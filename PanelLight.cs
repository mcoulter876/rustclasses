using System;
using UnityEngine;

// Token: 0x02000A1B RID: 2587
public class PanelLight : global::SimpleLight
{
	// Token: 0x0400407D RID: 16509
	public global::PanelLight.ColorSetting[] colorSettings;

	// Token: 0x0400407E RID: 16510
	public MeshRenderer lightOnMesh;

	// Token: 0x02000A1C RID: 2588
	[Serializable]
	public struct ColorSetting
	{
		// Token: 0x0400407F RID: 16511
		public Translate.Phrase name;

		// Token: 0x04004080 RID: 16512
		public Translate.Phrase desc;

		// Token: 0x04004081 RID: 16513
		public Color color;

		// Token: 0x04004082 RID: 16514
		public Material mat;
	}
}
