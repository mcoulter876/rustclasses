using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace TerrainTopologyMapJobs
{
	// Token: 0x02001498 RID: 5272
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	public struct GetTopologyByUVJobIndirect : IJob
	{
		// Token: 0x06007747 RID: 30535 RVA: 0x0029F748 File Offset: 0x0029D948
		public void Execute()
		{
			int max = this.Res - 1;
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				int num = Math.Clamp((int)(this.UV[index].x * (float)this.Res), 0, max);
				int index2 = Math.Clamp((int)(this.UV[index].y * (float)this.Res), 0, max) * this.Res + num;
				this.Topologies[index] = this.Data[index2];
			}
		}

		// Token: 0x0400715C RID: 29020
		[WriteOnly]
		public NativeArray<int> Topologies;

		// Token: 0x0400715D RID: 29021
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector2>.ReadOnly UV;

		// Token: 0x0400715E RID: 29022
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;

		// Token: 0x0400715F RID: 29023
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Data;

		// Token: 0x04007160 RID: 29024
		[Unity.Collections.ReadOnly]
		public int Res;
	}
}
