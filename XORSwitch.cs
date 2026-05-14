using System;
using UnityEngine;

// Token: 0x02000A20 RID: 2592
public class XORSwitch : global::IOEntity
{
	// Token: 0x0600528F RID: 21135 RVA: 0x001D92D4 File Offset: 0x001D74D4
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x06005290 RID: 21136 RVA: 0x001D92D8 File Offset: 0x001D74D8
	public override bool WantsPower(int inputIndex)
	{
		bool flag = this.input1Amount > 0;
		bool flag2 = this.input2Amount > 0;
		return flag != flag2;
	}

	// Token: 0x06005291 RID: 21137 RVA: 0x001D9300 File Offset: 0x001D7500
	public override void ResetState()
	{
		base.ResetState();
		this.input1Set = false;
		this.input2Set = false;
		this.firstRun = true;
	}

	// Token: 0x06005292 RID: 21138 RVA: 0x001D9320 File Offset: 0x001D7520
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if ((base.HasFlag(global::BaseEntity.Flags.Reserved1) && !this.input1Set) || (base.HasFlag(global::BaseEntity.Flags.Reserved2) && !this.input2Set))
		{
			return 0;
		}
		if (this.input1Amount > 0 && this.input2Amount > 0)
		{
			return 0;
		}
		int b = Mathf.Max(this.input1Amount, this.input2Amount);
		return Mathf.Max(0, b);
	}

	// Token: 0x06005293 RID: 21139 RVA: 0x001D9388 File Offset: 0x001D7588
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved8, this.input1Amount > 0 || this.input2Amount > 0, false, false);
	}

	// Token: 0x06005294 RID: 21140 RVA: 0x001D93AC File Offset: 0x001D75AC
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
	}

	// Token: 0x06005295 RID: 21141 RVA: 0x001D93B8 File Offset: 0x001D75B8
	public override void UpdateFromInput(int inputAmount, int slot)
	{
		if (inputAmount > 0 && base.IsConnectedTo(this, slot, global::IOEntity.backtracking, false))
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
			this.input1Set = true;
			this.input1Amount = inputAmount;
		}
		else if (slot == 1)
		{
			this.input2Set = true;
			this.input2Amount = inputAmount;
		}
		if (this.firstRun)
		{
			if (!base.IsInvoking(new Action(this.UpdateFlags)))
			{
				base.Invoke(new Action(this.UpdateFlags), 0.1f);
			}
		}
		else
		{
			this.UpdateFlags();
		}
		this.firstRun = false;
		base.UpdateFromInput(inputAmount, slot);
	}

	// Token: 0x06005296 RID: 21142 RVA: 0x001D946C File Offset: 0x001D766C
	private void UpdateFlags()
	{
		int num = (this.input1Amount > 0 && this.input2Amount > 0) ? 0 : Mathf.Max(this.input1Amount, this.input2Amount);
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
	}

	// Token: 0x04004085 RID: 16517
	private int input1Amount;

	// Token: 0x04004086 RID: 16518
	private int input2Amount;

	// Token: 0x04004087 RID: 16519
	private bool input1Set;

	// Token: 0x04004088 RID: 16520
	private bool input2Set;

	// Token: 0x04004089 RID: 16521
	private bool firstRun = true;
}
