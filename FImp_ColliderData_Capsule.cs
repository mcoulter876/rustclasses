using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02001668 RID: 5736
	public class FImp_ColliderData_Capsule : FImp_ColliderData_Base
	{
		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x060080F1 RID: 33009 RVA: 0x002D81FC File Offset: 0x002D63FC
		// (set) Token: 0x060080F2 RID: 33010 RVA: 0x002D8204 File Offset: 0x002D6404
		public CapsuleCollider Capsule { get; private set; }

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x060080F3 RID: 33011 RVA: 0x002D8210 File Offset: 0x002D6410
		// (set) Token: 0x060080F4 RID: 33012 RVA: 0x002D8218 File Offset: 0x002D6418
		public CapsuleCollider2D Capsule2D { get; private set; }

		// Token: 0x060080F5 RID: 33013 RVA: 0x002D8224 File Offset: 0x002D6424
		public FImp_ColliderData_Capsule(CapsuleCollider collider)
		{
			this.Is2D = false;
			base.Transform = collider.transform;
			base.Collider = collider;
			base.Transform = collider.transform;
			this.Capsule = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Capsule;
			FImp_ColliderData_Capsule.CalculateCapsuleParameters(this.Capsule, ref this.Direction, ref this.radius, ref this.scaleFactor);
			this.RefreshColliderData();
		}

		// Token: 0x060080F6 RID: 33014 RVA: 0x002D8290 File Offset: 0x002D6490
		public FImp_ColliderData_Capsule(CapsuleCollider2D collider)
		{
			this.Is2D = true;
			base.Transform = collider.transform;
			base.Collider2D = collider;
			base.Transform = collider.transform;
			this.Capsule2D = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Capsule;
			FImp_ColliderData_Capsule.CalculateCapsuleParameters(this.Capsule2D, ref this.Direction, ref this.radius, ref this.scaleFactor);
			this.RefreshColliderData();
		}

		// Token: 0x060080F7 RID: 33015 RVA: 0x002D82FC File Offset: 0x002D64FC
		public override void RefreshColliderData()
		{
			if (base.IsStatic)
			{
				return;
			}
			bool flag = false;
			if (!this.previousPosition.VIsSame(base.Transform.position))
			{
				flag = true;
			}
			else if (!base.Transform.rotation.QIsSame(this.previousRotation))
			{
				flag = true;
			}
			else if (!this.Is2D)
			{
				if (this.preRadius != this.Capsule.radius || !this.previousScale.VIsSame(base.Transform.lossyScale))
				{
					FImp_ColliderData_Capsule.CalculateCapsuleParameters(this.Capsule, ref this.Direction, ref this.radius, ref this.scaleFactor);
				}
			}
			else if (this.preRadius != FImp_ColliderData_Capsule.GetCapsule2DRadius(this.Capsule2D) || !this.previousScale.VIsSame(base.Transform.lossyScale))
			{
				FImp_ColliderData_Capsule.CalculateCapsuleParameters(this.Capsule2D, ref this.Direction, ref this.radius, ref this.scaleFactor);
			}
			if (flag)
			{
				if (!this.Is2D)
				{
					FImp_ColliderData_Capsule.GetCapsuleHeadsPositions(this.Capsule, ref this.Top, ref this.Bottom, this.Direction, this.radius, this.scaleFactor);
				}
				else
				{
					FImp_ColliderData_Capsule.GetCapsuleHeadsPositions(this.Capsule2D, ref this.Top, ref this.Bottom, this.Direction, this.radius, this.scaleFactor);
				}
			}
			base.RefreshColliderData();
			this.previousPosition = base.Transform.position;
			this.previousRotation = base.Transform.rotation;
			this.previousScale = base.Transform.lossyScale;
			if (!this.Is2D)
			{
				this.preRadius = this.Capsule.radius;
				return;
			}
			this.preRadius = FImp_ColliderData_Capsule.GetCapsule2DRadius(this.Capsule2D);
		}

		// Token: 0x060080F8 RID: 33016 RVA: 0x002D84B0 File Offset: 0x002D66B0
		public override bool PushIfInside(ref Vector3 point, float pointRadius, Vector3 pointOffset)
		{
			return FImp_ColliderData_Capsule.PushOutFromCapsuleCollider(pointRadius, ref point, this.Top, this.Bottom, this.radius, pointOffset, this.Is2D);
		}

		// Token: 0x060080F9 RID: 33017 RVA: 0x002D84D4 File Offset: 0x002D66D4
		public static bool PushOutFromCapsuleCollider(CapsuleCollider capsule, float segmentColliderRadius, ref Vector3 pos, Vector3 segmentOffset)
		{
			Vector3 zero = Vector3.zero;
			float capsuleRadius = capsule.radius;
			float scalerFactor = 1f;
			FImp_ColliderData_Capsule.CalculateCapsuleParameters(capsule, ref zero, ref capsuleRadius, ref scalerFactor);
			Vector3 zero2 = Vector3.zero;
			Vector3 zero3 = Vector3.zero;
			FImp_ColliderData_Capsule.GetCapsuleHeadsPositions(capsule, ref zero2, ref zero3, zero, capsuleRadius, scalerFactor);
			return FImp_ColliderData_Capsule.PushOutFromCapsuleCollider(segmentColliderRadius, ref pos, zero2, zero3, capsuleRadius, segmentOffset, false);
		}

		// Token: 0x060080FA RID: 33018 RVA: 0x002D8528 File Offset: 0x002D6728
		public static bool PushOutFromCapsuleCollider(float segmentColliderRadius, ref Vector3 segmentPos, Vector3 capSphereCenter1, Vector3 capSphereCenter2, float capsuleRadius, Vector3 segmentOffset, bool is2D = false)
		{
			float num = capsuleRadius + segmentColliderRadius;
			Vector3 vector = capSphereCenter2 - capSphereCenter1;
			Vector3 vector2 = segmentPos + segmentOffset - capSphereCenter1;
			if (is2D)
			{
				vector.z = 0f;
				vector2.z = 0f;
			}
			float num2 = Vector3.Dot(vector2, vector);
			if (num2 <= 0f)
			{
				float sqrMagnitude = vector2.sqrMagnitude;
				if (sqrMagnitude > 0f && sqrMagnitude < num * num)
				{
					segmentPos = capSphereCenter1 - segmentOffset + vector2 * (num / Mathf.Sqrt(sqrMagnitude));
					return true;
				}
			}
			else
			{
				float sqrMagnitude2 = vector.sqrMagnitude;
				if (num2 >= sqrMagnitude2)
				{
					vector2 = segmentPos + segmentOffset - capSphereCenter2;
					float sqrMagnitude3 = vector2.sqrMagnitude;
					if (sqrMagnitude3 > 0f && sqrMagnitude3 < num * num)
					{
						segmentPos = capSphereCenter2 - segmentOffset + vector2 * (num / Mathf.Sqrt(sqrMagnitude3));
						return true;
					}
				}
				else if (sqrMagnitude2 > 0f)
				{
					vector2 -= vector * (num2 / sqrMagnitude2);
					float sqrMagnitude4 = vector2.sqrMagnitude;
					if (sqrMagnitude4 > 0f && sqrMagnitude4 < num * num)
					{
						float num3 = Mathf.Sqrt(sqrMagnitude4);
						segmentPos += vector2 * ((num - num3) / num3);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060080FB RID: 33019 RVA: 0x002D8688 File Offset: 0x002D6888
		protected static void CalculateCapsuleParameters(CapsuleCollider capsule, ref Vector3 direction, ref float trueRadius, ref float scalerFactor)
		{
			Transform transform = capsule.transform;
			float num;
			if (capsule.direction == 1)
			{
				direction = Vector3.up;
				scalerFactor = transform.lossyScale.y;
				num = ((transform.lossyScale.x > transform.lossyScale.z) ? transform.lossyScale.x : transform.lossyScale.z);
			}
			else if (capsule.direction == 0)
			{
				direction = Vector3.right;
				scalerFactor = transform.lossyScale.x;
				num = ((transform.lossyScale.y > transform.lossyScale.z) ? transform.lossyScale.y : transform.lossyScale.z);
			}
			else
			{
				direction = Vector3.forward;
				scalerFactor = transform.lossyScale.z;
				num = ((transform.lossyScale.y > transform.lossyScale.x) ? transform.lossyScale.y : transform.lossyScale.x);
			}
			trueRadius = capsule.radius * num;
		}

		// Token: 0x060080FC RID: 33020 RVA: 0x002D879C File Offset: 0x002D699C
		private static float GetCapsule2DRadius(CapsuleCollider2D capsule)
		{
			if (capsule.direction == CapsuleDirection2D.Vertical)
			{
				return capsule.size.x / 2f;
			}
			return capsule.size.y / 2f;
		}

		// Token: 0x060080FD RID: 33021 RVA: 0x002D87CC File Offset: 0x002D69CC
		private static float GetCapsule2DHeight(CapsuleCollider2D capsule)
		{
			if (capsule.direction == CapsuleDirection2D.Vertical)
			{
				return capsule.size.y / 2f;
			}
			return capsule.size.x / 2f;
		}

		// Token: 0x060080FE RID: 33022 RVA: 0x002D87FC File Offset: 0x002D69FC
		protected static void CalculateCapsuleParameters(CapsuleCollider2D capsule, ref Vector3 direction, ref float trueRadius, ref float scalerFactor)
		{
			Transform transform = capsule.transform;
			if (capsule.direction == CapsuleDirection2D.Vertical)
			{
				direction = Vector3.up;
				scalerFactor = transform.lossyScale.y;
				float num = (transform.lossyScale.x > transform.lossyScale.z) ? transform.lossyScale.x : transform.lossyScale.z;
				trueRadius = capsule.size.x / 2f * num;
				return;
			}
			if (capsule.direction == CapsuleDirection2D.Horizontal)
			{
				direction = Vector3.right;
				scalerFactor = transform.lossyScale.x;
				float num = (transform.lossyScale.y > transform.lossyScale.z) ? transform.lossyScale.y : transform.lossyScale.z;
				trueRadius = capsule.size.y / 2f * num;
			}
		}

		// Token: 0x060080FF RID: 33023 RVA: 0x002D88E0 File Offset: 0x002D6AE0
		protected static void GetCapsuleHeadsPositions(CapsuleCollider capsule, ref Vector3 upper, ref Vector3 bottom, Vector3 direction, float radius, float scalerFactor)
		{
			Vector3 direction2 = direction * (capsule.height / 2f * scalerFactor - radius);
			upper = capsule.transform.position + capsule.transform.TransformDirection(direction2) + capsule.transform.TransformVector(capsule.center);
			Vector3 direction3 = -direction * (capsule.height / 2f * scalerFactor - radius);
			bottom = capsule.transform.position + capsule.transform.TransformDirection(direction3) + capsule.transform.TransformVector(capsule.center);
		}

		// Token: 0x06008100 RID: 33024 RVA: 0x002D8994 File Offset: 0x002D6B94
		protected static void GetCapsuleHeadsPositions(CapsuleCollider2D capsule, ref Vector3 upper, ref Vector3 bottom, Vector3 direction, float radius, float scalerFactor)
		{
			Vector3 direction2 = direction * (FImp_ColliderData_Capsule.GetCapsule2DHeight(capsule) * scalerFactor - radius);
			upper = capsule.transform.position + capsule.transform.TransformDirection(direction2) + capsule.transform.TransformVector(capsule.offset);
			upper.z = 0f;
			Vector3 direction3 = -direction * (FImp_ColliderData_Capsule.GetCapsule2DHeight(capsule) * scalerFactor - radius);
			bottom = capsule.transform.position + capsule.transform.TransformDirection(direction3) + capsule.transform.TransformVector(capsule.offset);
			bottom.z = 0f;
		}

		// Token: 0x04007B0F RID: 31503
		private Vector3 Top;

		// Token: 0x04007B10 RID: 31504
		private Vector3 Bottom;

		// Token: 0x04007B11 RID: 31505
		private Vector3 Direction;

		// Token: 0x04007B12 RID: 31506
		private float radius;

		// Token: 0x04007B13 RID: 31507
		private float scaleFactor;

		// Token: 0x04007B14 RID: 31508
		private float preRadius;
	}
}
