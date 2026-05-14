using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015A4 RID: 5540
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct ValidateOverlapCapsuleCommandsJob : IJob
	{
		// Token: 0x06007BCD RID: 31693 RVA: 0x002BB2A0 File Offset: 0x002B94A0
		public void Execute()
		{
			for (int i = 0; i < this.Commands.Length; i++)
			{
				OverlapCapsuleCommand overlapCapsuleCommand = this.Commands[i];
				if (overlapCapsuleCommand.radius <= 0f || (overlapCapsuleCommand.point1 - overlapCapsuleCommand.point0).magnitude / 2f <= 0f)
				{
					this.InvalidIndices.AddNoResize(i);
				}
			}
		}

		// Token: 0x04007680 RID: 30336
		[WriteOnly]
		public NativeList<int> InvalidIndices;

		// Token: 0x04007681 RID: 30337
		[Unity.Collections.ReadOnly]
		public NativeArray<OverlapCapsuleCommand>.ReadOnly Commands;
	}
}
