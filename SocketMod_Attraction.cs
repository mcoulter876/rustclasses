using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005E4 RID: 1508
public class SocketMod_Attraction : global::SocketMod
{
	// Token: 0x06003FA0 RID: 16288 RVA: 0x00180D58 File Offset: 0x0017EF58
	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
		Gizmos.DrawSphere(Vector3.zero, this.outerRadius);
		Gizmos.color = new Color(0f, 1f, 0f, 0.6f);
		Gizmos.DrawSphere(Vector3.zero, this.innerRadius);
	}

	// Token: 0x06003FA1 RID: 16289 RVA: 0x00180DD4 File Offset: 0x0017EFD4
	public override bool DoCheck(global::Construction.Placement place)
	{
		return true;
	}

	// Token: 0x06003FA2 RID: 16290 RVA: 0x00180DD8 File Offset: 0x0017EFD8
	public override void ModifyPlacement(ref global::Construction.Placement place)
	{
		if (this.shiftEnableSnap && !place.isHoldingShift)
		{
			return;
		}
		if (this.shiftDisableSnap && place.isHoldingShift)
		{
			return;
		}
		Vector3 vector = place.position + place.rotation * this.worldPosition;
		Quaternion rotation = place.rotation;
		List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(vector, this.outerRadius * 2f, list, -1, QueryTriggerInteraction.Collide);
		Vector3 position = Vector3.zero;
		float num = float.MaxValue;
		Vector3 position2 = place.position;
		Quaternion rotation2 = Quaternion.identity;
		foreach (global::BaseEntity baseEntity in list)
		{
			if (baseEntity.isServer == this.isServer)
			{
				global::AttractionPoint[] array = this.prefabAttribute.FindAll<global::AttractionPoint>(baseEntity.prefabID);
				if (array != null)
				{
					foreach (global::AttractionPoint attractionPoint in array)
					{
						if (!(attractionPoint.groupName != this.groupName))
						{
							Vector3 a = baseEntity.transform.position + baseEntity.transform.rotation * attractionPoint.worldPosition;
							float magnitude = (a - vector).magnitude;
							if (this.ignoreRotationForRadiusCheck)
							{
								Vector3 vector2 = baseEntity.transform.TransformPoint(Vector3.LerpUnclamped(Vector3.zero, attractionPoint.worldPosition.WithY(0f), 2f));
								float num2 = Vector3.Distance(vector2, position2);
								if (num2 < num)
								{
									num = num2;
									position = vector2;
									rotation2 = baseEntity.transform.rotation;
								}
							}
							if (magnitude <= this.outerRadius)
							{
								Quaternion b = (this.lockRotation && this.bypassPlayerRotation) ? (baseEntity.transform.rotation * attractionPoint.localRotation) : UnityEngine.QuaternionEx.LookRotationWithOffset(this.worldPosition, a - place.position, Vector3.up);
								float num3 = Mathf.InverseLerp(this.outerRadius, this.innerRadius, magnitude);
								if (this.lockRotation)
								{
									num3 = 1f;
								}
								if (this.lockRotation)
								{
									if (this.bypassPlayerRotation)
									{
										place.rotation = baseEntity.transform.rotation * attractionPoint.localRotation;
									}
									else
									{
										Vector3 vector3 = place.rotation.eulerAngles;
										vector3 -= new Vector3(vector3.x % 90f, vector3.y % 90f, vector3.z % 90f);
										place.rotation = Quaternion.Euler(vector3 + baseEntity.transform.eulerAngles);
									}
								}
								else
								{
									place.rotation = Quaternion.Lerp(place.rotation, b, num3);
								}
								vector = place.position + place.rotation * this.worldPosition;
								Vector3 a2 = a - vector;
								place.position += a2 * num3;
							}
						}
					}
				}
			}
		}
		if (num < 3.4028235E+38f && this.ignoreRotationForRadiusCheck)
		{
			place.position = position;
			place.rotation = rotation2;
		}
		if (this.applyPostRotationSnapping)
		{
			Quaternion rotation3 = place.rotation;
			float num4 = float.MaxValue;
			foreach (float y in global::SocketMod_Attraction.PostSnapRotations)
			{
				Quaternion quaternion = place.rotation * Quaternion.Euler(0f, y, 0f);
				float num5 = Quaternion.Angle(quaternion, rotation);
				if (num5 < num4)
				{
					num4 = num5;
					rotation3 = quaternion;
				}
			}
			if (num4 < 3.4028235E+38f)
			{
				place.rotation = rotation3;
			}
		}
		Pool.FreeUnmanaged<global::BaseEntity>(ref list);
	}

	// Token: 0x04002C0C RID: 11276
	public float outerRadius = 1f;

	// Token: 0x04002C0D RID: 11277
	public float innerRadius = 0.1f;

	// Token: 0x04002C0E RID: 11278
	public string groupName = "wallbottom";

	// Token: 0x04002C0F RID: 11279
	public bool lockRotation;

	// Token: 0x04002C10 RID: 11280
	public bool bypassPlayerRotation;

	// Token: 0x04002C11 RID: 11281
	public bool ignoreRotationForRadiusCheck;

	// Token: 0x04002C12 RID: 11282
	public bool shiftDisableSnap = true;

	// Token: 0x04002C13 RID: 11283
	public bool shiftEnableSnap;

	// Token: 0x04002C14 RID: 11284
	public bool applyPostRotationSnapping;

	// Token: 0x04002C15 RID: 11285
	private static float[] PostSnapRotations = new float[]
	{
		0f,
		90f,
		180f,
		270f
	};
}
