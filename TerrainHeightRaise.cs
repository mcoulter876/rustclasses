using System;
using UnityEngine;

// Token: 0x02000EA0 RID: 3744
public class TerrainHeightRaise : global::TerrainModifier
{
	// Token: 0x060064B6 RID: 25782 RVA: 0x002454E4 File Offset: 0x002436E4
	protected override void Apply(Vector3 position, float opacity, float radius, float fade)
	{
		if (!global::TerrainMeta.HeightMap)
		{
			return;
		}
		global::TerrainMeta.HeightMap.RaiseHeight(position, opacity, radius, fade);
	}
}
