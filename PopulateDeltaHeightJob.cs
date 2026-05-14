using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace GenerateErosionJobs
{
	// Token: 0x0200147F RID: 5247
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct PopulateDeltaHeightJob : IJobParallelFor
	{
		// Token: 0x0600772B RID: 30507 RVA: 0x0029E4E8 File Offset: 0x0029C6E8
		public void Execute(int index)
		{
			this.DeltaHeightMap[index] = this.HeightMapOriginal[index] - this.HeightMap[index];
		}

		// Token: 0x040070D1 RID: 28881
		public NativeArray<float>.ReadOnly HeightMapOriginal;

		// Token: 0x040070D2 RID: 28882
		public NativeArray<float>.ReadOnly HeightMap;

		// Token: 0x040070D3 RID: 28883
		[WriteOnly]
		public NativeArray<float> DeltaHeightMap;
	}
}
