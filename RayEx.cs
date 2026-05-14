using System;

namespace UnityEngine
{
	// Token: 0x020014EE RID: 5358
	public static class RayEx
	{
		// Token: 0x06007828 RID: 30760 RVA: 0x002A443C File Offset: 0x002A263C
		public static Vector3 ClosestPoint(this Ray ray, Vector3 pos)
		{
			return ray.origin + Vector3.Dot(pos - ray.origin, ray.direction) * ray.direction;
		}

		// Token: 0x06007829 RID: 30761 RVA: 0x002A4470 File Offset: 0x002A2670
		public static float Distance(this Ray ray, Vector3 pos)
		{
			return Vector3.Cross(ray.direction, pos - ray.origin).magnitude;
		}

		// Token: 0x0600782A RID: 30762 RVA: 0x002A44A0 File Offset: 0x002A26A0
		public static float SqrDistance(this Ray ray, Vector3 pos)
		{
			return Vector3.Cross(ray.direction, pos - ray.origin).sqrMagnitude;
		}

		// Token: 0x0600782B RID: 30763 RVA: 0x002A44D0 File Offset: 0x002A26D0
		public static bool IsNaNOrInfinity(this Ray r)
		{
			return r.origin.IsNaNOrInfinity() || r.direction.IsNaNOrInfinity();
		}
	}
}
