using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x0200159E RID: 5534
	[BurstCompile]
	public struct CheckHitsJob : IJob
	{
		// Token: 0x06007BC7 RID: 31687 RVA: 0x002BAFFC File Offset: 0x002B91FC
		public void Execute()
		{
			for (int i = 0; i < this.Hits.Length; i++)
			{
				this.Results[i] = (this.Hits[i].instanceID != 0);
			}
		}

		// Token: 0x04007665 RID: 30309
		[WriteOnly]
		public NativeArray<bool> Results;

		// Token: 0x04007666 RID: 30310
		[Unity.Collections.ReadOnly]
		public NativeArray<ColliderHit>.ReadOnly Hits;
	}
}
