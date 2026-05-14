using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020011F1 RID: 4593
public class TeamUI : MonoBehaviour
{
	// Token: 0x04006679 RID: 26233
	public static Translate.Phrase invitePhrase = new Translate.Phrase("team.invited", "{0} has invited you to join a team");

	// Token: 0x0400667A RID: 26234
	public Canvas canvas;

	// Token: 0x0400667B RID: 26235
	public RectTransform MemberPanel;

	// Token: 0x0400667C RID: 26236
	public GameObject memberEntryPrefab;

	// Token: 0x0400667D RID: 26237
	public global::GameObjectRef InviteFriendDialog;

	// Token: 0x0400667E RID: 26238
	public global::TeamMemberElement[] elements;

	// Token: 0x0400667F RID: 26239
	public GameObject NoTeamPanel;

	// Token: 0x04006680 RID: 26240
	public GameObject TeamPanel;

	// Token: 0x04006681 RID: 26241
	public GameObject LeaveTeamButton;

	// Token: 0x04006682 RID: 26242
	public GameObject InviteAcceptPanel;

	// Token: 0x04006683 RID: 26243
	public GameObject InviteButton;

	// Token: 0x04006684 RID: 26244
	public RustText inviteText;

	// Token: 0x04006685 RID: 26245
	public static bool dirty = true;

	// Token: 0x04006686 RID: 26246
	[NonSerialized]
	public static ulong pendingTeamID;

	// Token: 0x04006687 RID: 26247
	[NonSerialized]
	public static string pendingTeamLeaderName;

	// Token: 0x04006688 RID: 26248
	public GameObject teamMemberDetailsPanel;

	// Token: 0x04006689 RID: 26249
	public RustText selectedTeamMemberNameText;
}
