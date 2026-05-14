using System;
using UnityEngine;

// Token: 0x0200072B RID: 1835
public class SwapAmmoParticle : MonoBehaviour, IClientComponent, global::IEffect
{
	// Token: 0x0400312F RID: 12591
	public ParticleSystem Target;

	// Token: 0x04003130 RID: 12592
	public global::SwapAmmoParticle.Override[] Overrides;

	// Token: 0x0200072C RID: 1836
	[Serializable]
	public struct Override
	{
		// Token: 0x04003131 RID: 12593
		public global::ItemDefinition TargetAmmo;

		// Token: 0x04003132 RID: 12594
		public Material TargetMaterial;
	}
}
