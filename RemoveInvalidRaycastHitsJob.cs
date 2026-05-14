using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015BA RID: 5562
	[BurstCompile]
	public struct RemoveInvalidRaycastHitsJob : IJob
	{
		// Token: 0x06007BF6 RID: 31734 RVA: 0x002BBE98 File Offset: 0x002BA098
		public void Execute()
		{
			int num = this.Hits.Length / this.HitsPerBatch;
			for (int i = 0; i < num; i++)
			{
				int num2 = i * this.HitsPerBatch;
				int num3 = num2 + this.HitsPerBatch;
				int num4 = num2;
				int num5 = num2;
				while (num5 < num3 && !(this.Hits[num5].normal == Vector3.zero))
				{
					if (this.AreValid[num5])
					{
						this.Hits[num4++] = this.Hits[num5];
					}
					num5++;
				}
				if (num4 < num3)
				{
					this.Hits[num4] = default(RaycastHit);
				}
			}
		}

		// Token: 0x040076CB RID: 30411
		public NativeArray<RaycastHit> Hits;

		// Token: 0x040076CC RID: 30412
		public NativeArray<bool>.ReadOnly AreValid;

		// Token: 0x040076CD RID: 30413
		public int HitsPerBatch;
	}
}
