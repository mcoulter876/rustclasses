using System;
using UnityEngine;

// Token: 0x02000B95 RID: 2965
public class TriggerPlayer : global::TriggerBase
{
	// Token: 0x060058B7 RID: 22711 RVA: 0x001F6348 File Offset: 0x001F4548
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
		if (!(baseEntity is global::BasePlayer) || baseEntity.IsNpc)
		{
			return null;
		}
		return baseEntity.gameObject;
	}
}
