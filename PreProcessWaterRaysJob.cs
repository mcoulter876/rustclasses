using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015B3 RID: 5555
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct PreProcessWaterRaysJob : IJob
	{
		// Token: 0x06007BEF RID: 31727 RVA: 0x002BB8B0 File Offset: 0x002B9AB0
		public void Execute()
		{
			int num = 0;
			for (int i = 0; i < this.rays.Length; i++)
			{
				RaycastCommand raycastCommand = this.rays[i];
				if ((raycastCommand.queryParameters.layerMask & 16) != 0)
				{
					int num3;
					int num2 = Util.FindFreeSlot(i, this.hits, this.maxHitsPerTrace, out num3);
					if (num2 != num3)
					{
						int index = num++;
						Ray ray = new Ray(raycastCommand.from, raycastCommand.direction);
						this.WaterRays.Add(ray);
						if (this.DeepSeaBounds.Contains(ray.origin))
						{
							this.DeepIndices.Add(index);
						}
						else
						{
							this.MainIndices.Add(index);
						}
						this.WaterMaxDists[index] = raycastCommand.distance;
						Vector2i vector2i = new Vector2i(num2, num3);
						this.WaterIndices.Add(vector2i);
					}
				}
			}
		}

		// Token: 0x040076A7 RID: 30375
		public NativeArray<RaycastHit>.ReadOnly hits;

		// Token: 0x040076A8 RID: 30376
		public NativeArray<RaycastCommand>.ReadOnly rays;

		// Token: 0x040076A9 RID: 30377
		public int maxHitsPerTrace;

		// Token: 0x040076AA RID: 30378
		public NativeList<Vector2i> WaterIndices;

		// Token: 0x040076AB RID: 30379
		public NativeList<Ray> WaterRays;

		// Token: 0x040076AC RID: 30380
		public NativeArray<float> WaterMaxDists;

		// Token: 0x040076AD RID: 30381
		public NativeList<int> DeepIndices;

		// Token: 0x040076AE RID: 30382
		public NativeList<int> MainIndices;

		// Token: 0x040076AF RID: 30383
		public Bounds DeepSeaBounds;
	}
}
