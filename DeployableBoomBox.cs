using System;
using ConVar;
using Network;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001C6 RID: 454
public class DeployableBoomBox : global::ContainerIOEntity, global::ICassettePlayer, global::IAudioConnectionSource
{
	// Token: 0x06001F7D RID: 8061 RVA: 0x000C31F4 File Offset: 0x000C13F4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DeployableBoomBox.OnRpcMessage", 0))
		{
			if (rpc == 1918716764U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_UpdateRadioIP ");
				}
				using (TimeWarning.New("Server_UpdateRadioIP", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1918716764U, "Server_UpdateRadioIP", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1918716764U, "Server_UpdateRadioIP", this, player, 3f))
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
							this.Server_UpdateRadioIP(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_UpdateRadioIP", true);
					}
				}
				return true;
			}
			if (rpc == 1785864031U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerTogglePlay ");
				}
				using (TimeWarning.New("ServerTogglePlay", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1785864031U, "ServerTogglePlay", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1785864031U, "ServerTogglePlay", this, player, 3f))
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
							this.ServerTogglePlay(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in ServerTogglePlay", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x06001F7E RID: 8062 RVA: 0x000C3548 File Offset: 0x000C1748
	public global::BaseEntity ToBaseEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x06001F7F RID: 8063 RVA: 0x000C354C File Offset: 0x000C174C
	public global::IOEntity ToEntity()
	{
		return this;
	}

	// Token: 0x06001F80 RID: 8064 RVA: 0x000C3550 File Offset: 0x000C1750
	public override int ConsumptionAmount()
	{
		return 10;
	}

	// Token: 0x06001F81 RID: 8065 RVA: 0x000C3554 File Offset: 0x000C1754
	public override int DesiredPower(int inputIndex = 0)
	{
		if (!base.IsOn() || inputIndex != 0)
		{
			return 0;
		}
		return this.PowerUsageWhilePlaying;
	}

	// Token: 0x06001F82 RID: 8066 RVA: 0x000C356C File Offset: 0x000C176C
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		if (inputSlot == 0)
		{
			base.UpdateHasPower(inputAmount, inputSlot);
			if (!this.IsPowered() && base.IsOn())
			{
				this.BoxController.ServerTogglePlay(false);
			}
			return;
		}
		if (this.IsPowered() && !base.IsConnectedToAnySlot(this, inputSlot, global::IOEntity.backtracking, false))
		{
			this.BoxController.ServerTogglePlay(inputAmount > 0);
		}
	}

	// Token: 0x06001F83 RID: 8067 RVA: 0x000C35C8 File Offset: 0x000C17C8
	public override void ServerInit()
	{
		base.ServerInit();
		base.inventory.canAcceptItem = new Func<global::Item, int, bool>(this.ItemFilter);
		this.BoxController.HurtCallback = new Action<float>(this.HurtCallback);
		if (this.IsStatic)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
			global::DeployableBoomBox.ServerStaticInstances.Add(this);
		}
	}

	// Token: 0x06001F84 RID: 8068 RVA: 0x000C362C File Offset: 0x000C182C
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::DeployableBoomBox.ServerStaticInstances.Remove(this);
	}

	// Token: 0x06001F85 RID: 8069 RVA: 0x000C3640 File Offset: 0x000C1840
	public bool ItemFilter(global::Item item, int count)
	{
		global::ItemDefinition[] validCassettes = this.BoxController.ValidCassettes;
		for (int i = 0; i < validCassettes.Length; i++)
		{
			if (validCassettes[i] == item.info)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001F86 RID: 8070 RVA: 0x000C367C File Offset: 0x000C187C
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!base.IsOn())
		{
			return 0;
		}
		return base.GetPassthroughAmount(outputSlot);
	}

	// Token: 0x06001F87 RID: 8071 RVA: 0x000C3690 File Offset: 0x000C1890
	public override int CalculateCurrentEnergy(int inputAmount, int inputSlot)
	{
		if (inputSlot != 0)
		{
			return this.currentEnergy;
		}
		return base.CalculateCurrentEnergy(inputAmount, inputSlot);
	}

	// Token: 0x06001F88 RID: 8072 RVA: 0x000C36A4 File Offset: 0x000C18A4
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void ServerTogglePlay(global::BaseEntity.RPCMessage msg)
	{
		this.BoxController.ServerTogglePlay(msg, false);
	}

	// Token: 0x06001F89 RID: 8073 RVA: 0x000C36B4 File Offset: 0x000C18B4
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void Server_UpdateRadioIP(global::BaseEntity.RPCMessage msg)
	{
		this.BoxController.Server_UpdateRadioIP(msg);
	}

	// Token: 0x06001F8A RID: 8074 RVA: 0x000C36C4 File Offset: 0x000C18C4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		this.BoxController.Save(info);
	}

	// Token: 0x06001F8B RID: 8075 RVA: 0x000C36DC File Offset: 0x000C18DC
	public bool ClearRadioByUserId(ulong id)
	{
		return this.BoxController.ClearRadioByUserId(id);
	}

	// Token: 0x06001F8C RID: 8076 RVA: 0x000C36EC File Offset: 0x000C18EC
	public void OnCassetteInserted(global::Cassette c)
	{
		this.BoxController.OnCassetteInserted(c);
	}

	// Token: 0x06001F8D RID: 8077 RVA: 0x000C36FC File Offset: 0x000C18FC
	public void OnCassetteRemoved(global::Cassette c)
	{
		this.BoxController.OnCassetteRemoved(c);
	}

	// Token: 0x06001F8E RID: 8078 RVA: 0x000C370C File Offset: 0x000C190C
	public void HurtCallback(float amount)
	{
		base.Hurt(amount, Rust.DamageType.Decay, null, true);
	}

	// Token: 0x06001F8F RID: 8079 RVA: 0x000C371C File Offset: 0x000C191C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		this.BoxController.Load(info);
		base.Load(info);
		if (base.isServer && this.IsStatic)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
		}
	}

	// Token: 0x04000F68 RID: 3944
	public global::BoomBox BoxController;

	// Token: 0x04000F69 RID: 3945
	public int PowerUsageWhilePlaying = 10;

	// Token: 0x04000F6A RID: 3946
	public const int MaxBacktrackHopsClient = 30;

	// Token: 0x04000F6B RID: 3947
	public bool IsStatic;

	// Token: 0x04000F6C RID: 3948
	public static ListHashSet<global::DeployableBoomBox> ServerStaticInstances = new ListHashSet<global::DeployableBoomBox>();
}
