using System;
using UnityEngine;

// Token: 0x02000369 RID: 873
public class PressurePad : global::BaseDetector
{
	// Token: 0x060034D1 RID: 13521 RVA: 0x00151204 File Offset: 0x0014F404
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x060034D2 RID: 13522 RVA: 0x00151208 File Offset: 0x0014F408
	public override bool IsRootEntity()
	{
		return true;
	}

	// Token: 0x060034D3 RID: 13523 RVA: 0x0015120C File Offset: 0x0014F40C
	public override bool ShouldTrigger()
	{
		return true;
	}

	// Token: 0x060034D4 RID: 13524 RVA: 0x00151210 File Offset: 0x0014F410
	public override void OnDetectorTriggered()
	{
		base.OnDetectorTriggered();
		base.Invoke(new Action(this.UnpowerTime), this.pressPowerTime);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
	}

	// Token: 0x060034D5 RID: 13525 RVA: 0x00151240 File Offset: 0x0014F440
	public override void OnDetectorReleased()
	{
		base.OnDetectorReleased();
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
	}

	// Token: 0x060034D6 RID: 13526 RVA: 0x00151258 File Offset: 0x0014F458
	public void UnpowerTime()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		this.MarkDirty();
	}

	// Token: 0x060034D7 RID: 13527 RVA: 0x00151270 File Offset: 0x0014F470
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			int passthroughAmount = base.GetPassthroughAmount(0);
			if (base.HasFlag(global::BaseEntity.Flags.Reserved3))
			{
				return Mathf.Max(this.pressPowerAmount, passthroughAmount);
			}
			if (this.IsPowered())
			{
				return passthroughAmount;
			}
		}
		return 0;
	}

	// Token: 0x04001F7A RID: 8058
	public float pressPowerTime = 0.5f;

	// Token: 0x04001F7B RID: 8059
	public int pressPowerAmount = 2;

	// Token: 0x04001F7C RID: 8060
	public const global::BaseEntity.Flags Flag_EmittingPower = global::BaseEntity.Flags.Reserved3;
}
