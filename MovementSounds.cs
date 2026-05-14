using System;
using UnityEngine;

// Token: 0x02000CE4 RID: 3300
public class MovementSounds : MonoBehaviour
{
	// Token: 0x04004CDF RID: 19679
	public global::SoundDefinition waterMovementDef;

	// Token: 0x04004CE0 RID: 19680
	public float waterMovementFadeInSpeed = 1f;

	// Token: 0x04004CE1 RID: 19681
	public float waterMovementFadeOutSpeed = 1f;

	// Token: 0x04004CE2 RID: 19682
	public global::SoundDefinition enterWaterSmall;

	// Token: 0x04004CE3 RID: 19683
	public global::SoundDefinition enterWaterMedium;

	// Token: 0x04004CE4 RID: 19684
	public global::SoundDefinition enterWaterLarge;

	// Token: 0x04004CE5 RID: 19685
	private global::Sound waterMovement;

	// Token: 0x04004CE6 RID: 19686
	private global::SoundModulation.Modulator waterGainMod;

	// Token: 0x04004CE7 RID: 19687
	public bool inWater;

	// Token: 0x04004CE8 RID: 19688
	public float waterLevel;

	// Token: 0x04004CE9 RID: 19689
	public bool mute;
}
