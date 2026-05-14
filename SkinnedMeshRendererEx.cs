using System;

namespace UnityEngine
{
	// Token: 0x020014EF RID: 5359
	public static class SkinnedMeshRendererEx
	{
		// Token: 0x0600782C RID: 30764 RVA: 0x002A44F0 File Offset: 0x002A26F0
		public static Transform FindRig(this SkinnedMeshRenderer renderer)
		{
			Transform parent = renderer.transform.parent;
			Transform transform = renderer.rootBone;
			while (transform != null && transform.parent != null && transform.parent != parent)
			{
				transform = transform.parent;
			}
			return transform;
		}
	}
}
