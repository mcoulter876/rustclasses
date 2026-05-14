using System;

namespace UnityEngine
{
	// Token: 0x020014ED RID: 5357
	public static class QuaternionEx
	{
		// Token: 0x06007822 RID: 30754 RVA: 0x002A42F0 File Offset: 0x002A24F0
		public static Quaternion AlignToNormal(this Quaternion rot, Vector3 normal)
		{
			return Quaternion.FromToRotation(Vector3.up, normal) * rot;
		}

		// Token: 0x06007823 RID: 30755 RVA: 0x002A4304 File Offset: 0x002A2504
		public static Quaternion LookRotationWithOffset(Vector3 offset, Vector3 forward, Vector3 up)
		{
			return Quaternion.LookRotation(forward, Vector3.up) * Quaternion.Inverse(Quaternion.LookRotation(offset, Vector3.up));
		}

		// Token: 0x06007824 RID: 30756 RVA: 0x002A4328 File Offset: 0x002A2528
		public static Quaternion LookRotationForcedUp(Vector3 forward, Vector3 up)
		{
			if (forward == up)
			{
				return Quaternion.LookRotation(up);
			}
			Vector3 rhs = Vector3.Cross(forward, up);
			forward = Vector3.Cross(up, rhs);
			return Quaternion.LookRotation(forward, up);
		}

		// Token: 0x06007825 RID: 30757 RVA: 0x002A4360 File Offset: 0x002A2560
		public static Quaternion LookRotationGradient(Vector3 normal, Vector3 up)
		{
			Vector3 rhs = (normal == Vector3.up) ? Vector3.forward : Vector3.Cross(normal, Vector3.up);
			return QuaternionEx.LookRotationForcedUp(Vector3.Cross(normal, rhs), up);
		}

		// Token: 0x06007826 RID: 30758 RVA: 0x002A439C File Offset: 0x002A259C
		public static Quaternion LookRotationNormal(Vector3 normal, Vector3 up = default(Vector3))
		{
			if (up != Vector3.zero)
			{
				return QuaternionEx.LookRotationForcedUp(up, normal);
			}
			if (normal == Vector3.up)
			{
				return QuaternionEx.LookRotationForcedUp(Vector3.forward, normal);
			}
			if (normal == Vector3.down)
			{
				return QuaternionEx.LookRotationForcedUp(Vector3.back, normal);
			}
			if (normal.y == 0f)
			{
				return QuaternionEx.LookRotationForcedUp(Vector3.up, normal);
			}
			Vector3 rhs = Vector3.Cross(normal, Vector3.up);
			return QuaternionEx.LookRotationForcedUp(-Vector3.Cross(normal, rhs), normal);
		}

		// Token: 0x06007827 RID: 30759 RVA: 0x002A4428 File Offset: 0x002A2628
		public static Quaternion EnsureValid(this Quaternion rot, float epsilon = 1E-45f)
		{
			if (Quaternion.Dot(rot, rot) < epsilon)
			{
				return Quaternion.identity;
			}
			return rot;
		}
	}
}
