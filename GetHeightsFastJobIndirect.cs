using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace TerrainHeightMapJobs
{
	// Token: 0x02001499 RID: 5273
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	public struct GetHeightsFastJobIndirect : IJob
	{
		// Token: 0x06007748 RID: 30536 RVA: 0x0029F7EC File Offset: 0x0029D9EC
		public void Execute()
		{
			int num = this.Res - 1;
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				float num2 = this.UVs[index].x * (float)num;
				float num3 = this.UVs[index].y * (float)num;
				int num4 = (int)num2;
				int num5 = (int)num3;
				float num6 = num2 - (float)num4;
				float num7 = num3 - (float)num5;
				num4 = ((num4 >= 0) ? num4 : 0);
				num5 = ((num5 >= 0) ? num5 : 0);
				num4 = ((num4 <= num) ? num4 : num);
				num5 = ((num5 <= num) ? num5 : num);
				int num8 = (num2 < (float)num) ? 1 : 0;
				int num9 = (num3 < (float)num) ? this.Res : 0;
				int num10 = num5 * this.Res + num4;
				int index2 = num10 + num8;
				int num11 = num10 + num9;
				int index3 = num11 + num8;
				float num12 = BitUtility.Short2Float((int)this.Data[num10]);
				float num13 = BitUtility.Short2Float((int)this.Data[index2]);
				float num14 = BitUtility.Short2Float((int)this.Data[num11]);
				float num15 = BitUtility.Short2Float((int)this.Data[index3]);
				float num16 = (num13 - num12) * num6 + num12;
				float num17 = ((num15 - num14) * num6 + num14 - num16) * num7 + num16;
				this.Heights[index] = this.TerrainPos + num17 * this.TerrainScale;
			}
		}

		// Token: 0x04007161 RID: 29025
		[WriteOnly]
		public NativeArray<float> Heights;

		// Token: 0x04007162 RID: 29026
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector2>.ReadOnly UVs;

		// Token: 0x04007163 RID: 29027
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;

		// Token: 0x04007164 RID: 29028
		[Unity.Collections.ReadOnly]
		public NativeArray<short>.ReadOnly Data;

		// Token: 0x04007165 RID: 29029
		[Unity.Collections.ReadOnly]
		public int Res;

		// Token: 0x04007166 RID: 29030
		[Unity.Collections.ReadOnly]
		public float TerrainPos;

		// Token: 0x04007167 RID: 29031
		[Unity.Collections.ReadOnly]
		public float TerrainScale;
	}
}
