using System;
using UnityEngine;

// Token: 0x02000B6F RID: 2927
public class TriggerBoatBuildingArea : global::TriggerBase
{
	// Token: 0x06005812 RID: 22546 RVA: 0x001F2C20 File Offset: 0x001F0E20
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
		return baseEntity.gameObject;
	}
}
