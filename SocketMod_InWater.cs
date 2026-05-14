using System;
using UnityEngine;

// Token: 0x020005EE RID: 1518
public class SocketMod_InWater : global::SocketMod
{
	// Token: 0x170004A0 RID: 1184
	// (get) Token: 0x06003FC8 RID: 16328 RVA: 0x00181C0C File Offset: 0x0017FE0C
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			if (!this.wantsInWater)
			{
				return global::ConstructionErrors.InWater;
			}
			if (!this.excludeArtificialWater)
			{
				return global::ConstructionErrors.WantsWater;
			}
			return global::ConstructionErrors.WantsWaterBody;
		}
	}

	// Token: 0x06003FC9 RID: 16329 RVA: 0x00181C30 File Offset: 0x0017FE30
	public override bool DoCheck(global::Construction.Placement place)
	{
		global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(place.position + place.rotation * this.worldPosition - new Vector3(0f, 0.1f, 0f), true, true, null);
		bool isValid = waterInfo.isValid;
		bool artificalWater = waterInfo.artificalWater;
		return isValid == this.wantsInWater && (!artificalWater || !this.excludeArtificialWater);
	}

	// Token: 0x04002C2D RID: 11309
	public bool wantsInWater = true;

	// Token: 0x04002C2E RID: 11310
	public bool excludeArtificialWater;
}
