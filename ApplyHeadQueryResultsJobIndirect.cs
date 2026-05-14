using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace WaterLevelJobs
{
	// Token: 0x020014CD RID: 5325
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct ApplyHeadQueryResultsJobIndirect : IJob
	{
		// Token: 0x060077A3 RID: 30627 RVA: 0x002A2378 File Offset: 0x002A0578
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				float num = this.WaterHeights[index];
				if (this.ValidInfos[index])
				{
					UnsafeUtility.ArrayElementAsRef<global::WaterLevel.WaterInfo>(this.Infos.GetUnsafePtr<global::WaterLevel.WaterInfo>(), index).isValid = false;
					num = -1000f;
				}
				else
				{
					num = Mathf.Min(num, this.Starts[index].y);
				}
				this.WaterHeights[index] = num;
			}
		}

		// Token: 0x0400722C RID: 29228
		public NativeArray<float> WaterHeights;

		// Token: 0x0400722D RID: 29229
		[WriteOnly]
		public NativeArray<global::WaterLevel.WaterInfo> Infos;

		// Token: 0x0400722E RID: 29230
		[Unity.Collections.ReadOnly]
		public NativeArray<bool>.ReadOnly ValidInfos;

		// Token: 0x0400722F RID: 29231
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Starts;

		// Token: 0x04007230 RID: 29232
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
