using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002C9 RID: 713
public class SprayCanSpray : global::DecayEntity, global::ISplashable
{
	// Token: 0x06002E45 RID: 11845 RVA: 0x00126CCC File Offset: 0x00124ECC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SprayCanSpray.OnRpcMessage", 0))
		{
			if (rpc == 2774110739U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_RequestWaterClear ");
				}
				using (TimeWarning.New("Server_RequestWaterClear", 0))
				{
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
							this.Server_RequestWaterClear(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_RequestWaterClear", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002E46 RID: 11846 RVA: 0x00126E00 File Offset: 0x00125000
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.spray == null)
		{
			info.msg.spray = Facepunch.Pool.Get<Spray>();
		}
		info.msg.spray.sprayedBy = this.sprayedByPlayer;
		info.msg.spray.timestamp = this.sprayTimestamp.ToBinary();
	}

	// Token: 0x06002E47 RID: 11847 RVA: 0x00126E64 File Offset: 0x00125064
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.spray != null)
		{
			this.sprayedByPlayer = info.msg.spray.sprayedBy;
			this.sprayTimestamp = DateTime.FromBinary(info.msg.spray.timestamp);
		}
	}

	// Token: 0x06002E48 RID: 11848 RVA: 0x00126EB8 File Offset: 0x001250B8
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.sprayTimestamp = DateTime.Now;
		this.sprayedByPlayer = deployedBy.userID;
		if (ConVar.Global.MaxSpraysPerPlayer > 0 && this.sprayedByPlayer != 0UL)
		{
			int num = -1;
			DateTime now = DateTime.Now;
			int num2 = 0;
			for (int i = 0; i < global::SprayCanSpray.AllSprays.Count; i++)
			{
				if (global::SprayCanSpray.AllSprays[i].sprayedByPlayer == this.sprayedByPlayer)
				{
					num2++;
					if (num == -1 || global::SprayCanSpray.AllSprays[i].sprayTimestamp < now)
					{
						num = i;
						now = global::SprayCanSpray.AllSprays[i].sprayTimestamp;
					}
				}
			}
			if (num2 >= ConVar.Global.MaxSpraysPerPlayer && num != -1)
			{
				global::SprayCanSpray.AllSprays[num].Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		if (deployedBy == null || !deployedBy.IsBuildingAuthed())
		{
			base.Invoke(new Action(this.ApplyOutOfAuthConditionPenalty), 1f);
		}
	}

	// Token: 0x06002E49 RID: 11849 RVA: 0x00126FB0 File Offset: 0x001251B0
	public void ApplyOutOfAuthConditionPenalty()
	{
		if (!base.IsFullySpawned())
		{
			base.Invoke(new Action(this.ApplyOutOfAuthConditionPenalty), 1f);
			return;
		}
		float amount = this.MaxHealth() * (1f - ConVar.Global.SprayOutOfAuthMultiplier);
		base.Hurt(amount, Rust.DamageType.Decay, null, true);
	}

	// Token: 0x06002E4A RID: 11850 RVA: 0x00126FFC File Offset: 0x001251FC
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRandomized(new Action(this.RainCheck), 60f, 180f, 30f);
		if (!global::SprayCanSpray.AllSprays.Contains(this))
		{
			global::SprayCanSpray.AllSprays.Add(this);
		}
		global::SplashableStaticGrid.RegisterSplashable(this);
	}

	// Token: 0x06002E4B RID: 11851 RVA: 0x00127050 File Offset: 0x00125250
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (global::SprayCanSpray.AllSprays.Contains(this))
		{
			global::SprayCanSpray.AllSprays.Remove(this);
		}
		global::SplashableStaticGrid.DeregisterSplashable(this);
	}

	// Token: 0x06002E4C RID: 11852 RVA: 0x00127078 File Offset: 0x00125278
	public void RainCheck()
	{
		if (global::Climate.GetRain(base.transform.position) > 0f && this.IsOutside())
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06002E4D RID: 11853 RVA: 0x001270A0 File Offset: 0x001252A0
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return amount > this.splashThreshold;
	}

	// Token: 0x06002E4E RID: 11854 RVA: 0x001270AC File Offset: 0x001252AC
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		if (!base.IsDestroyed)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		return 1;
	}

	// Token: 0x06002E4F RID: 11855 RVA: 0x001270C0 File Offset: 0x001252C0
	[global::BaseEntity.RPC_Server]
	private void Server_RequestWaterClear(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (!this.Menu_WaterClear_ShowIf(player))
		{
			return;
		}
		if (Interface.CallHook("OnSprayRemove", this, player) != null)
		{
			return;
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x17000342 RID: 834
	// (get) Token: 0x06002E50 RID: 11856 RVA: 0x00127100 File Offset: 0x00125300
	public override bool BypassInsideDecayMultiplier
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002E51 RID: 11857 RVA: 0x00127104 File Offset: 0x00125304
	public bool Menu_WaterClear_ShowIf(global::BasePlayer player)
	{
		if (player.GetHeldEntity() != null)
		{
			global::BaseLiquidVessel baseLiquidVessel = player.GetHeldEntity() as global::BaseLiquidVessel;
			if (baseLiquidVessel != null)
			{
				return baseLiquidVessel.AmountHeld() > 0;
			}
		}
		return false;
	}

	// Token: 0x04001A20 RID: 6688
	private DateTime sprayTimestamp;

	// Token: 0x04001A21 RID: 6689
	[NonSerialized]
	public ulong sprayedByPlayer;

	// Token: 0x04001A22 RID: 6690
	public static ListHashSet<global::SprayCanSpray> AllSprays = new ListHashSet<global::SprayCanSpray>();

	// Token: 0x04001A23 RID: 6691
	[NonSerialized]
	public int splashThreshold;
}
