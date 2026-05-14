using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015B2 RID: 5554
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct PreProcessWaterSpheresJob : IJob
	{
		// Token: 0x06007BEE RID: 31726 RVA: 0x002BB7C4 File Offset: 0x002B99C4
		public void Execute()
		{
			int num = 0;
			for (int i = 0; i < this.rays.Length; i++)
			{
				SpherecastCommand spherecastCommand = this.rays[i];
				if ((spherecastCommand.queryParameters.layerMask & 16) != 0)
				{
					int num3;
					int num2 = Util.FindFreeSlot(i, this.hits, this.maxHitsPerTrace, out num3);
					if (num2 != num3)
					{
						int index = num++;
						Ray ray = new Ray(spherecastCommand.origin, spherecastCommand.direction);
						this.WaterRays.Add(ray);
						if (this.DeepSeaBounds.Contains(ray.origin))
						{
							this.DeepIndices.Add(index);
						}
						else
						{
							this.MainIndices.Add(index);
						}
						this.WaterMaxDists[index] = spherecastCommand.distance;
						Vector2i vector2i = new Vector2i(num2, num3);
						this.WaterIndices.Add(vector2i);
					}
				}
			}
		}

		// Token: 0x0400769E RID: 30366
		public NativeArray<RaycastHit>.ReadOnly hits;

		// Token: 0x0400769F RID: 30367
		public NativeArray<SpherecastCommand>.ReadOnly rays;

		// Token: 0x040076A0 RID: 30368
		public int maxHitsPerTrace;

		// Token: 0x040076A1 RID: 30369
		public NativeList<Vector2i> WaterIndices;

		// Token: 0x040076A2 RID: 30370
		public NativeList<Ray> WaterRays;

		// Token: 0x040076A3 RID: 30371
		public NativeArray<float> WaterMaxDists;

		// Token: 0x040076A4 RID: 30372
		public NativeList<int> DeepIndices;

		// Token: 0x040076A5 RID: 30373
		public NativeList<int> MainIndices;

		// Token: 0x040076A6 RID: 30374
		public Bounds DeepSeaBounds;
	}
}
