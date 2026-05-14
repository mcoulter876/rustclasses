using System;
using UnityEngine;

// Token: 0x0200036E RID: 878
public class ElectricalCombiner : global::IOEntity
{
	// Token: 0x060034ED RID: 13549 RVA: 0x00151618 File Offset: 0x0014F818
	public override bool IsRootEntity()
	{
		return true;
	}

	// Token: 0x060034EE RID: 13550 RVA: 0x0015161C File Offset: 0x0014F81C
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x170003BE RID: 958
	// (get) Token: 0x060034EF RID: 13551 RVA: 0x00151620 File Offset: 0x0014F820
	public override bool BlockFluidDraining
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060034F0 RID: 13552 RVA: 0x00151624 File Offset: 0x0014F824
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		int num = this.input1Amount + this.input2Amount + this.input3Amount;
		Mathf.Clamp(num, 0, num);
		return num;
	}

	// Token: 0x060034F1 RID: 13553 RVA: 0x00151650 File Offset: 0x0014F850
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved8, this.input1Amount > 0 || this.input2Amount > 0, false, false);
	}

	// Token: 0x060034F2 RID: 13554 RVA: 0x00151674 File Offset: 0x0014F874
	public override void UpdateFromInput(int inputAmount, int slot)
	{
		if (inputAmount > 0 && base.IsConnectedTo(this, slot, global::IOEntity.backtracking * 2, true))
		{
			inputAmount = 0;
			base.SetFlag(global::BaseEntity.Flags.Reserved7, true, false, true);
		}
		else
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved7, false, false, true);
		}
		if (slot == 0)
		{
			this.input1Amount = inputAmount;
		}
		else if (slot == 1)
		{
			this.input2Amount = inputAmount;
		}
		else if (slot == 2)
		{
			this.input3Amount = inputAmount;
		}
		int num = this.input1Amount + this.input2Amount + this.input3Amount;
		bool b = num > 0;
		global::BaseEntity.Flags flags = this.flags;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this.input1Amount > 0, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, this.input2Amount > 0, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, b, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved4, this.input1Amount > 0 || this.input2Amount > 0 || this.input3Amount > 0, false, false);
		base.SetFlag(global::BaseEntity.Flags.On, num > 0, false, false);
		if (flags != this.flags)
		{
			base.SendNetworkUpdate_Flags();
		}
		base.UpdateFromInput(num, slot);
	}

	// Token: 0x04001F86 RID: 8070
	public int input1Amount;

	// Token: 0x04001F87 RID: 8071
	public int input2Amount;

	// Token: 0x04001F88 RID: 8072
	public int input3Amount;
}
