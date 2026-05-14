using System;
using UnityEngine;

// Token: 0x02001354 RID: 4948
public class BackgroundColorAttribute : PropertyAttribute
{
	// Token: 0x060071C9 RID: 29129 RVA: 0x00282EE4 File Offset: 0x002810E4
	public BackgroundColorAttribute()
	{
		this.r = (this.g = (this.b = (this.a = 1f)));
	}

	// Token: 0x060071CA RID: 29130 RVA: 0x00282F20 File Offset: 0x00281120
	public BackgroundColorAttribute(float aR, float aG, float aB, float aA)
	{
		this.r = aR;
		this.g = aG;
		this.b = aB;
		this.a = aA;
	}

	// Token: 0x170008D2 RID: 2258
	// (get) Token: 0x060071CB RID: 29131 RVA: 0x00282F48 File Offset: 0x00281148
	public Color Color
	{
		get
		{
			return new Color(this.r, this.g, this.b, this.a);
		}
	}

	// Token: 0x04006B19 RID: 27417
	public float r;

	// Token: 0x04006B1A RID: 27418
	public float g;

	// Token: 0x04006B1B RID: 27419
	public float b;

	// Token: 0x04006B1C RID: 27420
	public float a;
}
