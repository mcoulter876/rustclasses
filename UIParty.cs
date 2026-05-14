using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020011C5 RID: 4549
public class UIParty : global::BaseMonoBehaviour
{
	// Token: 0x06006D24 RID: 27940 RVA: 0x00271258 File Offset: 0x0026F458
	public void LeavePartyClicked()
	{
	}

	// Token: 0x04006575 RID: 25973
	public global::GameObjectRef PartyMemberPrefab;

	// Token: 0x04006576 RID: 25974
	public global::GameObjectRef InvitePrefab;

	// Token: 0x04006577 RID: 25975
	public int MaxPartyMembersToRender = 6;

	// Token: 0x04006578 RID: 25976
	public GameObject HiddenPartyMemberContainer;

	// Token: 0x04006579 RID: 25977
	public RustText HiddenPartyMemberCountText;

	// Token: 0x0400657A RID: 25978
	public RectTransform PartyMemberContainer;

	// Token: 0x0400657B RID: 25979
	public GameObject PartySection;

	// Token: 0x0400657C RID: 25980
	public RustText PartyMemberCount;

	// Token: 0x0400657D RID: 25981
	public RectTransform InvitesContainer;

	// Token: 0x0400657E RID: 25982
	public GameObject InvitesSection;

	// Token: 0x0400657F RID: 25983
	public RustText InviteCountLabel;

	// Token: 0x04006580 RID: 25984
	public global::FriendStyleDef Style;

	// Token: 0x04006581 RID: 25985
	public global::UIFriendsList FriendsList;

	// Token: 0x04006582 RID: 25986
	public bool RenderParty = true;

	// Token: 0x04006583 RID: 25987
	public bool ShouldShowInvites = true;
}
