using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace GenerateErosionJobs
{
	// Token: 0x0200148A RID: 5258
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct RefillOceanJob : IJobParallelFor
	{
		// Token: 0x06007737 RID: 30519 RVA: 0x0029EE14 File Offset: 0x0029D014
		public void Execute(int index)
		{
			int index2 = this.OceanIndices[index];
			float num = this.HeightMap[index2];
			this.WaterMap[index2] = this.OceanLevel - num;
		}

		// Token: 0x0400710F RID: 28943
		public NativeArray<int>.ReadOnly OceanIndices;

		// Token: 0x04007110 RID: 28944
		public NativeArray<float>.ReadOnly HeightMap;

		// Token: 0x04007111 RID: 28945
		[WriteOnly]
		[NativeDisableParallelForRestriction]
		public NativeArray<float> WaterMap;

		// Token: 0x04007112 RID: 28946
		public float OceanLevel;
	}
}
