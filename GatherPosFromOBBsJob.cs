using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015A1 RID: 5537
	[BurstCompile]
	public struct GatherPosFromOBBsJob : IJob
	{
		// Token: 0x06007BCA RID: 31690 RVA: 0x002BB14C File Offset: 0x002B934C
		public void Execute()
		{
			for (int i = 0; i < this.OBBs.Length; i++)
			{
				this.Posi[i] = this.OBBs[i].position;
			}
		}

		// Token: 0x04007674 RID: 30324
		[WriteOnly]
		public NativeArray<Vector3> Posi;

		// Token: 0x04007675 RID: 30325
		[Unity.Collections.ReadOnly]
		public NativeArray<OBB>.ReadOnly OBBs;
	}
}
