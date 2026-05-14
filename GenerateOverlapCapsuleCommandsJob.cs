using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015A3 RID: 5539
	[BurstCompile]
	public struct GenerateOverlapCapsuleCommandsJob : IJob
	{
		// Token: 0x06007BCC RID: 31692 RVA: 0x002BB220 File Offset: 0x002B9420
		public void Execute()
		{
			for (int i = 0; i < this.From.Length; i++)
			{
				QueryParameters queryParameters = new QueryParameters(this.LayerMasks[i], this.HitMultipleFaces, this.TriggerInteraction, this.HitBackfaces);
				this.CapsuleCommands[i] = new OverlapCapsuleCommand(this.From[i], this.To[i], this.Radiii[i], queryParameters);
			}
		}

		// Token: 0x04007678 RID: 30328
		[WriteOnly]
		public NativeArray<OverlapCapsuleCommand> CapsuleCommands;

		// Token: 0x04007679 RID: 30329
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly From;

		// Token: 0x0400767A RID: 30330
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly To;

		// Token: 0x0400767B RID: 30331
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly LayerMasks;

		// Token: 0x0400767C RID: 30332
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly Radiii;

		// Token: 0x0400767D RID: 30333
		[Unity.Collections.ReadOnly]
		public QueryTriggerInteraction TriggerInteraction;

		// Token: 0x0400767E RID: 30334
		[Unity.Collections.ReadOnly]
		public bool HitMultipleFaces;

		// Token: 0x0400767F RID: 30335
		[Unity.Collections.ReadOnly]
		public bool HitBackfaces;
	}
}
