using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x0200166B RID: 5739
	public class FImp_ColliderData_Sphere : FImp_ColliderData_Base
	{
		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06008112 RID: 33042 RVA: 0x002D9678 File Offset: 0x002D7878
		// (set) Token: 0x06008113 RID: 33043 RVA: 0x002D9680 File Offset: 0x002D7880
		public SphereCollider Sphere { get; private set; }

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06008114 RID: 33044 RVA: 0x002D968C File Offset: 0x002D788C
		// (set) Token: 0x06008115 RID: 33045 RVA: 0x002D9694 File Offset: 0x002D7894
		public CircleCollider2D Sphere2D { get; private set; }

		// Token: 0x06008116 RID: 33046 RVA: 0x002D96A0 File Offset: 0x002D78A0
		public FImp_ColliderData_Sphere(SphereCollider collider)
		{
			this.Is2D = false;
			base.Transform = collider.transform;
			base.Collider = collider;
			this.Sphere = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Sphere;
			this.RefreshColliderData();
		}

		// Token: 0x06008117 RID: 33047 RVA: 0x002D96D8 File Offset: 0x002D78D8
		public FImp_ColliderData_Sphere(CircleCollider2D collider)
		{
			this.Is2D = true;
			base.Transform = collider.transform;
			base.Collider2D = collider;
			this.Sphere2D = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Sphere;
			this.RefreshColliderData();
		}

		// Token: 0x06008118 RID: 33048 RVA: 0x002D9710 File Offset: 0x002D7910
		public override void RefreshColliderData()
		{
			if (base.IsStatic)
			{
				return;
			}
			if (this.Sphere2D == null)
			{
				this.SphereRadius = FImp_ColliderData_Sphere.CalculateTrueRadiusOfSphereCollider(this.Sphere.transform, this.Sphere.radius);
				base.RefreshColliderData();
				return;
			}
			this.SphereRadius = FImp_ColliderData_Sphere.CalculateTrueRadiusOfSphereCollider(this.Sphere2D.transform, this.Sphere2D.radius);
			base.RefreshColliderData();
		}

		// Token: 0x06008119 RID: 33049 RVA: 0x002D9784 File Offset: 0x002D7984
		public override bool PushIfInside(ref Vector3 point, float pointRadius, Vector3 pointOffset)
		{
			if (!this.Is2D)
			{
				return FImp_ColliderData_Sphere.PushOutFromSphereCollider(this.Sphere, pointRadius, ref point, this.SphereRadius, pointOffset);
			}
			return FImp_ColliderData_Sphere.PushOutFromSphereCollider(this.Sphere2D, pointRadius, ref point, this.SphereRadius, pointOffset);
		}

		// Token: 0x0600811A RID: 33050 RVA: 0x002D97B8 File Offset: 0x002D79B8
		public static bool PushOutFromSphereCollider(SphereCollider sphere, float segmentColliderRadius, ref Vector3 segmentPos, Vector3 segmentOffset)
		{
			return FImp_ColliderData_Sphere.PushOutFromSphereCollider(sphere, segmentColliderRadius, ref segmentPos, FImp_ColliderData_Sphere.CalculateTrueRadiusOfSphereCollider(sphere), segmentOffset);
		}

		// Token: 0x0600811B RID: 33051 RVA: 0x002D97CC File Offset: 0x002D79CC
		public static bool PushOutFromSphereCollider(SphereCollider sphere, float segmentColliderRadius, ref Vector3 segmentPos, float collidingSphereRadius, Vector3 segmentOffset)
		{
			Vector3 vector = sphere.transform.position + sphere.transform.TransformVector(sphere.center);
			float num = collidingSphereRadius + segmentColliderRadius;
			Vector3 a = segmentPos + segmentOffset - vector;
			float sqrMagnitude = a.sqrMagnitude;
			if (sqrMagnitude > 0f && sqrMagnitude < num * num)
			{
				segmentPos = vector - segmentOffset + a * (num / Mathf.Sqrt(sqrMagnitude));
				return true;
			}
			return false;
		}

		// Token: 0x0600811C RID: 33052 RVA: 0x002D9850 File Offset: 0x002D7A50
		public static bool PushOutFromSphereCollider(CircleCollider2D sphere, float segmentColliderRadius, ref Vector3 segmentPos, float collidingSphereRadius, Vector3 segmentOffset)
		{
			Vector3 vector = sphere.transform.position + sphere.transform.TransformVector(sphere.offset);
			vector.z = 0f;
			float num = collidingSphereRadius + segmentColliderRadius;
			Vector3 a = segmentPos;
			a.z = 0f;
			Vector3 a2 = a + segmentOffset - vector;
			float sqrMagnitude = a2.sqrMagnitude;
			if (sqrMagnitude > 0f && sqrMagnitude < num * num)
			{
				segmentPos = vector - segmentOffset + a2 * (num / Mathf.Sqrt(sqrMagnitude));
				return true;
			}
			return false;
		}

		// Token: 0x0600811D RID: 33053 RVA: 0x002D98F4 File Offset: 0x002D7AF4
		public static float CalculateTrueRadiusOfSphereCollider(SphereCollider sphere)
		{
			return FImp_ColliderData_Sphere.CalculateTrueRadiusOfSphereCollider(sphere.transform, sphere.radius);
		}

		// Token: 0x0600811E RID: 33054 RVA: 0x002D9908 File Offset: 0x002D7B08
		public static float CalculateTrueRadiusOfSphereCollider(CircleCollider2D sphere)
		{
			return FImp_ColliderData_Sphere.CalculateTrueRadiusOfSphereCollider(sphere.transform, sphere.radius);
		}

		// Token: 0x0600811F RID: 33055 RVA: 0x002D991C File Offset: 0x002D7B1C
		public static float CalculateTrueRadiusOfSphereCollider(Transform transform, float componentRadius)
		{
			float result;
			if (transform.lossyScale.x > transform.lossyScale.y)
			{
				if (transform.lossyScale.x > transform.lossyScale.z)
				{
					result = componentRadius * transform.lossyScale.x;
				}
				else
				{
					result = componentRadius * transform.lossyScale.z;
				}
			}
			else if (transform.lossyScale.y > transform.lossyScale.z)
			{
				result = componentRadius * transform.lossyScale.y;
			}
			else
			{
				result = componentRadius * transform.lossyScale.z;
			}
			return result;
		}

		// Token: 0x04007B22 RID: 31522
		private float SphereRadius;
	}
}
