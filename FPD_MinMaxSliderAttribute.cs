using System;
using UnityEngine;

// Token: 0x02001352 RID: 4946
public class FPD_MinMaxSliderAttribute : PropertyAttribute
{
	// Token: 0x060071C7 RID: 29127 RVA: 0x00282E94 File Offset: 0x00281094
	public FPD_MinMaxSliderAttribute(int min, int max)
	{
		this.MinValue = (float)min;
		this.MaxValue = (float)max;
	}

	// Token: 0x04006B14 RID: 27412
	public float MinValue = -60f;

	// Token: 0x04006B15 RID: 27413
	public float MaxValue = 60f;
}
