using System;
using UnityEngine;

// Token: 0x020009DA RID: 2522
public class TriggerEntityType<TEntity> : global::TriggerBase where TEntity : global::BaseEntity
{
	// Token: 0x06005112 RID: 20754 RVA: 0x001D236C File Offset: 0x001D056C
	internal override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return null;
		}
		if (baseEntity.isClient)
		{
			return null;
		}
		if (!(baseEntity is TEntity))
		{
			return null;
		}
		return baseEntity.gameObject;
	}
}
