using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015A7 RID: 5543
	[BurstCompile]
	public struct GenerateOverlapSphereCommandsJob : IJob
	{
		// Token: 0x06007BD0 RID: 31696 RVA: 0x002BB3F8 File Offset: 0x002B95F8
		public void Execute()
		{
			for (int i = 0; i < this.Pos.Length; i++)
			{
				QueryParameters queryParameters = new QueryParameters(this.LayerMasks[i], this.HitMultipleFaces, this.TriggerInteraction, this.HitBackfaces);
				this.SphereCommands[i] = new OverlapSphereCommand(this.Pos[i], this.Radiii[i], queryParameters);
			}
		}

		// Token: 0x04007687 RID: 30343
		[WriteOnly]
		public NativeArray<OverlapSphereCommand> SphereCommands;

		// Token: 0x04007688 RID: 30344
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Pos;

		// Token: 0x04007689 RID: 30345
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly LayerMasks;

		// Token: 0x0400768A RID: 30346
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly Radiii;

		// Token: 0x0400768B RID: 30347
		[Unity.Collections.ReadOnly]
		public QueryTriggerInteraction TriggerInteraction;

		// Token: 0x0400768C RID: 30348
		[Unity.Collections.ReadOnly]
		public bool HitMultipleFaces;

		// Token: 0x0400768D RID: 30349
		[Unity.Collections.ReadOnly]
		public bool HitBackfaces;
	}
}
