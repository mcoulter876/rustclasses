using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011EC RID: 4588
public class SteamUserButton : MonoBehaviour
{
	// Token: 0x17000877 RID: 2167
	// (get) Token: 0x06006D63 RID: 28003 RVA: 0x00271C98 File Offset: 0x0026FE98
	// (set) Token: 0x06006D64 RID: 28004 RVA: 0x00271CA0 File Offset: 0x0026FEA0
	public ulong SteamId { get; private set; }

	// Token: 0x17000878 RID: 2168
	// (get) Token: 0x06006D65 RID: 28005 RVA: 0x00271CAC File Offset: 0x0026FEAC
	// (set) Token: 0x06006D66 RID: 28006 RVA: 0x00271CB4 File Offset: 0x0026FEB4
	public string Username { get; private set; }

	// Token: 0x06006D67 RID: 28007 RVA: 0x00271CC0 File Offset: 0x0026FEC0
	public void CopySteamId()
	{
		GUIUtility.systemCopyBuffer = this.SteamId.ToString();
	}

	// Token: 0x0400665A RID: 26202
	public RustButton copyButton;

	// Token: 0x0400665B RID: 26203
	public RustText steamName;

	// Token: 0x0400665C RID: 26204
	public RustText steamInfo;

	// Token: 0x0400665D RID: 26205
	public RawImage avatar;

	// Token: 0x0400665E RID: 26206
	public Color colorTeamOnline;

	// Token: 0x0400665F RID: 26207
	public Color colorTeamOffline;

	// Token: 0x04006660 RID: 26208
	public Color colorFriendOnline;

	// Token: 0x04006661 RID: 26209
	public Color colorFriendOffline;

	// Token: 0x04006662 RID: 26210
	public Color colorOnline;

	// Token: 0x04006663 RID: 26211
	public Color colorOffline;
}
