using System;
using UnityEngine;

// Token: 0x02000E9E RID: 3742
public class TerrainCarve : global::TerrainModifier
{
	// Token: 0x060064B2 RID: 25778 RVA: 0x00245474 File Offset: 0x00243674
	protected override void Apply(Vector3 position, float opacity, float radius, float fade)
	{
		if (!global::TerrainMeta.AlphaMap)
		{
			return;
		}
		global::TerrainMeta.AlphaMap.SetAlpha(position, 0f, opacity, radius, fade);
	}
}
