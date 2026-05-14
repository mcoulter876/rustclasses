using System;
using UnityEngine;

// Token: 0x02000E9F RID: 3743
public class TerrainHeightAdd : global::TerrainModifier
{
	// Token: 0x060064B4 RID: 25780 RVA: 0x002454A0 File Offset: 0x002436A0
	protected override void Apply(Vector3 position, float opacity, float radius, float fade)
	{
		if (!global::TerrainMeta.HeightMap)
		{
			return;
		}
		global::TerrainMeta.HeightMap.AddHeight(position, opacity * this.Delta * global::TerrainMeta.OneOverSize.y, radius, fade);
	}

	// Token: 0x040053DC RID: 21468
	public float Delta = 1f;
}
