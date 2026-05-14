using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace GenerateErosionJobs
{
	// Token: 0x02001483 RID: 5251
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct PrepareMapJob : IJobParallelForBatch
	{
		// Token: 0x0600772F RID: 30511 RVA: 0x0029E58C File Offset: 0x0029C78C
		public void Execute(int startIndex, int count)
		{
			NativeList<int> list = new NativeList<int>(count, Allocator.Temp);
			for (int i = startIndex; i < startIndex + count; i++)
			{
				if ((this.HeightMapAsFloat[i] = this.TerrainPositionY + BitUtility.Short2Float((int)this.HeightMapAsShort[i]) * this.TerrainSizeY) <= this.OceanLevel)
				{
					list.Add(i);
				}
			}
			this.OceanIndicesWriter.AddRangeNoResize(list);
		}

		// Token: 0x040070DD RID: 28893
		public NativeArray<short>.ReadOnly HeightMapAsShort;

		// Token: 0x040070DE RID: 28894
		[WriteOnly]
		public NativeArray<float> HeightMapAsFloat;

		// Token: 0x040070DF RID: 28895
		public NativeList<int>.ParallelWriter OceanIndicesWriter;

		// Token: 0x040070E0 RID: 28896
		public float TerrainPositionY;

		// Token: 0x040070E1 RID: 28897
		public float TerrainSizeY;

		// Token: 0x040070E2 RID: 28898
		public float OceanLevel;
	}
}
