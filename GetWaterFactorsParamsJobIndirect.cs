using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace BasePlayerJobs
{
	// Token: 0x020014D9 RID: 5337
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct GetWaterFactorsParamsJobIndirect : IJob
	{
		// Token: 0x060077BE RID: 30654 RVA: 0x002A2A8C File Offset: 0x002A0C8C
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				Vector2 vector = this.Ends[index];
				float x = vector.x;
				float num = vector.y * 0.5f;
				Vector3 a = this.Starts[index];
				Vector3 a2 = this.Pos[index];
				Quaternion rotation = this.Rots[index];
				Vector3 value = a2 + rotation * (a - Vector3.up * (num - x));
				Vector3 value2 = a2 + rotation * (a + Vector3.up * (num - x));
				this.Starts[index] = value;
				this.Ends[index] = value2;
				this.Radii[index] = x;
			}
		}

		// Token: 0x0400726B RID: 29291
		public NativeArray<Vector3> Starts;

		// Token: 0x0400726C RID: 29292
		public NativeArray<Vector3> Ends;

		// Token: 0x0400726D RID: 29293
		[WriteOnly]
		public NativeArray<float> Radii;

		// Token: 0x0400726E RID: 29294
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Pos;

		// Token: 0x0400726F RID: 29295
		[Unity.Collections.ReadOnly]
		public NativeArray<Quaternion>.ReadOnly Rots;

		// Token: 0x04007270 RID: 29296
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
