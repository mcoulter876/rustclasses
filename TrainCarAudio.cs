using System;
using UnityEngine;

// Token: 0x020009E5 RID: 2533
public class TrainCarAudio : MonoBehaviour
{
	// Token: 0x04003F71 RID: 16241
	[Header("Train Car Audio")]
	[SerializeField]
	private global::TrainCar trainCar;

	// Token: 0x04003F72 RID: 16242
	[SerializeField]
	private global::SoundDefinition movementStartDef;

	// Token: 0x04003F73 RID: 16243
	[SerializeField]
	private global::SoundDefinition movementStopDef;

	// Token: 0x04003F74 RID: 16244
	[SerializeField]
	private global::SoundDefinition movementLoopDef;

	// Token: 0x04003F75 RID: 16245
	[SerializeField]
	private AnimationCurve movementLoopGainCurve;

	// Token: 0x04003F76 RID: 16246
	[SerializeField]
	private float movementChangeOneshotDebounce = 1f;

	// Token: 0x04003F77 RID: 16247
	private global::Sound movementLoop;

	// Token: 0x04003F78 RID: 16248
	private global::SoundModulation.Modulator movementLoopGain;

	// Token: 0x04003F79 RID: 16249
	[SerializeField]
	private global::SoundDefinition turnLoopDef;

	// Token: 0x04003F7A RID: 16250
	private global::Sound turnLoop;

	// Token: 0x04003F7B RID: 16251
	[SerializeField]
	private global::SoundDefinition trackClatterLoopDef;

	// Token: 0x04003F7C RID: 16252
	[SerializeField]
	private AnimationCurve trackClatterGainCurve;

	// Token: 0x04003F7D RID: 16253
	[SerializeField]
	private AnimationCurve trackClatterPitchCurve;

	// Token: 0x04003F7E RID: 16254
	private global::Sound trackClatterLoop;

	// Token: 0x04003F7F RID: 16255
	private global::SoundModulation.Modulator trackClatterGain;

	// Token: 0x04003F80 RID: 16256
	private global::SoundModulation.Modulator trackClatterPitch;
}
