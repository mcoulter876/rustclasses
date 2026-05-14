using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001209 RID: 4617
public class UIConversationScreen : SingletonComponent<global::UIConversationScreen>, global::IUIScreen
{
	// Token: 0x040066D8 RID: 26328
	public RectTransform layoutGroupRectTransform;

	// Token: 0x040066D9 RID: 26329
	public CanvasGroup canvasGroup;

	// Token: 0x040066DA RID: 26330
	public global::NeedsCursor needsCursor;

	// Token: 0x040066DB RID: 26331
	public RustText conversationSpeechBody;

	// Token: 0x040066DC RID: 26332
	public RustText conversationProviderName;

	// Token: 0x040066DD RID: 26333
	public Image conversationProviderImage;

	// Token: 0x040066DE RID: 26334
	public global::UIDialogueChoice[] dialogueChoices;

	// Token: 0x040066DF RID: 26335
	public RectTransform letterBoxTop;

	// Token: 0x040066E0 RID: 26336
	public RectTransform letterBoxBottom;

	// Token: 0x040066E1 RID: 26337
	public CanvasGroup responseCanvasGroup;

	// Token: 0x040066E2 RID: 26338
	public GameObject cancelButton;

	// Token: 0x040066E3 RID: 26339
	public GameObject conversationPanel;

	// Token: 0x040066E4 RID: 26340
	public global::UIMissionInfoConversation missionInfo;

	// Token: 0x040066E5 RID: 26341
	public Canvas canvas;

	// Token: 0x040066E6 RID: 26342
	public GraphicRaycaster graphicRaycaster;

	// Token: 0x040066E7 RID: 26343
	public global::UIEscapeCapture escapeCapture;

	// Token: 0x040066E8 RID: 26344
	public RustButton skipTalkingButton;

	// Token: 0x040066E9 RID: 26345
	[Min(0f)]
	public float layoutGroupWidthWithDialogue;

	// Token: 0x040066EA RID: 26346
	[Min(0f)]
	public float layoutGroupWidthWithoutDialogue;
}
