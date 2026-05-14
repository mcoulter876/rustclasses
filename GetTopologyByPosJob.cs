using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace TerrainTopologyMapJobs
{
	// Token: 0x02001492 RID: 5266
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	public struct GetTopologyByPosJob : IJob
	{
		// Token: 0x06007741 RID: 30529 RVA: 0x0029F454 File Offset: 0x0029D654
		public void Execute()
		{
			int max = this.Res - 1;
			for (int i = 0; i < this.Pos.Length; i++)
			{
				float num = (this.Pos[i].x - this.DataOrigin.x) * this.DataScale.x;
				float num2 = (this.Pos[i].z - this.DataOrigin.y) * this.DataScale.y;
				int num3 = Math.Clamp((int)(num * (float)this.Res), 0, max);
				int index = Math.Clamp((int)(num2 * (float)this.Res), 0, max) * this.Res + num3;
				this.Topologies[i] = this.Data[index];
			}
		}

		// Token: 0x04007135 RID: 28981
		[WriteOnly]
		public NativeArray<int> Topologies;

		// Token: 0x04007136 RID: 28982
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3> Pos;

		// Token: 0x04007137 RID: 28983
		[Unity.Collections.ReadOnly]
		public NativeArray<int> Data;

		// Token: 0x04007138 RID: 28984
		[Unity.Collections.ReadOnly]
		public int Res;

		// Token: 0x04007139 RID: 28985
		[Unity.Collections.ReadOnly]
		public Vector2 DataOrigin;

		// Token: 0x0400713A RID: 28986
		[Unity.Collections.ReadOnly]
		public Vector2 DataScale;
	}
}
