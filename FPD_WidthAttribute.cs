using System;
using UnityEngine;

// Token: 0x02001355 RID: 4949
public class FPD_WidthAttribute : PropertyAttribute
{
	// Token: 0x060071CC RID: 29132 RVA: 0x00282F68 File Offset: 0x00281168
	public FPD_WidthAttribute(int labelWidth)
	{
		this.LabelWidth = (float)labelWidth;
	}

	// Token: 0x04006B1D RID: 27421
	public float LabelWidth;
}
