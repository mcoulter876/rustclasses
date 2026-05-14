using System;
using UnityEngine;

namespace Rust.Modular
{
	// Token: 0x0200181B RID: 6171
	public class ModularCarAudio : global::GroundVehicleAudio
	{
		// Token: 0x04008904 RID: 35076
		public bool showDebug;

		// Token: 0x04008905 RID: 35077
		[SerializeField]
		[Header("Skid")]
		private global::SoundDefinition skidSoundLoop;

		// Token: 0x04008906 RID: 35078
		[SerializeField]
		private global::SoundDefinition skidSoundDirtLoop;

		// Token: 0x04008907 RID: 35079
		[SerializeField]
		private global::SoundDefinition skidSoundSnowLoop;

		// Token: 0x04008908 RID: 35080
		[SerializeField]
		private float skidMinSlip = 10f;

		// Token: 0x04008909 RID: 35081
		[SerializeField]
		private float skidMaxSlip = 25f;

		// Token: 0x0400890A RID: 35082
		[Header("Movement & Suspension")]
		[SerializeField]
		private global::SoundDefinition movementStartOneshot;

		// Token: 0x0400890B RID: 35083
		[SerializeField]
		private global::SoundDefinition movementStopOneshot;

		// Token: 0x0400890C RID: 35084
		[SerializeField]
		private float movementStartStopMinTimeBetweenSounds = 0.25f;

		// Token: 0x0400890D RID: 35085
		[SerializeField]
		private global::SoundDefinition movementRattleLoop;

		// Token: 0x0400890E RID: 35086
		[SerializeField]
		private float movementRattleMaxSpeed = 10f;

		// Token: 0x0400890F RID: 35087
		[SerializeField]
		private float movementRattleMaxAngSpeed = 10f;

		// Token: 0x04008910 RID: 35088
		[SerializeField]
		private float movementRattleIdleGain = 0.3f;

		// Token: 0x04008911 RID: 35089
		[SerializeField]
		private global::SoundDefinition suspensionLurchSound;

		// Token: 0x04008912 RID: 35090
		[SerializeField]
		private float suspensionLurchMinExtensionDelta = 0.4f;

		// Token: 0x04008913 RID: 35091
		[SerializeField]
		private float suspensionLurchMinTimeBetweenSounds = 0.25f;

		// Token: 0x04008914 RID: 35092
		[Header("Wheels")]
		[SerializeField]
		private global::SoundDefinition tyreRollingSoundDef;

		// Token: 0x04008915 RID: 35093
		[SerializeField]
		private global::SoundDefinition tyreRollingWaterSoundDef;

		// Token: 0x04008916 RID: 35094
		[SerializeField]
		private global::SoundDefinition tyreRollingGrassSoundDef;

		// Token: 0x04008917 RID: 35095
		[SerializeField]
		private global::SoundDefinition tyreRollingSnowSoundDef;

		// Token: 0x04008918 RID: 35096
		[SerializeField]
		private AnimationCurve tyreRollGainCurve;
	}
}
