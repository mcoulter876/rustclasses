using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001033 RID: 4147
public class UIChatPopup : MonoBehaviour
{
	// Token: 0x04005B63 RID: 23395
	public static Translate.Phrase MutePhrase = new Translate.Phrase("chat.mute", "Mute");

	// Token: 0x04005B64 RID: 23396
	public static Translate.Phrase UnmutePhrase = new Translate.Phrase("chat.unmute", "Unmute");

	// Token: 0x04005B65 RID: 23397
	public static Translate.Phrase MutedGlobalChatPhrase = new Translate.Phrase("chat.mutedglobal", "Muted global chat.");

	// Token: 0x04005B66 RID: 23398
	public static Translate.Phrase UnmutedGlobalChatPhrase = new Translate.Phrase("chat.unmutedglobal", "Unmuted global chat.");

	// Token: 0x04005B67 RID: 23399
	public global::UIChat Chat;

	// Token: 0x04005B68 RID: 23400
	public RustText TextToggleMute;

	// Token: 0x04005B69 RID: 23401
	public RustText TextToggleGlobalMute;

	// Token: 0x04005B6A RID: 23402
	public Button SendMessageButton;

	// Token: 0x04005B6B RID: 23403
	public Button SteamProfileButton;

	// Token: 0x04005B6C RID: 23404
	public Button MuteButton;

	// Token: 0x04005B6D RID: 23405
	public Button ReportButton;

	// Token: 0x04005B6E RID: 23406
	public GameObject AddFriendRow;

	// Token: 0x04005B6F RID: 23407
	public Button AddSteamFriendButton;

	// Token: 0x04005B70 RID: 23408
	public Button AddDiscordFriendButton;

	// Token: 0x04005B71 RID: 23409
	public GameObject InviteToTeamButton;

	// Token: 0x04005B72 RID: 23410
	public GameObject ViewInDiscordButton;

	// Token: 0x04005B73 RID: 23411
	public GameObject AcceptInviteButton;
}
