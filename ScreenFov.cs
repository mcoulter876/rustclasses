using System;
using UnityEngine;

// Token: 0x02000728 RID: 1832
public class ScreenFov : global::BaseScreenShake
{
	// Token: 0x060043A4 RID: 17316 RVA: 0x001961A4 File Offset: 0x001943A4
	public override void Setup()
	{
	}

	// Token: 0x060043A5 RID: 17317 RVA: 0x001961A8 File Offset: 0x001943A8
	public override void Run(float delta, ref global::CachedTransform<Camera> cam, ref global::CachedTransform<global::BaseViewModel> vm)
	{
		if (cam)
		{
			cam.component.fieldOfView += this.FovAdjustment.Evaluate(delta);
		}
	}

	// Token: 0x04003124 RID: 12580
	public AnimationCurve FovAdjustment;
}
