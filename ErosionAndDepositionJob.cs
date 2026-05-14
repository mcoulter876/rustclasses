using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace GenerateErosionJobs
{
	// Token: 0x02001486 RID: 5254
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct ErosionAndDepositionJob : IJobParallelFor
	{
		// Token: 0x06007732 RID: 30514 RVA: 0x0029E7A0 File Offset: 0x0029C9A0
		public void Execute(int index)
		{
			float x = math.max(0.01047198f, this.AngleMap[index]);
			float2 x2 = this.VelocityMap[index];
			float num = 0.0015f * math.sin(x) * math.length(x2);
			ref float ptr = ref this.WaterMap.Get(index);
			float num2 = 1f - math.smoothstep(0f, 10f, ptr);
			ref float ptr2 = ref this.SedimentMap.Get(index);
			float num3 = this.DT * 0.15f * (num - ptr2) * num2;
			float num4 = math.select(-1f, 1f, num > ptr2) * num3;
			num4 = math.max(num4, 0f);
			float num5 = this.TerrainHeightMapSrcFloat[index];
			float num6 = num5 - num4;
			num6 = math.max(num6, this.MinTerrainHeightMap[index]);
			num4 = num6 - (num5 - num4);
			this.TerrainHeightMapDstFloat[index] = num6;
			ptr2 += num4;
			ptr += num4;
		}

		// Token: 0x040070EF RID: 28911
		public NativeArray<float> SedimentMap;

		// Token: 0x040070F0 RID: 28912
		public NativeArray<float>.ReadOnly MinTerrainHeightMap;

		// Token: 0x040070F1 RID: 28913
		public NativeArray<float>.ReadOnly TerrainHeightMapSrcFloat;

		// Token: 0x040070F2 RID: 28914
		public NativeArray<float> TerrainHeightMapDstFloat;

		// Token: 0x040070F3 RID: 28915
		public NativeArray<float> WaterMap;

		// Token: 0x040070F4 RID: 28916
		public NativeArray<float2>.ReadOnly VelocityMap;

		// Token: 0x040070F5 RID: 28917
		public NativeArray<float>.ReadOnly AngleMap;

		// Token: 0x040070F6 RID: 28918
		public float DT;

		// Token: 0x040070F7 RID: 28919
		private const float SedimentCapacityConst = 0.0015f;

		// Token: 0x040070F8 RID: 28920
		private const float DissolveRateConstant = 0.15f;
	}
}
