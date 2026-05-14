using System;

// Token: 0x02000800 RID: 2048
public class EntityFlag_ToggleNotify : global::EntityFlag_Toggle
{
	// Token: 0x06004808 RID: 18440 RVA: 0x001A8BD8 File Offset: 0x001A6DD8
	protected override void OnStateToggled(bool state)
	{
		base.OnStateToggled(state);
		if (!this.UseEntityParent && base.baseEntity != null)
		{
			global::IFlagNotify flagNotify = base.baseEntity as global::IFlagNotify;
			if (flagNotify != null)
			{
				flagNotify.OnFlagToggled(state);
			}
		}
		if (this.UseEntityParent && base.baseEntity != null && base.baseEntity.GetParentEntity() != null)
		{
			global::IFlagNotify flagNotify2 = base.baseEntity.GetParentEntity() as global::IFlagNotify;
			if (flagNotify2 != null)
			{
				flagNotify2.OnFlagToggled(state);
			}
		}
	}

	// Token: 0x0400347D RID: 13437
	public bool UseEntityParent;
}
