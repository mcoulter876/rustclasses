using System;
using UnityEngine;

// Token: 0x0200036F RID: 879
public class ElectricalDFlipFlop : global::IOEntity
{
	// Token: 0x060034F4 RID: 13556 RVA: 0x0015178C File Offset: 0x0014F98C
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x060034F5 RID: 13557 RVA: 0x00151790 File Offset: 0x0014F990
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		if (inputSlot == 0)
		{
			base.UpdateHasPower(inputAmount, inputSlot);
		}
	}

	// Token: 0x060034F6 RID: 13558 RVA: 0x001517A0 File Offset: 0x0014F9A0
	public bool GetDesiredState()
	{
		if (this.setAmount > 0 && this.resetAmount == 0)
		{
			return true;
		}
		if (this.setAmount > 0 && this.resetAmount > 0)
		{
			return true;
		}
		if (this.setAmount == 0 && this.resetAmount > 0)
		{
			return false;
		}
		if (this.toggleAmount > 0)
		{
			return !base.IsOn();
		}
		return this.setAmount == 0 && this.resetAmount == 0 && base.IsOn();
	}

	// Token: 0x060034F7 RID: 13559 RVA: 0x00151814 File Offset: 0x0014FA14
	public void UpdateState()
	{
		if (this.IsPowered())
		{
			bool flag = base.IsOn();
			bool desiredState = this.GetDesiredState();
			base.SetFlag(global::BaseEntity.Flags.On, desiredState, false, true);
			if (flag != base.IsOn())
			{
				base.MarkDirtyForceUpdateOutputs();
			}
		}
	}

	// Token: 0x060034F8 RID: 13560 RVA: 0x00151850 File Offset: 0x0014FA50
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		bool flag = false;
		if (inputSlot == 1)
		{
			flag = (inputAmount != this.setAmount);
			this.setAmount = inputAmount;
		}
		else if (inputSlot == 2)
		{
			flag = (inputAmount != this.resetAmount);
			this.resetAmount = inputAmount;
		}
		else if (inputSlot == 3)
		{
			flag = (inputAmount != this.toggleAmount);
			this.toggleAmount = inputAmount;
		}
		else if (inputSlot == 0)
		{
			base.UpdateFromInput(inputAmount, inputSlot);
			this.UpdateState();
		}
		if (flag)
		{
			this.UpdateState();
		}
	}

	// Token: 0x060034F9 RID: 13561 RVA: 0x001518C8 File Offset: 0x0014FAC8
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		int result = Mathf.Max(0, this.currentEnergy);
		if (outputSlot == -1)
		{
			return result;
		}
		if (!this.AllowDrainFrom(outputSlot))
		{
			return 0;
		}
		return result;
	}

	// Token: 0x060034FA RID: 13562 RVA: 0x001518F4 File Offset: 0x0014FAF4
	public override void UpdateOutputs()
	{
		if (!base.ShouldUpdateOutputs())
		{
			return;
		}
		if (this.ensureOutputsUpdated)
		{
			int passthroughAmount = this.GetPassthroughAmount(-1);
			if (this.outputs[0].connectedTo.Get(true) != null)
			{
				this.outputs[0].connectedTo.Get(true).UpdateFromInput(base.IsOn() ? passthroughAmount : 0, this.outputs[0].connectedToSlot);
			}
			if (this.outputs[1].connectedTo.Get(true) != null)
			{
				this.outputs[1].connectedTo.Get(true).UpdateFromInput(base.IsOn() ? 0 : passthroughAmount, this.outputs[1].connectedToSlot);
			}
		}
	}

	// Token: 0x060034FB RID: 13563 RVA: 0x001519B8 File Offset: 0x0014FBB8
	public override bool AllowDrainFrom(int outputSlot)
	{
		if (outputSlot == -1)
		{
			return true;
		}
		if (!base.IsOn())
		{
			return outputSlot == 1;
		}
		return outputSlot == 0;
	}

	// Token: 0x060034FC RID: 13564 RVA: 0x001519D4 File Offset: 0x0014FBD4
	public override bool WantsPower(int inputIndex)
	{
		return inputIndex == 0;
	}

	// Token: 0x04001F89 RID: 8073
	[NonSerialized]
	private int setAmount;

	// Token: 0x04001F8A RID: 8074
	[NonSerialized]
	private int resetAmount;

	// Token: 0x04001F8B RID: 8075
	[NonSerialized]
	private int toggleAmount;
}
