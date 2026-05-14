using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015A6 RID: 5542
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct GenerateSphereCmdsFromCapsuleCmdsJob : IJob
	{
		// Token: 0x06007BCF RID: 31695 RVA: 0x002BB378 File Offset: 0x002B9578
		public void Execute()
		{
			foreach (int index in this.Indices)
			{
				OverlapCapsuleCommand overlapCapsuleCommand = this.Commands[index];
				OverlapSphereCommand value = new OverlapSphereCommand(overlapCapsuleCommand.point0, overlapCapsuleCommand.radius, overlapCapsuleCommand.queryParameters);
				this.SphereCommands.AddNoResize(value);
			}
		}

		// Token: 0x04007684 RID: 30340
		[WriteOnly]
		public NativeList<OverlapSphereCommand> SphereCommands;

		// Token: 0x04007685 RID: 30341
		[Unity.Collections.ReadOnly]
		public NativeArray<OverlapCapsuleCommand>.ReadOnly Commands;

		// Token: 0x04007686 RID: 30342
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
