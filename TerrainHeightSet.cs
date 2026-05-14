using System;
using UnityEngine;

// Token: 0x02000EA1 RID: 3745
public class TerrainHeightSet : global::TerrainModifier
{
	// Token: 0x060064B8 RID: 25784 RVA: 0x0024550C File Offset: 0x0024370C
	protected override void Apply(Vector3 position, float opacity, float radius, float fade)
	{
		if (!global::TerrainMeta.HeightMap)
		{
			return;
		}
		switch (this.HeightMode)
		{
		case global::TerrainHeightSet.Mode.Set:
			global::TerrainMeta.HeightMap.SetHeight(position, opacity, radius, fade);
			return;
		case global::TerrainHeightSet.Mode.Raise:
			global::TerrainMeta.HeightMap.RaiseHeight(position, opacity, radius, fade);
			return;
		case global::TerrainHeightSet.Mode.Lower:
			global::TerrainMeta.HeightMap.LowerHeight(position, opacity, radius, fade);
			return;
		default:
			return;
		}
	}

	// Token: 0x040053DD RID: 21469
	public global::TerrainHeightSet.Mode HeightMode;

	// Token: 0x02000EA2 RID: 3746
	public enum Mode
	{
		// Token: 0x040053DF RID: 21471
		Set,
		// Token: 0x040053E0 RID: 21472
		Raise,
		// Token: 0x040053E1 RID: 21473
		Lower
	}
}
