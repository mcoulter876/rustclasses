using System;
using UnityEngine;

// Token: 0x02001367 RID: 4967
public class ExplosionsLightCurves : MonoBehaviour
{
	// Token: 0x0600720B RID: 29195 RVA: 0x00284378 File Offset: 0x00282578
	private void Awake()
	{
		this.lightSource = base.GetComponent<Light>();
		this.lightSource.intensity = this.LightCurve.Evaluate(0f);
	}

	// Token: 0x0600720C RID: 29196 RVA: 0x002843A4 File Offset: 0x002825A4
	private void OnEnable()
	{
		this.startTime = Time.time;
		this.canUpdate = true;
	}

	// Token: 0x0600720D RID: 29197 RVA: 0x002843B8 File Offset: 0x002825B8
	private void Update()
	{
		float num = Time.time - this.startTime;
		if (this.canUpdate)
		{
			float intensity = this.LightCurve.Evaluate(num / this.GraphTimeMultiplier) * this.GraphIntensityMultiplier;
			this.lightSource.intensity = intensity;
		}
		if (num >= this.GraphTimeMultiplier)
		{
			this.canUpdate = false;
		}
	}

	// Token: 0x04006B73 RID: 27507
	public AnimationCurve LightCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x04006B74 RID: 27508
	public float GraphTimeMultiplier = 1f;

	// Token: 0x04006B75 RID: 27509
	public float GraphIntensityMultiplier = 1f;

	// Token: 0x04006B76 RID: 27510
	private bool canUpdate;

	// Token: 0x04006B77 RID: 27511
	private float startTime;

	// Token: 0x04006B78 RID: 27512
	private Light lightSource;
}
