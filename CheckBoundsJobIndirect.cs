using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace CoarseQueryGridJobs
{
	// Token: 0x020014A0 RID: 5280
	[BurstCompile]
	public struct CheckBoundsJobIndirect : IJob
	{
		// Token: 0x0600774F RID: 30543 RVA: 0x0029FDB4 File Offset: 0x0029DFB4
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int num = this.Indices[i];
				Vector3 lhs = this.Starts[num];
				Vector3 rhs = this.Ends[num];
				float d = this.Radii[num];
				Vector3 b = Vector3.one * d;
				Vector3 b2 = Vector3.Min(lhs, rhs) - b;
				Vector3 a = Vector3.Max(lhs, rhs) + b;
				Bounds checkBounds = new Bounds((a + b2) * 0.5f, a - b2);
				if (this.Grid.Check(checkBounds))
				{
					this.OverlapIndices.AddNoResize(num);
				}
			}
		}

		// Token: 0x04007187 RID: 29063
		[WriteOnly]
		public NativeList<int> OverlapIndices;

		// Token: 0x04007188 RID: 29064
		[Unity.Collections.ReadOnly]
		[NativeDisableContainerSafetyRestriction]
		public global::CoarseQueryGrid Grid;

		// Token: 0x04007189 RID: 29065
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Starts;

		// Token: 0x0400718A RID: 29066
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Ends;

		// Token: 0x0400718B RID: 29067
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly Radii;

		// Token: 0x0400718C RID: 29068
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
