using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Burst.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace GenerateErosionJobs
{
	// Token: 0x02001488 RID: 5256
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct AdjustWaterHeightByFluxJob : IJobParallelFor
	{
		// Token: 0x06007734 RID: 30516 RVA: 0x0029EA54 File Offset: 0x0029CC54
		public unsafe void Execute(int index)
		{
			int num = index % this.Res;
			int num2 = index / this.Res;
			ref float2 ptr = ref this.VelocityMap.Get(index);
			if (num == 0 || num2 == 0 || num == this.Res - 1 || num2 == this.Res - 1)
			{
				ptr = float2.zero;
				return;
			}
			float4 @float = this.FluxMap[index];
			float num3 = math.csum(@float);
			int4x2 int4x = new int4x2(new int4(num - 1, num + 1, num, num), new int4(num2, num2, num2 + 1, num2 - 1));
			int4x.c0 = int4x.c1 * this.Res + int4x.c0;
			float y = this.FluxMap[int4x.c0.x].y;
			float x = this.FluxMap[int4x.c0.y].x;
			float w = this.FluxMap[int4x.c0.z].w;
			float z = this.FluxMap[int4x.c0.w].z;
			float num4 = y + x + w + z;
			float num5 = this.DT * (num4 - num3);
			*this.WaterMap.Get(index) += num5 * this.InvGridCellSquareSize;
			float2 lhs = new float2
			{
				x = y - @float.x + @float.y - x,
				y = w - @float.z + @float.w - z
			};
			lhs *= 0.5f;
			ptr += lhs * this.DT;
		}

		// Token: 0x06007735 RID: 30517 RVA: 0x0029EC1C File Offset: 0x0029CE1C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int ToIndex([AssumeRange(0L, 2147483647L)] int x, [AssumeRange(0L, 2147483647L)] int y, [AssumeRange(0L, 2147483647L)] int res)
		{
			return y * res + x;
		}

		// Token: 0x04007100 RID: 28928
		public NativeArray<float> WaterMap;

		// Token: 0x04007101 RID: 28929
		public NativeArray<float2> VelocityMap;

		// Token: 0x04007102 RID: 28930
		public NativeArray<float4>.ReadOnly FluxMap;

		// Token: 0x04007103 RID: 28931
		public int Res;

		// Token: 0x04007104 RID: 28932
		public float DT;

		// Token: 0x04007105 RID: 28933
		public float InvGridCellSquareSize;
	}
}
