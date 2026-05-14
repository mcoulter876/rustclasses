using System;
using UnityEngine;

// Token: 0x020008DE RID: 2270
public class LifeScale : global::BaseMonoBehaviour
{
	// Token: 0x06004C55 RID: 19541 RVA: 0x001BC928 File Offset: 0x001BAB28
	protected void Awake()
	{
		this.updateScaleAction = new Action(this.UpdateScale);
	}

	// Token: 0x06004C56 RID: 19542 RVA: 0x001BC93C File Offset: 0x001BAB3C
	public void OnEnable()
	{
		this.Init();
		base.transform.localScale = this.initialScale;
	}

	// Token: 0x06004C57 RID: 19543 RVA: 0x001BC958 File Offset: 0x001BAB58
	public void SetProgress(float progress)
	{
		this.Init();
		this.targetLerpScale = Vector3.Lerp(this.initialScale, this.finalScale, progress);
		base.InvokeRepeating(this.updateScaleAction, 0f, 0.015f);
	}

	// Token: 0x06004C58 RID: 19544 RVA: 0x001BC990 File Offset: 0x001BAB90
	public void Init()
	{
		if (!this.initialized)
		{
			this.initialScale = base.transform.localScale;
			this.initialized = true;
		}
	}

	// Token: 0x06004C59 RID: 19545 RVA: 0x001BC9B4 File Offset: 0x001BABB4
	public void UpdateScale()
	{
		base.transform.localScale = Vector3.Lerp(base.transform.localScale, this.targetLerpScale, Time.deltaTime);
		if (base.transform.localScale == this.targetLerpScale)
		{
			this.targetLerpScale = Vector3.zero;
			base.CancelInvoke(this.updateScaleAction);
		}
	}

	// Token: 0x04003909 RID: 14601
	[NonSerialized]
	private bool initialized;

	// Token: 0x0400390A RID: 14602
	[NonSerialized]
	private Vector3 initialScale;

	// Token: 0x0400390B RID: 14603
	public Vector3 finalScale = Vector3.one;

	// Token: 0x0400390C RID: 14604
	private Vector3 targetLerpScale = Vector3.zero;

	// Token: 0x0400390D RID: 14605
	private Action updateScaleAction;
}
