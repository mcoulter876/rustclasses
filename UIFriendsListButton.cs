using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020010AC RID: 4268
[RequireComponent(typeof(RustButton))]
public class UIFriendsListButton : global::UIFriendsListBase
{
	// Token: 0x04005EBA RID: 24250
	public GameObject OnlineTag;

	// Token: 0x04005EBB RID: 24251
	public RustFlexText OnlineCount;

	// Token: 0x04005EBC RID: 24252
	public GameObject Callout;

	// Token: 0x04005EBD RID: 24253
	public GameObject Notification;

	// Token: 0x04005EBE RID: 24254
	public CanvasGroup NotificationCanvasGroup;

	// Token: 0x04005EBF RID: 24255
	public global::ChatEntry ChatEntry;

	// Token: 0x04005EC0 RID: 24256
	public float NotificationDuration = 5f;

	// Token: 0x04005EC1 RID: 24257
	public global::UI_MainMenuChat chat;
}
