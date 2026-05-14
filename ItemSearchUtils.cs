using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

// Token: 0x0200115F RID: 4447
public static class ItemSearchUtils
{
	// Token: 0x06006C46 RID: 27718 RVA: 0x0026E894 File Offset: 0x0026CA94
	public static IOrderedEnumerable<global::ItemDefinition> SearchForItems(string searchString, Func<global::ItemDefinition, bool> validFilter = null)
	{
		if (searchString == "")
		{
			searchString = "BALLS BALLS BALLS";
		}
		return from y in (from x in global::ItemManager.itemList
		where global::ItemSearchUtils.IsValidSearchResult(searchString, x, validFilter == null) && (validFilter == null || validFilter(x))
		select x).Take(60)
		orderby global::ItemSearchUtils.ScoreSearchResult(searchString, y)
		select y;
	}

	// Token: 0x06006C47 RID: 27719 RVA: 0x0026E900 File Offset: 0x0026CB00
	public static bool IsValidSearchResult(string search, global::ItemDefinition target, bool checkItemIsValid)
	{
		return (!checkItemIsValid || (target.isRedirectOf != null && target.redirectVendingBehaviour == global::ItemDefinition.RedirectVendingBehaviour.ListAsUniqueItem) || !target.Hidden() || target.vehicleItem) && !string.IsNullOrEmpty(target.displayName.translated) && !string.IsNullOrEmpty(target.displayDescription.translated) && (target.shortname.Contains(search, CompareOptions.IgnoreCase) || target.displayName.translated.Contains(search, CompareOptions.IgnoreCase) || target.displayDescription.translated.Contains(search, CompareOptions.IgnoreCase) || CultureInfo.CurrentCulture.CompareInfo.IndexOf(target.displayName.translated, search, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0 || CultureInfo.CurrentCulture.CompareInfo.IndexOf(target.displayDescription.translated, search, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0);
	}

	// Token: 0x06006C48 RID: 27720 RVA: 0x0026E9DC File Offset: 0x0026CBDC
	private static float ScoreSearchResult(string search, global::ItemDefinition target)
	{
		float num = 0f;
		if (target.shortname.Equals(search, StringComparison.CurrentCultureIgnoreCase) || target.displayName.translated.Equals(search, StringComparison.CurrentCultureIgnoreCase))
		{
			num -= (float)(500 - search.Length);
		}
		float a = target.shortname.Contains(search, CompareOptions.IgnoreCase) ? ((float)search.Length / (float)target.shortname.Length) : 0f;
		float b = target.displayName.translated.Contains(search, CompareOptions.IgnoreCase) ? ((float)search.Length / (float)target.displayName.translated.Length) : 0f;
		float num2 = Mathf.Max(a, b);
		num -= 50f * num2;
		if (target.displayDescription.translated.Contains(search, CompareOptions.IgnoreCase))
		{
			num -= (float)search.Length;
		}
		return num;
	}
}
