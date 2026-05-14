using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace TerrainWaterMapJobs
{
	// Token: 0x02001490 RID: 5264
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct GetHeightByIndexJob : IJob
	{
		// Token: 0x0600773D RID: 30525 RVA: 0x0029F2F8 File Offset: 0x0029D4F8
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i].y * this.Res + this.Indices[i].x;
				this.Heights[i] = this.Offset + BitUtility.Short2Float((int)this.Data[index]) * this.Scale;
			}
		}

		// Token: 0x0400712F RID: 28975
		[WriteOnly]
		public NativeArray<float> Heights;

		// Token: 0x04007130 RID: 28976
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector2i> Indices;

		// Token: 0x04007131 RID: 28977
		[Unity.Collections.ReadOnly]
		public NativeArray<short> Data;

		// Token: 0x04007132 RID: 28978
		[Unity.Collections.ReadOnly]
		public int Res;

		// Token: 0x04007133 RID: 28979
		[Unity.Collections.ReadOnly]
		public float Offset;

		// Token: 0x04007134 RID: 28980
		[Unity.Collections.ReadOnly]
		public float Scale;
	}
}
