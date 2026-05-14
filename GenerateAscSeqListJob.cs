using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace UtilityJobs
{
	// Token: 0x020013C9 RID: 5065
	[BurstCompile]
	public struct GenerateAscSeqListJob : IJob
	{
		// Token: 0x06007465 RID: 29797 RVA: 0x002902A4 File Offset: 0x0028E4A4
		public void Execute()
		{
			int num = this.Start;
			for (int i = 0; i < this.Count; i++)
			{
				this.Values.AddNoResize(num);
				num += this.Step;
			}
		}

		// Token: 0x04006DD7 RID: 28119
		[WriteOnly]
		public NativeList<int> Values;

		// Token: 0x04006DD8 RID: 28120
		[Unity.Collections.ReadOnly]
		public int Start;

		// Token: 0x04006DD9 RID: 28121
		[Unity.Collections.ReadOnly]
		public int Step;

		// Token: 0x04006DDA RID: 28122
		[Unity.Collections.ReadOnly]
		public int Count;
	}
}
