using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace AntiHackJobs
{
	// Token: 0x02001431 RID: 5169
	[BurstCompile]
	public struct ScatterInvertedBool : IJob
	{
		// Token: 0x060075E8 RID: 30184 RVA: 0x00298E70 File Offset: 0x00297070
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				this.To[this.Indices[i]] = !this.From[i];
			}
		}

		// Token: 0x04006F5D RID: 28509
		[WriteOnly]
		public NativeArray<bool> To;

		// Token: 0x04006F5E RID: 28510
		[Unity.Collections.ReadOnly]
		public NativeArray<bool>.ReadOnly From;

		// Token: 0x04006F5F RID: 28511
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
