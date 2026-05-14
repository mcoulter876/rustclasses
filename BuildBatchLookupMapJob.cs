using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace AntiHackJobs
{
	// Token: 0x0200142D RID: 5165
	[BurstCompile]
	public struct BuildBatchLookupMapJob : IJob
	{
		// Token: 0x060075E4 RID: 30180 RVA: 0x00298AAC File Offset: 0x00296CAC
		public void Execute()
		{
			int num = 0;
			for (int i = 0; i < this.Batches.Length; i++)
			{
				global::AntiHack.Batch batch = this.Batches[i];
				for (int j = 0; j < batch.Count; j++)
				{
					int index = num + j;
					this.Lookup[index] = i;
				}
				num += batch.Count;
			}
		}

		// Token: 0x04006F41 RID: 28481
		[WriteOnly]
		public NativeArray<int> Lookup;

		// Token: 0x04006F42 RID: 28482
		[Unity.Collections.ReadOnly]
		internal NativeArray<global::AntiHack.Batch>.ReadOnly Batches;
	}
}
