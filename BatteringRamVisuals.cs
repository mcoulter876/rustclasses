using System;
using UnityEngine;

// Token: 0x0200092B RID: 2347
public class BatteringRamVisuals : global::BaseSiegeWeaponVisuals, IClientComponent
{
	// Token: 0x04003AC8 RID: 15048
	private global::BatteringRam ram;

	// Token: 0x04003AC9 RID: 15049
	public Transform frontAxle;

	// Token: 0x04003ACA RID: 15050
	public Transform middleAxle;

	// Token: 0x04003ACB RID: 15051
	public Transform rearAxle;

	// Token: 0x04003ACC RID: 15052
	[Space]
	public ParticleSystem rockDoorParticle;

	// Token: 0x04003ACD RID: 15053
	public ParticleSystem dirtDoorParticle;
}
