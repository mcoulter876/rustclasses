using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015AB RID: 5547
	[BurstCompile]
	public struct ScatterColliderHitsJob : IJob
	{
		// Token: 0x06007BD4 RID: 31700 RVA: 0x002BB57C File Offset: 0x002B977C
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int srcIndex = i * this.MaxHitsPerRay;
				int dstIndex = this.Indices[i] * this.MaxHitsPerRay;
				NativeArray<ColliderHit>.Copy(this.From, srcIndex, this.To, dstIndex, this.MaxHitsPerRay);
			}
		}

		// Token: 0x04007696 RID: 30358
		[WriteOnly]
		public NativeArray<ColliderHit> To;

		// Token: 0x04007697 RID: 30359
		[Unity.Collections.ReadOnly]
		public NativeArray<ColliderHit>.ReadOnly From;

		// Token: 0x04007698 RID: 30360
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;

		// Token: 0x04007699 RID: 30361
		[Unity.Collections.ReadOnly]
		public int MaxHitsPerRay;
	}
}
