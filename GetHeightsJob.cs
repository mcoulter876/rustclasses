using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace TerrainHeightMapJobs
{
	// Token: 0x0200149A RID: 5274
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	public struct GetHeightsJob : IJob
	{
		// Token: 0x06007749 RID: 30537 RVA: 0x0029F964 File Offset: 0x0029DB64
		public void Execute()
		{
			int num = this.Res - 1;
			for (int i = 0; i < this.Pos.Length; i++)
			{
				float num2 = (this.Pos[i].x - this.TerrainPos.x) * this.TerrainOneOverSize.x;
				float num3 = (this.Pos[i].z - this.TerrainPos.z) * this.TerrainOneOverSize.y;
				float num4 = num2 * (float)num;
				float num5 = num3 * (float)num;
				int num6 = (int)num4;
				int num7 = (int)num5;
				float num8 = num4 - (float)num6;
				float num9 = num5 - (float)num7;
				num6 = ((num6 >= 0) ? num6 : 0);
				num7 = ((num7 >= 0) ? num7 : 0);
				num6 = ((num6 <= num) ? num6 : num);
				num7 = ((num7 <= num) ? num7 : num);
				int num10 = (num4 < (float)num) ? 1 : 0;
				int num11 = (num5 < (float)num) ? this.Res : 0;
				int num12 = num7 * this.Res + num6;
				int index = num12 + num10;
				int num13 = num12 + num11;
				int index2 = num13 + num10;
				float num14 = BitUtility.Short2Float((int)this.Data[num12]);
				float num15 = BitUtility.Short2Float((int)this.Data[index]);
				float num16 = BitUtility.Short2Float((int)this.Data[num13]);
				float num17 = BitUtility.Short2Float((int)this.Data[index2]);
				float num18 = (num15 - num14) * num8 + num14;
				float num19 = ((num17 - num16) * num8 + num16 - num18) * num9 + num18;
				this.Heights[i] = this.TerrainPos.y + num19 * this.TerrainScale;
			}
		}

		// Token: 0x04007168 RID: 29032
		[WriteOnly]
		public NativeArray<float> Heights;

		// Token: 0x04007169 RID: 29033
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Pos;

		// Token: 0x0400716A RID: 29034
		[Unity.Collections.ReadOnly]
		public NativeArray<short>.ReadOnly Data;

		// Token: 0x0400716B RID: 29035
		[Unity.Collections.ReadOnly]
		public Vector3 TerrainPos;

		// Token: 0x0400716C RID: 29036
		[Unity.Collections.ReadOnly]
		public float TerrainScale;

		// Token: 0x0400716D RID: 29037
		[Unity.Collections.ReadOnly]
		public Vector2 TerrainOneOverSize;

		// Token: 0x0400716E RID: 29038
		[Unity.Collections.ReadOnly]
		public int Res;
	}
}
