using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace CompanionServer.Cameras
{
	// Token: 0x02001421 RID: 5153
	public struct RaycastSamplePositionsJob : IJob
	{
		// Token: 0x060075C7 RID: 30151 RVA: 0x002977FC File Offset: 0x002959FC
		public void Execute()
		{
			int i = 0;
			for (int j = 0; j < this.res.y; j++)
			{
				for (int k = 0; k < this.res.x; k++)
				{
					this.positions[i++] = new int2(k, j);
				}
			}
			for (i = this.res.x * this.res.y - 1; i >= 1; i--)
			{
				int num = this.random.NextInt(i + 1);
				int index = i;
				ref NativeArray<int2> ptr = ref this.positions;
				int index2 = num;
				int2 value = this.positions[num];
				int2 value2 = this.positions[i];
				this.positions[index] = value;
				ptr[index2] = value2;
			}
		}

		// Token: 0x04006F02 RID: 28418
		public int2 res;

		// Token: 0x04006F03 RID: 28419
		public Unity.Mathematics.Random random;

		// Token: 0x04006F04 RID: 28420
		public NativeArray<int2> positions;
	}
}
