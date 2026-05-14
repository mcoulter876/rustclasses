using System;
using UnityEngine;

// Token: 0x0200081D RID: 2077
public class VisualFoodModel : MonoBehaviour, IClientComponent
{
	// Token: 0x040034D0 RID: 13520
	public MeshRenderer[] meshRenderers;

	// Token: 0x040034D1 RID: 13521
	public Animator animator;

	// Token: 0x040034D2 RID: 13522
	public bool stopEffectOnEnd;

	// Token: 0x040034D3 RID: 13523
	public global::ParticleSystemContainer particleContainer;

	// Token: 0x040034D4 RID: 13524
	public bool lerpScale;

	// Token: 0x040034D5 RID: 13525
	public Vector3 startScale;

	// Token: 0x040034D6 RID: 13526
	public Vector3 endScale;

	// Token: 0x040034D7 RID: 13527
	public AnimationCurve riseCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x040034D8 RID: 13528
	public AnimationCurve colorCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x040034D9 RID: 13529
	public global::SoundDefinition cookingSound;
}
