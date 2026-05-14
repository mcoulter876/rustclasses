using System;
using Rust.UI;
using UnityEngine;

// Token: 0x0200101E RID: 4126
public class UIAIDesignerScreen : SingletonComponent<global::UIAIDesignerScreen>, global::IUIScreen
{
	// Token: 0x04005AF0 RID: 23280
	public GameObject SaveEntityButton;

	// Token: 0x04005AF1 RID: 23281
	public GameObject SaveServerButton;

	// Token: 0x04005AF2 RID: 23282
	public GameObject SaveDefaultButton;

	// Token: 0x04005AF3 RID: 23283
	public RustInput InputAIDescription;

	// Token: 0x04005AF4 RID: 23284
	public RustText TextDefaultStateContainer;

	// Token: 0x04005AF5 RID: 23285
	public Transform PrefabAddNewStateButton;

	// Token: 0x04005AF6 RID: 23286
	public Transform StateContainer;

	// Token: 0x04005AF7 RID: 23287
	public Transform PrefabState;

	// Token: 0x04005AF8 RID: 23288
	public global::EnumListUI PopupList;

	// Token: 0x04005AF9 RID: 23289
	public static global::EnumListUI EnumList;

	// Token: 0x04005AFA RID: 23290
	public global::NeedsCursor needsCursor;

	// Token: 0x04005AFB RID: 23291
	protected CanvasGroup canvasGroup;

	// Token: 0x04005AFC RID: 23292
	public GameObject RootPanel;
}
