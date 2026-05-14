using System;
using UnityEngine;

// Token: 0x0200134D RID: 4941
public class FPD_FixedCurveWindowAttribute : PropertyAttribute
{
	// Token: 0x060071C1 RID: 29121 RVA: 0x00282DD4 File Offset: 0x00280FD4
	public FPD_FixedCurveWindowAttribute(float startTime = 0f, float startValue = 0f, float endTime = 1f, float endValue = 1f, float r = 0f, float g = 1f, float b = 1f, float a = 1f)
	{
		this.StartTime = startTime;
		this.StartValue = startValue;
		this.EndTime = endTime;
		this.EndValue = endValue;
		this.Color = new Color(r, g, b, a);
	}

	// Token: 0x04006B08 RID: 27400
	public float StartTime;

	// Token: 0x04006B09 RID: 27401
	public float EndTime;

	// Token: 0x04006B0A RID: 27402
	public float StartValue;

	// Token: 0x04006B0B RID: 27403
	public float EndValue;

	// Token: 0x04006B0C RID: 27404
	public Color Color;
}
