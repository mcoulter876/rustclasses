using System;
using UnityEngine;

// Token: 0x0200135A RID: 4954
public class FPD_SuffixAttribute : PropertyAttribute
{
	// Token: 0x060071D0 RID: 29136 RVA: 0x00282FEC File Offset: 0x002811EC
	public FPD_SuffixAttribute(float min, float max, global::FPD_SuffixAttribute.SuffixMode mode = global::FPD_SuffixAttribute.SuffixMode.From0to100, string suffix = "%", bool editable = true, int wider = 0)
	{
		this.Min = min;
		this.Max = max;
		this.Mode = mode;
		this.Suffix = suffix;
		this.editableValue = editable;
		this.widerField = wider;
	}

	// Token: 0x04006B2D RID: 27437
	public readonly float Min;

	// Token: 0x04006B2E RID: 27438
	public readonly float Max;

	// Token: 0x04006B2F RID: 27439
	public readonly global::FPD_SuffixAttribute.SuffixMode Mode;

	// Token: 0x04006B30 RID: 27440
	public readonly string Suffix;

	// Token: 0x04006B31 RID: 27441
	public readonly bool editableValue;

	// Token: 0x04006B32 RID: 27442
	public readonly int widerField;

	// Token: 0x0200135B RID: 4955
	public enum SuffixMode
	{
		// Token: 0x04006B34 RID: 27444
		From0to100,
		// Token: 0x04006B35 RID: 27445
		PercentageUnclamped,
		// Token: 0x04006B36 RID: 27446
		FromMinToMax,
		// Token: 0x04006B37 RID: 27447
		FromMinToMaxRounded
	}
}
