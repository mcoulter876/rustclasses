using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace TerrainTopologyMapJobs
{
	// Token: 0x02001493 RID: 5267
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	public struct GetTopologyByUVJob : IJob
	{
		// Token: 0x06007742 RID: 30530 RVA: 0x0029F520 File Offset: 0x0029D720
		public void Execute()
		{
			int max = this.Res - 1;
			for (int i = 0; i < this.UV.Length; i++)
			{
				int num = Math.Clamp((int)(this.UV[i].x * (float)this.Res), 0, max);
				int index = Math.Clamp((int)(this.UV[i].y * (float)this.Res), 0, max) * this.Res + num;
				this.Topologies[i] = this.Data[index];
			}
		}

		// Token: 0x0400713B RID: 28987
		[WriteOnly]
		public NativeArray<int> Topologies;

		// Token: 0x0400713C RID: 28988
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector2> UV;

		// Token: 0x0400713D RID: 28989
		[Unity.Collections.ReadOnly]
		public NativeArray<int> Data;

		// Token: 0x0400713E RID: 28990
		[Unity.Collections.ReadOnly]
		public int Res;
	}
}
