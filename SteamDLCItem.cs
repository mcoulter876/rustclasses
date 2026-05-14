using System;
using UnityEngine;

// Token: 0x02000FE1 RID: 4065
[CreateAssetMenu(menuName = "Rust/Steam DLC Item")]
public class SteamDLCItem : ScriptableObject
{
	// Token: 0x060069DA RID: 27098 RVA: 0x00268838 File Offset: 0x00266A38
	public bool HasLicense(ulong steamid)
	{
		return this.bypassLicenseCheck || (PlatformService.Instance.IsValid && PlatformService.Instance.PlayerOwnsDownloadableContent(steamid, this.dlcAppID));
	}

	// Token: 0x060069DB RID: 27099 RVA: 0x00268864 File Offset: 0x00266A64
	public bool CanUse(global::BasePlayer player)
	{
		return player.isServer && (this.HasLicense(player.userID) || player.userID < 10000000UL);
	}

	// Token: 0x04005A26 RID: 23078
	public Translate.Phrase dlcName;

	// Token: 0x04005A27 RID: 23079
	public int dlcAppID;

	// Token: 0x04005A28 RID: 23080
	public bool bypassLicenseCheck;
}
