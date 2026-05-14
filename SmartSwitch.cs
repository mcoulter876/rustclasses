using System;
using ConVar;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002BB RID: 699
public class SmartSwitch : global::AppIOEntity
{
	// Token: 0x06002DAA RID: 11690 RVA: 0x001221B8 File Offset: 0x001203B8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SmartSwitch.OnRpcMessage", 0))
		{
			if (rpc == 2810053005U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ToggleSwitch ");
				}
				using (TimeWarning.New("ToggleSwitch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2810053005U, "ToggleSwitch", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2810053005U, "ToggleSwitch", this, player, 3f))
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
							this.ToggleSwitch(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ToggleSwitch", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002DAB RID: 11691 RVA: 0x00122388 File Offset: 0x00120588
	public override bool WantsPower(int inputIndex)
	{
		return inputIndex == 0 && base.IsOn();
	}

	// Token: 0x06002DAC RID: 11692 RVA: 0x00122398 File Offset: 0x00120598
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x17000334 RID: 820
	// (get) Token: 0x06002DAD RID: 11693 RVA: 0x0012239C File Offset: 0x0012059C
	public override AppEntityType Type
	{
		get
		{
			return AppEntityType.Switch;
		}
	}

	// Token: 0x06002DAE RID: 11694 RVA: 0x001223A0 File Offset: 0x001205A0
	public override void ServerInit()
	{
		base.ServerInit();
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x06002DAF RID: 11695 RVA: 0x001223B8 File Offset: 0x001205B8
	public override void ResetIOState()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06002DB0 RID: 11696 RVA: 0x001223C4 File Offset: 0x001205C4
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!base.IsOn())
		{
			return 0;
		}
		return this.GetCurrentEnergy();
	}

	// Token: 0x06002DB1 RID: 11697 RVA: 0x001223D8 File Offset: 0x001205D8
	public override int CalculateCurrentEnergy(int inputAmount, int inputSlot)
	{
		if (inputSlot != 0)
		{
			return this.currentEnergy;
		}
		return base.CalculateCurrentEnergy(inputAmount, inputSlot);
	}

	// Token: 0x06002DB2 RID: 11698 RVA: 0x001223EC File Offset: 0x001205EC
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

	// Token: 0x06002DB3 RID: 11699 RVA: 0x00122418 File Offset: 0x00120618
	public void SetSwitch(bool wantsOn)
	{
		if (wantsOn == base.IsOn())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, wantsOn, false, true);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.Invoke(new Action(this.Unbusy), 0.5f);
		base.SendNetworkUpdateImmediate();
		this.MarkDirty();
		base.BroadcastValueChange();
	}

	// Token: 0x06002DB4 RID: 11700 RVA: 0x00122470 File Offset: 0x00120670
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void ToggleSwitch(global::BaseEntity.RPCMessage msg)
	{
		if (!global::SmartSwitch.PlayerCanToggle(msg.player))
		{
			return;
		}
		this.SetSwitch(!base.IsOn());
	}

	// Token: 0x17000335 RID: 821
	// (get) Token: 0x06002DB5 RID: 11701 RVA: 0x00122490 File Offset: 0x00120690
	// (set) Token: 0x06002DB6 RID: 11702 RVA: 0x00122498 File Offset: 0x00120698
	public override bool Value
	{
		get
		{
			return base.IsOn();
		}
		set
		{
			this.SetSwitch(value);
		}
	}

	// Token: 0x06002DB7 RID: 11703 RVA: 0x001224A4 File Offset: 0x001206A4
	public void Unbusy()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x06002DB8 RID: 11704 RVA: 0x001224B4 File Offset: 0x001206B4
	private static bool PlayerCanToggle(global::BasePlayer player)
	{
		return player != null && player.CanBuild();
	}

	// Token: 0x0400198C RID: 6540
	[Header("Smart Switch")]
	public Animator ReceiverAnimator;
}
