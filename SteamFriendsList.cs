using System;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x020011EA RID: 4586
public class SteamFriendsList : MonoBehaviour
{
	// Token: 0x0400664C RID: 26188
	public RectTransform targetPanel;

	// Token: 0x0400664D RID: 26189
	public global::SteamUserButton userButton;

	// Token: 0x0400664E RID: 26190
	public bool IncludeFriendsList = true;

	// Token: 0x0400664F RID: 26191
	public bool IncludeRecentlySeen;

	// Token: 0x04006650 RID: 26192
	public bool IncludeLastAttacker;

	// Token: 0x04006651 RID: 26193
	public bool IncludeRecentlyPlayedWith;

	// Token: 0x04006652 RID: 26194
	public bool ShowTeamFirst;

	// Token: 0x04006653 RID: 26195
	public bool ExcludeTeamMembers;

	// Token: 0x04006654 RID: 26196
	public bool HideSteamIdsInStreamerMode;

	// Token: 0x04006655 RID: 26197
	public bool IncludeContacts;

	// Token: 0x04006656 RID: 26198
	public bool EnableCopy;

	// Token: 0x04006657 RID: 26199
	public bool RefreshOnEnable = true;

	// Token: 0x04006658 RID: 26200
	public global::SteamFriendsList.onFriendSelectedEvent onFriendSelected;

	// Token: 0x04006659 RID: 26201
	public Func<ulong, bool> shouldShowPlayer;

	// Token: 0x020011EB RID: 4587
	[Serializable]
	public class onFriendSelectedEvent : UnityEvent<ulong, string>
	{
	}
}
