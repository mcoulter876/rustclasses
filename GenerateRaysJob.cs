using System;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

namespace ProjectileJobs
{
	// Token: 0x020015C1 RID: 5569
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct GenerateRaysJob : IJobParallelForTransform
	{
		// Token: 0x06007BFA RID: 31738 RVA: 0x002BC124 File Offset: 0x002BA324
		public void Execute(int index, TransformAccess transform)
		{
			if (!transform.isValid)
			{
				return;
			}
			if (!this.Indices.Contains(index))
			{
				return;
			}
			RayGenBatchData rayGenBatchData = this.Data[index];
			Vector3 position = this.PositionData[index] = transform.position;
			this.Out[index] = RayGenUtil.GenerateRayGenOutput(transform, rayGenBatchData, position, this.Time, this.DeltaTime, this.IsClientDemo);
		}

		// Token: 0x040076DD RID: 30429
		public NativeHashSet<int>.ReadOnly Indices;

		// Token: 0x040076DE RID: 30430
		public NativeArray<RayGenBatchData>.ReadOnly Data;

		// Token: 0x040076DF RID: 30431
		public NativeArray<Vector3> PositionData;

		// Token: 0x040076E0 RID: 30432
		public NativeArray<RayGenOutput> Out;

		// Token: 0x040076E1 RID: 30433
		public float Time;

		// Token: 0x040076E2 RID: 30434
		public float DeltaTime;

		// Token: 0x040076E3 RID: 30435
		public bool IsClientDemo;
	}
}
