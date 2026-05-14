using System;
using UnityEngine;

// Token: 0x02001358 RID: 4952
public class FPD_PercentageAttribute : PropertyAttribute
{
	// Token: 0x060071CF RID: 29135 RVA: 0x00282FB4 File Offset: 0x002811B4
	public FPD_PercentageAttribute(float min, float max, bool goOver100Perc = false, bool editable = true, string suffix = "%", bool basicFromTo = false)
	{
		this.Min = min;
		this.Max = max;
		this.from0to100 = !goOver100Perc;
		this.editableValue = editable;
		this.Suffix = suffix;
		this.basic = basicFromTo;
	}

	// Token: 0x04006B22 RID: 27426
	public readonly float Min;

	// Token: 0x04006B23 RID: 27427
	public readonly float Max;

	// Token: 0x04006B24 RID: 27428
	public readonly string Suffix;

	// Token: 0x04006B25 RID: 27429
	public readonly bool from0to100;

	// Token: 0x04006B26 RID: 27430
	public readonly bool editableValue;

	// Token: 0x04006B27 RID: 27431
	public readonly bool basic;

	// Token: 0x02001359 RID: 4953
	public enum SuffixMode
	{
		// Token: 0x04006B29 RID: 27433
		From0to100,
		// Token: 0x04006B2A RID: 27434
		PercentageUnclamped,
		// Token: 0x04006B2B RID: 27435
		FromMinToMax,
		// Token: 0x04006B2C RID: 27436
		FromMinToMaxRounded
	}
}
