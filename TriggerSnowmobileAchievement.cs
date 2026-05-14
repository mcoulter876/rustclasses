using System;
using UnityEngine;

// Token: 0x02000B9D RID: 2973
public class TriggerSnowmobileAchievement : global::TriggerBase
{
	// Token: 0x060058EA RID: 22762 RVA: 0x001F7260 File Offset: 0x001F5460
	internal override GameObject InterestedInObject(GameObject obj)
	{
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity != null && baseEntity.isServer && baseEntity.ToPlayer() != null)
		{
			return baseEntity.gameObject;
		}
		return null;
	}
}
