using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace TerrainTexturingJobs
{
	// Token: 0x0200148C RID: 5260
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct GetCoarseDistsToShoreJobIndirect : IJob
	{
		// Token: 0x06007739 RID: 30521 RVA: 0x0029EE84 File Offset: 0x0029D084
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				Vector3 pos = this.Positions[index];
				this.Dists[index] = this.QueryStructure.GetCoarseDistanceToShore(pos);
			}
		}

		// Token: 0x04007116 RID: 28950
		[WriteOnly]
		public NativeArray<float> Dists;

		// Token: 0x04007117 RID: 28951
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Positions;

		// Token: 0x04007118 RID: 28952
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;

		// Token: 0x04007119 RID: 28953
		[Unity.Collections.ReadOnly]
		public global::TerrainTexturing.ShoreVectorQueryStructure QueryStructure;
	}
}
