using System;
using UnityEngine;

// Token: 0x02000721 RID: 1825
public class ScaleTrailRenderer : global::ScaleRenderer
{
	// Token: 0x0600438C RID: 17292 RVA: 0x00195A74 File Offset: 0x00193C74
	public override void GatherInitialValues()
	{
		base.GatherInitialValues();
		if (this.myRenderer)
		{
			this.trailRenderer = this.myRenderer.GetComponent<TrailRenderer>();
		}
		else
		{
			this.trailRenderer = base.GetComponentInChildren<TrailRenderer>();
		}
		this.startWidth = this.trailRenderer.startWidth;
		this.endWidth = this.trailRenderer.endWidth;
		this.duration = this.trailRenderer.time;
		this.startMultiplier = this.trailRenderer.widthMultiplier;
	}

	// Token: 0x0600438D RID: 17293 RVA: 0x00195AF8 File Offset: 0x00193CF8
	public override void SetScale_Internal(float scale)
	{
		if (scale == 0f)
		{
			this.trailRenderer.emitting = false;
			this.trailRenderer.enabled = false;
			this.trailRenderer.time = 0f;
			this.trailRenderer.Clear();
			return;
		}
		if (!this.trailRenderer.emitting)
		{
			this.trailRenderer.Clear();
		}
		this.trailRenderer.emitting = true;
		this.trailRenderer.enabled = true;
		base.SetScale_Internal(scale);
		this.trailRenderer.widthMultiplier = this.startMultiplier * scale;
		this.trailRenderer.time = this.duration * scale;
	}

	// Token: 0x040030FE RID: 12542
	private TrailRenderer trailRenderer;

	// Token: 0x040030FF RID: 12543
	[NonSerialized]
	private float startWidth;

	// Token: 0x04003100 RID: 12544
	[NonSerialized]
	private float endWidth;

	// Token: 0x04003101 RID: 12545
	[NonSerialized]
	private float duration;

	// Token: 0x04003102 RID: 12546
	[NonSerialized]
	private float startMultiplier;
}
