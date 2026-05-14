using System;
using UnityEngine;

// Token: 0x020003B3 RID: 947
public class FirecrackerRepeater : global::BaseMonoBehaviour, IClientComponent
{
	// Token: 0x040020EF RID: 8431
	public global::GameObjectRef singleExplosionEffect;

	// Token: 0x040020F0 RID: 8432
	public Transform[] parts;

	// Token: 0x040020F1 RID: 8433
	public float partWidth = 0.2f;

	// Token: 0x040020F2 RID: 8434
	public float partLength = 0.1f;

	// Token: 0x040020F3 RID: 8435
	public Quaternion[] targetRotations;

	// Token: 0x040020F4 RID: 8436
	public Quaternion[] initialRotations;

	// Token: 0x040020F5 RID: 8437
	public Renderer[] renderers;

	// Token: 0x040020F6 RID: 8438
	public Material materialSource;

	// Token: 0x040020F7 RID: 8439
	public float explodeRepeatMin = 0.05f;

	// Token: 0x040020F8 RID: 8440
	public float explodeRepeatMax = 0.15f;

	// Token: 0x040020F9 RID: 8441
	public float explodeLerpSpeed = 30f;

	// Token: 0x040020FA RID: 8442
	public Vector3 twistAmount;

	// Token: 0x040020FB RID: 8443
	public float fuseLength = 3f;

	// Token: 0x040020FC RID: 8444
	public float explodeStrength = 10f;

	// Token: 0x040020FD RID: 8445
	public float explodeDirBlend = 0.5f;

	// Token: 0x040020FE RID: 8446
	public float duration = 10f;

	// Token: 0x040020FF RID: 8447
	public global::ParticleSystemContainer smokeParticle;
}
