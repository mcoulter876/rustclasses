using System;
using UnityEngine;

// Token: 0x020006FE RID: 1790
public class BucketVMFluidSim : MonoBehaviour, IClientComponent
{
	// Token: 0x0400306F RID: 12399
	public Animator waterbucketAnim;

	// Token: 0x04003070 RID: 12400
	public ParticleSystem waterPour;

	// Token: 0x04003071 RID: 12401
	public ParticleSystem waterTurbulence;

	// Token: 0x04003072 RID: 12402
	public ParticleSystem waterFill;

	// Token: 0x04003073 RID: 12403
	public float waterLevel;

	// Token: 0x04003074 RID: 12404
	public float targetWaterLevel;

	// Token: 0x04003075 RID: 12405
	public AudioSource waterSpill;
}
