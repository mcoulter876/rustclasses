using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ConVar;
using Facepunch;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Instancing
{
	// Token: 0x0200145C RID: 5212
	public class CellMeshAllocator
	{
		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x0600767D RID: 30333 RVA: 0x0029AE28 File Offset: 0x00299028
		// (set) Token: 0x0600767E RID: 30334 RVA: 0x0029AE30 File Offset: 0x00299030
		public int CellCount { get; private set; }

		// Token: 0x0600767F RID: 30335 RVA: 0x0029AE3C File Offset: 0x0029903C
		public void Initialize()
		{
			this.AllocateNativeMemory();
			this.meshLookup = new Dictionary<long, int>();
			this.sliceIndexLookup = new Dictionary<long, int>();
			this.sliceLists = new Dictionary<int, List<long>>();
			this.partitions = new Dictionary<int, CellMeshAllocator.CellPartition>();
			this.recycledCells = new List<CellId>();
			this.CellCount = 0;
		}

		// Token: 0x06007680 RID: 30336 RVA: 0x0029AE90 File Offset: 0x00299090
		public void OnDestroy()
		{
			this.FreeNativeMemory();
			this.dirty = false;
		}

		// Token: 0x06007681 RID: 30337 RVA: 0x0029AEA0 File Offset: 0x002990A0
		private void AllocateNativeMemory()
		{
			this.Cells = new NativeArray<CellHeader>(8192, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			int length = this.Cells.Length * 32;
			this.CullData = new NativeArray<InstancedCullData>(length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this.PositionData = new NativeArray<float4x4>(length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this.OverrideArray = new NativeArray<MeshOverrideData>(length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this.PositionBuffer = new GPUBuffer<float4x4>(length, GPUBuffer.Target.Structured);
			this.CullingDataBuffer = new GPUBuffer<InstancedCullData>(length, GPUBuffer.Target.Structured);
			this.OverrideBuffer = new GPUBuffer<MeshOverrideData>(length, GPUBuffer.Target.Structured);
		}

		// Token: 0x06007682 RID: 30338 RVA: 0x0029AF20 File Offset: 0x00299120
		private void FreeNativeMemory()
		{
			ref this.Cells.SafeDispose<CellHeader>();
			ref this.CullData.SafeDispose<InstancedCullData>();
			ref this.PositionData.SafeDispose<float4x4>();
			GPUBuffer<float4x4> positionBuffer = this.PositionBuffer;
			if (positionBuffer != null)
			{
				positionBuffer.Dispose();
			}
			this.PositionBuffer = null;
			GPUBuffer<InstancedCullData> cullingDataBuffer = this.CullingDataBuffer;
			if (cullingDataBuffer != null)
			{
				cullingDataBuffer.Dispose();
			}
			this.CullingDataBuffer = null;
		}

		// Token: 0x06007683 RID: 30339 RVA: 0x0029AF80 File Offset: 0x00299180
		public CellId AddMesh(InstancedCullData data, int partitionKey, float4x4 localToWorld)
		{
			CellMeshAllocator.CellPartition cellPartition;
			if (!this.partitions.TryGetValue(partitionKey, out cellPartition))
			{
				cellPartition = Facepunch.Pool.Get<CellMeshAllocator.CellPartition>();
				this.partitions[partitionKey] = cellPartition;
			}
			if (cellPartition.CellsWithSpace.IsNullOrEmpty<CellId>())
			{
				cellPartition.AddCellWithSpace(this.CreateCell(partitionKey));
			}
			CellId cellId = cellPartition.CellsWithSpace[cellPartition.CellsWithSpace.Count - 1];
			CellHeader cellHeader = this.Cells[cellId.Index];
			int num = cellHeader.StartIndex + cellHeader.Count;
			cellHeader.Count++;
			int count = cellHeader.Count;
			this.Cells[cellId.Index] = cellHeader;
			List<long> list;
			if (!this.sliceLists.TryGetValue(data.RendererId, out list))
			{
				list = new List<long>();
				this.sliceLists[data.RendererId] = list;
			}
			data.SliceIndex = list.Count;
			list.Add(data.VirtualMeshId);
			this.CullData[num] = data;
			this.PositionData[num] = localToWorld;
			this.OverrideArray[num] = default(MeshOverrideData);
			if (ConVar.Render.computebuffer_setdata_immediate)
			{
				this.CullingDataBuffer.SetData(this.CullData, num, num, 1);
				this.PositionBuffer.SetData(this.PositionData, num, num, 1);
				this.OverrideBuffer.SetData(this.OverrideArray, num, num, 1);
			}
			else
			{
				this.dirty = true;
			}
			this.meshLookup.Add(data.VirtualMeshId, num);
			if (count == 32)
			{
				cellPartition.RemoveCellWithSpace(cellId);
				cellPartition.AddPackedCell(cellId);
			}
			else if (count > 32)
			{
				Debug.LogError(string.Format("AddMesh() fucked up: >{0} elements in cell {1}", 32, cellId));
			}
			return cellId;
		}

		// Token: 0x06007684 RID: 30340 RVA: 0x0029B13C File Offset: 0x0029933C
		public bool TryRemoveMesh(long virtualMeshId, out InstancedCullData removedData)
		{
			int num;
			if (!this.meshLookup.TryGetValue(virtualMeshId, out num))
			{
				removedData = default(InstancedCullData);
				return false;
			}
			removedData = this.CullData[num];
			CellId cellId = this.GetCellId(num);
			CellHeader cellHeader = this.Cells[cellId.Index];
			int num2 = cellHeader.StartIndex + cellHeader.Count - 1;
			int count = cellHeader.Count;
			int partitionKey = cellHeader.PartitionKey;
			int num3 = cellHeader.Count - 1;
			cellHeader.Count = num3;
			this.Cells[cellId.Index] = cellHeader;
			if (num != num2)
			{
				InstancedCullData instancedCullData = this.CullData[num2];
				this.CullData[num] = instancedCullData;
				this.PositionData[num] = this.PositionData[num2];
				this.OverrideArray[num] = this.OverrideArray[num2];
				this.meshLookup[instancedCullData.VirtualMeshId] = num;
				if (ConVar.Render.computebuffer_setdata_immediate)
				{
					this.CullingDataBuffer.SetData(this.CullData, num, num, 1);
					this.PositionBuffer.SetData(this.PositionData, num, num, 1);
					this.OverrideBuffer.SetData(this.OverrideArray, num, num, 1);
				}
				else
				{
					this.dirty = true;
				}
			}
			this.CullData[num2] = default(InstancedCullData);
			if (ConVar.Render.computebuffer_setdata_immediate)
			{
				this.CullingDataBuffer.SetData(this.CullData, num2, num2, 1);
			}
			else
			{
				this.dirty = true;
			}
			List<long> list = this.sliceLists[removedData.RendererId];
			long num4 = list[list.Count - 1];
			if (removedData.VirtualMeshId != num4)
			{
				int num5 = this.meshLookup[num4];
				InstancedCullData value = this.CullData[num5];
				value.SliceIndex = removedData.SliceIndex;
				this.CullData[num5] = value;
				if (ConVar.Render.computebuffer_setdata_immediate)
				{
					this.CullingDataBuffer.SetData(this.CullData, num5, num5, 1);
				}
				else
				{
					this.dirty = true;
				}
				list[removedData.SliceIndex] = num4;
			}
			list.RemoveAt(list.Count - 1);
			CellMeshAllocator.CellPartition cellPartition = this.partitions[partitionKey];
			if (count == 32)
			{
				cellPartition.RemovePackedCell(cellId);
				cellPartition.AddCellWithSpace(cellId);
			}
			else if (num3 == 0)
			{
				cellPartition.RemoveCellWithSpace(cellId);
				if (cellPartition.IsEmpty())
				{
					this.partitions.Remove(partitionKey);
					Facepunch.Pool.Free<CellMeshAllocator.CellPartition>(ref cellPartition);
				}
				this.RecycleCell(cellId);
			}
			this.meshLookup.Remove(virtualMeshId);
			return true;
		}

		// Token: 0x06007685 RID: 30341 RVA: 0x0029B3D0 File Offset: 0x002995D0
		public InstancedMeshData? TryGetMeshData(long virtualMeshId)
		{
			int index;
			if (!this.meshLookup.TryGetValue(virtualMeshId, out index))
			{
				return null;
			}
			return new InstancedMeshData?(new InstancedMeshData
			{
				CullData = this.CullData[index],
				LocalToWorld = this.PositionData[index]
			});
		}

		// Token: 0x06007686 RID: 30342 RVA: 0x0029B42C File Offset: 0x0029962C
		public void SetMeshVisible(long virtualMeshId, bool visible)
		{
			int num;
			if (!this.meshLookup.TryGetValue(virtualMeshId, out num))
			{
				Debug.LogError(string.Format("Trying to remove mesh {0} that doesn't exist", virtualMeshId));
				return;
			}
			InstancedCullData value = this.CullData[num];
			if (value.IsVisible != visible)
			{
				value.IsVisible = visible;
				this.CullData[num] = value;
				if (ConVar.Render.computebuffer_setdata_immediate)
				{
					this.CullingDataBuffer.SetData(this.CullData, num, num, 1);
					return;
				}
				this.dirty = true;
			}
		}

		// Token: 0x06007687 RID: 30343 RVA: 0x0029B4B0 File Offset: 0x002996B0
		public void SetOverride(long virtualMeshId, MeshOverrideData newData)
		{
			int num;
			if (!this.meshLookup.TryGetValue(virtualMeshId, out num))
			{
				Debug.LogError(string.Format("Trying to set override of mesh {0} that doesn't exist", virtualMeshId));
				return;
			}
			if (this.OverrideArray[num] != newData)
			{
				this.OverrideArray[num] = newData;
				if (ConVar.Render.computebuffer_setdata_immediate)
				{
					this.OverrideBuffer.SetData(this.OverrideArray, num, num, 1);
					return;
				}
				this.dirty = true;
			}
		}

		// Token: 0x06007688 RID: 30344 RVA: 0x0029B528 File Offset: 0x00299728
		private CellId CreateCell(int sortingKey)
		{
			CellId cellId;
			if (this.recycledCells.Count > 0)
			{
				cellId = this.recycledCells[this.recycledCells.Count - 1];
				this.recycledCells.RemoveAt(this.recycledCells.Count - 1);
			}
			else
			{
				cellId = new CellId(this.CellCount);
				int cellCount = this.CellCount;
				this.CellCount = cellCount + 1;
			}
			if (this.Cells.Length <= this.CellCount)
			{
				this.ExpandData();
			}
			this.Cells[cellId.Index] = new CellHeader
			{
				Count = 0,
				PartitionKey = sortingKey,
				StartIndex = cellId.Index * 32
			};
			return cellId;
		}

		// Token: 0x06007689 RID: 30345 RVA: 0x0029B5E8 File Offset: 0x002997E8
		public void ExpandData()
		{
			ref this.Cells.Expand(this.Cells.Length * 2, NativeArrayOptions.ClearMemory, true, false);
			int newCapacity = this.Cells.Length * 32;
			ref this.CullData.Expand(newCapacity, NativeArrayOptions.ClearMemory, true, false);
			ref this.PositionData.Expand(newCapacity, NativeArrayOptions.ClearMemory, true, false);
			ref this.OverrideArray.Expand(newCapacity, NativeArrayOptions.ClearMemory, true, false);
			this.CullingDataBuffer.Expand(newCapacity, false);
			this.CullingDataBuffer.SetData(this.CullData);
			this.PositionBuffer.Expand(newCapacity, false);
			this.PositionBuffer.SetData(this.PositionData);
			this.OverrideBuffer.Expand(newCapacity, false);
			this.OverrideBuffer.SetData(this.OverrideArray);
		}

		// Token: 0x0600768A RID: 30346 RVA: 0x0029B6A8 File Offset: 0x002998A8
		private void RecycleCell(CellId cellId)
		{
			this.recycledCells.Add(cellId);
		}

		// Token: 0x0600768B RID: 30347 RVA: 0x0029B6B8 File Offset: 0x002998B8
		private CellId GetCellId(int index)
		{
			return new CellId(index / 32);
		}

		// Token: 0x0600768C RID: 30348 RVA: 0x0029B6C4 File Offset: 0x002998C4
		public void PrintMemoryUsage(StringBuilder builder)
		{
			int num = this.Cells.Take(this.CellCount).Sum((CellHeader x) => 32 - x.Count);
			int num2 = this.CellCount * 32;
			builder.AppendLine("### CellAllocator ###");
			builder.AppendLine(string.Format("Cells: {0}", this.CellCount));
			builder.AppendLine(string.Format("Empty Space In Cells: {0} / {1} ({2}%)", num, num2, Math.Round((double)num / (double)num2, 1)));
			builder.MemoryUsage("Cell Headers", this.Cells, -1);
			builder.MemoryUsage("Data Array", this.CullData, -1);
			builder.MemoryUsage("MeshLookup", this.meshLookup);
			builder.MemoryUsage("Recycled Cells", this.recycledCells);
			builder.MemoryUsage("Partitions", this.partitions);
			builder.AppendLine("# Allocation Summary #");
			var array = (from x in this.Cells.Take(this.CellCount)
			group x by x.Count into x
			select new
			{
				amountInCell = x.Key,
				count = x.Count<CellHeader>()
			} into x
			orderby x.amountInCell
			select x).ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				var <>f__AnonymousType = array[i];
				builder.AppendLine(string.Format("{0}/{1} Cells: {2}", <>f__AnonymousType.amountInCell, 32, <>f__AnonymousType.count));
			}
		}

		// Token: 0x0600768D RID: 30349 RVA: 0x0029B8A0 File Offset: 0x00299AA0
		public void FlushComputeBuffers()
		{
			if (this.dirty)
			{
				this.dirty = false;
				this.CullingDataBuffer.SetData(this.CullData);
				this.PositionBuffer.SetData(this.PositionData);
				this.OverrideBuffer.SetData(this.OverrideArray);
			}
		}

		// Token: 0x04007006 RID: 28678
		public const int CellCapacity = 32;

		// Token: 0x04007007 RID: 28679
		private const int initialCellCount = 8192;

		// Token: 0x04007008 RID: 28680
		public const int InitialCapacity = 262144;

		// Token: 0x04007009 RID: 28681
		private Dictionary<int, CellMeshAllocator.CellPartition> partitions = new Dictionary<int, CellMeshAllocator.CellPartition>();

		// Token: 0x0400700A RID: 28682
		private List<CellId> recycledCells = new List<CellId>();

		// Token: 0x0400700C RID: 28684
		private Dictionary<long, int> meshLookup = new Dictionary<long, int>();

		// Token: 0x0400700D RID: 28685
		public Dictionary<long, int> sliceIndexLookup = new Dictionary<long, int>();

		// Token: 0x0400700E RID: 28686
		private Dictionary<int, List<long>> sliceLists = new Dictionary<int, List<long>>();

		// Token: 0x0400700F RID: 28687
		public NativeArray<CellHeader> Cells;

		// Token: 0x04007010 RID: 28688
		public NativeArray<InstancedCullData> CullData;

		// Token: 0x04007011 RID: 28689
		public NativeArray<float4x4> PositionData;

		// Token: 0x04007012 RID: 28690
		public NativeArray<MeshOverrideData> OverrideArray;

		// Token: 0x04007013 RID: 28691
		public GPUBuffer<float4x4> PositionBuffer;

		// Token: 0x04007014 RID: 28692
		public GPUBuffer<InstancedCullData> CullingDataBuffer;

		// Token: 0x04007015 RID: 28693
		public GPUBuffer<MeshOverrideData> OverrideBuffer;

		// Token: 0x04007016 RID: 28694
		private bool dirty;

		// Token: 0x0200145D RID: 5213
		private class CellPartition : Facepunch.Pool.IPooled
		{
			// Token: 0x0600768F RID: 30351 RVA: 0x0029B930 File Offset: 0x00299B30
			public bool IsEmpty()
			{
				return this.PackedCells.IsNullOrEmpty<CellId>() && this.CellsWithSpace.IsNullOrEmpty<CellId>();
			}

			// Token: 0x06007690 RID: 30352 RVA: 0x0029B94C File Offset: 0x00299B4C
			public void AddPackedCell(CellId cell)
			{
				if (this.PackedCells == null)
				{
					this.PackedCells = Facepunch.Pool.Get<List<CellId>>();
				}
				this.PackedCells.Add(cell);
			}

			// Token: 0x06007691 RID: 30353 RVA: 0x0029B970 File Offset: 0x00299B70
			public void RemovePackedCell(CellId cell)
			{
				if (this.PackedCells == null)
				{
					return;
				}
				this.PackedCells.Remove(cell);
				if (this.PackedCells.Count == 0)
				{
					Facepunch.Pool.FreeUnmanaged<CellId>(ref this.PackedCells);
				}
			}

			// Token: 0x06007692 RID: 30354 RVA: 0x0029B9A0 File Offset: 0x00299BA0
			public void AddCellWithSpace(CellId cell)
			{
				if (this.CellsWithSpace == null)
				{
					this.CellsWithSpace = Facepunch.Pool.Get<List<CellId>>();
				}
				this.CellsWithSpace.Add(cell);
			}

			// Token: 0x06007693 RID: 30355 RVA: 0x0029B9C4 File Offset: 0x00299BC4
			public void RemoveCellWithSpace(CellId cell)
			{
				if (this.CellsWithSpace == null)
				{
					return;
				}
				this.CellsWithSpace.Remove(cell);
				if (this.CellsWithSpace.Count == 0)
				{
					Facepunch.Pool.FreeUnmanaged<CellId>(ref this.CellsWithSpace);
				}
			}

			// Token: 0x06007694 RID: 30356 RVA: 0x0029B9F4 File Offset: 0x00299BF4
			public void EnterPool()
			{
				if (this.PackedCells != null)
				{
					Facepunch.Pool.FreeUnmanaged<CellId>(ref this.PackedCells);
				}
				if (this.CellsWithSpace != null)
				{
					Facepunch.Pool.FreeUnmanaged<CellId>(ref this.CellsWithSpace);
				}
			}

			// Token: 0x06007695 RID: 30357 RVA: 0x0029BA1C File Offset: 0x00299C1C
			public void LeavePool()
			{
			}

			// Token: 0x04007017 RID: 28695
			public List<CellId> PackedCells;

			// Token: 0x04007018 RID: 28696
			public List<CellId> CellsWithSpace;
		}
	}
}
