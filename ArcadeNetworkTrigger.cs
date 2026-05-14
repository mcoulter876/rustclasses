using System;
using UnityEngine;

// Token: 0x020003B8 RID: 952
public class ArcadeNetworkTrigger : global::TriggerBase
{
	// Token: 0x060035E4 RID: 13796 RVA: 0x00155918 File Offset: 0x00153B18
	public override GameObject InterestedInObject(GameObject obj)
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
