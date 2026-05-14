using System;
using UnityEngine;

// Token: 0x02001222 RID: 4642
public class UISleepingScreen : SingletonComponent<global::UISleepingScreen>, global::IUIScreen
{
	// Token: 0x06006DEC RID: 28140 RVA: 0x002733B0 File Offset: 0x002715B0
	protected override void Awake()
	{
		base.Awake();
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.canvas = base.GetComponent<Canvas>();
		this.visible = true;
	}

	// Token: 0x06006DED RID: 28141 RVA: 0x002733D8 File Offset: 0x002715D8
	public void SetVisible(bool b)
	{
		if (this.visible == b)
		{
			return;
		}
		this.visible = b;
		if (this.canvas != null)
		{
			this.canvas.enabled = b;
		}
		this.canvasGroup.alpha = (this.visible ? 1f : 0f);
	}

	// Token: 0x04006732 RID: 26418
	protected Canvas canvas;

	// Token: 0x04006733 RID: 26419
	protected CanvasGroup canvasGroup;

	// Token: 0x04006734 RID: 26420
	private bool visible;
}
