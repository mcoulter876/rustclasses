using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015B9 RID: 5561
	[BurstCompile]
	public struct FilterRaycastHitsJob : IJob
	{
		// Token: 0x06007BF5 RID: 31733 RVA: 0x002BBDE4 File Offset: 0x002B9FE4
		public void Execute()
		{
			int num = this.Hits.Length / this.HitsPerBatch;
			for (int i = 0; i < num; i++)
			{
				int num2 = i * this.HitsPerBatch;
				int num3 = num2 + this.HitsPerBatch;
				for (int j = num2; j < num3; j++)
				{
					RaycastHit value = this.Hits[j];
					if (value.normal == Vector3.zero)
					{
						break;
					}
					if (value.colliderInstanceID != 0)
					{
						this.ColliderHits.AddNoResize(value);
						this.ColliderIndices.AddNoResize(j);
					}
					else
					{
						this.WaterHits.AddNoResize(value.point);
						this.WaterIndices.AddNoResize(j);
					}
				}
			}
		}

		// Token: 0x040076C5 RID: 30405
		public NativeList<RaycastHit> ColliderHits;

		// Token: 0x040076C6 RID: 30406
		public NativeList<int> ColliderIndices;

		// Token: 0x040076C7 RID: 30407
		public NativeList<Vector3> WaterHits;

		// Token: 0x040076C8 RID: 30408
		public NativeList<int> WaterIndices;

		// Token: 0x040076C9 RID: 30409
		public NativeArray<RaycastHit>.ReadOnly Hits;

		// Token: 0x040076CA RID: 30410
		public int HitsPerBatch;
	}
}
