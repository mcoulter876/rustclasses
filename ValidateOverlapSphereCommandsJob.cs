using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015A8 RID: 5544
	[BurstCompile]
	public struct ValidateOverlapSphereCommandsJob : IJob
	{
		// Token: 0x06007BD1 RID: 31697 RVA: 0x002BB46C File Offset: 0x002B966C
		public void Execute()
		{
			for (int i = 0; i < this.Commands.Length; i++)
			{
				if (this.Commands[i].radius < 0f)
				{
					this.InvalidIndices.AddNoResize(i);
				}
			}
		}

		// Token: 0x0400768E RID: 30350
		[WriteOnly]
		public NativeList<int> InvalidIndices;

		// Token: 0x0400768F RID: 30351
		[Unity.Collections.ReadOnly]
		public NativeArray<OverlapSphereCommand>.ReadOnly Commands;
	}
}
