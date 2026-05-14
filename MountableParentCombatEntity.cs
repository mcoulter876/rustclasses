using System;

// Token: 0x020009E4 RID: 2532
public class MountableParentCombatEntity : global::BaseCombatEntity
{
	// Token: 0x1700063B RID: 1595
	// (get) Token: 0x0600515E RID: 20830 RVA: 0x001D46B0 File Offset: 0x001D28B0
	private global::BaseMountable Mountable
	{
		get
		{
			if (this.mountable == null)
			{
				this.mountable = base.GetComponentInParent<global::BaseMountable>();
			}
			return this.mountable;
		}
	}

	// Token: 0x04003F70 RID: 16240
	private global::BaseMountable mountable;
}
