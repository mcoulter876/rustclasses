using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace TerrainTopologyMapJobs
{
	// Token: 0x02001494 RID: 5268
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct GetTopologyRadiusJob : IJob
	{
		// Token: 0x06007743 RID: 30531 RVA: 0x0029F5B4 File Offset: 0x0029D7B4
		public void Execute()
		{
			this.Topo.Value = TerrainTopologyMapJobUtil.GetTopologyRadius(this.Src, this.Res, this.radius, this.x_min, this.x_mid, this.x_max, this.z_min, this.z_mid, this.z_max);
		}

		// Token: 0x0400713F RID: 28991
		public int Res;

		// Token: 0x04007140 RID: 28992
		public NativeArray<int>.ReadOnly Src;

		// Token: 0x04007141 RID: 28993
		public NativeReference<int> Topo;

		// Token: 0x04007142 RID: 28994
		public int x_mid;

		// Token: 0x04007143 RID: 28995
		public int z_mid;

		// Token: 0x04007144 RID: 28996
		public int x_min;

		// Token: 0x04007145 RID: 28997
		public int x_max;

		// Token: 0x04007146 RID: 28998
		public int z_min;

		// Token: 0x04007147 RID: 28999
		public int z_max;

		// Token: 0x04007148 RID: 29000
		public float radius;
	}
}
