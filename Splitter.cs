using System;

// Token: 0x02000A1F RID: 2591
public class Splitter : global::IOEntity
{
	// Token: 0x06005289 RID: 21129 RVA: 0x001D91EC File Offset: 0x001D73EC
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x17000668 RID: 1640
	// (get) Token: 0x0600528A RID: 21130 RVA: 0x001D91F0 File Offset: 0x001D73F0
	public override bool BlockFluidDraining
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600528B RID: 21131 RVA: 0x001D91F4 File Offset: 0x001D73F4
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (outputSlot < 0 || outputSlot >= this.outputs.Length)
		{
			return 0;
		}
		global::IOEntity ioentity = this.outputs[outputSlot].connectedTo.Get(true);
		if (ioentity == null || ioentity.IsDestroyed)
		{
			return 0;
		}
		int num = (this.cachedOutputsUsed == 0) ? 1 : this.cachedOutputsUsed;
		int currentEnergy = this.GetCurrentEnergy();
		int num2 = currentEnergy / num;
		int num3 = 0;
		for (int i = 0; i < this.outputs.Length; i++)
		{
			if (this.outputs[i].connectedTo.Get(true) != null && !this.outputs[i].connectedTo.Get(true).IsDestroyed)
			{
				if (outputSlot == i)
				{
					if (num3 < currentEnergy % num)
					{
						return num2 + 1;
					}
					return num2;
				}
				else
				{
					num3++;
				}
			}
		}
		return 0;
	}

	// Token: 0x0600528C RID: 21132 RVA: 0x001D92C0 File Offset: 0x001D74C0
	public override bool IsRootEntity()
	{
		return true;
	}

	// Token: 0x0600528D RID: 21133 RVA: 0x001D92C4 File Offset: 0x001D74C4
	public override void OnCircuitChanged(bool forceUpdate)
	{
		base.MarkDirtyForceUpdateOutputs();
	}
}
