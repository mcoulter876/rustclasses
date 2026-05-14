using System;
using UnityEngine;

// Token: 0x02000727 RID: 1831
public class ScreenBounceFade : global::BaseScreenShake
{
	// Token: 0x060043A1 RID: 17313 RVA: 0x00195FCC File Offset: 0x001941CC
	public override void Setup()
	{
		this.bounceTime = UnityEngine.Random.Range(0f, 1000f);
	}

	// Token: 0x060043A2 RID: 17314 RVA: 0x00195FE4 File Offset: 0x001941E4
	public override void Run(float delta, ref global::CachedTransform<Camera> cam, ref global::CachedTransform<global::BaseViewModel> vm)
	{
		float value = Vector3.Distance(cam.position, base.transform.position);
		float num = 1f - Mathf.InverseLerp(0f, this.maxDistance, value);
		this.bounceTime += Time.deltaTime * this.bounceSpeed.Evaluate(delta);
		float num2 = this.distanceFalloff.Evaluate(num);
		float num3 = this.bounceScale.Evaluate(delta) * 0.1f * num2 * this.scale * this.timeFalloff.Evaluate(delta);
		this.bounceVelocity.x = Mathf.Sin(this.bounceTime * 20f) * num3;
		this.bounceVelocity.y = Mathf.Cos(this.bounceTime * 25f) * num3;
		this.bounceVelocity.z = 0f;
		Vector3 vector = Vector3.zero;
		vector += this.bounceVelocity.x * cam.right;
		vector += this.bounceVelocity.y * cam.up;
		vector *= num;
		if (cam)
		{
			cam.position += vector;
		}
		if (vm)
		{
			vm.position += vector * -1f * this.bounceViewmodel.Evaluate(delta);
		}
	}

	// Token: 0x0400311B RID: 12571
	public AnimationCurve bounceScale;

	// Token: 0x0400311C RID: 12572
	public AnimationCurve bounceSpeed;

	// Token: 0x0400311D RID: 12573
	public AnimationCurve bounceViewmodel;

	// Token: 0x0400311E RID: 12574
	public AnimationCurve distanceFalloff;

	// Token: 0x0400311F RID: 12575
	public AnimationCurve timeFalloff;

	// Token: 0x04003120 RID: 12576
	private float bounceTime;

	// Token: 0x04003121 RID: 12577
	private Vector3 bounceVelocity = Vector3.zero;

	// Token: 0x04003122 RID: 12578
	public float maxDistance = 10f;

	// Token: 0x04003123 RID: 12579
	public float scale = 1f;
}
