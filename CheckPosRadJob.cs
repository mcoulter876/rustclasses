using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace CoarseQueryGridJobs
{
	// Token: 0x0200149C RID: 5276
	[BurstCompile]
	public struct CheckPosRadJob : IJob
	{
		// Token: 0x0600774B RID: 30539 RVA: 0x0029FCB8 File Offset: 0x0029DEB8
		public void Execute()
		{
			this.Result.Value = this.Grid.Check(this.CheckPos, this.CheckRad);
		}

		// Token: 0x04007177 RID: 29047
		public NativeReference<bool> Result;

		// Token: 0x04007178 RID: 29048
		[NativeDisableContainerSafetyRestriction]
		public global::CoarseQueryGrid Grid;

		// Token: 0x04007179 RID: 29049
		public Vector3 CheckPos;

		// Token: 0x0400717A RID: 29050
		public float CheckRad;
	}
}
