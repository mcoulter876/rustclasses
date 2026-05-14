using System;
using UnityEngine;

// Token: 0x02000A1A RID: 2586
public class ORSwitch : global::IOEntity
{
	// Token: 0x0600527B RID: 21115 RVA: 0x001D8FDC File Offset: 0x001D71DC
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x0600527C RID: 21116 RVA: 0x001D8FE0 File Offset: 0x001D71E0
	public override bool WantsPower(int inputIndex)
	{
		if (base.IsFlickering())
		{
			return true;
		}
		if (this.input1Amount == 0 && this.input2Amount == 0)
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

	// Token: 0x0600527D RID: 21117 RVA: 0x001D9034 File Offset: 0x001D7234
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		int b = Mathf.Max(this.input1Amount, this.input2Amount);
		return Mathf.Max(0, b);
	}

	// Token: 0x0600527E RID: 21118 RVA: 0x001D905C File Offset: 0x001D725C
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved8, this.input1Amount > 0 || this.input2Amount > 0, false, false);
	}

	// Token: 0x0600527F RID: 21119 RVA: 0x001D9080 File Offset: 0x001D7280
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
	}

	// Token: 0x06005280 RID: 21120 RVA: 0x001D908C File Offset: 0x001D728C
	public override void UpdateFromInput(int inputAmount, int slot)
	{
		if (base.IsConnectedTo(this, slot, global::IOEntity.backtracking, false))
		{
			inputAmount = 0;
		}
		if (slot == 0)
		{
			this.input1Amount = inputAmount;
		}
		else if (slot == 1)
		{
			this.input2Amount = inputAmount;
		}
		int num = this.input1Amount + this.input2Amount;
		bool b = num > 0;
		global::BaseEntity.Flags flags = this.flags;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this.input1Amount > 0, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, this.input2Amount > 0, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, b, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved4, this.input1Amount > 0 || this.input2Amount > 0, false, false);
		base.SetFlag(global::BaseEntity.Flags.On, num > 0, false, false);
		if (flags != this.flags)
		{
			base.SendNetworkUpdate_Flags();
		}
		base.UpdateFromInput(inputAmount, slot);
	}

	// Token: 0x0400407B RID: 16507
	private int input1Amount;

	// Token: 0x0400407C RID: 16508
	private int input2Amount;
}
