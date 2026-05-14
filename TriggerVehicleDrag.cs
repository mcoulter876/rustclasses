using System;
using UnityEngine;

// Token: 0x02000696 RID: 1686
public class TriggerVehicleDrag : global::TriggerBase, IServerComponent
{
	// Token: 0x06004166 RID: 16742 RVA: 0x0018A230 File Offset: 0x00188430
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
		if (this.losEyes != null)
		{
			if (this.entityContents != null && this.entityContents.Contains(baseEntity))
			{
				return baseEntity.gameObject;
			}
			if (!baseEntity.IsVisible(this.losEyes.transform.position, baseEntity.CenterPoint(), float.PositiveInfinity))
			{
				return null;
			}
		}
		return baseEntity.gameObject;
	}

	// Token: 0x04002ED6 RID: 11990
	[Tooltip("If set, the entering object must have line of sight to this transform to be added, note this is only checked on entry")]
	public Transform losEyes;

	// Token: 0x04002ED7 RID: 11991
	public float vehicleDrag;
}
