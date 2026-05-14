using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace AntiHackJobs
{
	// Token: 0x0200142F RID: 5167
	[BurstCompile]
	public struct FindValidIndicesJob : IJob
	{
		// Token: 0x060075E6 RID: 30182 RVA: 0x00298CCC File Offset: 0x00296ECC
		public void Execute()
		{
			foreach (int index in this.AllIndices)
			{
				this.WorkBuffer[index] = true;
			}
			foreach (int index2 in this.InvalidIndices)
			{
				this.WorkBuffer[index2] = false;
			}
			foreach (int num in this.AllIndices)
			{
				if (this.WorkBuffer[num])
				{
					this.ValidIndices.AddNoResize(num);
				}
			}
		}

		// Token: 0x04006F50 RID: 28496
		[WriteOnly]
		public NativeList<int> ValidIndices;

		// Token: 0x04006F51 RID: 28497
		public NativeArray<bool> WorkBuffer;

		// Token: 0x04006F52 RID: 28498
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly InvalidIndices;

		// Token: 0x04006F53 RID: 28499
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly AllIndices;
	}
}
