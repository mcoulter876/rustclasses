using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace WaterLevelJobs
{
	// Token: 0x020014C5 RID: 5317
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct ApplyMaxHeightsJobIndirect : IJob
	{
		// Token: 0x0600779B RID: 30619 RVA: 0x002A1F4C File Offset: 0x002A014C
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				bool flag = this.Heights[index] < this.WaterLevels[index];
				bool flag2 = (this.Topologies[index] & 384) != 0;
				if (flag && flag2)
				{
					this.Heights[index] = Math.Max(this.Heights[index], this.OceanLevel);
				}
			}
		}

		// Token: 0x04007205 RID: 29189
		public NativeArray<float> Heights;

		// Token: 0x04007206 RID: 29190
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Topologies;

		// Token: 0x04007207 RID: 29191
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;

		// Token: 0x04007208 RID: 29192
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly WaterLevels;

		// Token: 0x04007209 RID: 29193
		[Unity.Collections.ReadOnly]
		public float OceanLevel;
	}
}
