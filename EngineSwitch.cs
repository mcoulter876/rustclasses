using System;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001DD RID: 477
public class EngineSwitch : global::BaseEntity
{
	// Token: 0x060020F2 RID: 8434 RVA: 0x000CBF78 File Offset: 0x000CA178
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("EngineSwitch.OnRpcMessage", 0))
		{
			if (rpc == 1249530220U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - StartEngine ");
				}
				using (TimeWarning.New("StartEngine", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1249530220U, "StartEngine", this, player, 3f, false))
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
							this.StartEngine(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in StartEngine", true);
					}
				}
				return true;
			}
			if (rpc == 1739656243U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - StopEngine ");
				}
				using (TimeWarning.New("StopEngine", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1739656243U, "StopEngine", this, player, 3f, false))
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
							this.StopEngine(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in StopEngine", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060020F3 RID: 8435 RVA: 0x000CC294 File Offset: 0x000CA494
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void StopEngine(global::BaseEntity.RPCMessage msg)
	{
		global::MiningQuarry miningQuarry = base.GetParentEntity() as global::MiningQuarry;
		if (!miningQuarry || Interface.CallHook("OnQuarryToggle", miningQuarry, msg.player) != null)
		{
			return;
		}
		miningQuarry.EngineSwitch(false);
		Interface.CallHook("OnQuarryToggled", miningQuarry, msg.player);
	}

	// Token: 0x060020F4 RID: 8436 RVA: 0x000CC2E4 File Offset: 0x000CA4E4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void StartEngine(global::BaseEntity.RPCMessage msg)
	{
		global::MiningQuarry miningQuarry = base.GetParentEntity() as global::MiningQuarry;
		if (!miningQuarry || Interface.CallHook("OnQuarryToggle", miningQuarry, msg.player) != null)
		{
			return;
		}
		miningQuarry.EngineSwitch(true);
		Interface.CallHook("OnQuarryToggled", miningQuarry, msg.player);
	}
}
