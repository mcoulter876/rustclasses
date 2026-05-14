using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200103A RID: 4154
public class UIClanInvitation : global::BaseMonoBehaviour, global::IUIPlayerRefreshCallback
{
	// Token: 0x04005B8E RID: 23438
	public static readonly Translate.Phrase AcceptInvitationFailure = new global::TokenisedPhrase("clan.accept_invitation.fail", "Failed to accept the clan invitation.");

	// Token: 0x04005B8F RID: 23439
	public static readonly Translate.Phrase AcceptInvitationFull = new global::TokenisedPhrase("clan.accept_invitation.full", "Cannot accept this clan invitation because the clan is full.");

	// Token: 0x04005B90 RID: 23440
	public static readonly Translate.Phrase DeclineInvitationFailure = new global::TokenisedPhrase("clan.decline_invitation.fail", "Failed to decline the clan invitation.");

	// Token: 0x04005B91 RID: 23441
	public RustText ClanName;

	// Token: 0x04005B92 RID: 23442
	public RustText ClanMembers;

	// Token: 0x04005B93 RID: 23443
	public Image ClanBanner;

	// Token: 0x04005B94 RID: 23444
	public RawImage RecruiterAvatar;

	// Token: 0x04005B95 RID: 23445
	public RustText RecruiterName;

	// Token: 0x04005B96 RID: 23446
	public GameObject ActionsContainer;
}
