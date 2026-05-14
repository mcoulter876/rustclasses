using System;

// Token: 0x02000AC8 RID: 2760
public static class HitAreaUtil
{
	// Token: 0x06005586 RID: 21894 RVA: 0x001E779C File Offset: 0x001E599C
	public static string Format(global::HitArea area)
	{
		if (area == (global::HitArea)0)
		{
			return "None";
		}
		if (area == (global::HitArea)-1)
		{
			return "Generic";
		}
		return area.ToString();
	}
}
