using System;
using Rust.UI;
using UnityEngine.UI;

// Token: 0x02001045 RID: 4165
public class UIClanOverview : global::BaseMonoBehaviour, global::IUIPlayerRefreshCallback
{
	// Token: 0x04005BD9 RID: 23513
	public static readonly Translate.Phrase SetMotdFailure = new global::TokenisedPhrase("clan.set_motd.fail", "Failed to update the message of the day.");

	// Token: 0x04005BDA RID: 23514
	public global::UIClans UiClans;

	// Token: 0x04005BDB RID: 23515
	public RawImage MotdAuthorAvatar;

	// Token: 0x04005BDC RID: 23516
	public RustText MotdAuthorName;

	// Token: 0x04005BDD RID: 23517
	public RustText MotdTime;

	// Token: 0x04005BDE RID: 23518
	public RustInput MotdInput;

	// Token: 0x04005BDF RID: 23519
	public RustButton MotdSaveButton;

	// Token: 0x04005BE0 RID: 23520
	public RustButton MotdCancelButton;
}
