using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015B6 RID: 5558
	[BurstCompile]
	public struct SelectNearestHitsJob : IJob
	{
		// Token: 0x06007BF2 RID: 31730 RVA: 0x002BBB60 File Offset: 0x002B9D60
		public void Execute()
		{
			if (this.HitsPerBatch < 1)
			{
				Debug.LogError(string.Format("Invalid HitsPerBatch: {0}", this.HitsPerBatch));
				return;
			}
			int num = this.Hits.Length / this.HitsPerBatch;
			for (int i = 0; i < num; i++)
			{
				int num2 = -1;
				float num3 = float.MaxValue;
				for (int j = 0; j < this.HitsPerBatch; j++)
				{
					RaycastHit raycastHit = this.Hits[i * this.HitsPerBatch + j];
					if (raycastHit.normal == Vector3.zero)
					{
						break;
					}
					if (raycastHit.distance < num3)
					{
						num3 = raycastHit.distance;
						num2 = j;
					}
				}
				if (num2 != -1)
				{
					this.Results[i] = this.Hits[i * this.HitsPerBatch + num2];
				}
				else
				{
					this.Results[i] = default(RaycastHit);
				}
			}
		}

		// Token: 0x040076BA RID: 30394
		[WriteOnly]
		public NativeArray<RaycastHit> Results;

		// Token: 0x040076BB RID: 30395
		[Unity.Collections.ReadOnly]
		public NativeArray<RaycastHit>.ReadOnly Hits;

		// Token: 0x040076BC RID: 30396
		[Unity.Collections.ReadOnly]
		public int HitsPerBatch;
	}
}
