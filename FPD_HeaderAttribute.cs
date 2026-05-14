using System;
using UnityEngine;

// Token: 0x0200134F RID: 4943
public class FPD_HeaderAttribute : PropertyAttribute
{
	// Token: 0x060071C3 RID: 29123 RVA: 0x00282E1C File Offset: 0x0028101C
	public FPD_HeaderAttribute(string headerText, float upperPadding = 6f, float bottomPadding = 4f, int addHeight = 2)
	{
		this.HeaderText = headerText;
		this.UpperPadding = upperPadding;
		this.BottomPadding = bottomPadding;
		this.Height = (float)addHeight;
	}

	// Token: 0x04006B0E RID: 27406
	public string HeaderText;

	// Token: 0x04006B0F RID: 27407
	public float UpperPadding;

	// Token: 0x04006B10 RID: 27408
	public float BottomPadding;

	// Token: 0x04006B11 RID: 27409
	public float Height;
}
