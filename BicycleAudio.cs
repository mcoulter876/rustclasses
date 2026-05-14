using System;
using UnityEngine;

// Token: 0x02000947 RID: 2375
public class BicycleAudio : global::BikeVehicleAudio
{
	// Token: 0x04003B61 RID: 15201
	[SerializeField]
	[Header("Bicycle")]
	private global::SoundDefinition pedalActiveSoundDef;

	// Token: 0x04003B62 RID: 15202
	[SerializeField]
	private global::SoundDefinition pedalCoastSoundDef;

	// Token: 0x04003B63 RID: 15203
	[SerializeField]
	private global::SoundDefinition pedalStartDef;

	// Token: 0x04003B64 RID: 15204
	[SerializeField]
	private global::SoundDefinition pedalStopDef;

	// Token: 0x04003B65 RID: 15205
	[SerializeField]
	private global::SoundDefinition bellSoundDef;

	// Token: 0x04003B66 RID: 15206
	[SerializeField]
	private AnimationCurve pedalGainCurve;

	// Token: 0x04003B67 RID: 15207
	[SerializeField]
	private AnimationCurve pedalPitchCurve;

	// Token: 0x04003B68 RID: 15208
	[SerializeField]
	private global::SlicedGranularAudioClip pedalClicks;

	// Token: 0x04003B69 RID: 15209
	[SerializeField]
	private AnimationCurve pedalClickFrequencyCurve;
}
