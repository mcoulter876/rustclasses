using System;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000ECC RID: 3788
public class WaterVisibilityGrid : global::ICoarseQueryGridProvider, IDisposable
{
	// Token: 0x0600656D RID: 25965 RVA: 0x002492EC File Offset: 0x002474EC
	public WaterVisibilityGrid()
	{
		this._queryGrid = new global::CoarseQueryGrid(8, (int)(global::World.Size + 1000U), -5f);
		this._dynamicListSet = new ListHashSet<global::WaterVisibilityTrigger>();
	}

	// Token: 0x0600656E RID: 25966 RVA: 0x0024931C File Offset: 0x0024751C
	public global::CoarseQueryGrid GetQueryGrid()
	{
		this._queryGrid.PrepareForDynamicPopulate(this._dynamicListSet.Count);
		foreach (global::WaterVisibilityTrigger waterVisibilityTrigger in this._dynamicListSet.Values)
		{
			if (!(waterVisibilityTrigger == null) && !(waterVisibilityTrigger.volume == null) && !(waterVisibilityTrigger.volume.trigger == null))
			{
				this._queryGrid.AddDynamic(waterVisibilityTrigger.volume.trigger.bounds);
			}
		}
		return this._queryGrid;
	}

	// Token: 0x0600656F RID: 25967 RVA: 0x002493D0 File Offset: 0x002475D0
	public void AddTrigger(global::WaterVisibilityTrigger trigger)
	{
		if (trigger.IsDynamic)
		{
			this._dynamicListSet.Add(trigger);
			return;
		}
		this._queryGrid.AddStatic(trigger.volume.trigger.bounds);
	}

	// Token: 0x06006570 RID: 25968 RVA: 0x00249404 File Offset: 0x00247604
	public void RemoveTrigger(global::WaterVisibilityTrigger trigger)
	{
		if (trigger.IsDynamic)
		{
			this._dynamicListSet.Remove(trigger);
			return;
		}
		this._queryGrid.RemoveStatic(trigger.volume.trigger.bounds);
	}

	// Token: 0x06006571 RID: 25969 RVA: 0x00249438 File Offset: 0x00247638
	public bool Check(Bounds bounds)
	{
		return this.GetQueryGrid().CheckJob(bounds);
	}

	// Token: 0x06006572 RID: 25970 RVA: 0x00249454 File Offset: 0x00247654
	public bool Check(Vector3 worldPosition, float radius)
	{
		return this.GetQueryGrid().CheckJob(worldPosition, radius);
	}

	// Token: 0x06006573 RID: 25971 RVA: 0x00249474 File Offset: 0x00247674
	public JobHandle Check(NativeArray<Vector3>.ReadOnly positions, NativeArray<float>.ReadOnly radii, NativeList<int> results)
	{
		return this.GetQueryGrid().CheckJob(positions, radii, results);
	}

	// Token: 0x06006574 RID: 25972 RVA: 0x00249494 File Offset: 0x00247694
	public JobHandle CheckIndirect(NativeArray<Vector3>.ReadOnly positions, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly indices, NativeList<int> results)
	{
		return this.GetQueryGrid().CheckJobIndirect(positions, radii, indices, results);
	}

	// Token: 0x06006575 RID: 25973 RVA: 0x002494B4 File Offset: 0x002476B4
	public bool Check(Vector3 start, Vector3 end, float radius)
	{
		return this.GetQueryGrid().CheckJob(start, end, radius);
	}

	// Token: 0x06006576 RID: 25974 RVA: 0x002494D4 File Offset: 0x002476D4
	public JobHandle CheckIndirect(NativeArray<Vector3>.ReadOnly starts, NativeArray<Vector3>.ReadOnly ends, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly indices, NativeList<int> results)
	{
		return this.GetQueryGrid().CheckJobIndirect(starts, ends, radii, indices, results);
	}

	// Token: 0x06006577 RID: 25975 RVA: 0x002494F8 File Offset: 0x002476F8
	public void Dispose()
	{
		this._queryGrid.Dispose();
	}

	// Token: 0x04005499 RID: 21657
	private global::CoarseQueryGrid _queryGrid;

	// Token: 0x0400549A RID: 21658
	private const int CellSize = 8;

	// Token: 0x0400549B RID: 21659
	private readonly ListHashSet<global::WaterVisibilityTrigger> _dynamicListSet;
}
