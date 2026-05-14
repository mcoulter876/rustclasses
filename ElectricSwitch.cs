using System;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001DB RID: 475
public class ElectricSwitch : global::IOEntity
{
	// Token: 0x060020D3 RID: 8403 RVA: 0x000CB6F4 File Offset: 0x000C98F4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ElectricSwitch.OnRpcMessage", 0))
		{
			if (rpc == 3043863856U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Switch ");
				}
				using (TimeWarning.New("RPC_Switch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3043863856U, "RPC_Switch", this, player, 3f))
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
							this.RPC_Switch(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Switch", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060020D4 RID: 8404 RVA: 0x000CB8A8 File Offset: 0x000C9AA8
	public override bool WantsPower(int inputIndex)
	{
		return inputIndex == 0 && base.IsOn();
	}

	// Token: 0x060020D5 RID: 8405 RVA: 0x000CB8B8 File Offset: 0x000C9AB8
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x060020D6 RID: 8406 RVA: 0x000CB8BC File Offset: 0x000C9ABC
	public override void ResetIOState()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x060020D7 RID: 8407 RVA: 0x000CB8C8 File Offset: 0x000C9AC8
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!base.IsOn())
		{
			return 0;
		}
		return this.GetCurrentEnergy();
	}

	// Token: 0x060020D8 RID: 8408 RVA: 0x000CB8DC File Offset: 0x000C9ADC
	public override int CalculateCurrentEnergy(int inputAmount, int inputSlot)
	{
		if (inputSlot != 0)
		{
			return this.currentEnergy;
		}
		return base.CalculateCurrentEnergy(inputAmount, inputSlot);
	}

	// Token: 0x060020D9 RID: 8409 RVA: 0x000CB8F0 File Offset: 0x000C9AF0
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		if (inputSlot == 1 && inputAmount > 0)
		{
			this.SetSwitch(true);
		}
		if (inputSlot == 2 && inputAmount > 0)
		{
			this.SetSwitch(false);
		}
		if (inputSlot == 0)
		{
			base.UpdateHasPower(inputAmount, inputSlot);
		}
	}

	// Token: 0x060020DA RID: 8410 RVA: 0x000CB91C File Offset: 0x000C9B1C
	public override void ServerInit()
	{
		base.ServerInit();
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x060020DB RID: 8411 RVA: 0x000CB934 File Offset: 0x000C9B34
	public virtual void SetSwitch(bool state)
	{
		if (state == base.IsOn())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, state, false, true);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.Invoke(new Action(this.UnBusy), 0.5f);
		base.SendNetworkUpdateImmediate();
		this.MarkDirty();
	}

	// Token: 0x060020DC RID: 8412 RVA: 0x000CB988 File Offset: 0x000C9B88
	public void Flip()
	{
		this.SetSwitch(!base.IsOn());
	}

	// Token: 0x060020DD RID: 8413 RVA: 0x000CB99C File Offset: 0x000C9B9C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_Switch(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnSwitchToggle", this, msg.player) != null)
		{
			return;
		}
		bool @switch = msg.read.Bool();
		this.SetSwitch(@switch);
		Interface.CallHook("OnSwitchToggled", this, msg.player);
	}

	// Token: 0x060020DE RID: 8414 RVA: 0x000CB9E4 File Offset: 0x000C9BE4
	private void UnBusy()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x04001056 RID: 4182
	public bool isToggleSwitch;
}
