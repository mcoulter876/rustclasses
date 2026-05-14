using System;

namespace UnityEngine
{
	// Token: 0x020014DD RID: 5341
	[RequireComponent(typeof(Camera))]
	[DisallowMultipleComponent]
	public class InstancedDebugDraw : SingletonComponent<InstancedDebugDraw>
	{
		// Token: 0x04007277 RID: 29303
		public Material overlayMaterial;

		// Token: 0x04007278 RID: 29304
		public Material depthTestedMaterial;
	}
}
