using System;
using UnityEngine;
using UnityEngine.Jobs;

namespace ProjectileJobs
{
	// Token: 0x020015C0 RID: 5568
	public static class RayGenUtil
	{
		// Token: 0x06007BF9 RID: 31737 RVA: 0x002BC020 File Offset: 0x002BA220
		public static RayGenOutput GenerateRayGenOutput(TransformAccess transform, in RayGenBatchData data, Vector3 position, float time, float deltaTime, bool isClientDemo)
		{
			Vector3 a = data.CurrentVelocity;
			if (data.SwimScale != Vector3.zero)
			{
				Vector3 swimSpeed = data.SwimSpeed;
				Vector3 swimScale = data.SwimScale;
				float num = time + data.SwimRandom;
				Vector3 vector = new Vector3(Mathf.Sin(num * swimSpeed.x) * swimScale.x, Mathf.Cos(num * swimSpeed.y) * swimScale.y, Mathf.Sin(num * swimSpeed.z) * swimScale.z);
				vector = Quaternion.Inverse(transform.rotation) * vector;
				a += vector;
			}
			Vector3 a2 = a * deltaTime;
			float magnitude = a2.magnitude;
			float d = 1f / magnitude;
			Vector3 vector2 = a2 * d;
			if (isClientDemo && vector2.IsNaNOrInfinity())
			{
				vector2 = Vector3.zero;
			}
			return new RayGenOutput
			{
				Ray = new Ray(position, vector2),
				MaxDistance = magnitude
			};
		}
	}
}
