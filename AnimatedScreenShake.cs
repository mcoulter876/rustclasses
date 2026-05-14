using System;
using UnityEngine;

// Token: 0x02000723 RID: 1827
public class AnimatedScreenShake : global::BaseScreenShake
{
	// Token: 0x06004392 RID: 17298 RVA: 0x00195BF8 File Offset: 0x00193DF8
	public override void Setup()
	{
	}

	// Token: 0x06004393 RID: 17299 RVA: 0x00195BFC File Offset: 0x00193DFC
	public override void Run(float delta, ref global::CachedTransform<Camera> cam, ref global::CachedTransform<global::BaseViewModel> vm)
	{
		if (!this.canPlay)
		{
			return;
		}
		float x = this.rotX.Evaluate(delta);
		float y = this.rotY.Evaluate(delta);
		float z = this.rotZ.Evaluate(delta);
		float x2 = this.posX.Evaluate(delta);
		float y2 = this.posY.Evaluate(delta);
		float z2 = this.posZ.Evaluate(delta);
		Vector3 b = new Vector3(x, y, z);
		Vector3 b2 = new Vector3(x2, y2, z2);
		if (cam)
		{
			cam.rotation = Quaternion.Euler(cam.rotation.eulerAngles + b);
			cam.position += b2;
		}
		if (vm)
		{
			vm.rotation = Quaternion.Euler(vm.rotation.eulerAngles + b);
			vm.position += b2;
		}
	}

	// Token: 0x04003104 RID: 12548
	public AnimationClip TargetClip;

	// Token: 0x04003105 RID: 12549
	[ReadOnly]
	public AnimationCurve rotX;

	// Token: 0x04003106 RID: 12550
	[ReadOnly]
	public AnimationCurve rotY;

	// Token: 0x04003107 RID: 12551
	[ReadOnly]
	public AnimationCurve rotZ;

	// Token: 0x04003108 RID: 12552
	[ReadOnly]
	public AnimationCurve posX;

	// Token: 0x04003109 RID: 12553
	[ReadOnly]
	public AnimationCurve posY;

	// Token: 0x0400310A RID: 12554
	[ReadOnly]
	public AnimationCurve posZ;

	// Token: 0x0400310B RID: 12555
	private const float VALID_RANGE = 0.1f;

	// Token: 0x0400310C RID: 12556
	private bool canPlay;
}
