using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace UtilityJobs
{
	// Token: 0x020013CA RID: 5066
	[BurstCompile]
	public struct InvertIndexListJob : IJob
	{
		// Token: 0x06007466 RID: 29798 RVA: 0x002902E0 File Offset: 0x0028E4E0
		public void Execute()
		{
			for (int i = 0; i < this.WorkBuffer.Length; i++)
			{
				this.WorkBuffer[i] = false;
			}
			foreach (int index in this.Indices)
			{
				this.WorkBuffer[index] = true;
			}
			this.Indices.Clear();
			for (int j = 0; j < this.WorkBuffer.Length; j++)
			{
				if (!this.WorkBuffer[j])
				{
					this.Indices.AddNoResize(j);
				}
			}
		}

		// Token: 0x04006DDB RID: 28123
		public NativeList<int> Indices;

		// Token: 0x04006DDC RID: 28124
		public NativeArray<bool> WorkBuffer;
	}
}
