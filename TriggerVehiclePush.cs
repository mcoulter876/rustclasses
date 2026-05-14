using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200006B RID: 107
public class TriggerVehiclePush : global::TriggerBase, IServerComponent
{
	// Token: 0x06000227 RID: 551 RVA: 0x0000DAEC File Offset: 0x0000BCEC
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
		if (baseEntity is global::BuildingBlock)
		{
			return null;
		}
		if (baseEntity.isClient)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x17000058 RID: 88
	// (get) Token: 0x06000228 RID: 552 RVA: 0x0000DB3C File Offset: 0x0000BD3C
	public int ContentsCount
	{
		get
		{
			HashSet<global::BaseEntity> entityContents = this.entityContents;
			if (entityContents == null)
			{
				return 0;
			}
			return entityContents.Count;
		}
	}

	// Token: 0x06000229 RID: 553 RVA: 0x0000DB50 File Offset: 0x0000BD50
	public void FixedUpdate()
	{
		if (this.thisEntity == null)
		{
			return;
		}
		if (this.entityContents == null)
		{
			return;
		}
		Vector3 position = base.transform.position;
		foreach (global::BaseEntity baseEntity in this.entityContents)
		{
			if (baseEntity.IsValid() && !baseEntity.EqualNetID(this.thisEntity))
			{
				Rigidbody rigidbody = baseEntity.GetComponent<Rigidbody>();
				if (rigidbody == null && this.allowParentRigidbody)
				{
					rigidbody = baseEntity.GetComponentInParent<Rigidbody>();
				}
				if (rigidbody && !rigidbody.isKinematic)
				{
					float num = Vector3Ex.Distance2D(this.useRigidbodyPosition ? rigidbody.transform.position : baseEntity.transform.position, base.transform.position);
					float num2 = (baseEntity.bounds.extents.x + baseEntity.bounds.extents.z) / 2f;
					num -= num2;
					float d = 1f - Mathf.InverseLerp(this.minRadius, this.maxRadius, num);
					float num3 = 1f - Mathf.InverseLerp(this.minRadius - 1f, this.minRadius, num);
					Vector3 vector = baseEntity.ClosestPoint(position);
					Vector3 vector2 = Vector3Ex.Direction2D(vector, position);
					vector2 = Vector3Ex.Direction2D(this.useCentreOfMass ? rigidbody.worldCenterOfMass : vector, position);
					if (this.snapToAxis)
					{
						Vector3 from = base.transform.InverseTransformDirection(vector2);
						if (Vector3.Angle(from, this.axisToSnapTo) < Vector3.Angle(from, -this.axisToSnapTo))
						{
							vector2 = base.transform.TransformDirection(this.axisToSnapTo);
						}
						else
						{
							vector2 = -base.transform.TransformDirection(this.axisToSnapTo);
						}
					}
					rigidbody.AddForceAtPosition(vector2 * this.maxPushVelocity * d, vector, ForceMode.Acceleration);
					if (num3 > 0f)
					{
						rigidbody.AddForceAtPosition(vector2 * 1f * num3, vector, ForceMode.VelocityChange);
					}
				}
			}
		}
	}

	// Token: 0x0600022A RID: 554 RVA: 0x0000DD98 File Offset: 0x0000BF98
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, this.minRadius);
		Gizmos.color = new Color(0.5f, 0f, 0f, 1f);
		Gizmos.DrawWireSphere(base.transform.position, this.maxRadius);
		if (this.snapToAxis)
		{
			Gizmos.color = Color.cyan;
			Vector3 b = base.transform.TransformDirection(this.axisToSnapTo);
			Gizmos.DrawLine(base.transform.position + b, base.transform.position - b);
		}
	}

	// Token: 0x04000258 RID: 600
	public global::BaseEntity thisEntity;

	// Token: 0x04000259 RID: 601
	public float maxPushVelocity = 10f;

	// Token: 0x0400025A RID: 602
	public float minRadius;

	// Token: 0x0400025B RID: 603
	public float maxRadius;

	// Token: 0x0400025C RID: 604
	public bool snapToAxis;

	// Token: 0x0400025D RID: 605
	public Vector3 axisToSnapTo = Vector3.right;

	// Token: 0x0400025E RID: 606
	public bool allowParentRigidbody;

	// Token: 0x0400025F RID: 607
	public bool useRigidbodyPosition;

	// Token: 0x04000260 RID: 608
	public bool useCentreOfMass;
}
