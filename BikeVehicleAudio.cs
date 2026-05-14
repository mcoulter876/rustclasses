using System;
using UnityEngine;

// Token: 0x0200094F RID: 2383
public class BikeVehicleAudio : global::GroundVehicleAudio
{
	// Token: 0x04003B8F RID: 15247
	[Header("Engine")]
	[SerializeField]
	private global::EngineAudioSet engineAudioSet;

	// Token: 0x04003B90 RID: 15248
	[Header("Suspension")]
	[SerializeField]
	private global::SoundDefinition suspensionDef;

	// Token: 0x04003B91 RID: 15249
	[SerializeField]
	private float suspensionMinExtensionDelta = 0.4f;

	// Token: 0x04003B92 RID: 15250
	[SerializeField]
	private float suspensionMinTimeBetweenSounds = 0.25f;

	// Token: 0x04003B93 RID: 15251
	[Header("Tires")]
	[SerializeField]
	private global::SoundDefinition tireDirtSoundDef;

	// Token: 0x04003B94 RID: 15252
	[SerializeField]
	private global::SoundDefinition tireGrassSoundDef;

	// Token: 0x04003B95 RID: 15253
	[SerializeField]
	private global::SoundDefinition tireSnowSoundDef;

	// Token: 0x04003B96 RID: 15254
	[SerializeField]
	private global::SoundDefinition tireWaterSoundDef;

	// Token: 0x04003B97 RID: 15255
	[SerializeField]
	private AnimationCurve tireGainCurve;

	// Token: 0x04003B98 RID: 15256
	[SerializeField]
	[Header("Skid")]
	private global::SoundDefinition skidSoundLoop;

	// Token: 0x04003B99 RID: 15257
	[SerializeField]
	private global::SoundDefinition skidSoundDirtLoop;

	// Token: 0x04003B9A RID: 15258
	[SerializeField]
	private global::SoundDefinition skidSoundSnowLoop;

	// Token: 0x04003B9B RID: 15259
	[SerializeField]
	private float skidMinSlip = 10f;

	// Token: 0x04003B9C RID: 15260
	[SerializeField]
	private float skidMaxSlip = 25f;
}
