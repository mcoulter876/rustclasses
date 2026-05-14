using System;
using UnityEngine;

// Token: 0x02000053 RID: 83
public class FireworkShell : global::BaseMonoBehaviour, IClientComponent
{
	// Token: 0x0400015C RID: 348
	public float fuseLengthMin;

	// Token: 0x0400015D RID: 349
	public float fuseLengthMax;

	// Token: 0x0400015E RID: 350
	public float speedMin;

	// Token: 0x0400015F RID: 351
	public float speedMax;

	// Token: 0x04000160 RID: 352
	public ParticleSystem explodePFX;

	// Token: 0x04000161 RID: 353
	public global::SoundPlayer explodeSound;

	// Token: 0x04000162 RID: 354
	public float inaccuracyDegrees;

	// Token: 0x04000163 RID: 355
	public global::LightEx explosionLight;

	// Token: 0x04000164 RID: 356
	public float lifetime = 8f;
}
