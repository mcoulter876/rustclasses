using System;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001EC RID: 492
public class FreeableLootContainer : global::LootContainer
{
	// Token: 0x060021B8 RID: 8632 RVA: 0x000D0E08 File Offset: 0x000CF008
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("FreeableLootContainer.OnRpcMessage", 0))
		{
			if (rpc == 2202685945U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_FreeCrate ");
				}
				using (TimeWarning.New("RPC_FreeCrate", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2202685945U, "RPC_FreeCrate", this, player, 3f, false))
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
							this.RPC_FreeCrate(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_FreeCrate", true);
					}
				}
				return true;
			}
			if (rpc == 1460413277U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_FreeCrateTimer ");
				}
				using (TimeWarning.New("RPC_FreeCrateTimer", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1460413277U, "RPC_FreeCrateTimer", this, player, 3f, false))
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
							this.RPC_FreeCrateTimer(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_FreeCrateTimer", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060021B9 RID: 8633 RVA: 0x000D1124 File Offset: 0x000CF324
	public Rigidbody GetRB()
	{
		if (this.rb == null)
		{
			this.rb = base.GetComponent<Rigidbody>();
		}
		return this.rb;
	}

	// Token: 0x060021BA RID: 8634 RVA: 0x000D1148 File Offset: 0x000CF348
	public bool IsTiedDown()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved8);
	}

	// Token: 0x060021BB RID: 8635 RVA: 0x000D1158 File Offset: 0x000CF358
	public override void ServerInit()
	{
		this.GetRB().isKinematic = true;
		this.buoyancy.buoyancyScale = 0f;
		this.buoyancy.enabled = false;
		base.ServerInit();
		if (this.skinOverride != 0U)
		{
			this.skinID = (ulong)this.skinOverride;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x060021BC RID: 8636 RVA: 0x000D11B0 File Offset: 0x000CF3B0
	public override void OnAttacked(global::HitInfo info)
	{
		if (base.isServer && info.Weapon != null)
		{
			global::BaseMelee component = info.Weapon.GetComponent<global::BaseMelee>();
			if (component && component.canUntieCrates && this.IsTiedDown())
			{
				base.health -= 1f;
				info.DidGather = true;
				if (base.health <= 0f)
				{
					base.health = this.MaxHealth();
					this.Release(info.InitiatorPlayer);
				}
			}
		}
		base.OnAttacked(info);
	}

	// Token: 0x060021BD RID: 8637 RVA: 0x000D123C File Offset: 0x000CF43C
	public void Release(global::BasePlayer ply)
	{
		if (Interface.CallHook("OnFreeableContainerRelease", this, ply) != null)
		{
			return;
		}
		this.GetRB().isKinematic = false;
		this.buoyancy.enabled = true;
		this.buoyancy.buoyancyScale = 1f;
		base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
		base.ToggleNetworkPositionTick(true);
		if (this.freedEffect.isValid)
		{
			global::Effect.server.Run(this.freedEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		if (ply != null && !ply.IsNpc && ply.IsConnected && this.net != null)
		{
			ply.ProcessMissionEvent(global::BaseMission.MissionEventType.FREE_CRATE, this.net.ID, 1f);
			Facepunch.Rust.Analytics.Azure.OnFreeUnderwaterCrate(ply, this);
		}
		Interface.CallHook("OnFreeableContainerReleased", this, ply);
	}

	// Token: 0x060021BE RID: 8638 RVA: 0x000D1314 File Offset: 0x000CF514
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_FreeCrate(global::BaseEntity.RPCMessage msg)
	{
		if (!this.IsTiedDown())
		{
			return;
		}
		if (Mathf.Abs(this.startUntieTime + 6f - UnityEngine.Time.realtimeSinceStartup) > ConVar.AntiHack.rpc_timer_forgiveness)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		this.Release(player);
	}

	// Token: 0x060021BF RID: 8639 RVA: 0x000D1358 File Offset: 0x000CF558
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_FreeCrateTimer(global::BaseEntity.RPCMessage msg)
	{
		if (!this.IsTiedDown())
		{
			return;
		}
		this.startUntieTime = UnityEngine.Time.realtimeSinceStartup;
		Interface.CallHook("OnFreeableContainerReleaseStarted", this, msg.player);
	}

	// Token: 0x04001105 RID: 4357
	private const global::BaseEntity.Flags tiedDown = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04001106 RID: 4358
	public global::Buoyancy buoyancy;

	// Token: 0x04001107 RID: 4359
	public global::GameObjectRef freedEffect;

	// Token: 0x04001108 RID: 4360
	private Rigidbody rb;

	// Token: 0x04001109 RID: 4361
	private const float untieTime = 6f;

	// Token: 0x0400110A RID: 4362
	public uint skinOverride;

	// Token: 0x0400110B RID: 4363
	private float startUntieTime;
}
