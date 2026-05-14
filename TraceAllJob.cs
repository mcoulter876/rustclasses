using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace HitBoxSystemJobs
{
	// Token: 0x0200159C RID: 5532
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct TraceAllJob : IJobFor
	{
		// Token: 0x06007BC4 RID: 31684 RVA: 0x002BAE74 File Offset: 0x002B9074
		public void Execute(int index)
		{
			global::HitboxSystem.HitboxShape.JobStruct jobStruct = this.Shapes[index];
			RaycastHit value2;
			bool value = TraceAllJob.Trace(jobStruct, this.ray, out value2, this.forgiveness, this.maxDist);
			this.DidHits[index] = value;
			this.Hits[index] = value2;
		}

		// Token: 0x06007BC5 RID: 31685 RVA: 0x002BAEC4 File Offset: 0x002B90C4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool Trace(in global::HitboxSystem.HitboxShape.JobStruct shape, Ray ray, out RaycastHit hit, float forgivness = 0f, float maxDistance = float.PositiveInfinity)
		{
			Matrix4x4 matrix4x = shape.inverseTransform;
			ray.origin = matrix4x.MultiplyPoint3x4(ray.origin);
			matrix4x = shape.inverseTransform;
			ray.direction = matrix4x.MultiplyVector(ray.direction);
			if (shape.type == global::HitboxDefinition.Type.BOX)
			{
				AABB aabb = new AABB(Vector3.zero, shape.size);
				if (!aabb.Trace(ray, out hit, forgivness, maxDistance))
				{
					return false;
				}
			}
			else
			{
				Capsule capsule = new Capsule(Vector3.zero, shape.size.x, shape.size.y * 0.5f);
				if (!capsule.Trace(ray, out hit, forgivness, maxDistance))
				{
					return false;
				}
			}
			matrix4x = shape.transform;
			hit.point = matrix4x.MultiplyPoint3x4(hit.point);
			matrix4x = shape.transform;
			hit.normal = matrix4x.MultiplyVector(hit.normal);
			return true;
		}

		// Token: 0x0400765C RID: 30300
		public NativeArray<global::HitboxSystem.HitboxShape.JobStruct>.ReadOnly Shapes;

		// Token: 0x0400765D RID: 30301
		[WriteOnly]
		public NativeArray<bool> DidHits;

		// Token: 0x0400765E RID: 30302
		[WriteOnly]
		public NativeArray<RaycastHit> Hits;

		// Token: 0x0400765F RID: 30303
		public Ray ray;

		// Token: 0x04007660 RID: 30304
		public float maxDist;

		// Token: 0x04007661 RID: 30305
		public float forgiveness;
	}
}
