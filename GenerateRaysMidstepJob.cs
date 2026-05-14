using System;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

namespace ProjectileJobs
{
	// Token: 0x020015C2 RID: 5570
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct GenerateRaysMidstepJob : IJobParallelForTransform
	{
		// Token: 0x06007BFB RID: 31739 RVA: 0x002BC198 File Offset: 0x002BA398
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
			Vector3 position = this.PositionData[index];
			this.Out[index] = RayGenUtil.GenerateRayGenOutput(transform, rayGenBatchData, position, this.Time, this.DeltaTime, this.IsClientDemo);
		}

		// Token: 0x040076E4 RID: 30436
		public NativeArray<Vector3>.ReadOnly PositionData;

		// Token: 0x040076E5 RID: 30437
		public NativeHashSet<int>.ReadOnly Indices;

		// Token: 0x040076E6 RID: 30438
		public NativeArray<RayGenBatchData>.ReadOnly Data;

		// Token: 0x040076E7 RID: 30439
		public NativeArray<RayGenOutput> Out;

		// Token: 0x040076E8 RID: 30440
		public float Time;

		// Token: 0x040076E9 RID: 30441
		public float DeltaTime;

		// Token: 0x040076EA RID: 30442
		public bool IsClientDemo;
	}
}
