using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace AntiHackJobs
{
	// Token: 0x0200142C RID: 5164
	[BurstCompile]
	public struct GatherHitIndicesJob : IJob
	{
		// Token: 0x060075E3 RID: 30179 RVA: 0x00298A6C File Offset: 0x00296C6C
		public void Execute()
		{
			for (int i = 0; i < this.Hits.Length; i++)
			{
				if (this.Hits[i])
				{
					this.Results.AddNoResize(i);
				}
			}
		}

		// Token: 0x04006F3F RID: 28479
		[WriteOnly]
		public NativeList<int> Results;

		// Token: 0x04006F40 RID: 28480
		[Unity.Collections.ReadOnly]
		public NativeArray<bool>.ReadOnly Hits;
	}
}
