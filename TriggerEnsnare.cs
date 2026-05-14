using System;
using UnityEngine;

// Token: 0x02000B73 RID: 2931
public class TriggerEnsnare : global::TriggerBase
{
	// Token: 0x06005821 RID: 22561 RVA: 0x001F3078 File Offset: 0x001F1278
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
		return baseEntity.gameObject;
	}

	// Token: 0x040045F4 RID: 17908
	public bool blockHands = true;
}
