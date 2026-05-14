using System;
using UnityEngine;

// Token: 0x0200096E RID: 2414
public class DiverPropulsionVehicleAudio : MonoBehaviour
{
	// Token: 0x04003C9C RID: 15516
	[SerializeField]
	[Header("Engine")]
	private global::SoundDefinition engineStartSound;

	// Token: 0x04003C9D RID: 15517
	[SerializeField]
	private global::SoundDefinition engineStopSound;

	// Token: 0x04003C9E RID: 15518
	[SerializeField]
	private global::SoundDefinition engineStartFailSound;

	// Token: 0x04003C9F RID: 15519
	[SerializeField]
	private global::SoundDefinition engineLoopSound;

	// Token: 0x04003CA0 RID: 15520
	[SerializeField]
	private AnimationCurve engineLoopPitchCurve;

	// Token: 0x04003CA1 RID: 15521
	[SerializeField]
	private global::SoundDefinition engineActiveLoopDef;

	// Token: 0x04003CA2 RID: 15522
	[Header("Propeller")]
	[SerializeField]
	private global::SoundDefinition propellerLoopSoundDef;

	// Token: 0x04003CA3 RID: 15523
	[SerializeField]
	private AnimationCurve propellerPitchCurve;

	// Token: 0x04003CA4 RID: 15524
	[SerializeField]
	private AnimationCurve propellerGainCurve;

	// Token: 0x04003CA5 RID: 15525
	[Header("Water")]
	[SerializeField]
	private global::SoundDefinition waterMovementLoopDef;

	// Token: 0x04003CA6 RID: 15526
	[SerializeField]
	private AnimationCurve waterMovementGainCurve;

	// Token: 0x04003CA7 RID: 15527
	[SerializeField]
	private global::SoundDefinition waterSurfaceLoopDef;

	// Token: 0x04003CA8 RID: 15528
	[SerializeField]
	private float surfaceWaterMovementStartDepth = 0.2f;

	// Token: 0x04003CA9 RID: 15529
	[SerializeField]
	private float surfaceWaterMovementEndDepth = 2f;

	// Token: 0x04003CAA RID: 15530
	[SerializeField]
	private float waterMovementYSpeedScale = 0.2f;

	// Token: 0x04003CAB RID: 15531
	[SerializeField]
	private global::SoundDefinition waterEmergeSoundDef;

	// Token: 0x04003CAC RID: 15532
	[SerializeField]
	private global::SoundDefinition waterSubmergeSoundDef;
}
