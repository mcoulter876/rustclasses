using System;
using UnityEngine;

// Token: 0x02000B94 RID: 2964
public class TriggerPath : global::TriggerBase, IServerComponent
{
	// Token: 0x060058B4 RID: 22708 RVA: 0x001F6290 File Offset: 0x001F4490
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
		if (baseEntity.isServer)
		{
			return baseEntity.gameObject;
		}
		return null;
	}

	// Token: 0x060058B5 RID: 22709 RVA: 0x001F62D4 File Offset: 0x001F44D4
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		global::IPathListener pathListener;
		if (ent.TryGetComponent<global::IPathListener>(out pathListener))
		{
			if (this.spline)
			{
				pathListener.OnSplinePathTrigger(this.pathTriggerId, this.spline, this.splineDirection);
			}
			if (this.path)
			{
				pathListener.OnBasePathTrigger(this.pathTriggerId, this.path);
			}
		}
	}

	// Token: 0x04004672 RID: 18034
	public int pathTriggerId;

	// Token: 0x04004673 RID: 18035
	[Header("Path")]
	public global::BasePath path;

	// Token: 0x04004674 RID: 18036
	[Header("Spline")]
	public global::WorldSpline spline;

	// Token: 0x04004675 RID: 18037
	public int splineDirection = 1;
}
