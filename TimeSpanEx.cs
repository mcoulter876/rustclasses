using System;

// Token: 0x02001293 RID: 4755
public static class TimeSpanEx
{
	// Token: 0x06006F2B RID: 28459 RVA: 0x00277164 File Offset: 0x00275364
	public static string ToShortString(this TimeSpan timeSpan)
	{
		return string.Format("{0:00}:{1:00}:{2:00}", (int)timeSpan.TotalHours, timeSpan.Minutes, timeSpan.Seconds);
	}

	// Token: 0x06006F2C RID: 28460 RVA: 0x00277198 File Offset: 0x00275398
	public static string ToShortStringNoHours(this TimeSpan timeSpan)
	{
		return string.Format("{0:00}:{1:00}", timeSpan.Minutes, timeSpan.Seconds);
	}
}
