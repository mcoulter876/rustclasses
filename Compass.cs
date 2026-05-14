using System;
using UnityEngine;

// Token: 0x020007B6 RID: 1974
public class Compass : global::HeldEntity
{
	// Token: 0x0400331F RID: 13087
	private const string WORLDMODEL_NEEDLE_PATH = "w_compass_rig/weapon_parent/weapon_root/needle";

	// Token: 0x04003320 RID: 13088
	private const string ADMIRE_ANIMEVENT_TAP1 = "AdmireTap1";

	// Token: 0x04003321 RID: 13089
	private const string ADMIRE_ANIMEVENT_TAP2 = "AdmireTap2";

	// Token: 0x04003322 RID: 13090
	[Header("Compass")]
	[SerializeField]
	[Tooltip("Change this if it does not feel like the needle direction is accurate.")]
	private float needleYawAngleOffset;

	// Token: 0x04003323 RID: 13091
	[SerializeField]
	[Min(0f)]
	private float needleStiffness = 50f;

	// Token: 0x04003324 RID: 13092
	[Range(0f, 1f)]
	[SerializeField]
	private float needleDamping = 0.5f;

	// Token: 0x04003325 RID: 13093
	[Min(0f)]
	[SerializeField]
	private float maxAcceleration = 1500f;

	// Token: 0x04003326 RID: 13094
	[Min(0f)]
	[SerializeField]
	private float maxSpeed = 360f;

	// Token: 0x04003327 RID: 13095
	[Tooltip("Random variance in how far off the needle will be from target when first deployed.")]
	[global::MinMax(0f, 180f)]
	[SerializeField]
	private global::MinMax startingAngleDelta;

	// Token: 0x04003328 RID: 13096
	[SerializeField]
	private float wiggleAmplitude = 0.5f;

	// Token: 0x04003329 RID: 13097
	[SerializeField]
	private float wiggleFrequency = 1.5f;

	// Token: 0x0400332A RID: 13098
	[SerializeField]
	[Min(0f)]
	[Tooltip("Velocity change when the admire animation taps the needle")]
	private float admireTapNeedleVelocity = 300f;
}
