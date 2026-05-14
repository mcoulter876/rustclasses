using System;
using UnityEngine;

// Token: 0x020012D5 RID: 4821
public static class Ballistics
{
	// Token: 0x06007093 RID: 28819 RVA: 0x0027E020 File Offset: 0x0027C220
	public static Vector3 GetAimToTarget(Vector3 origin, Vector3 target, float speed, float maxAngle, float idealGravity, out float requiredGravity)
	{
		return global::Ballistics.GetAimToTarget(origin, target, speed, maxAngle, idealGravity, 0f, out requiredGravity);
	}

	// Token: 0x06007094 RID: 28820 RVA: 0x0027E034 File Offset: 0x0027C234
	public static Vector3 GetAimToTarget(Vector3 origin, Vector3 target, float speed, float maxAngle, float idealGravity, float minRange, out float requiredGravity)
	{
		requiredGravity = idealGravity;
		Vector3 vector = target - origin;
		float num = vector.Magnitude2D();
		float y = vector.y;
		float num2 = Mathf.Sqrt(speed * speed * speed * speed - requiredGravity * (requiredGravity * (num * num) + 2f * y * speed * speed));
		float num3 = Mathf.Atan((speed * speed + num2) / (requiredGravity * num)) * 57.29578f;
		float num4 = Mathf.Clamp(num3, 0f, 90f);
		if (float.IsNaN(num3))
		{
			num4 = 45f;
			requiredGravity = global::Ballistics.ProjectileDistToGravity(num, y, num4, speed);
		}
		else if (num3 > maxAngle)
		{
			num4 = maxAngle;
			requiredGravity = global::Ballistics.ProjectileDistToGravity(Mathf.Max(num, minRange), y, num4, speed);
		}
		vector.Normalize();
		vector.y = 0f;
		Vector3 axis = Vector3.Cross(vector, Vector3.up);
		return Quaternion.AngleAxis(num4, axis) * vector;
	}

	// Token: 0x06007095 RID: 28821 RVA: 0x0027E11C File Offset: 0x0027C31C
	public static bool TryGetPhysicsProjectileHitPos(Vector3 origin, Vector3 direction, float speed, float gravity, out Vector3 result, float flightTimePerUpwardCheck = 2f, float flightTimePerDownwardCheck = 0.66f, float maxRays = 128f, global::BaseNetworkable owner = null)
	{
		global::Ballistics.TheoreticalProjectile theoreticalProjectile = new global::Ballistics.TheoreticalProjectile(origin, direction * speed, gravity);
		int num = 0;
		float dt = (theoreticalProjectile.forward.y > 0f) ? flightTimePerUpwardCheck : flightTimePerDownwardCheck;
		while (!global::Ballistics.NextRayHitSomething(ref theoreticalProjectile, dt, owner) && (float)num < maxRays)
		{
			num++;
		}
		result = theoreticalProjectile.pos;
		return (float)num < maxRays;
	}

	// Token: 0x06007096 RID: 28822 RVA: 0x0027E180 File Offset: 0x0027C380
	public static Vector3 GetBulletHitPoint(Vector3 origin, Vector3 direction, global::BaseEntity ignoreEntity = null)
	{
		return global::Ballistics.GetBulletHitPoint(new Ray(origin, direction), ignoreEntity);
	}

	// Token: 0x06007097 RID: 28823 RVA: 0x0027E190 File Offset: 0x0027C390
	public static Vector3 GetBulletHitPoint(Ray aimRay, global::BaseEntity ignoreEntity = null)
	{
		RaycastHit raycastHit;
		if (global::GamePhysics.Trace(aimRay, 0f, out raycastHit, 300f, 1220225809, QueryTriggerInteraction.UseGlobal, ignoreEntity))
		{
			return raycastHit.point;
		}
		return aimRay.origin + aimRay.direction * 300f;
	}

	// Token: 0x06007098 RID: 28824 RVA: 0x0027E1E0 File Offset: 0x0027C3E0
	private static bool NextRayHitSomething(ref global::Ballistics.TheoreticalProjectile projectile, float dt, global::BaseNetworkable owner)
	{
		float gravity = projectile.gravity;
		Vector3 pos = projectile.pos;
		float d = projectile.forward.MagnitudeXZ() * dt;
		float y = projectile.forward.y * dt + gravity * dt * dt * 0.5f;
		Vector2 vector = projectile.forward.XZ2D().normalized * d;
		Vector3 b = new Vector3(vector.x, y, vector.y);
		projectile.pos += b;
		float y2 = projectile.forward.y + gravity * dt;
		projectile.forward.y = y2;
		RaycastHit hit;
		if (Physics.Linecast(pos, projectile.pos, out hit, 1084293393, QueryTriggerInteraction.Ignore))
		{
			projectile.pos = hit.point;
			global::BaseEntity entity = hit.GetEntity();
			bool flag = entity != null && entity.EqualNetID(owner);
			if (flag)
			{
				projectile.pos += projectile.forward * 1f;
			}
			return !flag;
		}
		return false;
	}

	// Token: 0x06007099 RID: 28825 RVA: 0x0027E2F8 File Offset: 0x0027C4F8
	private static float ProjectileDistToGravity(float x, float y, float θ, float v)
	{
		float num = θ * 0.017453292f;
		float num2 = (v * v * x * Mathf.Sin(2f * num) - 2f * v * v * y * Mathf.Cos(num) * Mathf.Cos(num)) / (x * x);
		if (float.IsNaN(num2) || num2 < 0.01f)
		{
			num2 = -Physics.gravity.y;
		}
		return num2;
	}

	// Token: 0x020012D6 RID: 4822
	private struct TheoreticalProjectile
	{
		// Token: 0x0600709A RID: 28826 RVA: 0x0027E35C File Offset: 0x0027C55C
		public TheoreticalProjectile(Vector3 pos, Vector3 forward, float gravity)
		{
			this.pos = pos;
			this.forward = forward;
			this.gravity = gravity;
		}

		// Token: 0x04006905 RID: 26885
		public Vector3 pos;

		// Token: 0x04006906 RID: 26886
		public Vector3 forward;

		// Token: 0x04006907 RID: 26887
		public float gravity;
	}
}
