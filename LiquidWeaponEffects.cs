using System;
using UnityEngine;

// Token: 0x020007C0 RID: 1984
public class LiquidWeaponEffects : MonoBehaviour
{
	// Token: 0x04003335 RID: 13109
	public ParticleSystem RootPS;

	// Token: 0x04003336 RID: 13110
	public ParticleSystem EmissionPS;

	// Token: 0x04003337 RID: 13111
	public ParticleSystem InnerEmissionPS;

	// Token: 0x04003338 RID: 13112
	public global::LiquidWobble Liquid;

	// Token: 0x04003339 RID: 13113
	[Header("Main Stream")]
	public float MinPressureSpeed = 1f;

	// Token: 0x0400333A RID: 13114
	public float MaxPressureSpeed = 20f;

	// Token: 0x0400333B RID: 13115
	public AnimationCurve PressureSpeedCurve;

	// Token: 0x0400333C RID: 13116
	public Vector2 StreamSize = new Vector2(0.04f, 0.08f);

	// Token: 0x0400333D RID: 13117
	public AnimationCurve PressureSizeMultiplierCurve;

	// Token: 0x0400333E RID: 13118
	[Header("Inner Stream")]
	public float MinPressureInnerSpeed = 1f;

	// Token: 0x0400333F RID: 13119
	public float MaxPressureInnerSpeed = 20f;

	// Token: 0x04003340 RID: 13120
	public AnimationCurve InnerPressureSpeedCurve;

	// Token: 0x04003341 RID: 13121
	public Vector2 InnerStreamSize = new Vector2(0.02f, 0.02f);

	// Token: 0x04003342 RID: 13122
	public AnimationCurve InnerPressureSizeMultiplierCurve;

	// Token: 0x04003343 RID: 13123
	[Header("Misc")]
	public bool UseImpactSplashEffect;

	// Token: 0x04003344 RID: 13124
	public global::GameObjectRef ImpactSplashEffect;

	// Token: 0x04003345 RID: 13125
	public float ImpactSplashEffectInterval = 0.1f;

	// Token: 0x04003346 RID: 13126
	public float FillSpeed = 1f;

	// Token: 0x04003347 RID: 13127
	[Header("Audio")]
	public bool firstPersonSounds;

	// Token: 0x04003348 RID: 13128
	public global::SoundDefinition shootStartSoundDef;

	// Token: 0x04003349 RID: 13129
	public global::SoundDefinition shootLoopSoundDef;

	// Token: 0x0400334A RID: 13130
	public global::SoundDefinition shootLowPressureLoopSoundDef;

	// Token: 0x0400334B RID: 13131
	public global::SoundDefinition impactStartSoundDef;

	// Token: 0x0400334C RID: 13132
	public global::SoundDefinition impactLoopSoundDef;
}
