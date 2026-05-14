using System;
using UnityEngine;

// Token: 0x02000B9F RID: 2975
public class TriggerSubmarineMoonpool : global::TriggerBase, IServerComponent
{
	// Token: 0x060058F0 RID: 22768 RVA: 0x001F7368 File Offset: 0x001F5568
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
		if (baseEntity.isServer)
		{
			global::BaseSubmarine baseSubmarine = baseEntity as global::BaseSubmarine;
			if (baseSubmarine != null)
			{
				return baseSubmarine.gameObject;
			}
		}
		return null;
	}

	// Token: 0x060058F1 RID: 22769 RVA: 0x001F73B8 File Offset: 0x001F55B8
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		global::BaseSubmarine baseSubmarine = ent as global::BaseSubmarine;
		if (baseSubmarine != null)
		{
			baseSubmarine.OnSurfacedInMoonpool();
		}
	}
}
