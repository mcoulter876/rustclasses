using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace GenerateErosionJobs
{
	// Token: 0x02001484 RID: 5252
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct TransportSedimentJob : IJobParallelFor
	{
		// Token: 0x06007730 RID: 30512 RVA: 0x0029E600 File Offset: 0x0029C800
		public void Execute(int index)
		{
			float num = (float)(index % this.Res);
			int num2 = index / this.Res;
			float2 @float = this.VelocityMap[index];
			int num3 = (int)(num - this.DT * @float.x);
			int num4 = (int)((float)num2 - this.DT * @float.y);
			num3 = math.clamp(num3, 0, this.Res - 1);
			num4 = math.clamp(num4, 0, this.Res - 1);
			this.SedimentMap[index] = this.SedimentReadOnlyMap[num4 * this.Res + num3];
		}

		// Token: 0x040070E3 RID: 28899
		public NativeArray<float> SedimentMap;

		// Token: 0x040070E4 RID: 28900
		public NativeArray<float>.ReadOnly SedimentReadOnlyMap;

		// Token: 0x040070E5 RID: 28901
		public NativeArray<float2>.ReadOnly VelocityMap;

		// Token: 0x040070E6 RID: 28902
		public int Res;

		// Token: 0x040070E7 RID: 28903
		public float DT;
	}
}
