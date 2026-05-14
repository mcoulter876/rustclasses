using System;
using UnityEngine;

// Token: 0x02000A10 RID: 2576
public static class DigitalClockEx
{
	// Token: 0x06005238 RID: 21048 RVA: 0x001D830C File Offset: 0x001D650C
	public static TimeSpan ToTimeSpan(this float value)
	{
		int num = Mathf.RoundToInt(value * 60f);
		int hours = num / 60;
		int minutes = num % 60;
		return new TimeSpan(hours, minutes, 0);
	}

	// Token: 0x06005239 RID: 21049 RVA: 0x001D8338 File Offset: 0x001D6538
	public static float ToFloat(this TimeSpan timeSpan)
	{
		float hours = (float)timeSpan.Hours;
		float num = (float)timeSpan.Minutes / 60f;
		return hours + num;
	}
}
