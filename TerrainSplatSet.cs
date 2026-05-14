using System;
using UnityEngine;

// Token: 0x02000EA7 RID: 3751
public class TerrainSplatSet : global::TerrainModifier
{
	// Token: 0x060064C4 RID: 25796 RVA: 0x002456B0 File Offset: 0x002438B0
	protected override void Apply(Vector3 position, float opacity, float radius, float fade)
	{
		if (!global::TerrainMeta.SplatMap)
		{
			return;
		}
		global::TerrainMeta.SplatMap.SetSplat(position, (int)this.SplatType, opacity, radius, fade);
	}

	// Token: 0x040053E6 RID: 21478
	public TerrainSplat.Enum SplatType;
}
