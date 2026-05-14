using System;
using UnityEngine;

// Token: 0x02000530 RID: 1328
[CreateAssetMenu(menuName = "Rust/Accessibility/Colour Collection")]
public class AccessibilityColourCollection : global::AccessibilityCollection<global::AccessibilityColourCollection.ColourPair>
{
	// Token: 0x02000531 RID: 1329
	[Serializable]
	public struct ColourPair
	{
		// Token: 0x0400282E RID: 10286
		public Color A;

		// Token: 0x0400282F RID: 10287
		public Color B;
	}
}
