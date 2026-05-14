using System;
using UnityEngine;

// Token: 0x0200036A RID: 874
public class ElectricalHeater : global::IOEntity
{
	// Token: 0x060034D9 RID: 13529 RVA: 0x001512D4 File Offset: 0x0014F4D4
	public override int ConsumptionAmount()
	{
		return 3;
	}

	// Token: 0x060034DA RID: 13530 RVA: 0x001512D8 File Offset: 0x0014F4D8
	public override void ResetState()
	{
		base.ResetState();
	}

	// Token: 0x060034DB RID: 13531 RVA: 0x001512E0 File Offset: 0x0014F4E0
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		bool flag = next.HasFlag(global::BaseEntity.Flags.Reserved8);
		if (old.HasFlag(global::BaseEntity.Flags.Reserved8) != flag && this.growableHeatSource != null)
		{
			this.growableHeatSource.ForceUpdateGrowablesInRange();
		}
	}

	// Token: 0x060034DC RID: 13532 RVA: 0x0015133C File Offset: 0x0014F53C
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		if (this.growableHeatSource != null)
		{
			this.growableHeatSource.ForceUpdateGrowablesInRange();
		}
	}

	// Token: 0x04001F7D RID: 8061
	public float fadeDuration = 1f;

	// Token: 0x04001F7E RID: 8062
	public Light sourceLight;

	// Token: 0x04001F7F RID: 8063
	public Light secondaryLight;

	// Token: 0x04001F80 RID: 8064
	public global::GrowableHeatSource growableHeatSource;
}
