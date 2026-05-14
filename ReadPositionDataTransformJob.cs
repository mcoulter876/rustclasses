using System;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

namespace ProjectileJobs
{
	// Token: 0x020015BB RID: 5563
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct ReadPositionDataTransformJob : IJobParallelForTransform
	{
		// Token: 0x06007BF7 RID: 31735 RVA: 0x002BBF54 File Offset: 0x002BA154
		public void Execute(int index, TransformAccess transform)
		{
			if (!transform.isValid)
			{
				return;
			}
			this.Positions[index] = transform.position;
		}

		// Token: 0x040076CE RID: 30414
		public NativeArray<Vector3> Positions;
	}
}
