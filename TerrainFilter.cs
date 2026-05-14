using System;
using UnityEngine;

// Token: 0x02000DF9 RID: 3577
public class TerrainFilter : global::PrefabAttribute
{
	// Token: 0x06006323 RID: 25379 RVA: 0x00231B38 File Offset: 0x0022FD38
	public bool Check(Vector3 pos)
	{
		return (!this.CheckTerrainBounds || !global::TerrainMeta.OutOfBounds(pos)) && this.Filter.GetFactor(pos, this.CheckPlacementMap, this.CheckTopologyRadius) > 0f;
	}

	// Token: 0x06006324 RID: 25380 RVA: 0x00231B6C File Offset: 0x0022FD6C
	protected override Type GetIndexedType()
	{
		return typeof(global::TerrainFilter);
	}

	// Token: 0x04005177 RID: 20855
	public global::SpawnFilter Filter;

	// Token: 0x04005178 RID: 20856
	public bool CheckPlacementMap = true;

	// Token: 0x04005179 RID: 20857
	public bool CheckTerrainBounds;

	// Token: 0x0400517A RID: 20858
	public float CheckTopologyRadius;
}
