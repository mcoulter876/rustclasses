using System;
using UnityEngine;

// Token: 0x02000726 RID: 1830
public class ScreenBounce : global::BaseScreenShake
{
	// Token: 0x0600439E RID: 17310 RVA: 0x00195E70 File Offset: 0x00194070
	public override void Setup()
	{
		this.bounceTime = UnityEngine.Random.Range(0f, 1000f);
	}

	// Token: 0x0600439F RID: 17311 RVA: 0x00195E88 File Offset: 0x00194088
	public override void Run(float delta, ref global::CachedTransform<Camera> cam, ref global::CachedTransform<global::BaseViewModel> vm)
	{
		this.bounceTime += Time.deltaTime * this.bounceSpeed.Evaluate(delta);
		float num = this.bounceScale.Evaluate(delta) * 0.1f;
		this.bounceVelocity.x = Mathf.Sin(this.bounceTime * 20f) * num;
		this.bounceVelocity.y = Mathf.Cos(this.bounceTime * 25f) * num;
		this.bounceVelocity.z = 0f;
		Vector3 vector = Vector3.zero;
		vector += this.bounceVelocity.x * cam.right;
		vector += this.bounceVelocity.y * cam.up;
		if (cam)
		{
			cam.position += vector;
		}
		if (vm)
		{
			vm.position += vector * -1f * this.bounceViewmodel.Evaluate(delta);
		}
	}

	// Token: 0x04003116 RID: 12566
	public AnimationCurve bounceScale;

	// Token: 0x04003117 RID: 12567
	public AnimationCurve bounceSpeed;

	// Token: 0x04003118 RID: 12568
	public AnimationCurve bounceViewmodel;

	// Token: 0x04003119 RID: 12569
	private float bounceTime;

	// Token: 0x0400311A RID: 12570
	private Vector3 bounceVelocity = Vector3.zero;
}
