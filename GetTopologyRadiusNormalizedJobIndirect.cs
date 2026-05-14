using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace TerrainTopologyMapJobs
{
	// Token: 0x02001496 RID: 5270
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct GetTopologyRadiusNormalizedJobIndirect : IJobParallelFor
	{
		// Token: 0x06007745 RID: 30533 RVA: 0x0029F67C File Offset: 0x0029D87C
		public void Execute(int index)
		{
			float x = this.WorldNXZ[index].x;
			float y = this.WorldNXZ[index].y;
			this.Topologies[index] = TerrainTopologyMapJobUtil.GetTopologyRadius(this.Src, this.Res, this.OneOverSizeX, this.Radii[index], x, y);
		}

		// Token: 0x04007152 RID: 29010
		public float OneOverSizeX;

		// Token: 0x04007153 RID: 29011
		public NativeArray<int>.ReadOnly Src;

		// Token: 0x04007154 RID: 29012
		public int Res;

		// Token: 0x04007155 RID: 29013
		public NativeArray<Vector2>.ReadOnly WorldNXZ;

		// Token: 0x04007156 RID: 29014
		public NativeArray<float>.ReadOnly Radii;

		// Token: 0x04007157 RID: 29015
		[WriteOnly]
		public NativeArray<int> Topologies;
	}
}
