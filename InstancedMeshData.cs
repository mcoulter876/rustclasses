using System;
using Unity.Mathematics;

namespace Instancing
{
	// Token: 0x0200145B RID: 5211
	public struct InstancedMeshData
	{
		// Token: 0x04007004 RID: 28676
		public InstancedCullData CullData;

		// Token: 0x04007005 RID: 28677
		public float4x4 LocalToWorld;
	}
}
