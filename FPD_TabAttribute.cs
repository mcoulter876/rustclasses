using System;
using UnityEngine;

// Token: 0x0200135C RID: 4956
public class FPD_TabAttribute : PropertyAttribute
{
	// Token: 0x060071D1 RID: 29137 RVA: 0x00283024 File Offset: 0x00281224
	public FPD_TabAttribute(string headerText, float r = 0.5f, float g = 0.5f, float b = 1f, string iconContent = "", string resourcesIconPath = "", int iconSize = 24, string foldVariable = "")
	{
		this.HeaderText = headerText;
		this.R = r;
		this.G = g;
		this.B = b;
		this.IconContent = iconContent;
		this.ResourcesIconPath = resourcesIconPath;
		this.IconSize = iconSize;
		this.FoldVariable = foldVariable;
	}

	// Token: 0x04006B38 RID: 27448
	public string HeaderText;

	// Token: 0x04006B39 RID: 27449
	public float R;

	// Token: 0x04006B3A RID: 27450
	public float G;

	// Token: 0x04006B3B RID: 27451
	public float B;

	// Token: 0x04006B3C RID: 27452
	public string IconContent;

	// Token: 0x04006B3D RID: 27453
	public string ResourcesIconPath;

	// Token: 0x04006B3E RID: 27454
	public int IconSize;

	// Token: 0x04006B3F RID: 27455
	public string FoldVariable;
}
