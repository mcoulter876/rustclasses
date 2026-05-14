using System;
using UnityEngine;

// Token: 0x0200071A RID: 1818
public class ParticleEmissionSound : FacepunchBehaviour, IClientComponent, global::ILOD
{
	// Token: 0x040030D4 RID: 12500
	public ParticleSystem particleSystem;

	// Token: 0x040030D5 RID: 12501
	public global::SoundDefinition soundDefinition;

	// Token: 0x040030D6 RID: 12502
	public float soundCooldown;
}
