using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace CoarseQueryGridJobs
{
	// Token: 0x0200149D RID: 5277
	[BurstCompile]
	public struct CheckPosRadBatchJob : IJob
	{
		// Token: 0x0600774C RID: 30540 RVA: 0x0029FCDC File Offset: 0x0029DEDC
		public void Execute()
		{
			for (int i = 0; i < this.Pos.Length; i++)
			{
				if (this.Grid.Check(this.Pos[i], this.Radii[i]))
				{
					this.OverlapIndices.AddNoResize(i);
				}
			}
		}

		// Token: 0x0400717B RID: 29051
		[WriteOnly]
		public NativeList<int> OverlapIndices;

		// Token: 0x0400717C RID: 29052
		[NativeDisableContainerSafetyRestriction]
		public global::CoarseQueryGrid Grid;

		// Token: 0x0400717D RID: 29053
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Pos;

		// Token: 0x0400717E RID: 29054
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly Radii;
	}
}
