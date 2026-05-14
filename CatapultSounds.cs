using System;
using UnityEngine;

// Token: 0x0200092E RID: 2350
public class CatapultSounds : global::GroundVehicleAudio
{
	// Token: 0x04003AD1 RID: 15057
	[Header("Reload")]
	public global::SoundDefinition reloadLoopDef;

	// Token: 0x04003AD2 RID: 15058
	public global::SoundDefinition reloadStartDef;

	// Token: 0x04003AD3 RID: 15059
	public global::SoundDefinition reloadStopDef;

	// Token: 0x04003AD4 RID: 15060
	[Header("Suspension")]
	[SerializeField]
	private global::SoundDefinition suspensionDef;

	// Token: 0x04003AD5 RID: 15061
	[SerializeField]
	private float suspensionMinExtensionDelta = 0.4f;

	// Token: 0x04003AD6 RID: 15062
	[SerializeField]
	private float suspensionMinTimeBetweenSounds = 0.25f;

	// Token: 0x04003AD7 RID: 15063
	[Header("Tires")]
	[SerializeField]
	private global::SoundDefinition tireDirtSoundDef;

	// Token: 0x04003AD8 RID: 15064
	[SerializeField]
	private global::SoundDefinition tireGrassSoundDef;

	// Token: 0x04003AD9 RID: 15065
	[SerializeField]
	private global::SoundDefinition tireSnowSoundDef;

	// Token: 0x04003ADA RID: 15066
	[SerializeField]
	private global::SoundDefinition tireWaterSoundDef;

	// Token: 0x04003ADB RID: 15067
	[SerializeField]
	private AnimationCurve tireGainCurve;

	// Token: 0x04003ADC RID: 15068
	[Header("Movement")]
	[SerializeField]
	private global::SoundDefinition movementLoopDef;

	// Token: 0x04003ADD RID: 15069
	[SerializeField]
	private AnimationCurve movementGainCurve;

	// Token: 0x04003ADE RID: 15070
	[SerializeField]
	private float movementGainAdjustmentSpeed = 5f;
}
