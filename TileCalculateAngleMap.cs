using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace GenerateErosionJobs
{
	// Token: 0x02001487 RID: 5255
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct TileCalculateAngleMap : IJobParallelFor
	{
		// Token: 0x06007733 RID: 30515 RVA: 0x0029E8AC File Offset: 0x0029CAAC
		public void Execute(int index)
		{
			int num = index % this.NumXTiles;
			int num2 = index / this.NumXTiles;
			int num3 = math.max(num * this.TileSizeX, 1);
			int num4 = math.max(num2 * this.TileSizeZ, 1);
			int num5 = math.min(num3 + this.TileSizeX, this.Res - 1);
			int num6 = math.min(num4 + this.TileSizeZ, this.Res - 1);
			int4 rhs = new int4(this.Res);
			int2 rhs2 = new int2(1, -1);
			for (int i = num4; i < num6; i++)
			{
				int4 lhs = (new int2(i) + rhs2).yyxy * rhs;
				for (int j = num3; j < num5; j++)
				{
					float4 @float = lhs + new int4(j + 1, j - 1, j - 1, j - 1);
					float x = (this.TerrainHeightMapSrcFloat[(int)@float.x] - this.TerrainHeightMapSrcFloat[(int)@float.y]) * -0.5f;
					float z = (this.TerrainHeightMapSrcFloat[(int)@float.z] - this.TerrainHeightMapSrcFloat[(int)@float.w]) * -0.5f;
					float3 float2 = math.normalize(new float3(x, this.NormY, z));
					float num7 = math.dot(float2, float2);
					this.AngleMap[i * this.Res + j] = math.acos(math.clamp(math.dot(math.up(), math.normalize(float2)) / num7, -1f, 1f));
				}
			}
		}

		// Token: 0x040070F9 RID: 28921
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float> AngleMap;

		// Token: 0x040070FA RID: 28922
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly TerrainHeightMapSrcFloat;

		// Token: 0x040070FB RID: 28923
		public float NormY;

		// Token: 0x040070FC RID: 28924
		public int Res;

		// Token: 0x040070FD RID: 28925
		public int NumXTiles;

		// Token: 0x040070FE RID: 28926
		public int TileSizeX;

		// Token: 0x040070FF RID: 28927
		public int TileSizeZ;
	}
}
