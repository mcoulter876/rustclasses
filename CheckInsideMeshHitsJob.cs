using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace AntiHackJobs
{
	// Token: 0x02001433 RID: 5171
	[BurstCompile]
	public struct CheckInsideMeshHitsJob : IJobFor
	{
		// Token: 0x060075EA RID: 30186 RVA: 0x00298F04 File Offset: 0x00297104
		public void Execute(int index)
		{
			RaycastHit raycastHit = this.Hits[index];
			this.Results[index] = (raycastHit.colliderInstanceID != 0 && Vector3.Dot(Vector3.up, raycastHit.normal) > 0f);
		}

		// Token: 0x04006F63 RID: 28515
		[WriteOnly]
		public NativeArray<bool> Results;

		// Token: 0x04006F64 RID: 28516
		[Unity.Collections.ReadOnly]
		public NativeArray<RaycastHit>.ReadOnly Hits;
	}
}
