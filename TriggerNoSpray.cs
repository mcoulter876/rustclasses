using System;
using UnityEngine;

// Token: 0x02000B81 RID: 2945
public class TriggerNoSpray : global::TriggerBase
{
	// Token: 0x0600585F RID: 22623 RVA: 0x001F3E94 File Offset: 0x001F2094
	private void OnEnable()
	{
		this.cachedTransform = base.transform;
		this.cachedBounds = new OBB(this.cachedTransform, new Bounds(this.TriggerCollider.center, this.TriggerCollider.size));
	}

	// Token: 0x06005860 RID: 22624 RVA: 0x001F3ED0 File Offset: 0x001F20D0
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
		if (baseEntity.ToPlayer() == null)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x06005861 RID: 22625 RVA: 0x001F3F1C File Offset: 0x001F211C
	public bool IsPositionValid(Vector3 worldPosition)
	{
		return !this.cachedBounds.Contains(worldPosition);
	}

	// Token: 0x04004621 RID: 17953
	public BoxCollider TriggerCollider;

	// Token: 0x04004622 RID: 17954
	private OBB cachedBounds;

	// Token: 0x04004623 RID: 17955
	private Transform cachedTransform;
}
