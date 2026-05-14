using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001043 RID: 4163
public class UIClanMemberDetails : global::UIClanMember
{
	// Token: 0x04005BC9 RID: 23497
	public static readonly Translate.Phrase KickConfirmation = new Translate.Phrase("clan.confirmation.kick", "Are you sure you want to kick this player out of your clan?");

	// Token: 0x04005BCA RID: 23498
	public static readonly Translate.Phrase SaveNotesFailure = new global::TokenisedPhrase("clan.set_member_notes.fail", "Failed to save your updated player notes.");

	// Token: 0x04005BCB RID: 23499
	public static readonly Translate.Phrase ChangeRankCannotDemoteLeader = new global::TokenisedPhrase("clan.change_member_rank.cannot_demote_leader", "As a clan leader, you cannot demote yourself unless you promote another clan member to the leader role.");

	// Token: 0x04005BCC RID: 23500
	public static readonly Translate.Phrase ChangeRankFailure = new global::TokenisedPhrase("clan.change_member_rank.fail", "Failed to change the rank of the player.");

	// Token: 0x04005BCD RID: 23501
	public static readonly Translate.Phrase KickFailure = new global::TokenisedPhrase("clan.kick_member.fail", "Failed to kick the player out of the clan.");

	// Token: 0x04005BCE RID: 23502
	public global::UIClans UiClans;

	// Token: 0x04005BCF RID: 23503
	public RustInput NoteEditor;

	// Token: 0x04005BD0 RID: 23504
	public RustButton SaveNoteButton;

	// Token: 0x04005BD1 RID: 23505
	public GameObject ChangeRankSection;

	// Token: 0x04005BD2 RID: 23506
	public Dropdown ChangeRankDropdown;

	// Token: 0x04005BD3 RID: 23507
	public GameObject KickSection;

	// Token: 0x04005BD4 RID: 23508
	public RustButton KickButton;
}
