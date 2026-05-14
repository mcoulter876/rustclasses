using System;
using Unity.Collections;

namespace Instancing
{
	// Token: 0x02001467 RID: 5223
	public class InstancedCullingManager
	{
		// Token: 0x04007050 RID: 28752
		public NativeArray<int> RenderSliceIndexes;

		// Token: 0x04007051 RID: 28753
		public NativeArray<int> PostCullingMeshCounts;
	}
}
