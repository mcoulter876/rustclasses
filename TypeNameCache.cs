using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// Token: 0x02000554 RID: 1364
public static class TypeNameCache
{
	// Token: 0x06003E27 RID: 15911 RVA: 0x0017A6A4 File Offset: 0x001788A4
	public static string GetName(Type type)
	{
		string text;
		if (!global::TypeNameCache.cache.TryGetValue(type, out text))
		{
			text = global::TypeNameCache.CalculateName(type);
			global::TypeNameCache.cache[type] = text;
		}
		return text;
	}

	// Token: 0x06003E28 RID: 15912 RVA: 0x0017A6D4 File Offset: 0x001788D4
	private static string CalculateName(Type type)
	{
		string text = type.ToString();
		text = global::TypeNameCache.genericPrefixRegex.Replace(text, "<");
		return text.Replace("]", ">");
	}

	// Token: 0x06003E29 RID: 15913 RVA: 0x0017A70C File Offset: 0x0017890C
	public static void ClearCache()
	{
		global::TypeNameCache.cache.Clear();
	}

	// Token: 0x040028E6 RID: 10470
	private static Dictionary<Type, string> cache = new Dictionary<Type, string>();

	// Token: 0x040028E7 RID: 10471
	private static Regex genericPrefixRegex = new Regex("`\\d+\\[");
}
