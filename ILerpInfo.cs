using System;

// Token: 0x02000678 RID: 1656
public interface ILerpInfo
{
	// Token: 0x06004113 RID: 16659
	float GetExtrapolationTime();

	// Token: 0x06004114 RID: 16660
	float GetInterpolationDelay(global::ILerpInfo.LerpType lerpType);

	// Token: 0x06004115 RID: 16661
	float GetInterpolationSmoothing();

	// Token: 0x02000679 RID: 1657
	public enum LerpType
	{
		// Token: 0x04002E30 RID: 11824
		Generic,
		// Token: 0x04002E31 RID: 11825
		Position
	}
}
