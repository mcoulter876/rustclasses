using System;
using UnityEngine;

// Token: 0x020009CC RID: 2508
public class SnowmobileAudio : global::GroundVehicleAudio
{
	// Token: 0x04003ECB RID: 16075
	[Header("Engine")]
	[SerializeField]
	private global::EngineAudioSet engineAudioSet;

	// Token: 0x04003ECC RID: 16076
	[Header("Skis")]
	[SerializeField]
	private AnimationCurve skiGainCurve;

	// Token: 0x04003ECD RID: 16077
	[SerializeField]
	private global::SoundDefinition skiSlideSoundDef;

	// Token: 0x04003ECE RID: 16078
	[SerializeField]
	private global::SoundDefinition skiSlideSnowSoundDef;

	// Token: 0x04003ECF RID: 16079
	[SerializeField]
	private global::SoundDefinition skiSlideSandSoundDef;

	// Token: 0x04003ED0 RID: 16080
	[SerializeField]
	private global::SoundDefinition skiSlideGrassSoundDef;

	// Token: 0x04003ED1 RID: 16081
	[SerializeField]
	private global::SoundDefinition skiSlideWaterSoundDef;

	// Token: 0x04003ED2 RID: 16082
	[SerializeField]
	[Header("Movement")]
	private AnimationCurve movementGainCurve;

	// Token: 0x04003ED3 RID: 16083
	[SerializeField]
	private global::SoundDefinition movementLoopDef;

	// Token: 0x04003ED4 RID: 16084
	[SerializeField]
	private global::SoundDefinition suspensionLurchSoundDef;

	// Token: 0x04003ED5 RID: 16085
	[SerializeField]
	private float suspensionLurchMinExtensionDelta = 0.4f;

	// Token: 0x04003ED6 RID: 16086
	[SerializeField]
	private float suspensionLurchMinTimeBetweenSounds = 0.25f;
}
