using System;
using Unity.Mathematics;

namespace Instancing
{
	// Token: 0x02001445 RID: 5189
	public struct GridJobData
	{
		// Token: 0x04006F8F RID: 28559
		public int GridId;

		// Token: 0x04006F90 RID: 28560
		public int StartIndex;

		// Token: 0x04006F91 RID: 28561
		public int Count;

		// Token: 0x04006F92 RID: 28562
		public int Capacity;

		// Token: 0x04006F93 RID: 28563
		public float3 MinBounds;

		// Token: 0x04006F94 RID: 28564
		public float3 MaxBounds;

		// Token: 0x04006F95 RID: 28565
		public bool CanBeFrustumCulled;

		// Token: 0x04006F96 RID: 28566
		public bool CanBeDistanceCulled;
	}
}
