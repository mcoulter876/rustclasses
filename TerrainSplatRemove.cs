using System;
using UnityEngine;

// Token: 0x02000EA6 RID: 3750
public class TerrainSplatRemove : global::TerrainModifier
{
	// Token: 0x060064C2 RID: 25794 RVA: 0x00245658 File Offset: 0x00243858
	protected override void Apply(Vector3 position, float opacity, float radius, float fade)
	{
		if (!global::TerrainMeta.SplatMap)
		{
			return;
		}
		if (!global::TerrainMeta.TopologyMap)
		{
			return;
		}
		if (global::TerrainMeta.TopologyMap.GetTopology(position, 8388608))
		{
			return;
		}
		global::TerrainMeta.SplatMap.RemoveSplat(position, (int)this.SplatType, opacity, radius, fade);
	}

	// Token: 0x040053E5 RID: 21477
	public TerrainSplat.Enum SplatType;
}
