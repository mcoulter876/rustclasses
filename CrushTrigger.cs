using System;
using UnityEngine;

// Token: 0x0200096B RID: 2411
public class CrushTrigger : global::TriggerHurt
{
	// Token: 0x06004ED7 RID: 20183 RVA: 0x001CA524 File Offset: 0x001C8724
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
		if (!this.includeNPCs && baseEntity.IsNpc)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x06004ED8 RID: 20184 RVA: 0x001CA57C File Offset: 0x001C877C
	protected override bool CanHurt(global::BaseCombatEntity ent)
	{
		return (!this.requireCentreBelowPosition || ent.CenterPoint().y <= base.transform.position.y) && base.CanHurt(ent);
	}

	// Token: 0x04003C94 RID: 15508
	public bool includeNPCs = true;

	// Token: 0x04003C95 RID: 15509
	public bool requireCentreBelowPosition;
}
