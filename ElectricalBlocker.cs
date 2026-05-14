using System;

// Token: 0x0200036D RID: 877
public class ElectricalBlocker : global::IOEntity
{
	// Token: 0x060034E5 RID: 13541 RVA: 0x00151568 File Offset: 0x0014F768
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x060034E6 RID: 13542 RVA: 0x0015156C File Offset: 0x0014F76C
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		return base.GetPassthroughAmount(outputSlot) * (base.IsOn() ? 0 : 1);
	}

	// Token: 0x060034E7 RID: 13543 RVA: 0x00151584 File Offset: 0x0014F784
	public override bool WantsPower(int inputIndex)
	{
		return (inputIndex == 0 && base.IsFlickering()) || !base.IsOn();
	}

	// Token: 0x060034E8 RID: 13544 RVA: 0x0015159C File Offset: 0x0014F79C
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved8, this.input2Amount > 0, false, false);
	}

	// Token: 0x060034E9 RID: 13545 RVA: 0x001515B4 File Offset: 0x0014F7B4
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
	}

	// Token: 0x060034EA RID: 13546 RVA: 0x001515C0 File Offset: 0x0014F7C0
	public virtual void UpdateBlocked()
	{
		bool flag = base.IsOn();
		base.SetFlag(global::BaseEntity.Flags.On, this.input1Amount > 0, false, false);
		if (flag != base.IsOn())
		{
			this.MarkDirty();
		}
	}

	// Token: 0x060034EB RID: 13547 RVA: 0x001515E8 File Offset: 0x0014F7E8
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		if (inputSlot == 1)
		{
			this.input1Amount = inputAmount;
			this.UpdateBlocked();
			return;
		}
		if (inputSlot == 0)
		{
			this.input2Amount = inputAmount;
			base.UpdateFromInput(inputAmount, inputSlot);
		}
	}

	// Token: 0x04001F84 RID: 8068
	protected int input1Amount;

	// Token: 0x04001F85 RID: 8069
	protected int input2Amount;
}
