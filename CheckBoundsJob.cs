using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace CoarseQueryGridJobs
{
	// Token: 0x0200149F RID: 5279
	[BurstCompile]
	public struct CheckBoundsJob : IJob
	{
		// Token: 0x0600774E RID: 30542 RVA: 0x0029FD94 File Offset: 0x0029DF94
		public void Execute()
		{
			this.Result.Value = this.Grid.Check(this.CheckBounds);
		}

		// Token: 0x04007184 RID: 29060
		public NativeReference<bool> Result;

		// Token: 0x04007185 RID: 29061
		[NativeDisableContainerSafetyRestriction]
		public global::CoarseQueryGrid Grid;

		// Token: 0x04007186 RID: 29062
		public Bounds CheckBounds;
	}
}
