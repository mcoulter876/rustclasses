using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace WaterSystemJobs
{
	// Token: 0x0200147B RID: 5243
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct AdjustByTopologyJob : IJobParallelForDefer
	{
		// Token: 0x0600771B RID: 30491 RVA: 0x0029D84C File Offset: 0x0029BA4C
		public void Execute(int index)
		{
			if (!this.hitResults[index])
			{
				return;
			}
			this.hitNormals[index] = Vector3.up;
			float num = (this.hitPositions[index].x - this.DataOrigin.x) * this.DataScale.x;
			float num2 = (this.hitPositions[index].z - this.DataOrigin.y) * this.DataScale.y;
			int num3 = Math.Clamp((int)(num * (float)this.TopologyRes), 0, this.TopologyRes - 1);
			int index2 = Math.Clamp((int)(num2 * (float)this.TopologyRes), 0, this.TopologyRes - 1) * this.TopologyRes + num3;
			this.hitResults[index] = ((this.TopologyData[index2] & 384) != 0);
		}

		// Token: 0x040070A3 RID: 28835
		[Unity.Collections.ReadOnly]
		public NativeList<Ray> rays;

		// Token: 0x040070A4 RID: 28836
		public NativeArray<bool> hitResults;

		// Token: 0x040070A5 RID: 28837
		public NativeArray<Vector3> hitNormals;

		// Token: 0x040070A6 RID: 28838
		public NativeArray<Vector3>.ReadOnly hitPositions;

		// Token: 0x040070A7 RID: 28839
		[Unity.Collections.ReadOnly]
		public NativeArray<int> TopologyData;

		// Token: 0x040070A8 RID: 28840
		[Unity.Collections.ReadOnly]
		public int TopologyRes;

		// Token: 0x040070A9 RID: 28841
		[Unity.Collections.ReadOnly]
		public Vector2 DataOrigin;

		// Token: 0x040070AA RID: 28842
		[Unity.Collections.ReadOnly]
		public Vector2 DataScale;
	}
}
