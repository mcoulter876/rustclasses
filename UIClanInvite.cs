using System;
using Rust.UI;
using UnityEngine.UI;

// Token: 0x0200103C RID: 4156
public class UIClanInvite : global::BaseMonoBehaviour, global::IUIPlayerRefreshCallback
{
	// Token: 0x04005B9A RID: 23450
	public static readonly Translate.Phrase CancelInviteFailure = new global::TokenisedPhrase("clan.cancel_invite.fail", "Failed to revoke the clan invitation.");

	// Token: 0x04005B9B RID: 23451
	public RawImage Avatar;

	// Token: 0x04005B9C RID: 23452
	public RustText Name;

	// Token: 0x04005B9D RID: 23453
	public RustText Recruiter;

	// Token: 0x04005B9E RID: 23454
	public RustText Created;

	// Token: 0x04005B9F RID: 23455
	public RustButton CancelButton;
}
