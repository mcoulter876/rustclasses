using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000283 RID: 643
public class ReclaimTerminal : global::StorageContainer
{
	// Token: 0x060029ED RID: 10733 RVA: 0x00108DF8 File Offset: 0x00106FF8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ReclaimTerminal.OnRpcMessage", 0))
		{
			if (rpc == 2609933020U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ReloadLoot ");
				}
				using (TimeWarning.New("RPC_ReloadLoot", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2609933020U, "RPC_ReloadLoot", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2609933020U, "RPC_ReloadLoot", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_ReloadLoot(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_ReloadLoot", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060029EE RID: 10734 RVA: 0x00108FC8 File Offset: 0x001071C8
	public override void ServerInit()
	{
		base.ServerInit();
		base.inventory.SetFlag(global::ItemContainer.Flag.NoItemInput, true);
	}

	// Token: 0x060029EF RID: 10735 RVA: 0x00108FE4 File Offset: 0x001071E4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	public void RPC_ReloadLoot(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (global::ReclaimManager.instance == null)
		{
			return;
		}
		if (player.inventory.loot.entitySource != this)
		{
			return;
		}
		this.LoadReclaimLoot(player);
	}

	// Token: 0x060029F0 RID: 10736 RVA: 0x00109030 File Offset: 0x00107230
	public void LoadReclaimLoot(global::BasePlayer player)
	{
		if (global::ReclaimManager.instance == null)
		{
			return;
		}
		List<global::ReclaimManager.PlayerReclaimEntry> list = Facepunch.Pool.Get<List<global::ReclaimManager.PlayerReclaimEntry>>();
		global::ReclaimManager.instance.GetReclaim(player.userID);
		this.itemCount = 0;
		for (int i = 0; i < base.inventory.capacity; i++)
		{
			if (base.inventory.GetSlot(i) != null)
			{
				this.itemCount++;
			}
		}
		foreach (global::ReclaimManager.PlayerReclaimEntry playerReclaimEntry in list)
		{
			for (int j = playerReclaimEntry.mainInventory.itemList.Count - 1; j >= 0; j--)
			{
				global::Item item = playerReclaimEntry.mainInventory.itemList[j];
				this.itemCount++;
				item.MoveToContainer(base.inventory, -1, true, false, null, true);
			}
		}
		Facepunch.Pool.Free<global::ReclaimManager.PlayerReclaimEntry>(ref list, false);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060029F1 RID: 10737 RVA: 0x0010913C File Offset: 0x0010733C
	public override bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		if (global::ReclaimManager.instance == null)
		{
			return false;
		}
		this.LoadReclaimLoot(player);
		return base.PlayerOpenLoot(player, panelToOpen, doPositionChecks);
	}

	// Token: 0x060029F2 RID: 10738 RVA: 0x00109160 File Offset: 0x00107360
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		if (global::ReclaimManager.instance == null)
		{
			return;
		}
		if (base.inventory.itemList.Count > 0)
		{
			global::ReclaimManager.instance.AddPlayerReclaim(player.userID, null, null, base.inventory.itemList, null);
		}
		base.PlayerStoppedLooting(player);
	}

	// Token: 0x060029F3 RID: 10739 RVA: 0x001091BC File Offset: 0x001073BC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk)
		{
			info.msg.reclaimTerminal = Facepunch.Pool.Get<ProtoBuf.ReclaimTerminal>();
			info.msg.reclaimTerminal.itemCount = this.itemCount;
		}
	}

	// Token: 0x060029F4 RID: 10740 RVA: 0x001091F4 File Offset: 0x001073F4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (!info.fromDisk && info.msg.reclaimTerminal != null)
		{
			this.itemCount = info.msg.reclaimTerminal.itemCount;
		}
	}

	// Token: 0x040016FC RID: 5884
	public int itemCount;
}
