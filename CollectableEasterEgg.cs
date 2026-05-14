using System;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001A2 RID: 418
public class CollectableEasterEgg : global::BaseEntity, global::INotifyLOD
{
	// Token: 0x06001DDB RID: 7643 RVA: 0x000B9174 File Offset: 0x000B7374
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CollectableEasterEgg.OnRpcMessage", 0))
		{
			if (rpc == 2436818324U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_PickUp ");
				}
				using (TimeWarning.New("RPC_PickUp", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2436818324U, "RPC_PickUp", this, player, 3f))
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
							this.RPC_PickUp(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_PickUp", true);
					}
				}
				return true;
			}
			if (rpc == 2243088389U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_StartPickUp ");
				}
				using (TimeWarning.New("RPC_StartPickUp", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2243088389U, "RPC_StartPickUp", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_StartPickUp(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_StartPickUp", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001DDC RID: 7644 RVA: 0x000B9490 File Offset: 0x000B7690
	public override void ServerInit()
	{
		int num = UnityEngine.Random.Range(0, 3);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, num == 0, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, num == 1, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, num == 2, false, false);
		base.ServerInit();
	}

	// Token: 0x06001DDD RID: 7645 RVA: 0x000B94E0 File Offset: 0x000B76E0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_StartPickUp(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		this.lastPickupStartTime = UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06001DDE RID: 7646 RVA: 0x000B94FC File Offset: 0x000B76FC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_PickUp(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		float num = UnityEngine.Time.realtimeSinceStartup - this.lastPickupStartTime;
		if (!(msg.player.GetHeldEntity() as global::EasterBasket))
		{
			if (num > 2f)
			{
				return;
			}
			if (num < 0.8f)
			{
				return;
			}
		}
		if (global::EggHuntEvent.serverEvent)
		{
			if (!global::EggHuntEvent.serverEvent.IsEventActive())
			{
				return;
			}
			if (Interface.CallHook("OnEventCollectablePickup", msg.player, this) != null)
			{
				return;
			}
			global::EggHuntEvent.serverEvent.OnEggCollected(msg.player, this);
			int iAmount = 1;
			msg.player.GiveItem(global::ItemManager.Create(this.itemToGive, iAmount, 0UL, true), global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
		}
		global::Effect.server.Run(this.pickupEffect.resourcePath, base.transform.position + Vector3.up * 0.3f, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x04000E65 RID: 3685
	public Transform artwork;

	// Token: 0x04000E66 RID: 3686
	public float bounceRange = 0.2f;

	// Token: 0x04000E67 RID: 3687
	public float bounceSpeed = 1f;

	// Token: 0x04000E68 RID: 3688
	public global::GameObjectRef pickupEffect;

	// Token: 0x04000E69 RID: 3689
	public global::ItemDefinition itemToGive;

	// Token: 0x04000E6A RID: 3690
	public Renderer vfx;

	// Token: 0x04000E6B RID: 3691
	[NonSerialized]
	public ulong ownerUserID;

	// Token: 0x04000E6C RID: 3692
	private float lastPickupStartTime;
}
