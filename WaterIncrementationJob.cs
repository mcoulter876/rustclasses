using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace GenerateErosionJobs
{
	// Token: 0x0200148B RID: 5259
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct WaterIncrementationJob : IJobParallelFor
	{
		// Token: 0x06007738 RID: 30520 RVA: 0x0029EE50 File Offset: 0x0029D050
		public void Execute(int index)
		{
			ref NativeArray<float> ptr = ref this.WaterMap;
			ptr[index] += this.WaterFillRate * this.DT;
		}

		// Token: 0x04007113 RID: 28947
		public NativeArray<float> WaterMap;

		// Token: 0x04007114 RID: 28948
		public float WaterFillRate;

		// Token: 0x04007115 RID: 28949
		public float DT;
	}
}
