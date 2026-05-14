using System;
using UnityEngine;

// Token: 0x02001369 RID: 4969
public class ExplosionsScaleCurves : MonoBehaviour
{
	// Token: 0x06007212 RID: 29202 RVA: 0x00284470 File Offset: 0x00282670
	private void Awake()
	{
		this.t = base.transform;
	}

	// Token: 0x06007213 RID: 29203 RVA: 0x00284480 File Offset: 0x00282680
	private void OnEnable()
	{
		this.startTime = Time.time;
		this.evalX = 0f;
		this.evalY = 0f;
		this.evalZ = 0f;
	}

	// Token: 0x06007214 RID: 29204 RVA: 0x002844B0 File Offset: 0x002826B0
	private void Update()
	{
		float num = Time.time - this.startTime;
		if (num <= this.GraphTimeMultiplier.x)
		{
			this.evalX = this.ScaleCurveX.Evaluate(num / this.GraphTimeMultiplier.x) * this.GraphScaleMultiplier.x;
		}
		if (num <= this.GraphTimeMultiplier.y)
		{
			this.evalY = this.ScaleCurveY.Evaluate(num / this.GraphTimeMultiplier.y) * this.GraphScaleMultiplier.y;
		}
		if (num <= this.GraphTimeMultiplier.z)
		{
			this.evalZ = this.ScaleCurveZ.Evaluate(num / this.GraphTimeMultiplier.z) * this.GraphScaleMultiplier.z;
		}
		this.t.localScale = new Vector3(this.evalX, this.evalY, this.evalZ);
	}

	// Token: 0x04006B7A RID: 27514
	public AnimationCurve ScaleCurveX = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x04006B7B RID: 27515
	public AnimationCurve ScaleCurveY = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x04006B7C RID: 27516
	public AnimationCurve ScaleCurveZ = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x04006B7D RID: 27517
	public Vector3 GraphTimeMultiplier = Vector3.one;

	// Token: 0x04006B7E RID: 27518
	public Vector3 GraphScaleMultiplier = Vector3.one;

	// Token: 0x04006B7F RID: 27519
	private float startTime;

	// Token: 0x04006B80 RID: 27520
	private Transform t;

	// Token: 0x04006B81 RID: 27521
	private float evalX;

	// Token: 0x04006B82 RID: 27522
	private float evalY;

	// Token: 0x04006B83 RID: 27523
	private float evalZ;
}
