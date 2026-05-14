using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000988 RID: 2440
public class PlayerHeliSounds : MonoBehaviour, IClientComponent
{
	// Token: 0x04003D42 RID: 15682
	[FormerlySerializedAs("miniCopter")]
	public global::PlayerHelicopter miniCopter;

	// Token: 0x04003D43 RID: 15683
	public GameObject soundAttachPoint;

	// Token: 0x04003D44 RID: 15684
	public List<global::PlayerHeliSounds.FlightSoundLayer> flightSoundLayers = new List<global::PlayerHeliSounds.FlightSoundLayer>();

	// Token: 0x04003D45 RID: 15685
	public global::SoundDefinition engineStartDef;

	// Token: 0x04003D46 RID: 15686
	public global::SoundDefinition engineLoopDef;

	// Token: 0x04003D47 RID: 15687
	public global::SoundDefinition engineStopDef;

	// Token: 0x04003D48 RID: 15688
	public global::SoundDefinition rotorLoopDef;

	// Token: 0x04003D49 RID: 15689
	public global::SoundDefinition radarWarningDef;

	// Token: 0x04003D4A RID: 15690
	public global::SoundDefinition radarLockDef;

	// Token: 0x04003D4B RID: 15691
	public global::SoundDefinition noAmmoDef;

	// Token: 0x04003D4C RID: 15692
	public global::SoundDefinition noFlaresDef;

	// Token: 0x04003D4D RID: 15693
	public global::SoundDefinition flaresReadyDef;

	// Token: 0x04003D4E RID: 15694
	public global::SoundDefinition flightControlMovementSoundDef;

	// Token: 0x04003D4F RID: 15695
	public GameObject flightControlSoundPosition;

	// Token: 0x04003D50 RID: 15696
	public float engineStartFadeOutTime = 1f;

	// Token: 0x04003D51 RID: 15697
	public float engineLoopFadeInTime = 0.7f;

	// Token: 0x04003D52 RID: 15698
	public float engineLoopFadeOutTime = 0.25f;

	// Token: 0x04003D53 RID: 15699
	public float engineStopFadeOutTime = 0.25f;

	// Token: 0x04003D54 RID: 15700
	public float rotorLoopFadeInTime = 0.7f;

	// Token: 0x04003D55 RID: 15701
	public float rotorLoopFadeOutTime = 0.25f;

	// Token: 0x04003D56 RID: 15702
	public float enginePitchInterpRate = 0.5f;

	// Token: 0x04003D57 RID: 15703
	public float rotorPitchInterpRate = 1f;

	// Token: 0x04003D58 RID: 15704
	public float rotorGainInterpRate = 0.5f;

	// Token: 0x04003D59 RID: 15705
	public float rotorStartStopPitchRateUp = 7f;

	// Token: 0x04003D5A RID: 15706
	public float rotorStartStopPitchRateDown = 9f;

	// Token: 0x04003D5B RID: 15707
	public float rotorStartStopGainRateUp = 5f;

	// Token: 0x04003D5C RID: 15708
	public float rotorStartStopGainRateDown = 4f;

	// Token: 0x04003D5D RID: 15709
	public AnimationCurve engineUpDotPitchCurve;

	// Token: 0x04003D5E RID: 15710
	public AnimationCurve rotorUpDotPitchCurve;

	// Token: 0x04003D5F RID: 15711
	public Animator animator;

	// Token: 0x04003D60 RID: 15712
	public global::SoundDefinition reloadStartSoundDef;

	// Token: 0x04003D61 RID: 15713
	public global::SoundDefinition reloadLoopSoundDef;

	// Token: 0x04003D62 RID: 15714
	public global::SoundDefinition reloadFinishSoundDef;

	// Token: 0x02000989 RID: 2441
	[Serializable]
	public class FlightSoundLayer
	{
		// Token: 0x04003D63 RID: 15715
		public global::SoundDefinition loopDefinition;

		// Token: 0x04003D64 RID: 15716
		public global::SoundDefinition startDefinition;

		// Token: 0x04003D65 RID: 15717
		public global::SoundDefinition stopDefinition;

		// Token: 0x04003D66 RID: 15718
		public Transform targetParent;

		// Token: 0x04003D67 RID: 15719
		public float fadeTime = 0.25f;

		// Token: 0x04003D68 RID: 15720
		public float initialGain = 1f;

		// Token: 0x04003D69 RID: 15721
		public float gainRateUp = 5f;

		// Token: 0x04003D6A RID: 15722
		public float gainRateDown = 5f;

		// Token: 0x04003D6B RID: 15723
		public float gainInterpRate = 0.5f;

		// Token: 0x04003D6C RID: 15724
		public float initialPitch = 1f;

		// Token: 0x04003D6D RID: 15725
		public float pitchRateUp = 5f;

		// Token: 0x04003D6E RID: 15726
		public float pitchRateDown = 5f;

		// Token: 0x04003D6F RID: 15727
		public float pitchInterpRate = 0.5f;

		// Token: 0x04003D70 RID: 15728
		public bool returnToInitialWhenTurnedOff;

		// Token: 0x04003D71 RID: 15729
		public bool useUpDotPitchCurve;

		// Token: 0x04003D72 RID: 15730
		public AnimationCurve upDotPitchCurve;
	}
}
