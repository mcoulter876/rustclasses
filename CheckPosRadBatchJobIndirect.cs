using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace CoarseQueryGridJobs
{
	// Token: 0x0200149E RID: 5278
	[BurstCompile]
	public struct CheckPosRadBatchJobIndirect : IJob
	{
		// Token: 0x0600774D RID: 30541 RVA: 0x0029FD30 File Offset: 0x0029DF30
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int num = this.Indices[i];
				if (this.Grid.Check(this.Pos[num], this.Radii[num]))
				{
					this.OverlapIndices.AddNoResize(num);
				}
			}
		}

		// Token: 0x0400717F RID: 29055
		[WriteOnly]
		public NativeList<int> OverlapIndices;

		// Token: 0x04007180 RID: 29056
		[NativeDisableContainerSafetyRestriction]
		public global::CoarseQueryGrid Grid;

		// Token: 0x04007181 RID: 29057
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Pos;

		// Token: 0x04007182 RID: 29058
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly Radii;

		// Token: 0x04007183 RID: 29059
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
