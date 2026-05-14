using System;
using UnityEngine;

// Token: 0x020004A4 RID: 1188
public class MiniCrossbowViewmodel : FacepunchBehaviour, global::IViewmodelComponent, global::IAnimationEventReceiver
{
	// Token: 0x040025DD RID: 9693
	public Renderer[] ArrowRenderers;

	// Token: 0x040025DE RID: 9694
	public Animator TargetAnimator;

	// Token: 0x040025DF RID: 9695
	public Transform BarrelJoint;

	// Token: 0x040025E0 RID: 9696
	public float RotateDuration = 0.6f;

	// Token: 0x040025E1 RID: 9697
	public AnimationCurve RotateCurve;

	// Token: 0x040025E2 RID: 9698
	public AnimationCurve RotateCurveReload;
}
