using System;
using UnityEngine;

// Token: 0x02000532 RID: 1330
[CreateAssetMenu(menuName = "Rust/Accessibility/Material Collection")]
public class AccessibilityMaterialCollection : global::AccessibilityCollection<global::AccessibilityMaterialCollection.MaterialOption>
{
	// Token: 0x02000533 RID: 1331
	[Serializable]
	public struct MaterialOption
	{
		// Token: 0x04002830 RID: 10288
		public Material TargetMaterial;

		// Token: 0x04002831 RID: 10289
		public Color HudColour;
	}
}
