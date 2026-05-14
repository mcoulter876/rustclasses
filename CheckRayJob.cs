using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace CoarseQueryGridJobs
{
	// Token: 0x020014A1 RID: 5281
	[BurstCompile]
	public struct CheckRayJob : IJob
	{
		// Token: 0x06007750 RID: 30544 RVA: 0x0029FE7C File Offset: 0x0029E07C
		public void Execute()
		{
			this.Result.Value = this.Grid.Check(this.Start, this.End, this.CheckRad);
		}

		// Token: 0x0400718D RID: 29069
		public NativeReference<bool> Result;

		// Token: 0x0400718E RID: 29070
		[NativeDisableContainerSafetyRestriction]
		public global::CoarseQueryGrid Grid;

		// Token: 0x0400718F RID: 29071
		public Vector3 Start;

		// Token: 0x04007190 RID: 29072
		public Vector3 End;

		// Token: 0x04007191 RID: 29073
		public float CheckRad;
	}
}
