using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace TerrainWaterMapJobs
{
	// Token: 0x0200148D RID: 5261
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct GetHeightByPosJob : IJob
	{
		// Token: 0x0600773A RID: 30522 RVA: 0x0029EEDC File Offset: 0x0029D0DC
		public void Execute()
		{
			int num = this.Res - 1;
			for (int i = 0; i < this.Pos.Length; i++)
			{
				float num2 = (this.Pos[i].x - this.DataOrigin.x) * this.DataScale.x;
				float num3 = (this.Pos[i].z - this.DataOrigin.y) * this.DataScale.y;
				float num4 = num2 * (float)num;
				float num5 = num3 * (float)num;
				int num6 = Mathf.Clamp((int)num4, 0, num);
				int num7 = Mathf.Clamp((int)num5, 0, num);
				int num8 = Mathf.Min(num6 + 1, num);
				int num9 = Mathf.Min(num7 + 1, num);
				float a = BitUtility.Short2Float((int)this.Data[num7 * this.Res + num6]);
				float b = BitUtility.Short2Float((int)this.Data[num7 * this.Res + num8]);
				float a2 = BitUtility.Short2Float((int)this.Data[num9 * this.Res + num6]);
				float b2 = BitUtility.Short2Float((int)this.Data[num9 * this.Res + num8]);
				float a3 = Mathf.Lerp(a, b, num4 - (float)num6);
				float b3 = Mathf.Lerp(a2, b2, num4 - (float)num6);
				this.Heights[i] = this.Offset + Mathf.Lerp(a3, b3, num5 - (float)num7) * this.Scale;
			}
		}

		// Token: 0x0400711A RID: 28954
		[WriteOnly]
		public NativeArray<float> Heights;

		// Token: 0x0400711B RID: 28955
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3> Pos;

		// Token: 0x0400711C RID: 28956
		[Unity.Collections.ReadOnly]
		public NativeArray<short> Data;

		// Token: 0x0400711D RID: 28957
		[Unity.Collections.ReadOnly]
		public int Res;

		// Token: 0x0400711E RID: 28958
		[Unity.Collections.ReadOnly]
		public float Offset;

		// Token: 0x0400711F RID: 28959
		[Unity.Collections.ReadOnly]
		public float Scale;

		// Token: 0x04007120 RID: 28960
		[Unity.Collections.ReadOnly]
		public Vector2 DataOrigin;

		// Token: 0x04007121 RID: 28961
		[Unity.Collections.ReadOnly]
		public Vector2 DataScale;
	}
}
