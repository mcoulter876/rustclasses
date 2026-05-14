using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace WaterLevelJobs
{
	// Token: 0x020014C6 RID: 5318
	[BurstCompile]
	public struct SelectMaxWaterLevelJobIndirect : IJob
	{
		// Token: 0x0600779C RID: 30620 RVA: 0x002A1FD4 File Offset: 0x002A01D4
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				float a = this.Heights[index];
				float b = this.OceanLevel + this.DynamicHeights[index];
				this.Heights[index] = Mathf.Max(a, b);
			}
		}

		// Token: 0x0400720A RID: 29194
		public NativeArray<float> Heights;

		// Token: 0x0400720B RID: 29195
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly DynamicHeights;

		// Token: 0x0400720C RID: 29196
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;

		// Token: 0x0400720D RID: 29197
		[Unity.Collections.ReadOnly]
		public float OceanLevel;
	}
}
