using System;
using UnityEngine;

// Token: 0x02001357 RID: 4951
public class FPD_HorizontalLineAttribute : PropertyAttribute
{
	// Token: 0x060071CE RID: 29134 RVA: 0x00282F9C File Offset: 0x0028119C
	public FPD_HorizontalLineAttribute(float r = 0.55f, float g = 0.55f, float b = 0.55f, float a = 0.7f)
	{
		this.color = new Color(r, g, b, a);
	}

	// Token: 0x04006B21 RID: 27425
	public Color color;
}
