using System;
using UnityEngine;

// Token: 0x02000970 RID: 2416
public abstract class GroundVehicleAudio : MonoBehaviour, IClientComponent
{
	// Token: 0x04003CBD RID: 15549
	[SerializeField]
	protected global::GroundVehicle groundVehicle;

	// Token: 0x04003CBE RID: 15550
	[SerializeField]
	[Header("Engine")]
	private global::SoundDefinition engineStartSound;

	// Token: 0x04003CBF RID: 15551
	[SerializeField]
	private global::SoundDefinition engineStopSound;

	// Token: 0x04003CC0 RID: 15552
	[SerializeField]
	private global::SoundDefinition engineStartFailSound;

	// Token: 0x04003CC1 RID: 15553
	[SerializeField]
	protected global::BlendedLoopEngineSound blendedEngineLoops;

	// Token: 0x04003CC2 RID: 15554
	[SerializeField]
	private float wheelRatioMultiplier = 600f;

	// Token: 0x04003CC3 RID: 15555
	[SerializeField]
	private float overallVolume = 1f;

	// Token: 0x04003CC4 RID: 15556
	[SerializeField]
	[Header("Water")]
	private global::SoundDefinition waterSplashSoundDef;

	// Token: 0x04003CC5 RID: 15557
	[SerializeField]
	private global::BlendedSoundLoops waterLoops;

	// Token: 0x04003CC6 RID: 15558
	[SerializeField]
	private float waterSoundsMaxSpeed = 10f;

	// Token: 0x04003CC7 RID: 15559
	[SerializeField]
	[Header("Brakes")]
	private global::SoundDefinition brakeSoundDef;

	// Token: 0x04003CC8 RID: 15560
	[SerializeField]
	private global::SoundDefinition brakeStartSoundDef;

	// Token: 0x04003CC9 RID: 15561
	[SerializeField]
	private global::SoundDefinition brakeStopSoundDef;

	// Token: 0x04003CCA RID: 15562
	[SerializeField]
	[Header("Lights")]
	protected global::SoundDefinition lightsToggleSound;
}
