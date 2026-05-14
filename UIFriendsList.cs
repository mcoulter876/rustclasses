using System;
using Facepunch.Flexbox;
using Rust.UI;
using UnityEngine;

// Token: 0x020010AA RID: 4266
public class UIFriendsList : global::UIFriendsListBase
{
	// Token: 0x04005EA3 RID: 24227
	public global::GameObjectRef FriendPrefab;

	// Token: 0x04005EA4 RID: 24228
	public global::FriendStyleDef FriendStyle;

	// Token: 0x04005EA5 RID: 24229
	public RustInput SearchInput;

	// Token: 0x04005EA6 RID: 24230
	public RustButton ShowPendingToggle;

	// Token: 0x04005EA7 RID: 24231
	public RustButton ShowOfflineToggle;

	// Token: 0x04005EA8 RID: 24232
	public FlexElement RootElement;

	// Token: 0x04005EA9 RID: 24233
	public GameObject PendingSection;

	// Token: 0x04005EAA RID: 24234
	public RustText PendingCount;

	// Token: 0x04005EAB RID: 24235
	public RectTransform PendingContainer;

	// Token: 0x04005EAC RID: 24236
	public GameObject InGameSection;

	// Token: 0x04005EAD RID: 24237
	public RustText InGameCount;

	// Token: 0x04005EAE RID: 24238
	public RectTransform InGameContainer;

	// Token: 0x04005EAF RID: 24239
	public GameObject OnlineSection;

	// Token: 0x04005EB0 RID: 24240
	public RustText OnlineCount;

	// Token: 0x04005EB1 RID: 24241
	public RectTransform OnlineContainer;

	// Token: 0x04005EB2 RID: 24242
	public GameObject OfflineSection;

	// Token: 0x04005EB3 RID: 24243
	public RustText OfflineCount;

	// Token: 0x04005EB4 RID: 24244
	public RectTransform OfflineContainer;

	// Token: 0x04005EB5 RID: 24245
	public GameObject LinkDiscordSection;

	// Token: 0x04005EB6 RID: 24246
	public global::UIChat Chat;

	// Token: 0x04005EB7 RID: 24247
	public global::UIFriendsListContextMenu ContextMenu;

	// Token: 0x04005EB8 RID: 24248
	public global::UIParty Party;

	// Token: 0x04005EB9 RID: 24249
	public global::UIParty FooterParty;
}
