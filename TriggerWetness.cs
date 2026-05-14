using System;
using UnityEngine;

// Token: 0x02000BA2 RID: 2978
public class TriggerWetness : global::TriggerBase
{
	// Token: 0x06005900 RID: 22784 RVA: 0x001F7804 File Offset: 0x001F5A04
	public float WorkoutWetness(Vector3 position)
	{
		if (this.ApplyLocalHeightCheck && base.transform.InverseTransformPoint(position).y < this.MinLocalHeight)
		{
			return 0f;
		}
		float num = Vector3Ex.Distance2D(this.OriginTransform.position, position) / this.TargetCollider.radius;
		num = Mathf.Clamp01(num);
		num = 1f - num;
		return Mathf.Lerp(0f, this.Wetness, num);
	}

	// Token: 0x06005901 RID: 22785 RVA: 0x001F7878 File Offset: 0x001F5A78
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
		return baseEntity.gameObject;
	}

	// Token: 0x040046A1 RID: 18081
	public float Wetness = 0.25f;

	// Token: 0x040046A2 RID: 18082
	public SphereCollider TargetCollider;

	// Token: 0x040046A3 RID: 18083
	public Transform OriginTransform;

	// Token: 0x040046A4 RID: 18084
	public bool ApplyLocalHeightCheck;

	// Token: 0x040046A5 RID: 18085
	public float MinLocalHeight;
}
