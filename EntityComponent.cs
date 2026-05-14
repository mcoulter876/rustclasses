using System;
using UnityEngine;

// Token: 0x020007F8 RID: 2040
public class EntityComponent<T> : global::EntityComponentBase where T : global::BaseEntity
{
	// Token: 0x1700055C RID: 1372
	// (get) Token: 0x060047E8 RID: 18408 RVA: 0x001A8860 File Offset: 0x001A6A60
	public T baseEntity
	{
		get
		{
			if (this._baseEntity == null)
			{
				this.UpdateBaseEntity();
			}
			return this._baseEntity;
		}
	}

	// Token: 0x060047E9 RID: 18409 RVA: 0x001A8884 File Offset: 0x001A6A84
	protected void UpdateBaseEntity()
	{
		if (!this)
		{
			return;
		}
		if (!base.gameObject)
		{
			return;
		}
		this._baseEntity = (base.gameObject.ToBaseEntity(false) as T);
	}

	// Token: 0x060047EA RID: 18410 RVA: 0x001A88BC File Offset: 0x001A6ABC
	public override global::BaseEntity GetBaseEntity()
	{
		return this.baseEntity;
	}

	// Token: 0x060047EB RID: 18411 RVA: 0x001A88CC File Offset: 0x001A6ACC
	public T GetCastedEntity()
	{
		return this.baseEntity;
	}

	// Token: 0x04003461 RID: 13409
	[NonSerialized]
	public T _baseEntity;
}
