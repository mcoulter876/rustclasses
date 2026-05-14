using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace WaterLevelJobs
{
	// Token: 0x020014CC RID: 5324
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct SetupHeadQueryJobIndirect : IJob
	{
		// Token: 0x060077A2 RID: 30626 RVA: 0x002A2278 File Offset: 0x002A0478
		public void Execute()
		{
			int value = 0;
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int num = this.Indices[i];
				if (this.ValidInfos[num])
				{
					Vector3 vector = this.Starts[num];
					Vector3 vector2 = this.Ends[num];
					float num2 = this.Radii[num];
					float a = Mathf.Min(vector.y, vector2.y) - num2;
					float b = Mathf.Max(vector.y, vector2.y) + num2;
					Vector3 value2 = ((vector + vector2) * 0.5f).WithY(Mathf.Lerp(a, b, 0.75f));
					this.Indices[value++] = num;
					this.QueryStarts[num] = value2;
					this.QueryRadii[num] = 0.01f;
				}
			}
			this.QueryIndexCount.Value = value;
		}

		// Token: 0x04007224 RID: 29220
		public NativeArray<int> Indices;

		// Token: 0x04007225 RID: 29221
		[WriteOnly]
		public NativeReference<int> QueryIndexCount;

		// Token: 0x04007226 RID: 29222
		[WriteOnly]
		public NativeArray<Vector3> QueryStarts;

		// Token: 0x04007227 RID: 29223
		[WriteOnly]
		public NativeArray<float> QueryRadii;

		// Token: 0x04007228 RID: 29224
		[Unity.Collections.ReadOnly]
		public NativeArray<bool>.ReadOnly ValidInfos;

		// Token: 0x04007229 RID: 29225
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Starts;

		// Token: 0x0400722A RID: 29226
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Ends;

		// Token: 0x0400722B RID: 29227
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly Radii;
	}
}
