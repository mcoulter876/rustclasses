using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001DA RID: 474
public class ElectricalBranch : global::IOEntity
{
	// Token: 0x060020CA RID: 8394 RVA: 0x000CB428 File Offset: 0x000C9628
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ElectricalBranch.OnRpcMessage", 0))
		{
			if (rpc == 4207410429U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_SetBranchOffPower ");
				}
				using (TimeWarning.New("RPC_SetBranchOffPower", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4207410429U, "RPC_SetBranchOffPower", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4207410429U, "RPC_SetBranchOffPower", this, player, 3f))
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
							this.RPC_SetBranchOffPower(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_SetBranchOffPower", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060020CB RID: 8395 RVA: 0x000CB5F8 File Offset: 0x000C97F8
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x060020CC RID: 8396 RVA: 0x000CB5FC File Offset: 0x000C97FC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_SetBranchOffPower(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || !player.CanBuild())
		{
			return;
		}
		int branchOffPower = msg.read.Int32();
		this.SetBranchOffPower(branchOffPower);
	}

	// Token: 0x060020CD RID: 8397 RVA: 0x000CB638 File Offset: 0x000C9838
	public void SetBranchOffPower(int power)
	{
		power = Mathf.Clamp(power, 1, 10000000);
		this.branchAmount = power;
		base.MarkDirtyForceUpdateOutputs();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060020CE RID: 8398 RVA: 0x000CB65C File Offset: 0x000C985C
	public override bool AllowDrainFrom(int outputSlot)
	{
		return true;
	}

	// Token: 0x060020CF RID: 8399 RVA: 0x000CB660 File Offset: 0x000C9860
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (outputSlot == 0)
		{
			return Mathf.Clamp(this.GetCurrentEnergy() - this.branchAmount, 0, this.GetCurrentEnergy());
		}
		if (outputSlot == 1)
		{
			return Mathf.Min(this.GetCurrentEnergy(), this.branchAmount);
		}
		return 0;
	}

	// Token: 0x060020D0 RID: 8400 RVA: 0x000CB698 File Offset: 0x000C9898
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity.genericInt1 = this.branchAmount;
	}

	// Token: 0x060020D1 RID: 8401 RVA: 0x000CB6B8 File Offset: 0x000C98B8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.branchAmount = info.msg.ioEntity.genericInt1;
		}
	}

	// Token: 0x04001054 RID: 4180
	public int branchAmount = 2;

	// Token: 0x04001055 RID: 4181
	public global::GameObjectRef branchPanelPrefab;
}
