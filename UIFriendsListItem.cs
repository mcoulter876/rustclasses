using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010AE RID: 4270
public class UIFriendsListItem : MonoBehaviour
{
	// Token: 0x04005ECD RID: 24269
	public HttpImage Avatar;

	// Token: 0x04005ECE RID: 24270
	public RawImage AvatarImage;

	// Token: 0x04005ECF RID: 24271
	public Image StatusIndicator;

	// Token: 0x04005ED0 RID: 24272
	public RustText Name;

	// Token: 0x04005ED1 RID: 24273
	public GameObject NicknameSection;

	// Token: 0x04005ED2 RID: 24274
	public RustText Nickname;

	// Token: 0x04005ED3 RID: 24275
	public RustText Subtitle;

	// Token: 0x04005ED4 RID: 24276
	public Image PlatformIcon;

	// Token: 0x04005ED5 RID: 24277
	public GameObject SteamAccountTag;

	// Token: 0x04005ED6 RID: 24278
	public RustText SteamAccountName;

	// Token: 0x04005ED7 RID: 24279
	public GameObject PendingFriendControls;

	// Token: 0x04005ED8 RID: 24280
	public GameObject PartyOwnerIcon;

	// Token: 0x04005ED9 RID: 24281
	public static Translate.Phrase InvitedToPartyPhrase = new Translate.Phrase("party_invite.invited_to_party", "has invited you to a party");
}
