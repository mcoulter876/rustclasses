using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015B7 RID: 5559
	[BurstCompile]
	public struct SelectNearestNHitsJob : IJob
	{
		// Token: 0x06007BF3 RID: 31731 RVA: 0x002BBC50 File Offset: 0x002B9E50
		public void Execute()
		{
			if (this.HitsPerBatch < 1)
			{
				Debug.LogError(string.Format("Invalid HitsPerBatch: {0}", this.HitsPerBatch));
				return;
			}
			if (this.SelectCount > this.HitsPerBatch)
			{
				Debug.LogError(string.Format("Invalid SelectCount: {0}", this.SelectCount));
				return;
			}
			int num = this.Hits.Length / this.HitsPerBatch;
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < this.SelectCount; j++)
				{
					RaycastHit value = this.Hits[i * this.HitsPerBatch + j];
					if (value.normal == Vector3.zero)
					{
						this.Results[i * this.SelectCount + j] = default(RaycastHit);
						break;
					}
					this.Results[i * this.SelectCount + j] = value;
				}
			}
		}

		// Token: 0x040076BD RID: 30397
		[WriteOnly]
		public NativeArray<RaycastHit> Results;

		// Token: 0x040076BE RID: 30398
		[Unity.Collections.ReadOnly]
		public NativeArray<RaycastHit>.ReadOnly Hits;

		// Token: 0x040076BF RID: 30399
		[Unity.Collections.ReadOnly]
		public int HitsPerBatch;

		// Token: 0x040076C0 RID: 30400
		[Unity.Collections.ReadOnly]
		public int SelectCount;
	}
}
