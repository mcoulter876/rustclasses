using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace TerrainWaterMapJobs
{
	// Token: 0x0200148E RID: 5262
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct GetHeightByUVJob : IJob
	{
		// Token: 0x0600773B RID: 30523 RVA: 0x0029F058 File Offset: 0x0029D258
		public void Execute()
		{
			int num = this.Res - 1;
			for (int i = 0; i < this.UV.Length; i++)
			{
				float num2 = this.UV[i].x * (float)num;
				float num3 = this.UV[i].y * (float)num;
				int num4 = Mathf.Clamp((int)num2, 0, num);
				int num5 = Mathf.Clamp((int)num3, 0, num);
				int num6 = Mathf.Min(num4 + 1, num);
				int num7 = Mathf.Min(num5 + 1, num);
				float a = BitUtility.Short2Float((int)this.Data[num5 * this.Res + num4]);
				float b = BitUtility.Short2Float((int)this.Data[num5 * this.Res + num6]);
				float a2 = BitUtility.Short2Float((int)this.Data[num7 * this.Res + num4]);
				float b2 = BitUtility.Short2Float((int)this.Data[num7 * this.Res + num6]);
				float a3 = Mathf.Lerp(a, b, num2 - (float)num4);
				float b3 = Mathf.Lerp(a2, b2, num2 - (float)num4);
				this.Heights[i] = this.Offset + Mathf.Lerp(a3, b3, num3 - (float)num5) * this.Scale;
			}
		}

		// Token: 0x04007122 RID: 28962
		[WriteOnly]
		public NativeArray<float> Heights;

		// Token: 0x04007123 RID: 28963
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector2> UV;

		// Token: 0x04007124 RID: 28964
		[Unity.Collections.ReadOnly]
		public NativeArray<short> Data;

		// Token: 0x04007125 RID: 28965
		[Unity.Collections.ReadOnly]
		public int Res;

		// Token: 0x04007126 RID: 28966
		[Unity.Collections.ReadOnly]
		public float Offset;

		// Token: 0x04007127 RID: 28967
		[Unity.Collections.ReadOnly]
		public float Scale;
	}
}
