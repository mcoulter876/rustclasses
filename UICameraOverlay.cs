using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001208 RID: 4616
public class UICameraOverlay : SingletonComponent<global::UICameraOverlay>
{
	// Token: 0x06006DB0 RID: 28080 RVA: 0x00272908 File Offset: 0x00270B08
	protected override void Awake()
	{
		base.Awake();
		this.Hide();
	}

	// Token: 0x06006DB1 RID: 28081 RVA: 0x00272918 File Offset: 0x00270B18
	public void Show()
	{
		if (this.Canvas != null)
		{
			this.Canvas.enabled = true;
		}
		this.CanvasGroup.alpha = 1f;
	}

	// Token: 0x06006DB2 RID: 28082 RVA: 0x00272944 File Offset: 0x00270B44
	public void Hide()
	{
		if (this.Canvas != null)
		{
			this.Canvas.enabled = false;
		}
		this.CanvasGroup.alpha = 0f;
	}

	// Token: 0x06006DB3 RID: 28083 RVA: 0x00272970 File Offset: 0x00270B70
	public void SetFlash(bool flashEnabled)
	{
		this.FlashLabel.SetPhrase(flashEnabled ? global::UICameraOverlay.FlashOn : global::UICameraOverlay.FlashOff, Array.Empty<object>());
	}

	// Token: 0x06006DB4 RID: 28084 RVA: 0x00272994 File Offset: 0x00270B94
	public void SetFocusMode(global::CameraFocusMode mode)
	{
		if (mode == global::CameraFocusMode.Auto)
		{
			this.FocusModeLabel.SetPhrase(global::UICameraOverlay.FocusAutoText, Array.Empty<object>());
			return;
		}
		if (mode != global::CameraFocusMode.Manual)
		{
			this.FocusModeLabel.SetPhrase(global::UICameraOverlay.FocusOffText, Array.Empty<object>());
			return;
		}
		this.FocusModeLabel.SetPhrase(global::UICameraOverlay.FocusManualText, Array.Empty<object>());
	}

	// Token: 0x040066CF RID: 26319
	public static readonly Translate.Phrase FocusOffText = new Translate.Phrase("camera.infinite_focus", "Infinite Focus");

	// Token: 0x040066D0 RID: 26320
	public static readonly Translate.Phrase FocusAutoText = new Translate.Phrase("camera.auto_focus", "Auto Focus");

	// Token: 0x040066D1 RID: 26321
	public static readonly Translate.Phrase FocusManualText = new Translate.Phrase("camera.manual_focus", "Manual Focus");

	// Token: 0x040066D2 RID: 26322
	public static readonly Translate.Phrase FlashOn = new Translate.Phrase("camera.flash_is_on", "Flash [ON]");

	// Token: 0x040066D3 RID: 26323
	public static readonly Translate.Phrase FlashOff = new Translate.Phrase("camera.flash_is_off", "Flash [OFF]");

	// Token: 0x040066D4 RID: 26324
	public Canvas Canvas;

	// Token: 0x040066D5 RID: 26325
	public CanvasGroup CanvasGroup;

	// Token: 0x040066D6 RID: 26326
	public RustText FocusModeLabel;

	// Token: 0x040066D7 RID: 26327
	public RustText FlashLabel;
}
