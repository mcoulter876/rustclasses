using System;
using ConVar;
using Network;
using Oxide.Core;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000292 RID: 658
public class RFBroadcaster : global::IOEntity, global::IRFObject
{
	// Token: 0x06002AD3 RID: 10963 RVA: 0x0010F674 File Offset: 0x0010D874
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("RFBroadcaster.OnRpcMessage", 0))
		{
			if (rpc == 1052196345U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_RequestOpenPanel ");
				}
				using (TimeWarning.New("SERVER_RequestOpenPanel", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1052196345U, "SERVER_RequestOpenPanel", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1052196345U, "SERVER_RequestOpenPanel", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1052196345U, "SERVER_RequestOpenPanel", this, player, 3f, false))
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
							this.SERVER_RequestOpenPanel(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_RequestOpenPanel", true);
					}
				}
				return true;
			}
			if (rpc == 2778616053U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerSetFrequency ");
				}
				using (TimeWarning.New("ServerSetFrequency", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2778616053U, "ServerSetFrequency", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2778616053U, "ServerSetFrequency", this, player, 3f))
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
							this.ServerSetFrequency(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in ServerSetFrequency", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002AD4 RID: 10964 RVA: 0x0010F9E8 File Offset: 0x0010DBE8
	public int GetFrequency()
	{
		return this.frequency;
	}

	// Token: 0x06002AD5 RID: 10965 RVA: 0x0010F9F0 File Offset: 0x0010DBF0
	public override bool WantsPower(int inputIndex)
	{
		return true;
	}

	// Token: 0x06002AD6 RID: 10966 RVA: 0x0010F9F4 File Offset: 0x0010DBF4
	public Vector3 GetPosition()
	{
		return base.transform.position;
	}

	// Token: 0x06002AD7 RID: 10967 RVA: 0x0010FA04 File Offset: 0x0010DC04
	public float GetMaxRange()
	{
		return float.PositiveInfinity;
	}

	// Token: 0x06002AD8 RID: 10968 RVA: 0x0010FA0C File Offset: 0x0010DC0C
	public void RFSignalUpdate(bool on)
	{
	}

	// Token: 0x06002AD9 RID: 10969 RVA: 0x0010FA10 File Offset: 0x0010DC10
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void ServerSetFrequency(global::BaseEntity.RPCMessage msg)
	{
		if (!this.CanChangeFrequency(msg.player))
		{
			return;
		}
		if (UnityEngine.Time.time < this.nextChangeTime)
		{
			return;
		}
		this.nextChangeTime = UnityEngine.Time.time + 2f;
		int num = msg.read.Int32();
		num = global::RFManager.ClampFrequency(num);
		if (global::RFManager.IsReserved(num))
		{
			global::RFManager.ReserveErrorPrint(msg.player);
			return;
		}
		global::RFManager.ChangeFrequency(this.frequency, num, this, false, this.IsPowered());
		if (Interface.CallHook("OnRfFrequencyChange", this, num, msg.player) != null)
		{
			return;
		}
		this.frequency = num;
		this.MarkDirty();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		base.Hurt(this.MaxHealth() * 0.01f, Rust.DamageType.Decay, this, true);
		Interface.CallHook("OnRfFrequencyChanged", this, num, msg.player);
	}

	// Token: 0x06002ADA RID: 10970 RVA: 0x0010FAE4 File Offset: 0x0010DCE4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.ioEntity.genericInt1 = this.frequency;
		}
	}

	// Token: 0x06002ADB RID: 10971 RVA: 0x0010FB0C File Offset: 0x0010DD0C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.frequency = info.msg.ioEntity.genericInt1;
		}
	}

	// Token: 0x06002ADC RID: 10972 RVA: 0x0010FB38 File Offset: 0x0010DD38
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		base.UpdateFromInput(inputAmount, inputSlot);
		if (inputAmount > 0)
		{
			global::RFManager.AddBroadcaster(this.frequency, this);
			base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, false);
			base.SendNetworkUpdate_Flags();
			return;
		}
		this.StopBroadcasting();
	}

	// Token: 0x06002ADD RID: 10973 RVA: 0x0010FB70 File Offset: 0x0010DD70
	public void StopBroadcasting()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, false);
		base.SendNetworkUpdate_Flags();
		global::RFManager.RemoveBroadcaster(this.frequency, this);
	}

	// Token: 0x06002ADE RID: 10974 RVA: 0x0010FB94 File Offset: 0x0010DD94
	internal override void DoServerDestroy()
	{
		global::RFManager.RemoveBroadcaster(this.frequency, this);
		base.DoServerDestroy();
	}

	// Token: 0x06002ADF RID: 10975 RVA: 0x0010FBA8 File Offset: 0x0010DDA8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void SERVER_RequestOpenPanel(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (this.CanChangeFrequency(player))
		{
			base.ClientRPC(global::RpcTarget.Player("CLIENT_OpenPanel", player), this.frequency);
		}
	}

	// Token: 0x06002AE0 RID: 10976 RVA: 0x0010FBE8 File Offset: 0x0010DDE8
	private bool CanChangeFrequency(global::BasePlayer player)
	{
		return this.playerUsable && player != null && player.CanBuild();
	}

	// Token: 0x0400175D RID: 5981
	public int frequency;

	// Token: 0x0400175E RID: 5982
	public global::GameObjectRef frequencyPanelPrefab;

	// Token: 0x0400175F RID: 5983
	public const global::BaseEntity.Flags Flag_Broadcasting = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04001760 RID: 5984
	public bool playerUsable = true;

	// Token: 0x04001761 RID: 5985
	private float nextChangeTime;
}
