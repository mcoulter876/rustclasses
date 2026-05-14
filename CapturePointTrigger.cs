using System;
using UnityEngine;

// Token: 0x02000AAD RID: 2733
public class CapturePointTrigger : global::TriggerBase
{
	// Token: 0x0600550D RID: 21773 RVA: 0x001E4A68 File Offset: 0x001E2C68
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
		if (baseEntity as global::BasePlayer == null)
		{
			return null;
		}
		return baseEntity.gameObject;
	}
}
