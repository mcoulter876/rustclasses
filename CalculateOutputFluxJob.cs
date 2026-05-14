using System;
using Unity.Burst;
using Unity.Burst.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace GenerateErosionJobs
{
	// Token: 0x02001489 RID: 5257
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct CalculateOutputFluxJob : IJobParallelFor
	{
		// Token: 0x06007736 RID: 30518 RVA: 0x0029EC24 File Offset: 0x0029CE24
		[SkipLocalsInit]
		public unsafe void Execute(int index)
		{
			ref float4 ptr = ref this.FluxMap.Get(index);
			int num = index % this.Res;
			int num2 = index / this.Res;
			if (num == 0 || num2 == 0 || num == this.Res - 1 || num2 == this.Res - 1)
			{
				ptr = float4.zero;
				return;
			}
			float num3 = this.TerrainHeightMapFloatVal[index];
			float num4 = this.WaterMap[index];
			float lhs = num3 + num4;
			int4x2 int4x = new int4x2(new int4(num - 1, num + 1, num, num), new int4(num2, num2, num2 + 1, num2 - 1));
			int4 @int = math.mad(int4x.c1, this.Res, int4x.c0);
			float4 rhs;
			rhs.x = *this.TerrainHeightMapFloatVal.GetReadonly(@int.x) + *this.WaterMap.GetReadonly(@int.x);
			rhs.y = *this.TerrainHeightMapFloatVal.GetReadonly(@int.y) + *this.WaterMap.GetReadonly(@int.y);
			rhs.z = *this.TerrainHeightMapFloatVal.GetReadonly(@int.z) + *this.WaterMap.GetReadonly(@int.z);
			rhs.w = *this.TerrainHeightMapFloatVal.GetReadonly(@int.w) + *this.WaterMap.GetReadonly(@int.w);
			ptr = math.max(float4.zero, ptr + this.DT * this.PipeArea * (10f * (lhs - rhs) / this.PipeLength));
			float rhs2 = math.min(1f, num4 * this.GridCellSquareSize / (math.csum(ptr) * this.DT));
			ptr *= rhs2;
		}

		// Token: 0x04007106 RID: 28934
		public NativeArray<float>.ReadOnly TerrainHeightMapFloatVal;

		// Token: 0x04007107 RID: 28935
		public NativeArray<float>.ReadOnly WaterMap;

		// Token: 0x04007108 RID: 28936
		public NativeArray<float4> FluxMap;

		// Token: 0x04007109 RID: 28937
		public int Res;

		// Token: 0x0400710A RID: 28938
		public float DT;

		// Token: 0x0400710B RID: 28939
		public float GridCellSquareSize;

		// Token: 0x0400710C RID: 28940
		public float PipeLength;

		// Token: 0x0400710D RID: 28941
		public float PipeArea;

		// Token: 0x0400710E RID: 28942
		private const float Gravity = 10f;
	}
}
