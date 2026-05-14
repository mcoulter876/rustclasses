using System;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001ED RID: 493
public class FuelGenerator : global::ContainerIOEntity
{
	// Token: 0x060021C1 RID: 8641 RVA: 0x000D1388 File Offset: 0x000CF588
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("FuelGenerator.OnRpcMessage", 0))
		{
			if (rpc == 1401355317U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_EngineSwitch ");
				}
				using (TimeWarning.New("RPC_EngineSwitch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1401355317U, "RPC_EngineSwitch", this, player, 3f))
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
							this.RPC_EngineSwitch(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_EngineSwitch", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060021C2 RID: 8642 RVA: 0x000D153C File Offset: 0x000CF73C
	public override bool IsRootEntity()
	{
		return true;
	}

	// Token: 0x060021C3 RID: 8643 RVA: 0x000D1540 File Offset: 0x000CF740
	public override int MaximalPowerOutput()
	{
		return this.outputEnergy;
	}

	// Token: 0x060021C4 RID: 8644 RVA: 0x000D1548 File Offset: 0x000CF748
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x060021C5 RID: 8645 RVA: 0x000D154C File Offset: 0x000CF74C
	public override void Init()
	{
		if (base.IsOn())
		{
			this.UpdateCurrentEnergy();
			base.InvokeRepeating(new Action(this.FuelConsumption), this.fuelTickRate, this.fuelTickRate);
		}
		base.Init();
	}

	// Token: 0x060021C6 RID: 8646 RVA: 0x000D1580 File Offset: 0x000CF780
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		if (inputSlot == 0 && inputAmount > 0)
		{
			this.TurnOn();
		}
		if (inputSlot == 1 && inputAmount > 0)
		{
			this.TurnOff();
		}
		base.UpdateFromInput(inputAmount, inputSlot);
	}

	// Token: 0x060021C7 RID: 8647 RVA: 0x000D15A8 File Offset: 0x000CF7A8
	public override int CalculateCurrentEnergy(int inputAmount, int inputSlot)
	{
		if (!base.IsOn())
		{
			return 0;
		}
		return this.outputEnergy;
	}

	// Token: 0x060021C8 RID: 8648 RVA: 0x000D15BC File Offset: 0x000CF7BC
	public void UpdateCurrentEnergy()
	{
		this.currentEnergy = this.CalculateCurrentEnergy(0, 0);
	}

	// Token: 0x060021C9 RID: 8649 RVA: 0x000D15CC File Offset: 0x000CF7CC
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (outputSlot != 0)
		{
			return 0;
		}
		return this.currentEnergy;
	}

	// Token: 0x060021CA RID: 8650 RVA: 0x000D15DC File Offset: 0x000CF7DC
	public override bool AllowDrainFrom(int outputSlot)
	{
		return false;
	}

	// Token: 0x060021CB RID: 8651 RVA: 0x000D15E0 File Offset: 0x000CF7E0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_EngineSwitch(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnSwitchToggle", this, msg.player) != null)
		{
			return;
		}
		bool generatorState = msg.read.Bit();
		this.SetGeneratorState(generatorState);
		Interface.CallHook("OnSwitchToggled", this, msg.player);
	}

	// Token: 0x060021CC RID: 8652 RVA: 0x000D1628 File Offset: 0x000CF828
	public void SetGeneratorState(bool wantsOn)
	{
		if (wantsOn)
		{
			this.TurnOn();
			return;
		}
		this.TurnOff();
	}

	// Token: 0x060021CD RID: 8653 RVA: 0x000D163C File Offset: 0x000CF83C
	public int GetFuelAmount()
	{
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null || slot.amount < 1)
		{
			return 0;
		}
		return slot.amount;
	}

	// Token: 0x060021CE RID: 8654 RVA: 0x000D166C File Offset: 0x000CF86C
	public bool HasFuel()
	{
		return this.GetFuelAmount() >= 1;
	}

	// Token: 0x060021CF RID: 8655 RVA: 0x000D167C File Offset: 0x000CF87C
	public bool UseFuel(float seconds)
	{
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null || slot.amount < 1)
		{
			return false;
		}
		this.pendingFuel += seconds * this.fuelPerSec;
		if (this.pendingFuel >= 1f)
		{
			int num = Mathf.FloorToInt(this.pendingFuel);
			slot.UseItem(num);
			Facepunch.Rust.Analytics.Azure.AddPendingItems(this, slot.info.shortname, num, "generator", true, false);
			this.pendingFuel -= (float)num;
		}
		return true;
	}

	// Token: 0x060021D0 RID: 8656 RVA: 0x000D1704 File Offset: 0x000CF904
	public void TurnOn()
	{
		if (base.IsOn())
		{
			return;
		}
		if (this.UseFuel(1f))
		{
			base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
			this.UpdateCurrentEnergy();
			this.MarkDirty();
			base.InvokeRepeating(new Action(this.FuelConsumption), this.fuelTickRate, this.fuelTickRate);
		}
	}

	// Token: 0x060021D1 RID: 8657 RVA: 0x000D175C File Offset: 0x000CF95C
	public void FuelConsumption()
	{
		if (!this.UseFuel(this.fuelTickRate))
		{
			this.TurnOff();
		}
	}

	// Token: 0x060021D2 RID: 8658 RVA: 0x000D1774 File Offset: 0x000CF974
	public void TurnOff()
	{
		if (!base.IsOn())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		this.UpdateCurrentEnergy();
		this.MarkDirty();
		base.CancelInvoke(new Action(this.FuelConsumption));
	}

	// Token: 0x0400110C RID: 4364
	public int outputEnergy = 35;

	// Token: 0x0400110D RID: 4365
	public float fuelPerSec = 1f;

	// Token: 0x0400110E RID: 4366
	protected float fuelTickRate = 3f;

	// Token: 0x0400110F RID: 4367
	private float pendingFuel;
}
