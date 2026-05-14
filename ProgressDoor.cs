using System;
using UnityEngine;

// Token: 0x02000A32 RID: 2610
public class ProgressDoor : global::IOEntity
{
	// Token: 0x060052D4 RID: 21204 RVA: 0x001DA1F0 File Offset: 0x001D83F0
	public override void ResetIOState()
	{
		this.storedEnergy = 0f;
		this.UpdateProgress();
	}

	// Token: 0x060052D5 RID: 21205 RVA: 0x001DA204 File Offset: 0x001D8404
	public override float IOInput(global::IOEntity from, global::IOEntity.IOType inputType, float inputAmount, int slot = 0)
	{
		if (inputAmount <= 0f)
		{
			this.NoEnergy();
			return inputAmount;
		}
		this.AddEnergy(inputAmount);
		if (this.storedEnergy == this.energyForOpen)
		{
			return inputAmount;
		}
		return 0f;
	}

	// Token: 0x060052D6 RID: 21206 RVA: 0x001DA234 File Offset: 0x001D8434
	public virtual void NoEnergy()
	{
	}

	// Token: 0x060052D7 RID: 21207 RVA: 0x001DA238 File Offset: 0x001D8438
	public virtual void AddEnergy(float amount)
	{
		if (amount <= 0f)
		{
			return;
		}
		this.storedEnergy += amount;
		this.storedEnergy = Mathf.Clamp(this.storedEnergy, 0f, this.energyForOpen);
	}

	// Token: 0x060052D8 RID: 21208 RVA: 0x001DA270 File Offset: 0x001D8470
	public virtual void UpdateProgress()
	{
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x040040CF RID: 16591
	public float storedEnergy;

	// Token: 0x040040D0 RID: 16592
	public float energyForOpen = 1f;

	// Token: 0x040040D1 RID: 16593
	public float secondsToClose = 1f;

	// Token: 0x040040D2 RID: 16594
	public float openProgress;
}
