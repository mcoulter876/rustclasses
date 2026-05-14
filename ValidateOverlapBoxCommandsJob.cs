using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015A2 RID: 5538
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct ValidateOverlapBoxCommandsJob : IJob
	{
		// Token: 0x06007BCB RID: 31691 RVA: 0x002BB18C File Offset: 0x002B938C
		public void Execute()
		{
			for (int i = 0; i < this.Commands.Length; i++)
			{
				OverlapBoxCommand overlapBoxCommand = this.Commands[i];
				if (overlapBoxCommand.halfExtents.IsNaNOrInfinity())
				{
					this.InvalidIndices.AddNoResize(i);
				}
				else if (overlapBoxCommand.halfExtents.x <= 0f || overlapBoxCommand.halfExtents.y <= 0f || overlapBoxCommand.halfExtents.z <= 0f)
				{
					this.InvalidIndices.AddNoResize(i);
				}
			}
		}

		// Token: 0x04007676 RID: 30326
		[WriteOnly]
		public NativeList<int> InvalidIndices;

		// Token: 0x04007677 RID: 30327
		[Unity.Collections.ReadOnly]
		public NativeArray<OverlapBoxCommand>.ReadOnly Commands;
	}
}
