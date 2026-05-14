using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;

// Token: 0x020007ED RID: 2029
public class SimplePrivilege : global::BaseEntity
{
	// Token: 0x060047C2 RID: 18370 RVA: 0x001A7B50 File Offset: 0x001A5D50
	public override void ResetState()
	{
		base.ResetState();
		this.authorizedPlayers.Clear();
	}

	// Token: 0x060047C3 RID: 18371 RVA: 0x001A7B64 File Offset: 0x001A5D64
	public bool IsAuthed(global::BasePlayer player)
	{
		return this.IsAuthed(player.userID);
	}

	// Token: 0x060047C4 RID: 18372 RVA: 0x001A7B78 File Offset: 0x001A5D78
	public bool IsAuthed(ulong userID)
	{
		return this.authorizedPlayers.Contains(userID);
	}

	// Token: 0x060047C5 RID: 18373 RVA: 0x001A7B88 File Offset: 0x001A5D88
	public bool AnyAuthed()
	{
		return this.authorizedPlayers.Count > 0;
	}

	// Token: 0x060047C6 RID: 18374 RVA: 0x001A7B98 File Offset: 0x001A5D98
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.buildingPrivilege = Pool.Get<BuildingPrivilege>();
		if (this.authorizedPlayers != null)
		{
			info.msg.buildingPrivilege.users = Pool.Get<List<PlayerNameID>>();
			foreach (ulong userid in this.authorizedPlayers)
			{
				PlayerNameID playerNameID = Pool.Get<PlayerNameID>();
				playerNameID.userid = userid;
				info.msg.buildingPrivilege.users.Add(playerNameID);
			}
		}
	}

	// Token: 0x060047C7 RID: 18375 RVA: 0x001A7C3C File Offset: 0x001A5E3C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.authorizedPlayers.Clear();
		if (info.msg.buildingPrivilege != null && info.msg.buildingPrivilege.users != null)
		{
			foreach (PlayerNameID playerNameID in info.msg.buildingPrivilege.users)
			{
				this.authorizedPlayers.Add(playerNameID.userid);
			}
		}
	}

	// Token: 0x060047C8 RID: 18376 RVA: 0x001A7CD8 File Offset: 0x001A5ED8
	public bool AtMaxAuthCapacity()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved5);
	}

	// Token: 0x060047C9 RID: 18377 RVA: 0x001A7CE8 File Offset: 0x001A5EE8
	public void UpdateMaxAuthCapacity()
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode && activeGameMode.limitTeamAuths)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved5, this.authorizedPlayers.Count >= activeGameMode.GetMaxRelationshipTeamSize(), false, true);
		}
	}

	// Token: 0x04003446 RID: 13382
	public HashSet<ulong> authorizedPlayers = new HashSet<ulong>();

	// Token: 0x04003447 RID: 13383
	public const global::BaseEntity.Flags Flag_MaxAuths = global::BaseEntity.Flags.Reserved5;
}
