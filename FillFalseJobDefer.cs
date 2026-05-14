using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace WaterSystemJobs
{
	// Token: 0x0200147A RID: 5242
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct FillFalseJobDefer : IJobParallelForDefer
	{
		// Token: 0x0600771A RID: 30490 RVA: 0x0029D83C File Offset: 0x0029BA3C
		public void Execute(int index)
		{
			this.HitResults[index] = false;
		}

		// Token: 0x040070A1 RID: 28833
		[Unity.Collections.ReadOnly]
		public NativeList<Ray> rays;

		// Token: 0x040070A2 RID: 28834
		public NativeArray<bool> HitResults;
	}
}
