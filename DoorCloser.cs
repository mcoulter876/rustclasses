using System;
using System.Collections.Generic;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001D1 RID: 465
public class DoorCloser : global::BaseEntity
{
	// Token: 0x06002058 RID: 8280 RVA: 0x000C8700 File Offset: 0x000C6900
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DoorCloser.OnRpcMessage", 0))
		{
			if (rpc == 342802563U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Take ");
				}
				using (TimeWarning.New("RPC_Take", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(342802563U, "RPC_Take", this, player, 3f, false))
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
							this.RPC_Take(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Take", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002059 RID: 8281 RVA: 0x000C88B4 File Offset: 0x000C6AB4
	public override float AntiHackPadding()
	{
		return 1f;
	}

	// Token: 0x0600205A RID: 8282 RVA: 0x000C88BC File Offset: 0x000C6ABC
	public void Think()
	{
		base.Invoke(new Action(this.SendClose), this.delay);
	}

	// Token: 0x0600205B RID: 8283 RVA: 0x000C88D8 File Offset: 0x000C6AD8
	public void SendClose()
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (this.children != null)
		{
			using (List<global::BaseEntity>.Enumerator enumerator = this.children.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current != null)
					{
						base.Invoke(new Action(this.SendClose), this.delay);
						return;
					}
				}
			}
		}
		if (parentEntity)
		{
			parentEntity.SendMessage("CloseRequest");
		}
	}

	// Token: 0x0600205C RID: 8284 RVA: 0x000C8968 File Offset: 0x000C6B68
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_Take(global::BaseEntity.RPCMessage rpc)
	{
		if (Interface.CallHook("ICanPickupEntity", rpc.player, this) != null)
		{
			return;
		}
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!rpc.player.CanBuild())
		{
			return;
		}
		global::Door door = this.GetDoor();
		if (door == null)
		{
			return;
		}
		if (!door.GetPlayerLockPermission(rpc.player))
		{
			return;
		}
		global::Item item = global::ItemManager.Create(this.itemType, 1, this.skinID, true);
		if (item != null)
		{
			rpc.player.GiveItem(item, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x0600205D RID: 8285 RVA: 0x000C89F4 File Offset: 0x000C6BF4
	public global::Door GetDoor()
	{
		return base.GetParentEntity() as global::Door;
	}

	// Token: 0x04000FED RID: 4077
	[global::ItemSelector]
	public global::ItemDefinition itemType;

	// Token: 0x04000FEE RID: 4078
	public float delay = 3f;
}
