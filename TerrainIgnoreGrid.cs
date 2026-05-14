using System;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000DB6 RID: 3510
public class TerrainIgnoreGrid : global::ICoarseQueryGridProvider, IDisposable
{
	// Token: 0x06006114 RID: 24852 RVA: 0x00226AE0 File Offset: 0x00224CE0
	public TerrainIgnoreGrid()
	{
		this._queryGrid = new global::CoarseQueryGrid(8, (int)(global::World.Size + 1000U), -5f);
	}

	// Token: 0x06006115 RID: 24853 RVA: 0x00226B04 File Offset: 0x00224D04
	public global::CoarseQueryGrid GetQueryGrid()
	{
		return this._queryGrid;
	}

	// Token: 0x06006116 RID: 24854 RVA: 0x00226B0C File Offset: 0x00224D0C
	public void AddTrigger(global::TerrainCollisionTrigger trigger)
	{
		this._queryGrid.AddStatic(trigger.volume.trigger.bounds);
	}

	// Token: 0x06006117 RID: 24855 RVA: 0x00226B2C File Offset: 0x00224D2C
	public void RemoveTrigger(global::TerrainCollisionTrigger trigger)
	{
		this._queryGrid.RemoveStatic(trigger.volume.trigger.bounds);
	}

	// Token: 0x06006118 RID: 24856 RVA: 0x00226B4C File Offset: 0x00224D4C
	public bool Check(Vector3 pos, float radius)
	{
		bool result;
		using (TimeWarning.New("TerrainIgnoreGrid.Check(pos,rad)", 0))
		{
			result = this._queryGrid.CheckJob(pos, radius);
		}
		return result;
	}

	// Token: 0x06006119 RID: 24857 RVA: 0x00226B90 File Offset: 0x00224D90
	public JobHandle Check(NativeArray<Vector3>.ReadOnly starts, NativeArray<float>.ReadOnly radii, NativeList<int> results)
	{
		return this._queryGrid.CheckJob(starts, radii, results);
	}

	// Token: 0x0600611A RID: 24858 RVA: 0x00226BA0 File Offset: 0x00224DA0
	public JobHandle CheckIndirect(NativeArray<Vector3>.ReadOnly pos, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly indices, NativeList<int> results)
	{
		return this._queryGrid.CheckJobIndirect(pos, radii, indices, results);
	}

	// Token: 0x0600611B RID: 24859 RVA: 0x00226BB4 File Offset: 0x00224DB4
	public bool Check(Vector3 pos)
	{
		bool result;
		using (TimeWarning.New("TerraingIgnoreGrid.Check(pos)", 0))
		{
			result = this._queryGrid.CheckJob(pos, 0f);
		}
		return result;
	}

	// Token: 0x0600611C RID: 24860 RVA: 0x00226BFC File Offset: 0x00224DFC
	public void Dispose()
	{
		this._queryGrid.Dispose();
	}

	// Token: 0x04005053 RID: 20563
	private global::CoarseQueryGrid _queryGrid;

	// Token: 0x04005054 RID: 20564
	private const int CellSize = 8;
}
