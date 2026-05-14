using System;
using UnityEngine;

// Token: 0x020009A2 RID: 2466
public class TriggerMagnet : global::TriggerBase
{
	// Token: 0x06005012 RID: 20498 RVA: 0x001CF298 File Offset: 0x001CD498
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
		if (!baseEntity.syncPosition)
		{
			return null;
		}
		if (!baseEntity.GetComponent<global::MagnetLiftable>())
		{
			return null;
		}
		return baseEntity.gameObject;
	}
}
