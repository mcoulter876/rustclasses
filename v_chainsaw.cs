using System;
using UnityEngine;

// Token: 0x02000497 RID: 1175
public class v_chainsaw : MonoBehaviour
{
	// Token: 0x04002597 RID: 9623
	[NonSerialized]
	public bool bAttacking;

	// Token: 0x04002598 RID: 9624
	[NonSerialized]
	public bool bHitMetal;

	// Token: 0x04002599 RID: 9625
	[NonSerialized]
	public bool bHitWood;

	// Token: 0x0400259A RID: 9626
	[NonSerialized]
	public bool bHitFlesh;

	// Token: 0x0400259B RID: 9627
	[NonSerialized]
	public bool bEngineOn;

	// Token: 0x0400259C RID: 9628
	[NonSerialized]
	public bool bCanHitParticlesPlay;

	// Token: 0x0400259D RID: 9629
	public ParticleSystem[] hitMetalFX;

	// Token: 0x0400259E RID: 9630
	public ParticleSystem[] hitWoodFX;

	// Token: 0x0400259F RID: 9631
	public ParticleSystem[] hitFleshFX;

	// Token: 0x040025A0 RID: 9632
	public global::SoundDefinition hitMetalSoundDef;

	// Token: 0x040025A1 RID: 9633
	public global::SoundDefinition hitWoodSoundDef;

	// Token: 0x040025A2 RID: 9634
	public global::SoundDefinition hitFleshSoundDef;

	// Token: 0x040025A3 RID: 9635
	public float hitSoundFadeTime = 0.1f;

	// Token: 0x040025A4 RID: 9636
	public ParticleSystem[] smokeEffects = Array.Empty<ParticleSystem>();

	// Token: 0x040025A5 RID: 9637
	public Animator chainsawAnimator;

	// Token: 0x040025A6 RID: 9638
	public Renderer chainRenderer;
}
