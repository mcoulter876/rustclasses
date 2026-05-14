using System;

// Token: 0x020007A2 RID: 1954
public class MicrophoneStandIOEntity : global::IOEntity, global::IAudioConnectionSource
{
	// Token: 0x06004580 RID: 17792 RVA: 0x0019CB34 File Offset: 0x0019AD34
	public override int ConsumptionAmount()
	{
		return this.PowerCost;
	}

	// Token: 0x06004581 RID: 17793 RVA: 0x0019CB3C File Offset: 0x0019AD3C
	public override int DesiredPower(int inputIndex = 0)
	{
		return this.PowerCost;
	}

	// Token: 0x06004582 RID: 17794 RVA: 0x0019CB44 File Offset: 0x0019AD44
	public override int MaximalPowerOutput()
	{
		if (this.IsStatic)
		{
			return 100;
		}
		return base.MaximalPowerOutput();
	}

	// Token: 0x06004583 RID: 17795 RVA: 0x0019CB58 File Offset: 0x0019AD58
	public override int CalculateCurrentEnergy(int inputAmount, int inputSlot)
	{
		if (this.IsStatic)
		{
			return 100;
		}
		return base.CalculateCurrentEnergy(inputAmount, inputSlot);
	}

	// Token: 0x06004584 RID: 17796 RVA: 0x0019CB70 File Offset: 0x0019AD70
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (this.IsStatic)
		{
			return 100;
		}
		return base.GetPassthroughAmount(outputSlot);
	}

	// Token: 0x06004585 RID: 17797 RVA: 0x0019CB84 File Offset: 0x0019AD84
	public override bool IsRootEntity()
	{
		return this.IsStatic || base.IsRootEntity();
	}

	// Token: 0x06004586 RID: 17798 RVA: 0x0019CB98 File Offset: 0x0019AD98
	public global::IOEntity ToEntity()
	{
		return this;
	}

	// Token: 0x040032AE RID: 12974
	public int PowerCost = 5;

	// Token: 0x040032AF RID: 12975
	public global::TriggerBase InstrumentTrigger;

	// Token: 0x040032B0 RID: 12976
	public bool IsStatic;
}
