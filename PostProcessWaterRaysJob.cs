using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015B4 RID: 5556
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct PostProcessWaterRaysJob : IJob
	{
		// Token: 0x06007BF0 RID: 31728 RVA: 0x002BB99C File Offset: 0x002B9B9C
		public void Execute()
		{
			int num = 0;
			for (int i = 0; i < this.WaterIndices.Length; i++)
			{
				Vector2i vector2i = this.WaterIndices[i];
				int x = vector2i.x;
				int y = vector2i.y;
				int index = num++;
				if (this.hitsSub[index])
				{
					Vector3 vector = this.positionsSub[index];
					Ray ray = this.rays[index];
					RaycastHit value = new RaycastHit
					{
						point = vector,
						normal = this.normalsSub[index],
						distance = (vector - ray.origin).magnitude
					};
					this.hits[x++] = value;
				}
				if (x < y)
				{
					this.hits[x] = default(RaycastHit);
				}
			}
		}

		// Token: 0x040076B0 RID: 30384
		public NativeArray<RaycastHit> hits;

		// Token: 0x040076B1 RID: 30385
		public NativeArray<Ray> rays;

		// Token: 0x040076B2 RID: 30386
		public NativeList<Vector2i> WaterIndices;

		// Token: 0x040076B3 RID: 30387
		public NativeArray<bool> hitsSub;

		// Token: 0x040076B4 RID: 30388
		public NativeArray<Vector3> positionsSub;

		// Token: 0x040076B5 RID: 30389
		public NativeArray<Vector3> normalsSub;
	}
}
