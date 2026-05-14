using System;
using System.Threading;
using Rust.UI;
using UnityEngine;

// Token: 0x02001196 RID: 4502
public class PartyInviteModal : SingletonComponent<global::PartyInviteModal>
{
	// Token: 0x17000865 RID: 2149
	// (get) Token: 0x06006CC8 RID: 27848 RVA: 0x002702E4 File Offset: 0x0026E4E4
	public bool IsShown
	{
		get
		{
			return base.gameObject.activeInHierarchy;
		}
	}

	// Token: 0x06006CC9 RID: 27849 RVA: 0x002702F4 File Offset: 0x0026E4F4
	public void Show(string username, ulong userId, ulong lobbyId)
	{
	}

	// Token: 0x06006CCA RID: 27850 RVA: 0x002702F8 File Offset: 0x0026E4F8
	public void OnClientStartup()
	{
		if (this.lastUserId != 0UL)
		{
			this.age = 0f;
		}
	}

	// Token: 0x06006CCB RID: 27851 RVA: 0x00270314 File Offset: 0x0026E514
	public void Hide()
	{
	}

	// Token: 0x06006CCC RID: 27852 RVA: 0x00270318 File Offset: 0x0026E518
	public void OnAcceptButtonClicked()
	{
	}

	// Token: 0x04006486 RID: 25734
	public RustText InviteLabel;

	// Token: 0x04006487 RID: 25735
	public RustButton AcceptButton;

	// Token: 0x04006488 RID: 25736
	public static Translate.Phrase InvitePhrase = new Translate.Phrase("party.invite", "{0} has invited you to a party");

	// Token: 0x04006489 RID: 25737
	private ulong pendingLobbyId;

	// Token: 0x0400648A RID: 25738
	private TimeSince age;

	// Token: 0x0400648B RID: 25739
	public HttpImage ProfilePicture;

	// Token: 0x0400648C RID: 25740
	public RectTransform ProgressBar;

	// Token: 0x0400648D RID: 25741
	private CancellationTokenSource cancel;

	// Token: 0x0400648E RID: 25742
	private ulong lastUserId;
}
