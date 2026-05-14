using System;
using UnityEngine;

// Token: 0x0200041A RID: 1050
public class StringLightsBulb : MonoBehaviour
{
	// Token: 0x04002320 RID: 8992
	public Renderer bulbRenderer;

	// Token: 0x04002321 RID: 8993
	public global::StringLightsBulb.EmissionData[] emissionColors;

	// Token: 0x0200041B RID: 1051
	[Serializable]
	public struct EmissionData
	{
		// Token: 0x04002322 RID: 8994
		public int materialIndex;

		// Token: 0x04002323 RID: 8995
		[ColorUsage(true, true, 0f, 100f, 0f, 100f)]
		public Color onColor;

		// Token: 0x04002324 RID: 8996
		[ColorUsage(true, true, 0f, 100f, 0f, 100f)]
		public Color offColor;
	}
}
