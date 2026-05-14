using System;

// Token: 0x0200128D RID: 4749
public static class ObjectEx
{
	// Token: 0x06006F18 RID: 28440 RVA: 0x00276E58 File Offset: 0x00275058
	public static bool IsUnityNull<T>(this T obj) where T : class
	{
		return obj == null || obj.Equals(null);
	}
}
