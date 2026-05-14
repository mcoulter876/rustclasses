using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace AntiHackJobs
{
	// Token: 0x0200142A RID: 5162
	[BurstCompile]
	public struct GatherPlayersWithTicksJob : IJob
	{
		// Token: 0x060075E1 RID: 30177 RVA: 0x00298978 File Offset: 0x00296B78
		public void Execute()
		{
			foreach (int num in this.Indices)
			{
				if (this.TickCache.Infos[num].Count > 0)
				{
					this.ValidIndices.AddNoResize(num);
				}
			}
		}

		// Token: 0x04006F38 RID: 28472
		[WriteOnly]
		public NativeList<int> ValidIndices;

		// Token: 0x04006F39 RID: 28473
		[Unity.Collections.ReadOnly]
		public global::TickInterpolatorCache.ReadOnlyState TickCache;

		// Token: 0x04006F3A RID: 28474
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
