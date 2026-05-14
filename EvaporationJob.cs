using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace GenerateErosionJobs
{
	// Token: 0x02001481 RID: 5249
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct EvaporationJob : IJobParallelFor
	{
		// Token: 0x0600772D RID: 30509 RVA: 0x0029E540 File Offset: 0x0029C740
		public void Execute(int index)
		{
			ref NativeArray<float> ptr = ref this.WaterMap;
			ptr[index] *= 1f - this.EvaporationRate * this.DT;
		}

		// Token: 0x040070D8 RID: 28888
		public NativeArray<float> WaterMap;

		// Token: 0x040070D9 RID: 28889
		public float DT;

		// Token: 0x040070DA RID: 28890
		public float EvaporationRate;
	}
}
