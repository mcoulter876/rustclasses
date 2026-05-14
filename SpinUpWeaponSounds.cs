using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020007C9 RID: 1993
public class SpinUpWeaponSounds : MonoBehaviour, IClientComponent
{
	// Token: 0x04003368 RID: 13160
	public global::SoundDefinition spinStartDef;

	// Token: 0x04003369 RID: 13161
	public global::SoundDefinition spinReleaseDef;

	// Token: 0x0400336A RID: 13162
	public global::SoundDefinition spinStopDef;

	// Token: 0x0400336B RID: 13163
	public global::SoundDefinition spinLoopUnpitchedDef;

	// Token: 0x0400336C RID: 13164
	public global::SoundDefinition spinLoopPitchedDef;

	// Token: 0x0400336D RID: 13165
	public AnimationCurve spinUnpitchedGainCurve;

	// Token: 0x0400336E RID: 13166
	public AnimationCurve spinPitchedGainCurve;

	// Token: 0x0400336F RID: 13167
	public AnimationCurve spinPitchCurve;

	// Token: 0x04003370 RID: 13168
	public AnimationCurve spinPitchedGainCurveDown;

	// Token: 0x04003371 RID: 13169
	public AnimationCurve spinPitchCurveDown;

	// Token: 0x04003372 RID: 13170
	public List<global::SpinUpWeaponSounds.GunshotLayer> gunshotLayers = new List<global::SpinUpWeaponSounds.GunshotLayer>();

	// Token: 0x020007CA RID: 1994
	[Serializable]
	public class GunshotLayer
	{
		// Token: 0x04003373 RID: 13171
		public global::SoundDefinition startDef;

		// Token: 0x04003374 RID: 13172
		public global::SoundDefinition loopDef;

		// Token: 0x04003375 RID: 13173
		public global::SoundDefinition stopDef;
	}
}
