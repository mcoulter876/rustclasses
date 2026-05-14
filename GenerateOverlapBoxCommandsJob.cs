using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x0200159F RID: 5535
	[BurstCompile]
	public struct GenerateOverlapBoxCommandsJob : IJob
	{
		// Token: 0x06007BC8 RID: 31688 RVA: 0x002BB044 File Offset: 0x002B9244
		public void Execute()
		{
			for (int i = 0; i < this.Centers.Length; i++)
			{
				QueryParameters queryParameters = new QueryParameters(this.LayerMasks[i], this.HitMultipleFaces, this.TriggerInteraction, this.HitBackfaces);
				this.BoxCommands[i] = new OverlapBoxCommand(this.Centers[i], this.Extents[i], Quaternion.identity, queryParameters);
			}
		}

		// Token: 0x04007667 RID: 30311
		[WriteOnly]
		public NativeArray<OverlapBoxCommand> BoxCommands;

		// Token: 0x04007668 RID: 30312
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Centers;

		// Token: 0x04007669 RID: 30313
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Extents;

		// Token: 0x0400766A RID: 30314
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly LayerMasks;

		// Token: 0x0400766B RID: 30315
		[Unity.Collections.ReadOnly]
		public QueryTriggerInteraction TriggerInteraction;

		// Token: 0x0400766C RID: 30316
		[Unity.Collections.ReadOnly]
		public bool HitMultipleFaces;

		// Token: 0x0400766D RID: 30317
		[Unity.Collections.ReadOnly]
		public bool HitBackfaces;
	}
}
