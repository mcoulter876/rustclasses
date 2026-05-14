using System;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

namespace ProjectileJobs
{
	// Token: 0x020015C3 RID: 5571
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct PosRotReadJob : IJobParallelForTransform
	{
		// Token: 0x06007BFC RID: 31740 RVA: 0x002BC200 File Offset: 0x002BA400
		public void Execute(int index, TransformAccess transform)
		{
			if (!transform.isValid)
			{
				return;
			}
			Vector3 value;
			Quaternion value2;
			transform.GetPositionAndRotation(out value, out value2);
			this.Positions[index] = value;
			this.Rotations[index] = value2;
		}

		// Token: 0x040076EB RID: 30443
		public NativeArray<Vector3> Positions;

		// Token: 0x040076EC RID: 30444
		public NativeArray<Quaternion> Rotations;
	}
}
