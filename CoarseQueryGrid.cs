using System;
using CoarseQueryGridJobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000DAC RID: 3500
[GenerateTestsForBurstCompatibility]
public struct CoarseQueryGrid : IDisposable
{
	// Token: 0x060060D4 RID: 24788 RVA: 0x00225778 File Offset: 0x00223978
	public CoarseQueryGrid(int cellSize, int maxWorldSizeXZ, float yCutoff)
	{
		this._cellSize = cellSize;
		this._cellXZDimensionCount = (int)((float)(maxWorldSizeXZ / cellSize) + 0.5f);
		this._gridCentre = new Vector2((float)maxWorldSizeXZ * 0.5f, (float)maxWorldSizeXZ * 0.5f);
		this._yCutoff = yCutoff;
		this._hasDisposed = false;
		this._result = new NativeReference<bool>(Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this._upperStaticSpatialArray = global::CoarseQueryGrid.RefCountedSpatialArray.Init(this._cellXZDimensionCount * this._cellXZDimensionCount);
		this._lowerStaticSpatialArray = global::CoarseQueryGrid.RefCountedSpatialArray.Init(this._cellXZDimensionCount * this._cellXZDimensionCount);
		this._dynamicBounds = new NativeList<Bounds>(Allocator.Persistent);
		this._cellClampLimit = this._upperStaticSpatialArray.Length - 1;
	}

	// Token: 0x060060D5 RID: 24789 RVA: 0x0022582C File Offset: 0x00223A2C
	private bool TouchesUpperSpatial(Bounds bounds)
	{
		return bounds.max.y >= this._yCutoff;
	}

	// Token: 0x060060D6 RID: 24790 RVA: 0x00225848 File Offset: 0x00223A48
	private bool TouchesUpperSpatial(Vector3 pos, float r)
	{
		return pos.y + r >= this._yCutoff;
	}

	// Token: 0x060060D7 RID: 24791 RVA: 0x00225860 File Offset: 0x00223A60
	private bool TouchesLowerSpatial(Bounds bounds)
	{
		return bounds.min.y <= this._yCutoff;
	}

	// Token: 0x060060D8 RID: 24792 RVA: 0x0022587C File Offset: 0x00223A7C
	private bool TouchesLowerSpatial(Vector3 pos, float r)
	{
		return pos.y - r <= this._yCutoff;
	}

	// Token: 0x060060D9 RID: 24793 RVA: 0x00225894 File Offset: 0x00223A94
	public void PrepareForDynamicPopulate(int dynamicCount)
	{
		if (this._hasDisposed)
		{
			return;
		}
		this._dynamicBounds.Clear();
		if (this._dynamicBounds.Capacity < dynamicCount)
		{
			this._dynamicBounds.SetCapacity(dynamicCount);
		}
	}

	// Token: 0x060060DA RID: 24794 RVA: 0x002258C4 File Offset: 0x00223AC4
	private bool CheckStateAdd()
	{
		if (this._hasDisposed)
		{
			Debug.LogError("Adding bounds to disposed CoarseQueryGrid");
		}
		return this._hasDisposed;
	}

	// Token: 0x060060DB RID: 24795 RVA: 0x002258E0 File Offset: 0x00223AE0
	public void AddDynamic(Bounds bounds)
	{
		if (this.CheckStateAdd())
		{
			return;
		}
		this._dynamicBounds.Add(bounds);
	}

	// Token: 0x060060DC RID: 24796 RVA: 0x002258F8 File Offset: 0x00223AF8
	public void AddStatic(Bounds bounds)
	{
		if (this.CheckStateAdd())
		{
			return;
		}
		bounds.Expand(0.1f);
		Vector2i min = this.WorldPosToStaticGrid(bounds.min);
		Vector2i max = this.WorldPosToStaticGrid(bounds.max);
		if (this.TouchesUpperSpatial(bounds))
		{
			this.AddStatic(min, max, this._upperStaticSpatialArray);
		}
		if (this.TouchesLowerSpatial(bounds))
		{
			this.AddStatic(min, max, this._lowerStaticSpatialArray);
		}
	}

	// Token: 0x060060DD RID: 24797 RVA: 0x00225964 File Offset: 0x00223B64
	private void AddStatic(Vector2i min, Vector2i max, global::CoarseQueryGrid.RefCountedSpatialArray spatial)
	{
		for (int i = min.x; i <= max.x; i++)
		{
			for (int j = min.y; j <= max.y; j++)
			{
				int index = this.GridToStaticIndex(new Vector2i(i, j));
				spatial.Add(index);
			}
		}
	}

	// Token: 0x060060DE RID: 24798 RVA: 0x002259B4 File Offset: 0x00223BB4
	public void RemoveStatic(Bounds bounds)
	{
		if (this._hasDisposed)
		{
			return;
		}
		bounds.Expand(0.1f);
		Vector2i min = this.WorldPosToStaticGrid(bounds.min);
		Vector2i max = this.WorldPosToStaticGrid(bounds.max);
		if (this.TouchesUpperSpatial(bounds))
		{
			this.RemoveStatic(min, max, this._upperStaticSpatialArray);
		}
		if (this.TouchesLowerSpatial(bounds))
		{
			this.RemoveStatic(min, max, this._lowerStaticSpatialArray);
		}
	}

	// Token: 0x060060DF RID: 24799 RVA: 0x00225A20 File Offset: 0x00223C20
	private void RemoveStatic(Vector2i min, Vector2i max, global::CoarseQueryGrid.RefCountedSpatialArray spatial)
	{
		for (int i = min.x; i <= max.x; i++)
		{
			for (int j = min.y; j <= max.y; j++)
			{
				int index = this.GridToStaticIndex(new Vector2i(i, j));
				spatial.Remove(index);
			}
		}
	}

	// Token: 0x060060E0 RID: 24800 RVA: 0x00225A70 File Offset: 0x00223C70
	public bool CheckJob(Bounds checkBounds)
	{
		if (this._hasDisposed)
		{
			return true;
		}
		CoarseQueryGridJobs.CheckBoundsJob checkBoundsJob = new CoarseQueryGridJobs.CheckBoundsJob
		{
			Grid = this,
			CheckBounds = checkBounds,
			Result = this._result
		};
		ref checkBoundsJob.RunByRef<CoarseQueryGridJobs.CheckBoundsJob>();
		return this._result.Value;
	}

	// Token: 0x060060E1 RID: 24801 RVA: 0x00225AC8 File Offset: 0x00223CC8
	public bool Check(Bounds checkBounds)
	{
		if (this._hasDisposed)
		{
			return true;
		}
		Vector2i min = this.WorldPosToStaticGrid(checkBounds.min);
		Vector2i max = this.WorldPosToStaticGrid(checkBounds.max);
		if (this.TouchesUpperSpatial(checkBounds) && this.Check(min, max, this._upperStaticSpatialArray))
		{
			return true;
		}
		if (this.TouchesLowerSpatial(checkBounds) && this.Check(min, max, this._lowerStaticSpatialArray))
		{
			return true;
		}
		foreach (Bounds bounds in this._dynamicBounds)
		{
			if (bounds.Intersects(checkBounds))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060060E2 RID: 24802 RVA: 0x00225B84 File Offset: 0x00223D84
	private bool Check(Vector2i min, Vector2i max, global::CoarseQueryGrid.RefCountedSpatialArray spatial)
	{
		for (int i = min.x; i <= max.x; i++)
		{
			for (int j = min.y; j <= max.y; j++)
			{
				int index = this.GridToStaticIndex(new Vector2i(i, j));
				if (spatial.Get(index))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060060E3 RID: 24803 RVA: 0x00225BD8 File Offset: 0x00223DD8
	public bool CheckJob(Vector3 worldPosition, float radius)
	{
		if (this._hasDisposed)
		{
			return true;
		}
		CoarseQueryGridJobs.CheckPosRadJob checkPosRadJob = new CoarseQueryGridJobs.CheckPosRadJob
		{
			Grid = this,
			CheckPos = worldPosition,
			CheckRad = radius,
			Result = this._result
		};
		ref checkPosRadJob.RunByRef<CoarseQueryGridJobs.CheckPosRadJob>();
		return this._result.Value;
	}

	// Token: 0x060060E4 RID: 24804 RVA: 0x00225C38 File Offset: 0x00223E38
	public JobHandle CheckJob(NativeArray<Vector3>.ReadOnly worldPositions, NativeArray<float>.ReadOnly radii, NativeList<int> overlapIndices)
	{
		if (this._hasDisposed)
		{
			throw new Exception("CoarseQueryGrid already disposed!");
		}
		CoarseQueryGridJobs.CheckPosRadBatchJob checkPosRadBatchJob = new CoarseQueryGridJobs.CheckPosRadBatchJob
		{
			Grid = this,
			Pos = worldPositions,
			Radii = radii,
			OverlapIndices = overlapIndices
		};
		return ref checkPosRadBatchJob.ScheduleByRef(default(JobHandle));
	}

	// Token: 0x060060E5 RID: 24805 RVA: 0x00225C98 File Offset: 0x00223E98
	public JobHandle CheckJobIndirect(NativeArray<Vector3>.ReadOnly worldPositions, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly indices, NativeList<int> overlapIndices)
	{
		if (this._hasDisposed)
		{
			throw new Exception("CoarseQueryGrid already disposed!");
		}
		CoarseQueryGridJobs.CheckPosRadBatchJobIndirect checkPosRadBatchJobIndirect = new CoarseQueryGridJobs.CheckPosRadBatchJobIndirect
		{
			Grid = this,
			Pos = worldPositions,
			Radii = radii,
			OverlapIndices = overlapIndices,
			Indices = indices
		};
		return ref checkPosRadBatchJobIndirect.ScheduleByRef(default(JobHandle));
	}

	// Token: 0x060060E6 RID: 24806 RVA: 0x00225D00 File Offset: 0x00223F00
	public bool Check(Vector3 worldPosition, float radius)
	{
		if (this._hasDisposed)
		{
			return true;
		}
		Vector2i min = this.WorldPosToStaticGrid(worldPosition - Vector3.one * radius);
		Vector2i max = this.WorldPosToStaticGrid(worldPosition + Vector3.one * radius);
		if (this.TouchesUpperSpatial(worldPosition, radius) && this.Check(min, max, this._upperStaticSpatialArray))
		{
			return true;
		}
		if (this.TouchesLowerSpatial(worldPosition, radius) && this.Check(min, max, this._lowerStaticSpatialArray))
		{
			return true;
		}
		float num = radius * radius;
		foreach (Bounds bounds in this._dynamicBounds)
		{
			if (Vector3.SqrMagnitude(bounds.ClosestPoint(worldPosition) - worldPosition) <= num)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060060E7 RID: 24807 RVA: 0x00225DE4 File Offset: 0x00223FE4
	public bool CheckJob(Vector3 start, Vector3 end, float radius)
	{
		if (this._hasDisposed)
		{
			return true;
		}
		Vector3 b = Vector3.one * radius;
		Vector3 b2 = Vector3.Min(start, end) - b;
		Vector3 a = Vector3.Max(start, end) + b;
		Bounds checkBounds = new Bounds((a + b2) * 0.5f, a - b2);
		return this.CheckJob(checkBounds);
	}

	// Token: 0x060060E8 RID: 24808 RVA: 0x00225E4C File Offset: 0x0022404C
	public JobHandle CheckJobIndirect(NativeArray<Vector3>.ReadOnly starts, NativeArray<Vector3>.ReadOnly ends, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly indices, NativeList<int> overlapIndices)
	{
		if (this._hasDisposed)
		{
			throw new Exception("CoarseQueryGrid already disposed!");
		}
		CoarseQueryGridJobs.CheckBoundsJobIndirect checkBoundsJobIndirect = new CoarseQueryGridJobs.CheckBoundsJobIndirect
		{
			Grid = this,
			Starts = starts,
			Ends = ends,
			Radii = radii,
			OverlapIndices = overlapIndices,
			Indices = indices
		};
		return ref checkBoundsJobIndirect.ScheduleByRef(default(JobHandle));
	}

	// Token: 0x060060E9 RID: 24809 RVA: 0x00225EC0 File Offset: 0x002240C0
	public bool Check(Vector3 start, Vector3 end, float radius)
	{
		if (this._hasDisposed)
		{
			return true;
		}
		Vector3 b = Vector3.one * radius;
		Vector3 b2 = Vector3.Min(start, end) - b;
		Vector3 a = Vector3.Max(start, end) + b;
		Bounds checkBounds = new Bounds((a + b2) * 0.5f, a - b2);
		return this.Check(checkBounds);
	}

	// Token: 0x060060EA RID: 24810 RVA: 0x00225F28 File Offset: 0x00224128
	private Vector2i WorldPosToStaticGrid(Vector3 worldPosition)
	{
		return new Vector2i((int)((worldPosition.x + this._gridCentre.x) / (float)this._cellSize), (int)((worldPosition.z + this._gridCentre.y) / (float)this._cellSize));
	}

	// Token: 0x060060EB RID: 24811 RVA: 0x00225F68 File Offset: 0x00224168
	private int GridToStaticIndex(Vector2i gridPosition)
	{
		return math.clamp(gridPosition.x + gridPosition.y * this._cellXZDimensionCount, 0, this._cellClampLimit);
	}

	// Token: 0x060060EC RID: 24812 RVA: 0x00225F8C File Offset: 0x0022418C
	public void Dispose()
	{
		this._hasDisposed = true;
		this._result.Dispose();
		this._dynamicBounds.Dispose();
		this._upperStaticSpatialArray.Dispose();
		this._lowerStaticSpatialArray.Dispose();
	}

	// Token: 0x0400501D RID: 20509
	private const float StaticBoundsInflation = 0.1f;

	// Token: 0x0400501E RID: 20510
	private readonly int _cellXZDimensionCount;

	// Token: 0x0400501F RID: 20511
	private readonly Vector2 _gridCentre;

	// Token: 0x04005020 RID: 20512
	private readonly float _yCutoff;

	// Token: 0x04005021 RID: 20513
	private readonly int _cellSize;

	// Token: 0x04005022 RID: 20514
	private readonly int _cellClampLimit;

	// Token: 0x04005023 RID: 20515
	private NativeReference<bool> _result;

	// Token: 0x04005024 RID: 20516
	private bool _hasDisposed;

	// Token: 0x04005025 RID: 20517
	private NativeList<Bounds> _dynamicBounds;

	// Token: 0x04005026 RID: 20518
	private global::CoarseQueryGrid.RefCountedSpatialArray _upperStaticSpatialArray;

	// Token: 0x04005027 RID: 20519
	private global::CoarseQueryGrid.RefCountedSpatialArray _lowerStaticSpatialArray;

	// Token: 0x02000DAD RID: 3501
	public struct RefCountedSpatialArray : IDisposable
	{
		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x060060ED RID: 24813 RVA: 0x00225FC4 File Offset: 0x002241C4
		public NativeArray<byte> RawArray
		{
			get
			{
				return this._array;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x060060EE RID: 24814 RVA: 0x00225FCC File Offset: 0x002241CC
		public int Length
		{
			get
			{
				return this._array.Length;
			}
		}

		// Token: 0x060060EF RID: 24815 RVA: 0x00225FDC File Offset: 0x002241DC
		public static global::CoarseQueryGrid.RefCountedSpatialArray Init(int length)
		{
			return new global::CoarseQueryGrid.RefCountedSpatialArray
			{
				_array = new NativeArray<byte>(length, Allocator.Persistent, NativeArrayOptions.ClearMemory)
			};
		}

		// Token: 0x060060F0 RID: 24816 RVA: 0x00226004 File Offset: 0x00224204
		public void Add(int index)
		{
			Debug.Assert(this._array[index] != byte.MaxValue);
			byte b = this._array[index];
			this._array[index] = b + 1;
		}

		// Token: 0x060060F1 RID: 24817 RVA: 0x00226048 File Offset: 0x00224248
		public void Remove(int index)
		{
			Debug.Assert(this._array[index] > 0);
			byte b = this._array[index];
			this._array[index] = b - 1;
		}

		// Token: 0x060060F2 RID: 24818 RVA: 0x00226084 File Offset: 0x00224284
		public bool Get(int index)
		{
			return this._array[index] > 0;
		}

		// Token: 0x060060F3 RID: 24819 RVA: 0x00226098 File Offset: 0x00224298
		public void Dispose()
		{
			this._array.Dispose();
		}

		// Token: 0x04005028 RID: 20520
		private NativeArray<byte> _array;
	}
}
