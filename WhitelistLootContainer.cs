using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;

// Token: 0x020008C8 RID: 2248
public class WhitelistLootContainer : global::LootContainer
{
	// Token: 0x06004BDD RID: 19421 RVA: 0x001BA394 File Offset: 0x001B8594
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.whitelist = Pool.Get<Whitelist>();
			info.msg.whitelist.users = Pool.Get<List<ulong>>();
			foreach (ulong item in this.whitelist)
			{
				info.msg.whitelist.users.Add(item);
			}
		}
	}

	// Token: 0x06004BDE RID: 19422 RVA: 0x001BA42C File Offset: 0x001B862C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		if (info.fromDisk && info.msg.whitelist != null)
		{
			foreach (ulong item in info.msg.whitelist.users)
			{
				this.whitelist.Add(item);
			}
		}
		base.Load(info);
	}

	// Token: 0x06004BDF RID: 19423 RVA: 0x001BA4AC File Offset: 0x001B86AC
	public void MissionSetupPlayer(global::BasePlayer player)
	{
		this.AddToWhitelist(player.userID);
	}

	// Token: 0x06004BE0 RID: 19424 RVA: 0x001BA4C0 File Offset: 0x001B86C0
	public void AddToWhitelist(ulong userid)
	{
		if (!this.whitelist.Contains(userid))
		{
			this.whitelist.Add(userid);
		}
	}

	// Token: 0x06004BE1 RID: 19425 RVA: 0x001BA4DC File Offset: 0x001B86DC
	public void RemoveFromWhitelist(ulong userid)
	{
		if (this.whitelist.Contains(userid))
		{
			this.whitelist.Remove(userid);
		}
	}

	// Token: 0x06004BE2 RID: 19426 RVA: 0x001BA4FC File Offset: 0x001B86FC
	public override bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		ulong item = player.userID.Get();
		if (!this.whitelist.Contains(item))
		{
			player.ShowToast(global::GameTip.Styles.Red_Normal, global::WhitelistLootContainer.CantLootToast, false, Array.Empty<string>());
			return false;
		}
		return base.PlayerOpenLoot(player, panelToOpen, doPositionChecks);
	}

	// Token: 0x0400386D RID: 14445
	public static readonly Translate.Phrase CantLootToast = new Translate.Phrase("whitelistcontainer.noloot", "You are not authorized to access this box");

	// Token: 0x0400386E RID: 14446
	[NonSerialized]
	public List<ulong> whitelist = new List<ulong>();
}
