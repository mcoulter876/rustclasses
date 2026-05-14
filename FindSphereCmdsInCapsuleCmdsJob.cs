using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015A5 RID: 5541
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct FindSphereCmdsInCapsuleCmdsJob : IJob
	{
		// Token: 0x06007BCE RID: 31694 RVA: 0x002BB314 File Offset: 0x002B9514
		public void Execute()
		{
			for (int i = 0; i < this.Commands.Length; i++)
			{
				OverlapCapsuleCommand overlapCapsuleCommand = this.Commands[i];
				if ((overlapCapsuleCommand.point1 - overlapCapsuleCommand.point0).magnitude / 2f <= 0f)
				{
					this.SphereIndices.AddNoResize(i);
				}
			}
		}

		// Token: 0x04007682 RID: 30338
		[WriteOnly]
		public NativeList<int> SphereIndices;

		// Token: 0x04007683 RID: 30339
		[Unity.Collections.ReadOnly]
		public NativeArray<OverlapCapsuleCommand>.ReadOnly Commands;
	}
}
