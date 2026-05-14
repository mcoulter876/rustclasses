using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02001669 RID: 5737
	public class FImp_ColliderData_CharacterCapsule : FImp_ColliderData_Base
	{
		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06008101 RID: 33025 RVA: 0x002D8A5C File Offset: 0x002D6C5C
		// (set) Token: 0x06008102 RID: 33026 RVA: 0x002D8A64 File Offset: 0x002D6C64
		public CharacterController Capsule { get; private set; }

		// Token: 0x06008103 RID: 33027 RVA: 0x002D8A70 File Offset: 0x002D6C70
		public FImp_ColliderData_CharacterCapsule(CharacterController collider)
		{
			this.Is2D = false;
			base.Transform = collider.transform;
			base.Collider = collider;
			base.Transform = collider.transform;
			this.Capsule = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Capsule;
			FImp_ColliderData_CharacterCapsule.CalculateCapsuleParameters(this.Capsule, ref this.Direction, ref this.radius, ref this.scaleFactor);
			this.RefreshColliderData();
		}

		// Token: 0x06008104 RID: 33028 RVA: 0x002D8ADC File Offset: 0x002D6CDC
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
			else if (this.preRadius != this.Capsule.radius || !this.previousScale.VIsSame(base.Transform.lossyScale))
			{
				FImp_ColliderData_CharacterCapsule.CalculateCapsuleParameters(this.Capsule, ref this.Direction, ref this.radius, ref this.scaleFactor);
			}
			if (flag)
			{
				FImp_ColliderData_CharacterCapsule.GetCapsuleHeadsPositions(this.Capsule, ref this.Top, ref this.Bottom, this.Direction, this.radius, this.scaleFactor);
			}
			base.RefreshColliderData();
			this.previousPosition = base.Transform.position;
			this.previousRotation = base.Transform.rotation;
			this.previousScale = base.Transform.lossyScale;
			this.preRadius = this.Capsule.radius;
		}

		// Token: 0x06008105 RID: 33029 RVA: 0x002D8BEC File Offset: 0x002D6DEC
		public override bool PushIfInside(ref Vector3 point, float pointRadius, Vector3 pointOffset)
		{
			return FImp_ColliderData_CharacterCapsule.PushOutFromCapsuleCollider(pointRadius, ref point, this.Top, this.Bottom, this.radius, pointOffset, false);
		}

		// Token: 0x06008106 RID: 33030 RVA: 0x002D8C0C File Offset: 0x002D6E0C
		public static bool PushOutFromCapsuleCollider(float segmentColliderRadius, ref Vector3 segmentPos, Vector3 capSphereCenter1, Vector3 capSphereCenter2, float capsuleRadius, Vector3 segmentOffset, bool is2D = false)
		{
			float num = capsuleRadius + segmentColliderRadius;
			Vector3 vector = capSphereCenter2 - capSphereCenter1;
			Vector3 vector2 = segmentPos + segmentOffset - capSphereCenter1;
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

		// Token: 0x06008107 RID: 33031 RVA: 0x002D8D50 File Offset: 0x002D6F50
		protected static void CalculateCapsuleParameters(CharacterController capsule, ref Vector3 direction, ref float trueRadius, ref float scalerFactor)
		{
			Transform transform = capsule.transform;
			direction = Vector3.up;
			scalerFactor = transform.lossyScale.y;
			float num = (transform.lossyScale.x > transform.lossyScale.z) ? transform.lossyScale.x : transform.lossyScale.z;
			trueRadius = capsule.radius * num;
		}

		// Token: 0x06008108 RID: 33032 RVA: 0x002D8DB8 File Offset: 0x002D6FB8
		protected static void GetCapsuleHeadsPositions(CharacterController capsule, ref Vector3 upper, ref Vector3 bottom, Vector3 direction, float radius, float scalerFactor)
		{
			Vector3 direction2 = direction * (capsule.height / 2f * scalerFactor - radius);
			upper = capsule.transform.position + capsule.transform.TransformDirection(direction2) + capsule.transform.TransformVector(capsule.center);
			Vector3 direction3 = -direction * (capsule.height / 2f * scalerFactor - radius);
			bottom = capsule.transform.position + capsule.transform.TransformDirection(direction3) + capsule.transform.TransformVector(capsule.center);
		}

		// Token: 0x04007B16 RID: 31510
		private Vector3 Top;

		// Token: 0x04007B17 RID: 31511
		private Vector3 Bottom;

		// Token: 0x04007B18 RID: 31512
		private Vector3 Direction;

		// Token: 0x04007B19 RID: 31513
		private float radius;

		// Token: 0x04007B1A RID: 31514
		private float scaleFactor;

		// Token: 0x04007B1B RID: 31515
		private float preRadius;
	}
}
