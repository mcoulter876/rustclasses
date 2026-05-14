using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace UtilityJobs
{
	// Token: 0x020013C7 RID: 5063
	[BurstCompile]
	public struct FlipBoolJob : IJob
	{
		// Token: 0x06007463 RID: 29795 RVA: 0x0029022C File Offset: 0x0028E42C
		public void Execute()
		{
			for (int i = 0; i < this.Values.Length; i++)
			{
				this.Values[i] = !this.Values[i];
			}
		}

		// Token: 0x04006DD4 RID: 28116
		public NativeArray<bool> Values;
	}
}
