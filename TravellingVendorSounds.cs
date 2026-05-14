using System;
using UnityEngine;

// Token: 0x020008BD RID: 2237
public class TravellingVendorSounds : MonoBehaviour
{
	// Token: 0x0400382C RID: 14380
	[SerializeField]
	[Header("Engine")]
	private global::EngineAudioSet EngineAudioSet;

	// Token: 0x0400382D RID: 14381
	[SerializeField]
	private global::BlendedLoopEngineSound blendedEngineLoops;

	// Token: 0x0400382E RID: 14382
	[SerializeField]
	private float engineRPMThrottleWeight = 0.75f;

	// Token: 0x0400382F RID: 14383
	[SerializeField]
	private float engineRPMThrottleSpeedWeight = 0.25f;

	// Token: 0x04003830 RID: 14384
	[SerializeField]
	private float engineRPMSpeedWeight = 0.25f;

	// Token: 0x04003831 RID: 14385
	[SerializeField]
	private float wheelRatioMultiplier = 600f;

	// Token: 0x04003832 RID: 14386
	[SerializeField]
	private global::SoundDefinition missGearSoundDef;

	// Token: 0x04003833 RID: 14387
	[SerializeField]
	private float gearMissCooldown = 5f;

	// Token: 0x04003834 RID: 14388
	[Header("Suspension")]
	[SerializeField]
	private global::SoundDefinition suspensionDef;

	// Token: 0x04003835 RID: 14389
	[SerializeField]
	private float suspensionMinTimeBetweenSounds = 0.25f;

	// Token: 0x04003836 RID: 14390
	[SerializeField]
	private float suspensionUpAngleDeltaThreshold = 0.05f;

	// Token: 0x04003837 RID: 14391
	[SerializeField]
	private AnimationCurve suspensionDeltaSpeedGain;

	// Token: 0x04003838 RID: 14392
	[SerializeField]
	private AnimationCurve suspensionUpAngleDeltaGain;

	// Token: 0x04003839 RID: 14393
	[SerializeField]
	[Header("Tires")]
	private global::SoundDefinition tireDirtSoundDef;

	// Token: 0x0400383A RID: 14394
	[SerializeField]
	private global::SoundDefinition tireGrassSoundDef;

	// Token: 0x0400383B RID: 14395
	[SerializeField]
	private global::SoundDefinition tireSnowSoundDef;

	// Token: 0x0400383C RID: 14396
	[SerializeField]
	private global::SoundDefinition tireWaterSoundDef;

	// Token: 0x0400383D RID: 14397
	[SerializeField]
	private AnimationCurve tireGainCurve;

	// Token: 0x0400383E RID: 14398
	[SerializeField]
	[Header("Movement")]
	private global::SoundDefinition movementLoopDef;

	// Token: 0x0400383F RID: 14399
	[SerializeField]
	private AnimationCurve movementLoopGainCurve;

	// Token: 0x04003840 RID: 14400
	[Header("Brakes")]
	[SerializeField]
	private global::SoundDefinition brakeLoopDef;

	// Token: 0x04003841 RID: 14401
	[SerializeField]
	private global::SoundDefinition brakeHissDef;

	// Token: 0x04003842 RID: 14402
	[SerializeField]
	private float brakeHissCooldown = 2f;

	// Token: 0x04003843 RID: 14403
	[SerializeField]
	[Header("Misc")]
	private global::SoundDefinition angryHornSoundDef;

	// Token: 0x04003844 RID: 14404
	[SerializeField]
	private global::SoundDefinition musicLoopSoundDef;
}
