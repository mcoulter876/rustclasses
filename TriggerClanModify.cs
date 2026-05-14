using System;
using UnityEngine;

// Token: 0x02000B70 RID: 2928
public class TriggerClanModify : global::TriggerBase
{
	// Token: 0x06005814 RID: 22548 RVA: 0x001F2C64 File Offset: 0x001F0E64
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
		return baseEntity.gameObject;
	}
}
