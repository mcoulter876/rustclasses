using System;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000293 RID: 659
public class RFReceiver : global::IOEntity, global::IRFObject
{
	// Token: 0x06002AE2 RID: 10978 RVA: 0x0010FC14 File Offset: 0x0010DE14
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("RFReceiver.OnRpcMessage", 0))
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

	// Token: 0x06002AE3 RID: 10979 RVA: 0x0010FF68 File Offset: 0x0010E168
	public int GetFrequency()
	{
		return this.frequency;
	}

	// Token: 0x06002AE4 RID: 10980 RVA: 0x0010FF70 File Offset: 0x0010E170
	public override bool WantsPower(int inputIndex)
	{
		return base.IsOn();
	}

	// Token: 0x06002AE5 RID: 10981 RVA: 0x0010FF78 File Offset: 0x0010E178
	public override void ResetIOState()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06002AE6 RID: 10982 RVA: 0x0010FF84 File Offset: 0x0010E184
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!base.IsOn())
		{
			return 0;
		}
		return this.GetCurrentEnergy();
	}

	// Token: 0x06002AE7 RID: 10983 RVA: 0x0010FF98 File Offset: 0x0010E198
	public Vector3 GetPosition()
	{
		return base.transform.position;
	}

	// Token: 0x06002AE8 RID: 10984 RVA: 0x0010FFA8 File Offset: 0x0010E1A8
	public float GetMaxRange()
	{
		return 100000f;
	}

	// Token: 0x06002AE9 RID: 10985 RVA: 0x0010FFB0 File Offset: 0x0010E1B0
	internal override void DoServerDestroy()
	{
		global::RFManager.RemoveListener(this.frequency, this);
		base.DoServerDestroy();
	}

	// Token: 0x06002AEA RID: 10986 RVA: 0x0010FFC4 File Offset: 0x0010E1C4
	public void RFSignalUpdate(bool on)
	{
		if (base.IsDestroyed)
		{
			return;
		}
		if (base.IsOn() == on)
		{
			return;
		}
		if (!this.IsPowered() && on)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, on, false, false);
		base.SendNetworkUpdate_Flags();
		this.MarkDirty();
	}

	// Token: 0x06002AEB RID: 10987 RVA: 0x00110000 File Offset: 0x0010E200
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		base.UpdateFromInput(inputAmount, inputSlot);
		if (inputAmount > 0 && !base.IsOn())
		{
			global::RFManager.AddListener(this.frequency, this);
			return;
		}
		if (inputAmount == 0)
		{
			global::RFManager.RemoveListener(this.frequency, this);
			base.SetFlag(global::BaseEntity.Flags.On, false, false, false);
			base.SendNetworkUpdate_Flags();
		}
	}

	// Token: 0x06002AEC RID: 10988 RVA: 0x00110050 File Offset: 0x0010E250
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void ServerSetFrequency(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null || !msg.player.CanBuild())
		{
			return;
		}
		int num = msg.read.Int32();
		if (Interface.CallHook("OnRfFrequencyChange", this, num, msg.player) != null)
		{
			return;
		}
		num = global::RFManager.ClampFrequency(num);
		global::RFManager.ChangeFrequency(this.frequency, num, this, true, true);
		this.frequency = num;
		this.MarkDirty();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		Interface.CallHook("OnRfFrequencyChanged", this, num, msg.player);
	}

	// Token: 0x06002AED RID: 10989 RVA: 0x001100E4 File Offset: 0x0010E2E4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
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

	// Token: 0x06002AEE RID: 10990 RVA: 0x00110124 File Offset: 0x0010E324
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.ioEntity.genericInt1 = this.frequency;
		}
	}

	// Token: 0x06002AEF RID: 10991 RVA: 0x0011014C File Offset: 0x0010E34C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.frequency = info.msg.ioEntity.genericInt1;
			if (info.fromDisk && base.isServer)
			{
				this.RFSignalUpdate(false);
			}
		}
	}

	// Token: 0x06002AF0 RID: 10992 RVA: 0x0011019C File Offset: 0x0010E39C
	private bool CanChangeFrequency(global::BasePlayer player)
	{
		return player != null && player.CanBuild();
	}

	// Token: 0x04001762 RID: 5986
	public int frequency;

	// Token: 0x04001763 RID: 5987
	public global::GameObjectRef frequencyPanelPrefab;
}
