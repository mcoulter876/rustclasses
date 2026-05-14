using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace WaterLevelJobs
{
	// Token: 0x020014CA RID: 5322
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct GatherInvalidInfosJobIndirect : IJob
	{
		// Token: 0x060077A0 RID: 30624 RVA: 0x002A21B4 File Offset: 0x002A03B4
		public void Execute()
		{
			int value = 0;
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int num = this.Indices[i];
				if (!this.Infos[num].isValid)
				{
					this.InvalidIndices[value++] = num;
				}
			}
			this.InvalidIndexCount.Value = value;
		}

		// Token: 0x0400721D RID: 29213
		[WriteOnly]
		public NativeArray<int> InvalidIndices;

		// Token: 0x0400721E RID: 29214
		[WriteOnly]
		public NativeReference<int> InvalidIndexCount;

		// Token: 0x0400721F RID: 29215
		[Unity.Collections.ReadOnly]
		public NativeArray<global::WaterLevel.WaterInfo>.ReadOnly Infos;

		// Token: 0x04007220 RID: 29216
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
