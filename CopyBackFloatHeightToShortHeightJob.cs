using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace GenerateErosionJobs
{
	// Token: 0x02001480 RID: 5248
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct CopyBackFloatHeightToShortHeightJob : IJobParallelFor
	{
		// Token: 0x0600772C RID: 30508 RVA: 0x0029E510 File Offset: 0x0029C710
		public void Execute(int index)
		{
			this.HeightMapAsShort[index] = BitUtility.Float2Short(this.TerrainOneOverSizeY * (this.HeightMapAsFloat[index] - this.TerrainPositionY));
		}

		// Token: 0x040070D4 RID: 28884
		public NativeArray<float>.ReadOnly HeightMapAsFloat;

		// Token: 0x040070D5 RID: 28885
		[WriteOnly]
		public NativeArray<short> HeightMapAsShort;

		// Token: 0x040070D6 RID: 28886
		public float TerrainOneOverSizeY;

		// Token: 0x040070D7 RID: 28887
		public float TerrainPositionY;
	}
}
