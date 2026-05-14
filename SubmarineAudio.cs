using System;
using UnityEngine;

// Token: 0x020009D1 RID: 2513
public class SubmarineAudio : MonoBehaviour
{
	// Token: 0x04003EF7 RID: 16119
	[Header("Engine")]
	[SerializeField]
	private global::SoundDefinition engineStartSound;

	// Token: 0x04003EF8 RID: 16120
	[SerializeField]
	private global::SoundDefinition engineStopSound;

	// Token: 0x04003EF9 RID: 16121
	[SerializeField]
	private global::SoundDefinition engineStartFailSound;

	// Token: 0x04003EFA RID: 16122
	[SerializeField]
	private global::SoundDefinition engineLoopSound;

	// Token: 0x04003EFB RID: 16123
	[SerializeField]
	private AnimationCurve engineLoopPitchCurve;

	// Token: 0x04003EFC RID: 16124
	[Header("Water")]
	[SerializeField]
	private global::SoundDefinition underwaterLoopDef;

	// Token: 0x04003EFD RID: 16125
	[SerializeField]
	private global::SoundDefinition underwaterMovementLoopDef;

	// Token: 0x04003EFE RID: 16126
	[SerializeField]
	private global::BlendedSoundLoops surfaceWaterLoops;

	// Token: 0x04003EFF RID: 16127
	[SerializeField]
	private float surfaceWaterSoundsMaxSpeed = 5f;

	// Token: 0x04003F00 RID: 16128
	[SerializeField]
	private global::SoundDefinition waterEmergeSoundDef;

	// Token: 0x04003F01 RID: 16129
	[SerializeField]
	private global::SoundDefinition waterSubmergeSoundDef;

	// Token: 0x04003F02 RID: 16130
	[SerializeField]
	[Header("Interior")]
	private global::SoundDefinition activeLoopDef;

	// Token: 0x04003F03 RID: 16131
	[SerializeField]
	private global::SoundDefinition footPedalSoundDef;

	// Token: 0x04003F04 RID: 16132
	[SerializeField]
	private Transform footPedalSoundPos;

	// Token: 0x04003F05 RID: 16133
	[SerializeField]
	private global::SoundDefinition steeringWheelSoundDef;

	// Token: 0x04003F06 RID: 16134
	[SerializeField]
	private Transform steeringWheelSoundPos;

	// Token: 0x04003F07 RID: 16135
	[SerializeField]
	private global::SoundDefinition heavyDamageSparksDef;

	// Token: 0x04003F08 RID: 16136
	[SerializeField]
	private Transform heavyDamageSparksPos;

	// Token: 0x04003F09 RID: 16137
	[SerializeField]
	private global::SoundDefinition flagRaise;

	// Token: 0x04003F0A RID: 16138
	[SerializeField]
	private global::SoundDefinition flagLower;

	// Token: 0x04003F0B RID: 16139
	[SerializeField]
	private GameObject dashboardAudioPoint;

	// Token: 0x04003F0C RID: 16140
	[Header("Other")]
	[SerializeField]
	private global::SoundDefinition climbOrDiveLoopSound;

	// Token: 0x04003F0D RID: 16141
	[SerializeField]
	private global::SoundDefinition torpedoFailedSound;
}
