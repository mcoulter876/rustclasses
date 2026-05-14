using System;
using UnityEngine;

// Token: 0x020009A6 RID: 2470
public class MLRSAudio : MonoBehaviour
{
	// Token: 0x04003E09 RID: 15881
	[SerializeField]
	private global::MLRS mlrs;

	// Token: 0x04003E0A RID: 15882
	[SerializeField]
	private Transform pitchTransform;

	// Token: 0x04003E0B RID: 15883
	[SerializeField]
	private Transform yawTransform;

	// Token: 0x04003E0C RID: 15884
	[SerializeField]
	private float pitchDeltaSmoothRate = 5f;

	// Token: 0x04003E0D RID: 15885
	[SerializeField]
	private float yawDeltaSmoothRate = 5f;

	// Token: 0x04003E0E RID: 15886
	[SerializeField]
	private float pitchDeltaThreshold = 0.5f;

	// Token: 0x04003E0F RID: 15887
	[SerializeField]
	private float yawDeltaThreshold = 0.5f;

	// Token: 0x04003E10 RID: 15888
	private float lastPitch;

	// Token: 0x04003E11 RID: 15889
	private float lastYaw;

	// Token: 0x04003E12 RID: 15890
	private float pitchDelta;

	// Token: 0x04003E13 RID: 15891
	private float yawDelta;

	// Token: 0x04003E14 RID: 15892
	public global::SoundDefinition turretMovementStartDef;

	// Token: 0x04003E15 RID: 15893
	public global::SoundDefinition turretMovementLoopDef;

	// Token: 0x04003E16 RID: 15894
	public global::SoundDefinition turretMovementStopDef;

	// Token: 0x04003E17 RID: 15895
	private global::Sound turretMovementLoop;
}
