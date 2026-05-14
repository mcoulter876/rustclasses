using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace BasePlayerJobs
{
	// Token: 0x020014D6 RID: 5334
	[BurstCompile]
	internal struct GatherPosToValidateJob : IJob
	{
		// Token: 0x060077BB RID: 30651 RVA: 0x002A2948 File Offset: 0x002A0B48
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int num = this.Indices[i];
				Vector3 startPoint = global::TickInterpolatorCache.GetStartPoint(this.TickCache, num);
				Vector3 endPoint = global::TickInterpolatorCache.GetEndPoint(this.TickCache, num);
				bool flag = startPoint != endPoint;
				this.Changes[num] = global::BasePlayer.PositionChange.Same;
				if (flag)
				{
					this.ToValidate.AddNoResize(num);
				}
			}
		}

		// Token: 0x0400725D RID: 29277
		[WriteOnly]
		public NativeArray<global::BasePlayer.PositionChange> Changes;

		// Token: 0x0400725E RID: 29278
		[WriteOnly]
		public NativeList<int> ToValidate;

		// Token: 0x0400725F RID: 29279
		[Unity.Collections.ReadOnly]
		public global::TickInterpolatorCache.ReadOnlyState TickCache;

		// Token: 0x04007260 RID: 29280
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
