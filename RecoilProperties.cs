using System;
using UnityEngine;

// Token: 0x02000FDB RID: 4059
[CreateAssetMenu(menuName = "Rust/Recoil Properties")]
public class RecoilProperties : ScriptableObject
{
	// Token: 0x060069CF RID: 27087 RVA: 0x00268608 File Offset: 0x00266808
	public global::RecoilProperties GetRecoil()
	{
		if (!(this.newRecoilOverride != null))
		{
			return this;
		}
		return this.newRecoilOverride;
	}

	// Token: 0x040059F6 RID: 23030
	public float recoilYawMin;

	// Token: 0x040059F7 RID: 23031
	public float recoilYawMax;

	// Token: 0x040059F8 RID: 23032
	public float recoilPitchMin;

	// Token: 0x040059F9 RID: 23033
	public float recoilPitchMax;

	// Token: 0x040059FA RID: 23034
	public float timeToTakeMin;

	// Token: 0x040059FB RID: 23035
	public float timeToTakeMax = 0.1f;

	// Token: 0x040059FC RID: 23036
	public float ADSScale = 0.5f;

	// Token: 0x040059FD RID: 23037
	public float movementPenalty;

	// Token: 0x040059FE RID: 23038
	public float clampPitch = float.NegativeInfinity;

	// Token: 0x040059FF RID: 23039
	public AnimationCurve pitchCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04005A00 RID: 23040
	public AnimationCurve yawCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04005A01 RID: 23041
	public bool useCurves;

	// Token: 0x04005A02 RID: 23042
	public bool curvesAsScalar;

	// Token: 0x04005A03 RID: 23043
	public int shotsUntilMax = 30;

	// Token: 0x04005A04 RID: 23044
	public float maxRecoilRadius = 5f;

	// Token: 0x04005A05 RID: 23045
	[Header("AimCone")]
	public bool overrideAimconeWithCurve;

	// Token: 0x04005A06 RID: 23046
	public float aimconeCurveScale = 1f;

	// Token: 0x04005A07 RID: 23047
	[Tooltip("How much to scale aimcone by based on how far into the shot sequence we are (shots v shotsUntilMax)")]
	public AnimationCurve aimconeCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04005A08 RID: 23048
	[Tooltip("Randomly select how much to scale final aimcone by per shot, you can use this to weigh a fraction of shots closer to the center")]
	public AnimationCurve aimconeProbabilityCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(0.5f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04005A09 RID: 23049
	[Tooltip("Scale the actual final aimcone produced by the ammunition itself if the ammo contains multiple projectiles")]
	public float ammoAimconeScaleMultiProjectile = 1f;

	// Token: 0x04005A0A RID: 23050
	[Tooltip("Scale the actual final aimcone produced by the ammunition itself if the ammo contains only one projectile")]
	public float ammoAimconeScaleSingleProjectile = 1f;

	// Token: 0x04005A0B RID: 23051
	public global::RecoilProperties newRecoilOverride;
}
