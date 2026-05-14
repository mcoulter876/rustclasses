using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace TerrainTopologyMapJobs
{
	// Token: 0x02001497 RID: 5271
	[BurstCompile]
	public struct GetTopologyByIndexJob : IJob
	{
		// Token: 0x06007746 RID: 30534 RVA: 0x0029F6E0 File Offset: 0x0029D8E0
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i].y * this.Res + this.Indices[i].x;
				this.Topologies[i] = this.Data[index];
			}
		}

		// Token: 0x04007158 RID: 29016
		[WriteOnly]
		public NativeArray<int> Topologies;

		// Token: 0x04007159 RID: 29017
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector2i> Indices;

		// Token: 0x0400715A RID: 29018
		[Unity.Collections.ReadOnly]
		public NativeArray<int> Data;

		// Token: 0x0400715B RID: 29019
		[Unity.Collections.ReadOnly]
		public int Res;
	}
}
