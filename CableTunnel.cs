using System;

// Token: 0x0200037C RID: 892
public class CableTunnel : global::IOEntity
{
	// Token: 0x06003536 RID: 13622 RVA: 0x00152A20 File Offset: 0x00150C20
	public override bool WantsPower(int inputIndex)
	{
		return true;
	}

	// Token: 0x06003537 RID: 13623 RVA: 0x00152A24 File Offset: 0x00150C24
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		int num = this.inputAmounts[inputSlot];
		this.inputAmounts[inputSlot] = inputAmount;
		if (inputAmount != num)
		{
			this.ensureOutputsUpdated = true;
		}
		base.IOStateChanged(inputAmount, inputSlot);
	}

	// Token: 0x06003538 RID: 13624 RVA: 0x00152A58 File Offset: 0x00150C58
	public override void UpdateOutputs()
	{
		if (!base.ShouldUpdateOutputs())
		{
			return;
		}
		if (this.ensureOutputsUpdated)
		{
			for (int i = 0; i < 4; i++)
			{
				global::IOEntity.IOSlot ioslot = this.outputs[i];
				if (ioslot.connectedTo.Get(true) != null)
				{
					ioslot.connectedTo.Get(true).UpdateFromInput(this.inputAmounts[i], ioslot.connectedToSlot);
				}
			}
		}
	}

	// Token: 0x04001FBF RID: 8127
	private const int numChannels = 4;

	// Token: 0x04001FC0 RID: 8128
	private int[] inputAmounts = new int[4];
}
