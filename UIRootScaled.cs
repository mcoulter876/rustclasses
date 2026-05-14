using System;
using ConVar;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200121D RID: 4637
public class UIRootScaled : global::UIRoot
{
	// Token: 0x17000881 RID: 2177
	// (get) Token: 0x06006DE5 RID: 28133 RVA: 0x002732C0 File Offset: 0x002714C0
	public static Canvas DragOverlayCanvas
	{
		get
		{
			return global::UIRootScaled.Instance.overlayCanvas;
		}
	}

	// Token: 0x06006DE6 RID: 28134 RVA: 0x002732CC File Offset: 0x002714CC
	protected override void Awake()
	{
		global::UIRootScaled.Instance = this;
		base.Awake();
	}

	// Token: 0x06006DE7 RID: 28135 RVA: 0x002732DC File Offset: 0x002714DC
	protected override void Refresh()
	{
		Vector2 vector = new Vector2(1280f / ConVar.Graphics.uiscale, 720f / ConVar.Graphics.uiscale);
		if (this.OverrideReference)
		{
			vector = new Vector2(this.TargetReference.x / ConVar.Graphics.uiscale, this.TargetReference.y / ConVar.Graphics.uiscale);
		}
		if (this.scaler.referenceResolution != vector)
		{
			this.scaler.referenceResolution = vector;
		}
	}

	// Token: 0x04006728 RID: 26408
	private static global::UIRootScaled Instance;

	// Token: 0x04006729 RID: 26409
	public bool OverrideReference;

	// Token: 0x0400672A RID: 26410
	public Vector2 TargetReference = new Vector2(1280f, 720f);

	// Token: 0x0400672B RID: 26411
	public CanvasScaler scaler;
}
