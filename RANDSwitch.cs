using System;
using UnityEngine;

// Token: 0x02000370 RID: 880
public class RANDSwitch : global::ElectricalBlocker
{
	// Token: 0x060034FE RID: 13566 RVA: 0x001519E4 File Offset: 0x0014FBE4
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		return this.GetCurrentEnergy() * (base.IsOn() ? 1 : 0);
	}

	// Token: 0x060034FF RID: 13567 RVA: 0x001519FC File Offset: 0x0014FBFC
	public override bool WantsPower(int inputIndex)
	{
		return inputIndex == 0 && base.IsOn();
	}

	// Token: 0x06003500 RID: 13568 RVA: 0x00151A0C File Offset: 0x0014FC0C
	public override void UpdateBlocked()
	{
		bool flag = base.IsOn();
		base.SetFlag(global::BaseEntity.Flags.On, this.rand, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved8, this.rand, false, false);
		this.UpdateHasPower(this.input1Amount + this.input2Amount, 1);
		if (flag != base.IsOn())
		{
			this.MarkDirty();
		}
	}

	// Token: 0x06003501 RID: 13569 RVA: 0x00151A64 File Offset: 0x0014FC64
	public bool RandomRoll()
	{
		return UnityEngine.Random.Range(0, 2) == 1;
	}

	// Token: 0x06003502 RID: 13570 RVA: 0x00151A70 File Offset: 0x0014FC70
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		if (inputSlot == 1 && inputAmount > 0)
		{
			this.input1Amount = inputAmount;
			this.rand = this.RandomRoll();
			this.UpdateBlocked();
		}
		if (inputSlot == 2)
		{
			if (inputAmount > 0)
			{
				this.rand = false;
				this.UpdateBlocked();
				return;
			}
		}
		else
		{
			base.UpdateFromInput(inputAmount, inputSlot);
		}
	}

	// Token: 0x04001F8C RID: 8076
	private bool rand;
}
