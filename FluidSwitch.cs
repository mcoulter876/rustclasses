using System;
using UnityEngine;

// Token: 0x02000A17 RID: 2583
public class FluidSwitch : global::ElectricSwitch
{
	// Token: 0x06005265 RID: 21093 RVA: 0x001D8D00 File Offset: 0x001D6F00
	public override void ResetState()
	{
		base.ResetState();
	}

	// Token: 0x06005266 RID: 21094 RVA: 0x001D8D08 File Offset: 0x001D6F08
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		if (inputSlot == 1 && this.lastToggleInput != inputAmount)
		{
			this.lastToggleInput = inputAmount;
			this.SetSwitch(inputAmount > 0);
		}
		if (inputSlot == 2)
		{
			bool flag = this.pumpEnabled;
			this.pumpEnabled = (inputAmount > 0);
			if (flag != this.pumpEnabled)
			{
				this.lastPassthroughEnergy = -1;
				base.SetFlag(this.Flag_PumpPowered, this.pumpEnabled, false, true);
				this.SendChangedToRoot(true);
			}
		}
	}

	// Token: 0x06005267 RID: 21095 RVA: 0x001D8D74 File Offset: 0x001D6F74
	public override void SetSwitch(bool wantsOn)
	{
		base.SetSwitch(wantsOn);
		if (this.delayedSendChangedAction == null)
		{
			this.delayedSendChangedAction = new Action(this.DelayedSendChanged);
		}
		base.Invoke(this.delayedSendChangedAction, global::IOEntity.responsetime * 2f);
	}

	// Token: 0x06005268 RID: 21096 RVA: 0x001D8DB0 File Offset: 0x001D6FB0
	private void DelayedSendChanged()
	{
		this.SendChangedToRoot(true);
	}

	// Token: 0x06005269 RID: 21097 RVA: 0x001D8DBC File Offset: 0x001D6FBC
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (outputSlot != 0)
		{
			return 0;
		}
		if (!base.IsOn())
		{
			return 0;
		}
		return this.GetCurrentEnergy();
	}

	// Token: 0x0600526A RID: 21098 RVA: 0x001D8DD4 File Offset: 0x001D6FD4
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x17000665 RID: 1637
	// (get) Token: 0x0600526B RID: 21099 RVA: 0x001D8DD8 File Offset: 0x001D6FD8
	public override bool IsGravitySource
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000666 RID: 1638
	// (get) Token: 0x0600526C RID: 21100 RVA: 0x001D8DDC File Offset: 0x001D6FDC
	protected override bool DisregardGravityRestrictionsOnLiquid
	{
		get
		{
			return base.HasFlag(this.Flag_PumpPowered);
		}
	}

	// Token: 0x0600526D RID: 21101 RVA: 0x001D8DEC File Offset: 0x001D6FEC
	public override bool AllowLiquidPassthrough(global::IOEntity fromSource, Vector3 sourceWorldPosition, bool forPlacement = false)
	{
		return (forPlacement || base.IsOn()) && base.AllowLiquidPassthrough(fromSource, sourceWorldPosition, false);
	}

	// Token: 0x04004072 RID: 16498
	private global::BaseEntity.Flags Flag_PumpPowered = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04004073 RID: 16499
	public Animator PumpAnimator;

	// Token: 0x04004074 RID: 16500
	private bool pumpEnabled;

	// Token: 0x04004075 RID: 16501
	private int lastToggleInput;

	// Token: 0x04004076 RID: 16502
	private Action delayedSendChangedAction;
}
