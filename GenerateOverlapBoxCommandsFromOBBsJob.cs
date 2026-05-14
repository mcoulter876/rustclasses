using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015A0 RID: 5536
	[BurstCompile]
	public struct GenerateOverlapBoxCommandsFromOBBsJob : IJob
	{
		// Token: 0x06007BC9 RID: 31689 RVA: 0x002BB0BC File Offset: 0x002B92BC
		public void Execute()
		{
			for (int i = 0; i < this.OBBs.Length; i++)
			{
				QueryParameters queryParameters = new QueryParameters(this.LayerMasks[i], this.HitMultipleFaces, this.TriggerInteraction, this.HitBackfaces);
				this.BoxCommands[i] = new OverlapBoxCommand(this.OBBs[i].position, this.OBBs[i].extents, this.OBBs[i].rotation, queryParameters);
			}
		}

		// Token: 0x0400766E RID: 30318
		[WriteOnly]
		public NativeArray<OverlapBoxCommand> BoxCommands;

		// Token: 0x0400766F RID: 30319
		[Unity.Collections.ReadOnly]
		public NativeArray<OBB>.ReadOnly OBBs;

		// Token: 0x04007670 RID: 30320
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly LayerMasks;

		// Token: 0x04007671 RID: 30321
		[Unity.Collections.ReadOnly]
		public QueryTriggerInteraction TriggerInteraction;

		// Token: 0x04007672 RID: 30322
		[Unity.Collections.ReadOnly]
		public bool HitMultipleFaces;

		// Token: 0x04007673 RID: 30323
		[Unity.Collections.ReadOnly]
		public bool HitBackfaces;
	}
}
