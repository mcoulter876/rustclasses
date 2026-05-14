using System;
using UnityEngine;

// Token: 0x02000D76 RID: 3446
public class DecorSwim : global::DecorComponent
{
	// Token: 0x06006066 RID: 24678 RVA: 0x002238A0 File Offset: 0x00221AA0
	public override void Apply(ref Vector3 pos, ref Quaternion rot, ref Vector3 scale)
	{
		pos.y = global::WaterLevel.GetWaterSurface(pos, false, false, null);
		if (pos.y <= global::TerrainMeta.Position.y + 1f)
		{
			pos.y = 0f;
		}
	}
}
