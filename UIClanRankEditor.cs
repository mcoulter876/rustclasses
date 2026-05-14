using System;
using Rust.UI;

// Token: 0x02001049 RID: 4169
public class UIClanRankEditor : global::BaseMonoBehaviour
{
	// Token: 0x04005BF3 RID: 23539
	public static readonly Translate.Phrase SaveRankFailure = new global::TokenisedPhrase("clan.save_rank.fail", "Failed to save your changes to the rank.");

	// Token: 0x04005BF4 RID: 23540
	public static readonly Translate.Phrase SaveRankDuplicate = new global::TokenisedPhrase("clan.save_rank.duplicate", "There is already a rank in your clan with that name.");

	// Token: 0x04005BF5 RID: 23541
	public global::UIClans UiClans;

	// Token: 0x04005BF6 RID: 23542
	public RustInput NameEditor;

	// Token: 0x04005BF7 RID: 23543
	public RustButton SetMotd;

	// Token: 0x04005BF8 RID: 23544
	public RustButton SetLogo;

	// Token: 0x04005BF9 RID: 23545
	public RustButton Invite;

	// Token: 0x04005BFA RID: 23546
	public RustButton Kick;

	// Token: 0x04005BFB RID: 23547
	public RustButton Promote;

	// Token: 0x04005BFC RID: 23548
	public RustButton Demote;

	// Token: 0x04005BFD RID: 23549
	public RustButton SetPlayerNotes;

	// Token: 0x04005BFE RID: 23550
	public RustButton AccessLogs;

	// Token: 0x04005BFF RID: 23551
	public RustButton AccessScoreEvents;

	// Token: 0x04005C00 RID: 23552
	public RustButton CancelButton;

	// Token: 0x04005C01 RID: 23553
	public RustButton SubmitButton;
}
