using System;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000291 RID: 657
public class ResourceContainer : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x06002ACF RID: 10959 RVA: 0x0010F424 File Offset: 0x0010D624
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ResourceContainer.OnRpcMessage", 0))
		{
			if (rpc == 548378753U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - StartLootingContainer ");
				}
				using (TimeWarning.New("StartLootingContainer", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(548378753U, "StartLootingContainer", this.GetBaseEntity(), player, 3f))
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
							this.StartLootingContainer(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in StartLootingContainer", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170002F4 RID: 756
	// (get) Token: 0x06002AD0 RID: 10960 RVA: 0x0010F5DC File Offset: 0x0010D7DC
	public int accessedSecondsAgo
	{
		get
		{
			return (int)(UnityEngine.Time.realtimeSinceStartup - this.lastAccessTime);
		}
	}

	// Token: 0x06002AD1 RID: 10961 RVA: 0x0010F5EC File Offset: 0x0010D7EC
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void StartLootingContainer(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!player || !player.CanInteract())
		{
			return;
		}
		if (!this.lootable)
		{
			return;
		}
		if (Interface.CallHook("CanLootEntity", player, this) != null)
		{
			return;
		}
		if (player.inventory.loot.StartLootingEntity(base.baseEntity, true))
		{
			this.lastAccessTime = UnityEngine.Time.realtimeSinceStartup;
			player.inventory.loot.AddContainer(this.container);
		}
	}

	// Token: 0x0400175A RID: 5978
	public bool lootable = true;

	// Token: 0x0400175B RID: 5979
	[NonSerialized]
	public global::ItemContainer container;

	// Token: 0x0400175C RID: 5980
	[NonSerialized]
	public float lastAccessTime;
}
