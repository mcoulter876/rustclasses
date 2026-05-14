using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200104B RID: 4171
public class UIClans : SingletonComponent<global::UIClans>
{
	// Token: 0x04005C08 RID: 23560
	public static readonly Translate.Phrase LeaveConfirmation = new Translate.Phrase("clan.confirmation.leave", "Are you sure you want to leave your clan?");

	// Token: 0x04005C09 RID: 23561
	public static readonly Translate.Phrase GetInvitationsFailure = new global::TokenisedPhrase("clan.get_invitations.fail", "Failed to load your clan invitations from the server.");

	// Token: 0x04005C0A RID: 23562
	public static readonly Translate.Phrase GetClanFailure = new global::TokenisedPhrase("clan.get_clan.fail", "Failed to load your clan from the server.");

	// Token: 0x04005C0B RID: 23563
	public static readonly Translate.Phrase LeaveFailure = new global::TokenisedPhrase("clan.leave.fail", "Failed to leave your clan.");

	// Token: 0x04005C0C RID: 23564
	public static readonly Translate.Phrase LeaveNoOtherLeader = new global::TokenisedPhrase("clan.leave.no_other_leader", "As a clan leader, you cannot leave your clan unless it is empty or you promote another member to the leader role.");

	// Token: 0x04005C0D RID: 23565
	public Canvas Canvas;

	// Token: 0x04005C0E RID: 23566
	public GraphicRaycaster GraphicRaycaster;

	// Token: 0x04005C0F RID: 23567
	public CanvasGroup CanvasGroup;

	// Token: 0x04005C10 RID: 23568
	public global::UIEscapeCapture EscapeCapture;

	// Token: 0x04005C11 RID: 23569
	public global::NeedsCursor NeedsCursor;

	// Token: 0x04005C12 RID: 23570
	public NeedsKeyboard NeedsKeyboard;

	// Token: 0x04005C13 RID: 23571
	public GameObject ClanTableRequired;

	// Token: 0x04005C14 RID: 23572
	[Header("States")]
	public GameObject EmptyState;

	// Token: 0x04005C15 RID: 23573
	public GameObject CreateState;

	// Token: 0x04005C16 RID: 23574
	public GameObject InvitesState;

	// Token: 0x04005C17 RID: 23575
	public GameObject MainState;

	// Token: 0x04005C18 RID: 23576
	[Header("General")]
	public RustText ClanName;

	// Token: 0x04005C19 RID: 23577
	public Image ClanBanner;

	// Token: 0x04005C1A RID: 23578
	public RawImage ClanLogo;

	// Token: 0x04005C1B RID: 23579
	public RustText ClanMembers;

	// Token: 0x04005C1C RID: 23580
	public RustText ClanScore;

	// Token: 0x04005C1D RID: 23581
	public RustButton LeaveButton;

	// Token: 0x04005C1E RID: 23582
	public Texture2D DefaultLogo;

	// Token: 0x04005C1F RID: 23583
	public RustButton OverviewButton;

	// Token: 0x04005C20 RID: 23584
	public RustButton ScoreEventsButton;

	// Token: 0x04005C21 RID: 23585
	public RustButton LogsButton;

	// Token: 0x04005C22 RID: 23586
	public RustButton SettingsButton;

	// Token: 0x04005C23 RID: 23587
	public RustButton CreatePrompt;

	// Token: 0x04005C24 RID: 23588
	public CanvasGroup LoadingIndicator;

	// Token: 0x04005C25 RID: 23589
	public global::UIClanLeaderboard Leaderboard;

	// Token: 0x04005C26 RID: 23590
	public global::UIClanConfirmation Confirmation;

	// Token: 0x04005C27 RID: 23591
	public global::UIClanConfirmation Error;

	// Token: 0x04005C28 RID: 23592
	[Header("Tabs")]
	public global::UIClanInvitations Invitations;

	// Token: 0x04005C29 RID: 23593
	public global::UIClanOverview Overview;

	// Token: 0x04005C2A RID: 23594
	public global::UIClanMembers Members;

	// Token: 0x04005C2B RID: 23595
	public global::UIClanInvites Invites;

	// Token: 0x04005C2C RID: 23596
	public global::UIClanRanks Ranks;

	// Token: 0x04005C2D RID: 23597
	public global::UIClanScoreEvents ScoreEvents;

	// Token: 0x04005C2E RID: 23598
	public global::UIClanLog Logs;

	// Token: 0x04005C2F RID: 23599
	public global::UIClanSettings Settings;
}
