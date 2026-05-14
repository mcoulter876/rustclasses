using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace WaterLevelJobs
{
	// Token: 0x020014CB RID: 5323
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct UpdateWaterHeightsJobIndirect : IJob
	{
		// Token: 0x060077A1 RID: 30625 RVA: 0x002A2218 File Offset: 0x002A0418
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				if (this.Infos[index].isValid)
				{
					this.WaterHeights[index] = this.Infos[index].surfaceLevel;
				}
			}
		}

		// Token: 0x04007221 RID: 29217
		[WriteOnly]
		public NativeArray<float> WaterHeights;

		// Token: 0x04007222 RID: 29218
		[Unity.Collections.ReadOnly]
		public NativeArray<global::WaterLevel.WaterInfo> Infos;

		// Token: 0x04007223 RID: 29219
		[Unity.Collections.ReadOnly]
		public NativeArray<int> Indices;
	}
}
