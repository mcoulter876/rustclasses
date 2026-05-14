using System;
using UnityEngine;

// Token: 0x02001310 RID: 4880
public class RotaryGunCylinderViewmodelComponent : MonoBehaviour, global::IViewmodelComponent, global::IAnimationEventReceiver
{
	// Token: 0x040069DA RID: 27098
	public Transform AmmoCylinderRoot;

	// Token: 0x040069DB RID: 27099
	[Tooltip("Root GameObject for the ammo piece which is visible in the midst of a reload.")]
	public GameObject MainReloadingAmmoRoot;

	// Token: 0x040069DC RID: 27100
	[Tooltip("Root GameObjects for the ammo pieces visible inside the cylinder.")]
	public GameObject[] AmmoLocationRoots;

	// Token: 0x040069DD RID: 27101
	public global::RotaryGunCylinderViewmodelComponent.AmmoVisualSwapData[] AmmoVisualSwapSetups;

	// Token: 0x040069DE RID: 27102
	[Min(0f)]
	public float AmmoEjectionVisibleDuration;

	// Token: 0x040069DF RID: 27103
	[Min(0f)]
	public float ReloadRotationDuration;

	// Token: 0x040069E0 RID: 27104
	[Min(0f)]
	public float FiredRotationDuration;

	// Token: 0x040069E1 RID: 27105
	public LeanTweenType ReloadRotationEaseType = LeanTweenType.linear;

	// Token: 0x040069E2 RID: 27106
	public LeanTweenType FiredRotationEaseType = LeanTweenType.linear;

	// Token: 0x02001311 RID: 4881
	[Serializable]
	public class AmmoVisualSwapData
	{
		// Token: 0x040069E3 RID: 27107
		public global::ItemDefinition AmmoItem;

		// Token: 0x040069E4 RID: 27108
		public GameObject[] AmmoVisualRoots;
	}

	// Token: 0x02001312 RID: 4882
	public enum RotationType
	{
		// Token: 0x040069E6 RID: 27110
		Reload,
		// Token: 0x040069E7 RID: 27111
		GunFired
	}
}
