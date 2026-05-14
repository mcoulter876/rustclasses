using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace WaterLevelJobs
{
	// Token: 0x020014C9 RID: 5321
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct GatherValidInfosJobIndirect : IJob
	{
		// Token: 0x0600779F RID: 30623 RVA: 0x002A2150 File Offset: 0x002A0350
		public void Execute()
		{
			int value = 0;
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int num = this.Indices[i];
				if (this.Infos[num].isValid)
				{
					this.ValidIndices[value++] = num;
				}
			}
			this.ValidIndexCount.Value = value;
		}

		// Token: 0x04007219 RID: 29209
		[WriteOnly]
		public NativeArray<int> ValidIndices;

		// Token: 0x0400721A RID: 29210
		[WriteOnly]
		public NativeReference<int> ValidIndexCount;

		// Token: 0x0400721B RID: 29211
		[Unity.Collections.ReadOnly]
		public NativeArray<global::WaterLevel.WaterInfo>.ReadOnly Infos;

		// Token: 0x0400721C RID: 29212
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
