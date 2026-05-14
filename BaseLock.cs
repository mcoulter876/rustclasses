using System;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020000E4 RID: 228
public class BaseLock : global::BaseEntity
{
	// Token: 0x0600135B RID: 4955 RVA: 0x00069E20 File Offset: 0x00068020
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseLock.OnRpcMessage", 0))
		{
			if (rpc == 3572556655U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_TakeLock ");
				}
				using (TimeWarning.New("RPC_TakeLock", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3572556655U, "RPC_TakeLock", this, player, 3f, true))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_TakeLock(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_TakeLock", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600135C RID: 4956 RVA: 0x00069FD4 File Offset: 0x000681D4
	public virtual bool GetPlayerLockPermission(global::BasePlayer player)
	{
		return this.OnTryToOpen(player);
	}

	// Token: 0x0600135D RID: 4957 RVA: 0x00069FE0 File Offset: 0x000681E0
	public virtual bool OnTryToOpen(global::BasePlayer player)
	{
		return !base.IsLocked();
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x00069FEC File Offset: 0x000681EC
	public virtual bool OnTryToClose(global::BasePlayer player)
	{
		return true;
	}

	// Token: 0x0600135F RID: 4959 RVA: 0x00069FF0 File Offset: 0x000681F0
	public virtual bool HasLockPermission(global::BasePlayer player)
	{
		return true;
	}

	// Token: 0x06001360 RID: 4960 RVA: 0x00069FF4 File Offset: 0x000681F4
	[global::BaseEntity.RPC_Server.MaxDistance(3f, CheckParent = true)]
	[global::BaseEntity.RPC_Server]
	public void RPC_TakeLock(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!this.CanRemove)
		{
			return;
		}
		if (Interface.CallHook("CanPickupLock", rpc.player, this) != null)
		{
			return;
		}
		if (base.IsLocked())
		{
			return;
		}
		global::Item item = global::ItemManager.Create(this.itemType, 1, this.skinID, true);
		if (item != null)
		{
			rpc.player.GiveItem(item, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
		}
		Facepunch.Rust.Analytics.Azure.OnEntityPickedUp(rpc.player, this);
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity != null && parentEntity.GetSlot(global::BaseEntity.Slot.Lock) == this)
		{
			parentEntity.SetSlot(global::BaseEntity.Slot.Lock, null);
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06001361 RID: 4961 RVA: 0x0006A098 File Offset: 0x00068298
	public override float AntiHackPadding()
	{
		return 2f;
	}

	// Token: 0x040005FA RID: 1530
	[global::ItemSelector]
	public global::ItemDefinition itemType;

	// Token: 0x040005FB RID: 1531
	public bool CanRemove = true;
}
