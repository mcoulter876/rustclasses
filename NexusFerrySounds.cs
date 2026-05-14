using System;
using UnityEngine;

// Token: 0x0200004B RID: 75
public class NexusFerrySounds : MonoBehaviour, IClientComponent
{
	// Token: 0x04000118 RID: 280
	[SerializeField]
	private global::NexusFerry ferry;

	// Token: 0x04000119 RID: 281
	[SerializeField]
	private float roughHalfWidth = 5f;

	// Token: 0x0400011A RID: 282
	[SerializeField]
	private float roughHalfLength = 10f;

	// Token: 0x0400011B RID: 283
	private float soundCullDistanceSq;

	// Token: 0x0400011C RID: 284
	[SerializeField]
	[Header("Engine")]
	private global::SoundDefinition engineLoopDef;

	// Token: 0x0400011D RID: 285
	private global::Sound engineLoop;

	// Token: 0x0400011E RID: 286
	private global::SoundModulation.Modulator engineGainMod;

	// Token: 0x0400011F RID: 287
	private global::SoundModulation.Modulator enginePitchMod;

	// Token: 0x04000120 RID: 288
	[SerializeField]
	private global::SoundDefinition engineStartDef;

	// Token: 0x04000121 RID: 289
	[SerializeField]
	private global::SoundDefinition engineStopDef;

	// Token: 0x04000122 RID: 290
	[SerializeField]
	private AnimationCurve engineGainCurve;

	// Token: 0x04000123 RID: 291
	[SerializeField]
	private AnimationCurve enginePitchCurve;

	// Token: 0x04000124 RID: 292
	[SerializeField]
	private float engineGainChangeRate = 1f;

	// Token: 0x04000125 RID: 293
	[SerializeField]
	private float enginePitchChangeRate = 0.5f;

	// Token: 0x04000126 RID: 294
	[SerializeField]
	private Transform engineTransform;

	// Token: 0x04000127 RID: 295
	[SerializeField]
	[Header("Water")]
	private global::SoundDefinition waterIdleDef;

	// Token: 0x04000128 RID: 296
	[SerializeField]
	private global::SoundDefinition waterSideMovementSlowDef;

	// Token: 0x04000129 RID: 297
	[SerializeField]
	private global::SoundDefinition waterSideMovementFastDef;

	// Token: 0x0400012A RID: 298
	[SerializeField]
	private AnimationCurve waterMovementGainCurve;

	// Token: 0x0400012B RID: 299
	[SerializeField]
	private float waterMovementGainChangeRate = 0.5f;

	// Token: 0x0400012C RID: 300
	[SerializeField]
	private AnimationCurve waterDistanceGainCurve;

	// Token: 0x0400012D RID: 301
	private global::Sound leftWaterSound;

	// Token: 0x0400012E RID: 302
	private global::SoundModulation.Modulator leftWaterGainMod;

	// Token: 0x0400012F RID: 303
	private global::Sound rightWaterSound;

	// Token: 0x04000130 RID: 304
	private global::SoundModulation.Modulator rightWaterGainMod;

	// Token: 0x04000131 RID: 305
	[SerializeField]
	private Vector3 sideSoundLineStern;

	// Token: 0x04000132 RID: 306
	[SerializeField]
	private Vector3 sideSoundLineBow;

	// Token: 0x04000133 RID: 307
	[SerializeField]
	[Header("Dock")]
	private global::SoundDefinition dockArrivalSoundDef;

	// Token: 0x04000134 RID: 308
	[SerializeField]
	private global::SoundDefinition dockDepartureSoundDef;

	// Token: 0x04000135 RID: 309
	[SerializeField]
	private Transform dockSoundTransform;

	// Token: 0x04000136 RID: 310
	[Header("Ambient")]
	private global::Sound ambientIdleSound;

	// Token: 0x04000137 RID: 311
	[SerializeField]
	private global::SoundDefinition ambientActiveLoopDef;

	// Token: 0x04000138 RID: 312
	private global::Sound ambientActiveSound;

	// Token: 0x04000139 RID: 313
	private Line leftSoundLine;

	// Token: 0x0400013A RID: 314
	private Line rightSoundLine;

	// Token: 0x0400013B RID: 315
	[Header("Runtime")]
	public bool engineOn = true;
}
