using System;
using UnityEngine;

// Token: 0x02000BC6 RID: 3014
public class WearableRandomMaterial : MonoBehaviour
{
	// Token: 0x04004756 RID: 18262
	public global::WearableRandomMaterial.TargetRenderer[] TargetRenderers;

	// Token: 0x04004757 RID: 18263
	public global::WearableRandomMaterial.MaterialOption[] MaterialOptions;

	// Token: 0x04004758 RID: 18264
	public bool RunRandomisation;

	// Token: 0x02000BC7 RID: 3015
	[Serializable]
	public struct MaterialOption
	{
		// Token: 0x04004759 RID: 18265
		public int Chance;

		// Token: 0x0400475A RID: 18266
		public Material ToApply;
	}

	// Token: 0x02000BC8 RID: 3016
	[Serializable]
	public struct TargetRenderer
	{
		// Token: 0x0400475B RID: 18267
		public Renderer Renderer;

		// Token: 0x0400475C RID: 18268
		public int MaterialIndex;
	}
}
