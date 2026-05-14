using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace WaterLevelJobs
{
	// Token: 0x020014C7 RID: 5319
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct CalcCenterJobIndirect : IJob
	{
		// Token: 0x0600779D RID: 30621 RVA: 0x002A2038 File Offset: 0x002A0238
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				this.Results[index] = (this.Starts[index] + this.Ends[index]) * 0.5f;
			}
		}

		// Token: 0x0400720E RID: 29198
		[WriteOnly]
		public NativeArray<Vector3> Results;

		// Token: 0x0400720F RID: 29199
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Starts;

		// Token: 0x04007210 RID: 29200
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Ends;

		// Token: 0x04007211 RID: 29201
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
