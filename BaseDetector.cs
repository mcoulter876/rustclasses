using System;
using UnityEngine;

// Token: 0x02000365 RID: 869
public class BaseDetector : global::IOEntity, global::IDetector
{
	// Token: 0x060034B7 RID: 13495 RVA: 0x00150D64 File Offset: 0x0014EF64
	public override int ConsumptionAmount()
	{
		return base.ConsumptionAmount();
	}

	// Token: 0x060034B8 RID: 13496 RVA: 0x00150D6C File Offset: 0x0014EF6C
	public virtual bool ShouldTrigger()
	{
		return this.IsPowered();
	}

	// Token: 0x060034B9 RID: 13497 RVA: 0x00150D74 File Offset: 0x0014EF74
	public virtual void OnObjects()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		if (this.ShouldTrigger())
		{
			this.OnDetectorTriggered();
			this.MarkDirty();
		}
	}

	// Token: 0x060034BA RID: 13498 RVA: 0x00150D98 File Offset: 0x0014EF98
	public void OnObjectAdded(GameObject obj, Collider col)
	{
	}

	// Token: 0x060034BB RID: 13499 RVA: 0x00150D9C File Offset: 0x0014EF9C
	public virtual void OnEmpty()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		if (this.ShouldTrigger())
		{
			this.OnDetectorReleased();
			this.MarkDirty();
		}
	}

	// Token: 0x060034BC RID: 13500 RVA: 0x00150DC0 File Offset: 0x0014EFC0
	public virtual void OnDetectorTriggered()
	{
	}

	// Token: 0x060034BD RID: 13501 RVA: 0x00150DC4 File Offset: 0x0014EFC4
	public virtual void OnDetectorReleased()
	{
	}

	// Token: 0x060034BE RID: 13502 RVA: 0x00150DC8 File Offset: 0x0014EFC8
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			return 0;
		}
		return base.GetPassthroughAmount(0);
	}

	// Token: 0x04001F75 RID: 8053
	public global::PlayerDetectionTrigger myTrigger;

	// Token: 0x04001F76 RID: 8054
	public const global::BaseEntity.Flags Flag_HasContents = global::BaseEntity.Flags.Reserved1;
}
