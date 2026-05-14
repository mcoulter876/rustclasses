using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002B5 RID: 693
public class SleepingBagCamper : global::SleepingBag
{
	// Token: 0x06002D57 RID: 11607 RVA: 0x0011FCFC File Offset: 0x0011DEFC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SleepingBagCamper.OnRpcMessage", 0))
		{
			if (rpc == 2177887503U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerClearBed ");
				}
				using (TimeWarning.New("ServerClearBed", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2177887503U, "ServerClearBed", this, player, 3f, false))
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
							this.ServerClearBed(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ServerClearBed", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002D58 RID: 11608 RVA: 0x0011FEB0 File Offset: 0x0011E0B0
	public override void ServerInit()
	{
		base.ServerInit();
		base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
	}

	// Token: 0x06002D59 RID: 11609 RVA: 0x0011FEC8 File Offset: 0x0011E0C8
	protected override void PostPlayerSpawn(global::BasePlayer p)
	{
		base.PostPlayerSpawn(p);
		global::BaseVehicleSeat baseVehicleSeat = this.AssociatedSeat.Get(base.isServer);
		if (baseVehicleSeat != null)
		{
			if (p.IsConnected)
			{
				p.EndSleeping();
			}
			baseVehicleSeat.MountPlayer(p);
		}
	}

	// Token: 0x06002D5A RID: 11610 RVA: 0x0011FF0C File Offset: 0x0011E10C
	public void SetSeat(global::BaseVehicleSeat seat, bool sendNetworkUpdate = false)
	{
		this.AssociatedSeat.Set(seat);
		if (sendNetworkUpdate)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002D5B RID: 11611 RVA: 0x0011FF24 File Offset: 0x0011E124
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk)
		{
			info.msg.sleepingBagCamper = Facepunch.Pool.Get<ProtoBuf.SleepingBagCamper>();
			info.msg.sleepingBagCamper.seatID = this.AssociatedSeat.uid;
		}
	}

	// Token: 0x06002D5C RID: 11612 RVA: 0x0011FF60 File Offset: 0x0011E160
	public override RespawnInformation.SpawnOptions.RespawnState GetRespawnState(ulong userID)
	{
		RespawnInformation.SpawnOptions.RespawnState respawnState = base.GetRespawnState(userID);
		if (respawnState != RespawnInformation.SpawnOptions.RespawnState.OK)
		{
			return respawnState;
		}
		if (this.AssociatedSeat.IsValid(base.isServer))
		{
			global::BasePlayer mounted = this.AssociatedSeat.Get(base.isServer).GetMounted();
			if (mounted != null && mounted.userID != userID)
			{
				return RespawnInformation.SpawnOptions.RespawnState.Occupied;
			}
		}
		return RespawnInformation.SpawnOptions.RespawnState.OK;
	}

	// Token: 0x06002D5D RID: 11613 RVA: 0x0011FFC0 File Offset: 0x0011E1C0
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void ServerClearBed(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || !this.AssociatedSeat.IsValid(base.isServer) || this.AssociatedSeat.Get(base.isServer).GetMounted() != player)
		{
			return;
		}
		ulong deployerUserID = this.deployerUserID;
		global::SleepingBag.RemoveBagForPlayer(this, this.deployerUserID);
		this.deployerUserID = 0UL;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(deployerUserID);
		if (basePlayer != null && !basePlayer.IsDestroyed)
		{
			basePlayer.SendRespawnOptions();
		}
	}

	// Token: 0x04001945 RID: 6469
	public global::EntityRef<global::BaseVehicleSeat> AssociatedSeat;
}
