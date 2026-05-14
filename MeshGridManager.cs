using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Instancing
{
	// Token: 0x02001469 RID: 5225
	public class MeshGridManager
	{
		// Token: 0x060076CF RID: 30415 RVA: 0x0029C838 File Offset: 0x0029AA38
		public void Initialize()
		{
			this.AllocateNativeMemory();
		}

		// Token: 0x060076D0 RID: 30416 RVA: 0x0029C840 File Offset: 0x0029AA40
		public void OnDestroy()
		{
			this.FreeNativeMemory();
		}

		// Token: 0x060076D1 RID: 30417 RVA: 0x0029C848 File Offset: 0x0029AA48
		private void AllocateNativeMemory()
		{
			this.Grids = new NativeArray<GridJobData>(2049, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		}

		// Token: 0x060076D2 RID: 30418 RVA: 0x0029C85C File Offset: 0x0029AA5C
		private void FreeNativeMemory()
		{
			ref this.Grids.SafeDispose<GridJobData>();
		}

		// Token: 0x060076D3 RID: 30419 RVA: 0x0029C86C File Offset: 0x0029AA6C
		public int GetPartitionKey(float3 position, bool hasShadow)
		{
			int num = this.GetGridId(position);
			if (hasShadow && num != 2048)
			{
				num += 1024;
			}
			return num;
		}

		// Token: 0x060076D4 RID: 30420 RVA: 0x0029C898 File Offset: 0x0029AA98
		public void SetWorldSize(float worldSize)
		{
			this.GridSize = worldSize / 32f;
			this.HalfWorldSize = worldSize / 2f;
			this.UpdateGridBounds();
		}

		// Token: 0x060076D5 RID: 30421 RVA: 0x0029C8BC File Offset: 0x0029AABC
		private void UpdateGridBounds()
		{
			for (int i = 0; i < this.Grids.Length; i++)
			{
				GridJobData gridJobData = this.Grids[i];
				gridJobData.GridId = i;
				if (i < 1024)
				{
					gridJobData.CanBeFrustumCulled = true;
				}
				if (i < 2048)
				{
					Bounds gridBounds = this.GetGridBounds(i);
					gridJobData.CanBeDistanceCulled = true;
					gridJobData.MinBounds = gridBounds.min;
					gridJobData.MaxBounds = gridBounds.max;
				}
			}
		}

		// Token: 0x060076D6 RID: 30422 RVA: 0x0029C944 File Offset: 0x0029AB44
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int GetGridId(float3 point)
		{
			int num = (int)((point.x + this.HalfWorldSize) / this.GridSize);
			int num2 = (int)((point.z + this.HalfWorldSize) / this.GridSize);
			int result;
			if (num < 0 || num2 < 0 || num >= 32 || num2 >= 32)
			{
				result = 2048;
			}
			else
			{
				result = num + num2 * 32;
			}
			return result;
		}

		// Token: 0x060076D7 RID: 30423 RVA: 0x0029C9A0 File Offset: 0x0029ABA0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private float3 GetGridCenter(int gridId)
		{
			if (gridId >= 1024 && gridId < 2048)
			{
				gridId -= 1024;
			}
			float num = (float)(gridId % 32) * this.GridSize - this.HalfWorldSize;
			float num2 = (float)(gridId / 32) * this.GridSize - this.HalfWorldSize;
			return new float3(num + this.GridSize / 2f, 0f, num2 + this.GridSize / 2f);
		}

		// Token: 0x060076D8 RID: 30424 RVA: 0x0029CA14 File Offset: 0x0029AC14
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private Bounds GetGridBounds(int gridId)
		{
			float3 gridCenter = this.GetGridCenter(gridId);
			return new Bounds(gridCenter, new Vector3(this.GridSize, 1000f, this.GridSize));
		}

		// Token: 0x060076D9 RID: 30425 RVA: 0x0029CA4C File Offset: 0x0029AC4C
		public void PrintMemoryUsage(StringBuilder builder)
		{
			builder.AppendLine("### GridManager ###");
			builder.MemoryUsage("Grids", this.Grids, this.Grids.Length);
		}

		// Token: 0x04007053 RID: 28755
		public NativeArray<GridJobData> Grids;

		// Token: 0x04007054 RID: 28756
		private float HalfWorldSize;

		// Token: 0x04007055 RID: 28757
		private float GridSize;

		// Token: 0x04007056 RID: 28758
		private const int GridCount = 32;

		// Token: 0x04007057 RID: 28759
		private const int normalGridCount = 1024;

		// Token: 0x04007058 RID: 28760
		private const int shadowGridCount = 1024;

		// Token: 0x04007059 RID: 28761
		private const int outOfBoundsGrid = 2048;

		// Token: 0x0400705A RID: 28762
		private const int lastGridId = 2048;

		// Token: 0x0200146A RID: 5226
		private struct MeshGridKey
		{
			// Token: 0x0400705B RID: 28763
			public int SpatialId;

			// Token: 0x0400705C RID: 28764
			public bool IsShadow;
		}

		// Token: 0x0200146B RID: 5227
		private class GridAllocationInfo
		{
			// Token: 0x0400705D RID: 28765
			public List<int> Cells = new List<int>();
		}
	}
}
