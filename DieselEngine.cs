using System;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001CB RID: 459
public class DieselEngine : global::StorageContainer
{
	// Token: 0x06001FBF RID: 8127 RVA: 0x000C4AF0 File Offset: 0x000C2CF0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DieselEngine.OnRpcMessage", 0))
		{
			if (rpc == 578721460U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - EngineSwitch ");
				}
				using (TimeWarning.New("EngineSwitch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(578721460U, "EngineSwitch", this, player, 6f))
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
							this.EngineSwitch(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in EngineSwitch", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001FC0 RID: 8128 RVA: 0x000C4CA4 File Offset: 0x000C2EA4
	public void FixedUpdate()
	{
		if (base.isClient)
		{
			return;
		}
		if (base.IsOn())
		{
			if (this.cachedFuelTime <= UnityEngine.Time.fixedDeltaTime && this.ConsumeFuelItem(1))
			{
				this.cachedFuelTime += this.runningTimePerFuelUnit;
			}
			this.cachedFuelTime -= UnityEngine.Time.fixedDeltaTime;
			if (this.cachedFuelTime <= 0f)
			{
				this.cachedFuelTime = 0f;
				this.EngineOff();
			}
		}
	}

	// Token: 0x06001FC1 RID: 8129 RVA: 0x000C4D1C File Offset: 0x000C2F1C
	[global::BaseEntity.RPC_Server.IsVisible(6f)]
	[global::BaseEntity.RPC_Server]
	public void EngineSwitch(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnDieselEngineToggle", this, msg.player) != null)
		{
			return;
		}
		if (msg.read.Bit())
		{
			if (this.GetFuelAmount() > 0)
			{
				this.EngineOn();
				this.startedByPlayer = msg.player;
				if (GameInfo.HasAchievements && msg.player != null)
				{
					msg.player.stats.Add("excavator_activated", 1, global::Stats.All);
					msg.player.stats.Save(true);
					return;
				}
			}
		}
		else
		{
			this.EngineOff();
		}
	}

	// Token: 0x06001FC2 RID: 8130 RVA: 0x000C4DAC File Offset: 0x000C2FAC
	public void TimedShutdown()
	{
		this.EngineOff();
	}

	// Token: 0x06001FC3 RID: 8131 RVA: 0x000C4DB4 File Offset: 0x000C2FB4
	public bool ConsumeFuelItem(int amount = 1)
	{
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null || slot.amount < amount)
		{
			return false;
		}
		slot.UseItem(amount);
		Facepunch.Rust.Analytics.Azure.OnExcavatorConsumeFuel(slot, amount, this);
		if (this.startedByPlayer != null && this.startedByPlayer.serverClan != null)
		{
			this.startedByPlayer.AddClanScore(ClanScoreEventType.RanExcavator, amount, null, null, null, null);
		}
		this.UpdateHasFuelFlag();
		return true;
	}

	// Token: 0x06001FC4 RID: 8132 RVA: 0x000C4E20 File Offset: 0x000C3020
	public int GetFuelAmount()
	{
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null || slot.amount < 1)
		{
			return 0;
		}
		return slot.amount;
	}

	// Token: 0x06001FC5 RID: 8133 RVA: 0x000C4E50 File Offset: 0x000C3050
	public void UpdateHasFuelFlag()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, this.GetFuelAmount() > 0, false, true);
	}

	// Token: 0x06001FC6 RID: 8134 RVA: 0x000C4E68 File Offset: 0x000C3068
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		base.PlayerStoppedLooting(player);
		this.UpdateHasFuelFlag();
	}

	// Token: 0x06001FC7 RID: 8135 RVA: 0x000C4E78 File Offset: 0x000C3078
	public void EngineOff()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		base.BroadcastEntityMessage("DieselEngineOff", 20f, 1218652417);
		Interface.CallHook("OnDieselEngineToggled", this);
	}

	// Token: 0x06001FC8 RID: 8136 RVA: 0x000C4EA8 File Offset: 0x000C30A8
	public void EngineOn()
	{
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.BroadcastEntityMessage("DieselEngineOn", 20f, 1218652417);
		Interface.CallHook("OnDieselEngineToggled", this);
	}

	// Token: 0x06001FC9 RID: 8137 RVA: 0x000C4ED8 File Offset: 0x000C30D8
	public void RescheduleEngineShutdown()
	{
		float time = 120f;
		base.Invoke(new Action(this.TimedShutdown), time);
	}

	// Token: 0x06001FCA RID: 8138 RVA: 0x000C4F00 File Offset: 0x000C3100
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (base.IsOn())
		{
			base.BroadcastEntityMessage("DieselEngineOn", 20f, 1218652417);
			return;
		}
		base.BroadcastEntityMessage("DieselEngineOff", 20f, 1218652417);
	}

	// Token: 0x06001FCB RID: 8139 RVA: 0x000C4F3C File Offset: 0x000C313C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.dieselEngine = Facepunch.Pool.Get<ProtoBuf.DieselEngine>();
		info.msg.dieselEngine.fuelTime = this.cachedFuelTime;
		if (info.forDisk)
		{
			info.msg.dieselEngine.startedByPlayer = ((this.startedByPlayer != null) ? this.startedByPlayer.userID : 0UL);
		}
	}

	// Token: 0x06001FCC RID: 8140 RVA: 0x000C4FB8 File Offset: 0x000C31B8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.cachedFuelTime = info.msg.ioEntity.genericFloat1;
			return;
		}
		if (info.msg.dieselEngine != null)
		{
			this.cachedFuelTime = info.msg.dieselEngine.fuelTime;
			if (base.isServer)
			{
				this.startedByPlayer = global::BasePlayer.FindAwakeOrSleepingByID(info.msg.dieselEngine.startedByPlayer);
			}
		}
	}

	// Token: 0x06001FCD RID: 8141 RVA: 0x000C5038 File Offset: 0x000C3238
	public bool HasFuel()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved3);
	}

	// Token: 0x04000F7C RID: 3964
	public global::GameObjectRef rumbleEffect;

	// Token: 0x04000F7D RID: 3965
	public Transform rumbleOrigin;

	// Token: 0x04000F7E RID: 3966
	public const global::BaseEntity.Flags Flag_HasFuel = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04000F7F RID: 3967
	public float runningTimePerFuelUnit = 120f;

	// Token: 0x04000F80 RID: 3968
	public float cachedFuelTime;

	// Token: 0x04000F81 RID: 3969
	private const float rumbleMaxDistSq = 100f;

	// Token: 0x04000F82 RID: 3970
	private const string EXCAVATOR_ACTIVATED_STAT = "excavator_activated";

	// Token: 0x04000F83 RID: 3971
	private global::BasePlayer startedByPlayer;
}
