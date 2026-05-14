using System;
using UnityEngine;

// Token: 0x02000729 RID: 1833
public class ScreenRotate : global::BaseScreenShake
{
	// Token: 0x060043A7 RID: 17319 RVA: 0x001961E0 File Offset: 0x001943E0
	public override void Setup()
	{
	}

	// Token: 0x060043A8 RID: 17320 RVA: 0x001961E4 File Offset: 0x001943E4
	public override void Run(float delta, ref global::CachedTransform<Camera> cam, ref global::CachedTransform<global::BaseViewModel> vm)
	{
		Vector3 zero = Vector3.zero;
		zero.x = this.Pitch.Evaluate(delta);
		zero.y = this.Yaw.Evaluate(delta);
		zero.z = this.Roll.Evaluate(delta);
		if (cam)
		{
			cam.rotation *= Quaternion.Euler(zero * this.scale);
		}
		if (vm && this.useViewModelEffect)
		{
			vm.rotation *= Quaternion.Euler(zero * this.scale * -1f * (1f - this.ViewmodelEffect.Evaluate(delta)));
		}
	}

	// Token: 0x04003125 RID: 12581
	public AnimationCurve Pitch;

	// Token: 0x04003126 RID: 12582
	public AnimationCurve Yaw;

	// Token: 0x04003127 RID: 12583
	public AnimationCurve Roll;

	// Token: 0x04003128 RID: 12584
	public AnimationCurve ViewmodelEffect;

	// Token: 0x04003129 RID: 12585
	public float scale = 1f;

	// Token: 0x0400312A RID: 12586
	public bool useViewModelEffect = true;
}
