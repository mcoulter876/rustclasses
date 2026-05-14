using System;
using UnityEngine;

// Token: 0x02000712 RID: 1810
public class FirstPersonEffect : MonoBehaviour, global::IEffect
{
	// Token: 0x040030BA RID: 12474
	public bool isGunShot;

	// Token: 0x040030BB RID: 12475
	[HideInInspector]
	public global::EffectParentToWeaponBone parentToWeaponComponent;
}
