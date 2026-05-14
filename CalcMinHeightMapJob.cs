using System;
using TerrainTopologyMapJobs;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace GenerateErosionJobs
{
	// Token: 0x02001485 RID: 5253
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct CalcMinHeightMapJob : IJobParallelFor
	{
		// Token: 0x06007731 RID: 30513 RVA: 0x0029E690 File Offset: 0x0029C890
		public void Execute(int index)
		{
			float num = this.TerrainHeightMap[index];
			if (num >= this.OceanHeight)
			{
				float num2 = (float)(index % this.HeightMapRes);
				int num3 = index / this.HeightMapRes;
				float normX = (num2 - 0.5f) / (float)this.HeightMapRes;
				float normZ = ((float)num3 - 0.5f) / (float)this.HeightMapRes;
				bool flag = (TerrainTopologyMapJobs.TerrainTopologyMapJobUtil.GetTopologyRadius(this.TopologyMap, this.TopologyMapRes, this.TerrainOneOverSizeX, 0f, normX, normZ) & 82048) != 0;
				float x = 8f;
				float num4 = 8f;
				while (num4 > 0f && !flag && (TerrainTopologyMapJobs.TerrainTopologyMapJobUtil.GetTopologyRadius(this.TopologyMap, this.TopologyMapRes, this.TerrainOneOverSizeX, num4, normX, normZ) & 246168) != 0)
				{
					x = num4;
					num4 -= 0.25f;
				}
				float num5 = flag ? 0f : math.unlerp(0f, 8f, x);
				num = math.max(this.OceanHeight, num - 1f * num5);
			}
			this.MinTerrainHeightMap[index] = num;
		}

		// Token: 0x040070E8 RID: 28904
		public NativeArray<float>.ReadOnly TerrainHeightMap;

		// Token: 0x040070E9 RID: 28905
		public int HeightMapRes;

		// Token: 0x040070EA RID: 28906
		[WriteOnly]
		public NativeArray<float> MinTerrainHeightMap;

		// Token: 0x040070EB RID: 28907
		public NativeArray<int>.ReadOnly TopologyMap;

		// Token: 0x040070EC RID: 28908
		public int TopologyMapRes;

		// Token: 0x040070ED RID: 28909
		public float OceanHeight;

		// Token: 0x040070EE RID: 28910
		public float TerrainOneOverSizeX;
	}
}
