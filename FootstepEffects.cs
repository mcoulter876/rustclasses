using System;
using UnityEngine;

// Token: 0x02000713 RID: 1811
public class FootstepEffects : global::BaseFootstepEffect
{
	// Token: 0x040030BC RID: 12476
	public Transform leftFoot;

	// Token: 0x040030BD RID: 12477
	public Transform rightFoot;

	// Token: 0x040030BE RID: 12478
	public string footstepEffectName = "footstep/barefoot";

	// Token: 0x040030BF RID: 12479
	public string jumpStartEffectName = "jump-start/barefoot";

	// Token: 0x040030C0 RID: 12480
	public string jumpLandEffectName = "jump-land/barefoot";

	// Token: 0x040030C1 RID: 12481
	public global::SoundDefinition accentSound;
}
