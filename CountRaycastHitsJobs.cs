using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015AA RID: 5546
	[BurstCompile]
	public struct CountRaycastHitsJobs : IJob
	{
		// Token: 0x06007BD3 RID: 31699 RVA: 0x002BB508 File Offset: 0x002B9708
		public void Execute()
		{
			for (int i = 0; i < this.Counts.Length; i++)
			{
				int num = 0;
				for (int j = 0; j < this.MaxHitsPerRay; j++)
				{
					int index = i * this.MaxHitsPerRay + j;
					if (this.Hits[index].normal == Vector3.zero)
					{
						break;
					}
					num++;
				}
				this.Counts[i] = num;
			}
		}

		// Token: 0x04007693 RID: 30355
		public NativeArray<int> Counts;

		// Token: 0x04007694 RID: 30356
		[Unity.Collections.ReadOnly]
		public NativeArray<RaycastHit>.ReadOnly Hits;

		// Token: 0x04007695 RID: 30357
		[Unity.Collections.ReadOnly]
		public int MaxHitsPerRay;
	}
}
