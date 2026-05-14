using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace TerrainWaterMapJobs
{
	// Token: 0x0200148F RID: 5263
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct GetHeightByUVJobIndirect : IJob
	{
		// Token: 0x0600773C RID: 30524 RVA: 0x0029F1A0 File Offset: 0x0029D3A0
		public void Execute()
		{
			int num = this.Res - 1;
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				float num2 = this.UV[index].x * (float)num;
				float num3 = this.UV[index].y * (float)num;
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
				this.Heights[index] = this.Offset + Mathf.Lerp(a3, b3, num3 - (float)num5) * this.Scale;
			}
		}

		// Token: 0x04007128 RID: 28968
		[WriteOnly]
		public NativeArray<float> Heights;

		// Token: 0x04007129 RID: 28969
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector2>.ReadOnly UV;

		// Token: 0x0400712A RID: 28970
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;

		// Token: 0x0400712B RID: 28971
		[Unity.Collections.ReadOnly]
		public NativeArray<short>.ReadOnly Data;

		// Token: 0x0400712C RID: 28972
		[Unity.Collections.ReadOnly]
		public int Res;

		// Token: 0x0400712D RID: 28973
		[Unity.Collections.ReadOnly]
		public float Offset;

		// Token: 0x0400712E RID: 28974
		[Unity.Collections.ReadOnly]
		public float Scale;
	}
}
