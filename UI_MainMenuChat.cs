using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001034 RID: 4148
public class UI_MainMenuChat : global::UIChat
{
	// Token: 0x1700084E RID: 2126
	// (get) Token: 0x06006A68 RID: 27240 RVA: 0x0026A004 File Offset: 0x00268204
	public override int Priority
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x04005B74 RID: 23412
	public static global::UI_MainMenuChat MenuChatInstance;

	// Token: 0x04005B75 RID: 23413
	[Header("Menu Chat")]
	public RustText placeholderText;

	// Token: 0x04005B76 RID: 23414
	public GameObject dmTargetIconSteam;

	// Token: 0x04005B77 RID: 23415
	public GameObject dmTargetIconDiscord;

	// Token: 0x04005B78 RID: 23416
	public GameObject dmTargetIconDefault;

	// Token: 0x04005B79 RID: 23417
	[Space]
	public RectTransform windowMovingParent;

	// Token: 0x04005B7A RID: 23418
	public global::UIEscapeCapture escapeCapture;

	// Token: 0x04005B7B RID: 23419
	public CanvasGroup dismisser;
}
