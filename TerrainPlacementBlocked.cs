using System;
using UnityEngine;

// Token: 0x02000EA5 RID: 3749
public class TerrainPlacementBlocked : global::TerrainModifier
{
	// Token: 0x060064C0 RID: 25792 RVA: 0x00245630 File Offset: 0x00243830
	protected override void Apply(Vector3 position, float opacity, float radius, float fade)
	{
		if (!global::TerrainMeta.PlacementMap)
		{
			return;
		}
		global::TerrainMeta.PlacementMap.SetBlocked(position, radius, fade);
	}
}
