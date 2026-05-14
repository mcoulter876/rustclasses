using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x0200159D RID: 5533
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct CalcMidpoingJob : IJob
	{
		// Token: 0x06007BC6 RID: 31686 RVA: 0x002BAFA0 File Offset: 0x002B91A0
		public void Execute()
		{
			for (int i = 0; i < this.From.Length; i++)
			{
				Vector3 a = this.From[i];
				Vector3 b = this.To[i];
				this.Results[i] = (a + b) * 0.5f;
			}
		}

		// Token: 0x04007662 RID: 30306
		[WriteOnly]
		public NativeArray<Vector3> Results;

		// Token: 0x04007663 RID: 30307
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly From;

		// Token: 0x04007664 RID: 30308
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly To;
	}
}
