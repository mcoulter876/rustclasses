using System;
using UnityEngine;

// Token: 0x02000A94 RID: 2708
public class EffectSilencerSelect : MonoBehaviour
{
	// Token: 0x06005490 RID: 21648 RVA: 0x001E3158 File Offset: 0x001E1358
	public bool GetEffectForSilencerType(global::ProjectileWeaponMod.SilencerType silencerType, out global::GameObjectRef result)
	{
		result = null;
		switch (silencerType)
		{
		case global::ProjectileWeaponMod.SilencerType.Military:
			result = this.MilitaryEffect;
			break;
		case global::ProjectileWeaponMod.SilencerType.OilFilter:
			result = this.OilFilterEffect;
			break;
		case global::ProjectileWeaponMod.SilencerType.SodaCan:
			result = this.SodaCanEffect;
			break;
		}
		return result != null && result.isValid;
	}

	// Token: 0x04004257 RID: 16983
	public global::GameObjectRef MilitaryEffect;

	// Token: 0x04004258 RID: 16984
	public global::GameObjectRef OilFilterEffect;

	// Token: 0x04004259 RID: 16985
	public global::GameObjectRef SodaCanEffect;
}
