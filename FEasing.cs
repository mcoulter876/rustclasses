using System;
using UnityEngine;

// Token: 0x02001347 RID: 4935
public static class FEasing
{
	// Token: 0x060071AA RID: 29098 RVA: 0x00282964 File Offset: 0x00280B64
	public static float EaseInCubic(float start, float end, float value, float ignore = 1f)
	{
		end -= start;
		return end * value * value * value + start;
	}

	// Token: 0x060071AB RID: 29099 RVA: 0x00282974 File Offset: 0x00280B74
	public static float EaseOutCubic(float start, float end, float value, float ignore = 1f)
	{
		value -= 1f;
		end -= start;
		return end * (value * value * value + 1f) + start;
	}

	// Token: 0x060071AC RID: 29100 RVA: 0x00282994 File Offset: 0x00280B94
	public static float EaseInOutCubic(float start, float end, float value, float ignore = 1f)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * value * value * value + start;
		}
		value -= 2f;
		return end * 0.5f * (value * value * value + 2f) + start;
	}

	// Token: 0x060071AD RID: 29101 RVA: 0x002829E8 File Offset: 0x00280BE8
	public static float EaseOutElastic(float start, float end, float value, float rangeMul = 1f)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f * rangeMul;
		float num3 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num) == 1f)
		{
			return start + end;
		}
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 * 0.25f * rangeMul;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		return num3 * Mathf.Pow(2f, -10f * value * rangeMul) * Mathf.Sin((value * num - num4) * 6.2831855f / num2) + end + start;
	}

	// Token: 0x060071AE RID: 29102 RVA: 0x00282A88 File Offset: 0x00280C88
	public static float EaseInElastic(float start, float end, float value, float rangeMul = 1f)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f * rangeMul;
		float num3 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num) == 1f)
		{
			return start + end;
		}
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 / 4f * rangeMul;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		return -(num3 * Mathf.Pow(2f, 10f * rangeMul * (value -= 1f)) * Mathf.Sin((value * num - num4) * 6.2831855f / num2)) + start;
	}

	// Token: 0x060071AF RID: 29103 RVA: 0x00282B30 File Offset: 0x00280D30
	public static float EaseInOutElastic(float start, float end, float value, float rangeMul = 1f)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f * rangeMul;
		float num3 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num * 0.5f) == 2f)
		{
			return start + end;
		}
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 / 4f * rangeMul;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		if (value < 1f)
		{
			return -0.5f * (num3 * Mathf.Pow(2f, 10f * (value -= 1f)) * Mathf.Sin((value * num - num4) * 6.2831855f / num2)) + start;
		}
		return num3 * Mathf.Pow(2f, -10f * rangeMul * (value -= 1f)) * Mathf.Sin((value * num - num4) * 6.2831855f / num2) * 0.5f + end + start;
	}

	// Token: 0x060071B0 RID: 29104 RVA: 0x00282C24 File Offset: 0x00280E24
	public static float EaseInExpo(float start, float end, float value, float ignore = 1f)
	{
		end -= start;
		return end * Mathf.Pow(2f, 10f * (value - 1f)) + start;
	}

	// Token: 0x060071B1 RID: 29105 RVA: 0x00282C48 File Offset: 0x00280E48
	public static float EaseOutExpo(float start, float end, float value, float ignore = 1f)
	{
		end -= start;
		return end * (-Mathf.Pow(2f, -10f * value) + 1f) + start;
	}

	// Token: 0x060071B2 RID: 29106 RVA: 0x00282C6C File Offset: 0x00280E6C
	public static float EaseInOutExpo(float start, float end, float value, float ignore = 1f)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * Mathf.Pow(2f, 10f * (value - 1f)) + start;
		}
		value -= 1f;
		return end * 0.5f * (-Mathf.Pow(2f, -10f * value) + 2f) + start;
	}

	// Token: 0x060071B3 RID: 29107 RVA: 0x00282CDC File Offset: 0x00280EDC
	public static float Linear(float start, float end, float value, float ignore = 1f)
	{
		return Mathf.Lerp(start, end, value);
	}

	// Token: 0x060071B4 RID: 29108 RVA: 0x00282CE8 File Offset: 0x00280EE8
	public static global::FEasing.Function GetEasingFunction(global::FEasing.EFease easingFunction)
	{
		if (easingFunction == global::FEasing.EFease.EaseInCubic)
		{
			return new global::FEasing.Function(global::FEasing.EaseInCubic);
		}
		if (easingFunction == global::FEasing.EFease.EaseOutCubic)
		{
			return new global::FEasing.Function(global::FEasing.EaseOutCubic);
		}
		if (easingFunction == global::FEasing.EFease.EaseInOutCubic)
		{
			return new global::FEasing.Function(global::FEasing.EaseInOutCubic);
		}
		if (easingFunction == global::FEasing.EFease.EaseInElastic)
		{
			return new global::FEasing.Function(global::FEasing.EaseInElastic);
		}
		if (easingFunction == global::FEasing.EFease.EaseOutElastic)
		{
			return new global::FEasing.Function(global::FEasing.EaseOutElastic);
		}
		if (easingFunction == global::FEasing.EFease.EaseInOutElastic)
		{
			return new global::FEasing.Function(global::FEasing.EaseInOutElastic);
		}
		if (easingFunction == global::FEasing.EFease.EaseInExpo)
		{
			return new global::FEasing.Function(global::FEasing.EaseInExpo);
		}
		if (easingFunction == global::FEasing.EFease.EaseOutExpo)
		{
			return new global::FEasing.Function(global::FEasing.EaseOutExpo);
		}
		if (easingFunction == global::FEasing.EFease.EaseInOutExpo)
		{
			return new global::FEasing.Function(global::FEasing.EaseInOutExpo);
		}
		if (easingFunction == global::FEasing.EFease.Linear)
		{
			return new global::FEasing.Function(global::FEasing.Linear);
		}
		return null;
	}

	// Token: 0x02001348 RID: 4936
	public enum EFease
	{
		// Token: 0x04006AFE RID: 27390
		EaseInCubic,
		// Token: 0x04006AFF RID: 27391
		EaseOutCubic,
		// Token: 0x04006B00 RID: 27392
		EaseInOutCubic,
		// Token: 0x04006B01 RID: 27393
		EaseInOutElastic,
		// Token: 0x04006B02 RID: 27394
		EaseInElastic,
		// Token: 0x04006B03 RID: 27395
		EaseOutElastic,
		// Token: 0x04006B04 RID: 27396
		EaseInExpo,
		// Token: 0x04006B05 RID: 27397
		EaseOutExpo,
		// Token: 0x04006B06 RID: 27398
		EaseInOutExpo,
		// Token: 0x04006B07 RID: 27399
		Linear
	}

	// Token: 0x02001349 RID: 4937
	// (Invoke) Token: 0x060071B6 RID: 29110
	public delegate float Function(float s, float e, float v, float extraParameter = 1f);
}
