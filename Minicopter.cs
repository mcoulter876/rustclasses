using System;
using UnityEngine;

// Token: 0x02000986 RID: 2438
public class Minicopter : global::PlayerHelicopterWithFlares
{
	// Token: 0x04003D3C RID: 15676
	[ServerVar(Help = "Population active on the server", ShowInAdminUI = true)]
	public static float population;

	// Token: 0x04003D3D RID: 15677
	[Header(" Minicopter Specific ")]
	[SerializeField]
	private global::ParticleSystemContainer fxMediumDamage;

	// Token: 0x04003D3E RID: 15678
	[SerializeField]
	private global::ParticleSystemContainer fxHeavyDamage;

	// Token: 0x04003D3F RID: 15679
	[SerializeField]
	private global::SoundDefinition damagedMediumLoop;

	// Token: 0x04003D40 RID: 15680
	[SerializeField]
	private global::SoundDefinition damagedHeavyLoop;

	// Token: 0x04003D41 RID: 15681
	[SerializeField]
	private GameObject damageSoundTarget;
}
