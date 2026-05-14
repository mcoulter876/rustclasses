using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace AntiHackJobs
{
	// Token: 0x02001434 RID: 5172
	[BurstCompile]
	public struct FilterInsideMeshHitsJob : IJobFor
	{
		// Token: 0x060075EB RID: 30187 RVA: 0x00298F50 File Offset: 0x00297150
		public void Execute(int index)
		{
			RaycastHit raycastHit = this.Hits[index];
			if (raycastHit.colliderInstanceID == 0 || Vector3.Dot(Vector3.up, raycastHit.normal) <= 0f)
			{
				this.Hits[index] = default(RaycastHit);
			}
		}

		// Token: 0x04006F65 RID: 28517
		public NativeArray<RaycastHit> Hits;
	}
}
