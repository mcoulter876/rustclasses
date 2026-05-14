using System;
using UnityEngine;

// Token: 0x0200087A RID: 2170
public class TargetTrigger : global::TriggerBase
{
	// Token: 0x060049F7 RID: 18935 RVA: 0x001AFEFC File Offset: 0x001AE0FC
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
		if (this.losEyes != null && !baseEntity.IsVisible(this.losEyes.transform.position, baseEntity.CenterPoint(), float.PositiveInfinity))
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x0400364F RID: 13903
	[Tooltip("If set, the entering object must have line of sight to this transform to be added, note this is only checked on entry")]
	public Transform losEyes;
}
