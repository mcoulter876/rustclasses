using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace TerrainTopologyMapJobs
{
	// Token: 0x02001495 RID: 5269
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct GetTopologyRadiusJobIndirect : IJobParallelFor
	{
		// Token: 0x06007744 RID: 30532 RVA: 0x0029F608 File Offset: 0x0029D808
		public void Execute(int index)
		{
			Vector3 vector = this.WorldPositions[index];
			float normX = (vector.x - this.WorldX) * this.OneOverSizeX;
			float normZ = (vector.z - this.WorldZ) * this.OneOverSizeZ;
			this.Topologies[index] = TerrainTopologyMapJobUtil.GetTopologyRadius(this.Src, this.Res, this.OneOverSizeX, this.Radii[index], normX, normZ);
		}

		// Token: 0x04007149 RID: 29001
		public float WorldX;

		// Token: 0x0400714A RID: 29002
		public float WorldZ;

		// Token: 0x0400714B RID: 29003
		public float OneOverSizeX;

		// Token: 0x0400714C RID: 29004
		public float OneOverSizeZ;

		// Token: 0x0400714D RID: 29005
		public NativeArray<int>.ReadOnly Src;

		// Token: 0x0400714E RID: 29006
		public int Res;

		// Token: 0x0400714F RID: 29007
		public NativeArray<Vector3>.ReadOnly WorldPositions;

		// Token: 0x04007150 RID: 29008
		public NativeArray<float>.ReadOnly Radii;

		// Token: 0x04007151 RID: 29009
		[WriteOnly]
		public NativeArray<int> Topologies;
	}
}
