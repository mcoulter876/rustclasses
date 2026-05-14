using System;
using UnityEngine;

// Token: 0x020009EB RID: 2539
public class TrainEngineAudio : global::TrainCarAudio
{
	// Token: 0x04003FA4 RID: 16292
	[SerializeField]
	private global::TrainEngine trainEngine;

	// Token: 0x04003FA5 RID: 16293
	[SerializeField]
	private Transform cockpitSoundPosition;

	// Token: 0x04003FA6 RID: 16294
	[SerializeField]
	private Transform hornSoundPosition;

	// Token: 0x04003FA7 RID: 16295
	[SerializeField]
	[Header("Engine")]
	private global::SoundDefinition engineStartSound;

	// Token: 0x04003FA8 RID: 16296
	[SerializeField]
	private global::SoundDefinition engineStopSound;

	// Token: 0x04003FA9 RID: 16297
	[SerializeField]
	private global::SoundDefinition engineActiveLoopDef;

	// Token: 0x04003FAA RID: 16298
	[SerializeField]
	private AnimationCurve engineActiveLoopPitchCurve;

	// Token: 0x04003FAB RID: 16299
	[SerializeField]
	private float engineActiveLoopChangeSpeed = 0.2f;

	// Token: 0x04003FAC RID: 16300
	private global::Sound engineActiveLoop;

	// Token: 0x04003FAD RID: 16301
	private global::SoundModulation.Modulator engineActiveLoopPitch;

	// Token: 0x04003FAE RID: 16302
	[SerializeField]
	private global::BlendedLoopEngineSound engineLoops;

	// Token: 0x04003FAF RID: 16303
	[SerializeField]
	private global::TrainEngineAudio.EngineReflection[] engineReflections;

	// Token: 0x04003FB0 RID: 16304
	[SerializeField]
	private LayerMask reflectionLayerMask;

	// Token: 0x04003FB1 RID: 16305
	[SerializeField]
	private float reflectionMaxDistance = 20f;

	// Token: 0x04003FB2 RID: 16306
	[SerializeField]
	private float reflectionGainChangeSpeed = 10f;

	// Token: 0x04003FB3 RID: 16307
	[SerializeField]
	private float reflectionPositionChangeSpeed = 10f;

	// Token: 0x04003FB4 RID: 16308
	[SerializeField]
	private float reflectionRayOffset = 0.5f;

	// Token: 0x04003FB5 RID: 16309
	[SerializeField]
	[Header("Horn")]
	private global::SoundDefinition hornLoop;

	// Token: 0x04003FB6 RID: 16310
	[SerializeField]
	private global::SoundDefinition hornStart;

	// Token: 0x04003FB7 RID: 16311
	[Header("Other")]
	[SerializeField]
	private global::SoundDefinition lightsToggleSound;

	// Token: 0x04003FB8 RID: 16312
	[SerializeField]
	private global::SoundDefinition proximityAlertDef;

	// Token: 0x04003FB9 RID: 16313
	private global::Sound proximityAlertSound;

	// Token: 0x04003FBA RID: 16314
	[SerializeField]
	private global::SoundDefinition damagedLoopDef;

	// Token: 0x04003FBB RID: 16315
	private global::Sound damagedLoop;

	// Token: 0x04003FBC RID: 16316
	[SerializeField]
	private global::SoundDefinition changeThrottleDef;

	// Token: 0x04003FBD RID: 16317
	[SerializeField]
	private global::SoundDefinition changeCouplingDef;

	// Token: 0x04003FBE RID: 16318
	[SerializeField]
	private global::SoundDefinition unloadableStartDef;

	// Token: 0x04003FBF RID: 16319
	[SerializeField]
	private global::SoundDefinition unloadableEndDef;

	// Token: 0x04003FC0 RID: 16320
	[SerializeField]
	private GameObject bellObject;

	// Token: 0x04003FC1 RID: 16321
	[SerializeField]
	private global::SoundDefinition bellRingDef;

	// Token: 0x04003FC2 RID: 16322
	[SerializeField]
	private global::SoundPlayer brakeSound;

	// Token: 0x020009EC RID: 2540
	[Serializable]
	public class EngineReflection
	{
		// Token: 0x04003FC3 RID: 16323
		public Vector3 direction;

		// Token: 0x04003FC4 RID: 16324
		public Vector3 offset;

		// Token: 0x04003FC5 RID: 16325
		public global::SoundDefinition soundDef;

		// Token: 0x04003FC6 RID: 16326
		public global::Sound sound;

		// Token: 0x04003FC7 RID: 16327
		public global::SoundModulation.Modulator pitchMod;

		// Token: 0x04003FC8 RID: 16328
		public global::SoundModulation.Modulator gainMod;

		// Token: 0x04003FC9 RID: 16329
		public float distance = 20f;
	}
}
