using System;
using UnityEngine;

// Token: 0x02000720 RID: 1824
public class ScaleRenderer : MonoBehaviour
{
	// Token: 0x06004385 RID: 17285 RVA: 0x0019597C File Offset: 0x00193B7C
	private bool ScaleDifferent(float newScale)
	{
		return newScale != this.lastScale;
	}

	// Token: 0x06004386 RID: 17286 RVA: 0x0019598C File Offset: 0x00193B8C
	public void Start()
	{
		if (this.useRandomScale)
		{
			this.SetScale(UnityEngine.Random.Range(this.scaleMin, this.scaleMax));
		}
	}

	// Token: 0x06004387 RID: 17287 RVA: 0x001959B0 File Offset: 0x00193BB0
	public void SetScale(float scale)
	{
		if (!this.hasInitialValues)
		{
			this.GatherInitialValues();
		}
		if (this.ScaleDifferent(scale) || (scale > 0f && !this.myRenderer.enabled))
		{
			this.SetRendererEnabled(scale != 0f);
			this.SetScale_Internal(scale);
		}
	}

	// Token: 0x06004388 RID: 17288 RVA: 0x00195A04 File Offset: 0x00193C04
	public virtual void SetScale_Internal(float scale)
	{
		this.lastScale = scale;
	}

	// Token: 0x06004389 RID: 17289 RVA: 0x00195A10 File Offset: 0x00193C10
	public virtual void SetRendererEnabled(bool isEnabled)
	{
		if (this.myRenderer && this.myRenderer.enabled != isEnabled)
		{
			this.myRenderer.enabled = isEnabled;
		}
	}

	// Token: 0x0600438A RID: 17290 RVA: 0x00195A3C File Offset: 0x00193C3C
	public virtual void GatherInitialValues()
	{
		this.hasInitialValues = true;
	}

	// Token: 0x040030F8 RID: 12536
	public bool useRandomScale;

	// Token: 0x040030F9 RID: 12537
	public float scaleMin = 1f;

	// Token: 0x040030FA RID: 12538
	public float scaleMax = 1f;

	// Token: 0x040030FB RID: 12539
	private float lastScale = -1f;

	// Token: 0x040030FC RID: 12540
	protected bool hasInitialValues;

	// Token: 0x040030FD RID: 12541
	public Renderer myRenderer;
}
