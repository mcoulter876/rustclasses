using System;
using UnityEngine;

// Token: 0x02000AEF RID: 2799
public abstract class LODComponentParticleSystem : global::LODComponent
{
	// Token: 0x040043DF RID: 17375
	[Tooltip("Automatically call Play() the particle system when it's shown via LOD")]
	public bool playOnShow = true;

	// Token: 0x040043E0 RID: 17376
	public bool disableSubEmittersOnShow;
}
