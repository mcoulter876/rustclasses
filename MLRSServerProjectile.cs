using System;

// Token: 0x020009A9 RID: 2473
public class MLRSServerProjectile : global::ServerProjectile
{
	// Token: 0x17000606 RID: 1542
	// (get) Token: 0x06005027 RID: 20519 RVA: 0x001CF55C File Offset: 0x001CD75C
	public override bool HasRangeLimit
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000607 RID: 1543
	// (get) Token: 0x06005028 RID: 20520 RVA: 0x001CF560 File Offset: 0x001CD760
	protected override int mask
	{
		get
		{
			return 1235954449;
		}
	}

	// Token: 0x06005029 RID: 20521 RVA: 0x001CF568 File Offset: 0x001CD768
	protected override bool IsAValidHit(global::BaseEntity hitEnt)
	{
		return base.IsAValidHit(hitEnt) && (!hitEnt.IsValid() || !(hitEnt is global::MLRS));
	}
}
