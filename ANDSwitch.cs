using System;
using UnityEngine;

// Token: 0x02000A0D RID: 2573
public class ANDSwitch : global::IOEntity
{
	// Token: 0x0600521E RID: 21022 RVA: 0x001D7D48 File Offset: 0x001D5F48
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x0600521F RID: 21023 RVA: 0x001D7D4C File Offset: 0x001D5F4C
	public override bool WantsPower(int inputIndex)
	{
		if (this.input1Amount == 0 || this.input2Amount == 0)
		{
			return false;
		}
		if (this.input1Amount == this.input2Amount)
		{
			return inputIndex == 0;
		}
		int num = (this.input1Amount > this.input2Amount) ? 0 : 1;
		return inputIndex == num;
	}

	// Token: 0x06005220 RID: 21024 RVA: 0x001D7D98 File Offset: 0x001D5F98
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (this.input1Amount <= 0 || this.input2Amount <= 0)
		{
			return 0;
		}
		return Mathf.Max(this.input1Amount, this.input2Amount);
	}

	// Token: 0x06005221 RID: 21025 RVA: 0x001D7DC0 File Offset: 0x001D5FC0
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved8, this.input1Amount > 0 || this.input2Amount > 0, false, false);
	}

	// Token: 0x06005222 RID: 21026 RVA: 0x001D7DE4 File Offset: 0x001D5FE4
	public override void UpdateFromInput(int inputAmount, int slot)
	{
		if (slot == 0)
		{
			this.input1Amount = inputAmount;
		}
		else if (slot == 1)
		{
			this.input2Amount = inputAmount;
		}
		int num = (this.input1Amount > 0 && this.input2Amount > 0) ? (this.input1Amount + this.input2Amount) : 0;
		bool b = num > 0;
		global::BaseEntity.Flags flags = this.flags;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this.input1Amount > 0, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, this.input2Amount > 0, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, b, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved4, this.input1Amount > 0 && this.input2Amount > 0, false, false);
		base.SetFlag(global::BaseEntity.Flags.On, num > 0, false, false);
		if (flags != this.flags)
		{
			base.SendNetworkUpdate_Flags();
		}
		base.UpdateFromInput(inputAmount, slot);
	}

	// Token: 0x0400405C RID: 16476
	private int input1Amount;

	// Token: 0x0400405D RID: 16477
	private int input2Amount;
}
