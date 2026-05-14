using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015B5 RID: 5557
	[BurstCompile]
	internal struct AppendRaycastHitsJob : IJob
	{
		// Token: 0x06007BF1 RID: 31729 RVA: 0x002BBA88 File Offset: 0x002B9C88
		public void Execute()
		{
			if (this.Src.Length == 0 || this.Dst.Length == 0)
			{
				return;
			}
			int num = this.Src.Length / this.SrcMaxHitsPerBatch;
			for (int i = 0; i < num; i++)
			{
				int num3;
				int num2 = Util.FindFreeSlot(i, this.Dst, this.DstMaxHitsPerBatch, out num3);
				int num4 = i * this.SrcMaxHitsPerBatch;
				int num5 = num4 + this.SrcMaxHitsPerBatch;
				while (num2 < num3 && num4 < num5)
				{
					RaycastHit value = this.Src[num4++];
					if (value.normal == Vector3.zero)
					{
						break;
					}
					this.Dst[num2++] = value;
				}
				if (num2 < num3)
				{
					this.Dst[num2] = default(RaycastHit);
				}
			}
		}

		// Token: 0x040076B6 RID: 30390
		public NativeArray<RaycastHit> Dst;

		// Token: 0x040076B7 RID: 30391
		public NativeArray<RaycastHit>.ReadOnly Src;

		// Token: 0x040076B8 RID: 30392
		public int DstMaxHitsPerBatch;

		// Token: 0x040076B9 RID: 30393
		public int SrcMaxHitsPerBatch;
	}
}
