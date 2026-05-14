using System;

// Token: 0x0200034C RID: 844
public class CookingWorkbenchBbq : global::BaseOven
{
	// Token: 0x170003B3 RID: 947
	// (get) Token: 0x06003409 RID: 13321 RVA: 0x0014E560 File Offset: 0x0014C760
	private global::CookingWorkbench ParentBench
	{
		get
		{
			if (!this.parentEntity.IsValid(base.isServer))
			{
				return null;
			}
			return this.parentEntity.Get(base.isServer) as global::CookingWorkbench;
		}
	}

	// Token: 0x0600340A RID: 13322 RVA: 0x0014E590 File Offset: 0x0014C790
	public override void OnAttacked(global::HitInfo info)
	{
		if (this.ParentBench != null && base.isServer)
		{
			this.ParentBench.Hurt(info);
		}
	}

	// Token: 0x0600340B RID: 13323 RVA: 0x0014E5B4 File Offset: 0x0014C7B4
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer && next.HasFlag(global::BaseEntity.Flags.On) != old.HasFlag(global::BaseEntity.Flags.On))
		{
			global::CookingWorkbench parentBench = this.ParentBench;
			if (parentBench != null)
			{
				bool b = parentBench.IsOn() ? parentBench.IsOn() : next.HasFlag(global::BaseEntity.Flags.On);
				parentBench.SetFlag(global::BaseEntity.Flags.Reserved9, b, false, true);
			}
		}
	}

	// Token: 0x0600340C RID: 13324 RVA: 0x0014E638 File Offset: 0x0014C838
	public override void AdminKill()
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity != null)
		{
			parentEntity.AdminKill();
		}
	}
}
