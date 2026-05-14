using System;
using Facepunch;
using UnityEngine;

// Token: 0x02001295 RID: 4757
public static class FuzzySearch
{
	// Token: 0x06006F2E RID: 28462 RVA: 0x002771C4 File Offset: 0x002753C4
	private static int DamerauLevenshteinDistance(string source, string target)
	{
		if (global::FuzzySearch._levenshteinDistancePool == null)
		{
			global::FuzzySearch._levenshteinDistancePool = new ArrayPool<int>(256);
		}
		if (string.IsNullOrEmpty(source))
		{
			if (!string.IsNullOrEmpty(target))
			{
				return target.Length;
			}
			return 0;
		}
		else
		{
			if (string.IsNullOrEmpty(target))
			{
				return source.Length;
			}
			if (source.Length > target.Length)
			{
				string text = target;
				string text2 = source;
				source = text;
				target = text2;
			}
			int length = source.Length;
			int length2 = target.Length;
			int[] array = global::FuzzySearch._levenshteinDistancePool.Rent(length2 + 1);
			int[] array2 = global::FuzzySearch._levenshteinDistancePool.Rent(length2 + 1);
			int[] array3 = global::FuzzySearch._levenshteinDistancePool.Rent(length2 + 1);
			int result;
			try
			{
				for (int i = 0; i <= length2; i++)
				{
					array[i] = i;
				}
				for (int j = 1; j <= length; j++)
				{
					array2[0] = j;
					for (int k = 1; k <= length2; k++)
					{
						int num = (source[j - 1] == target[k - 1]) ? 0 : 1;
						int val = array[k] + 1;
						int val2 = array2[k - 1] + 1;
						int val3 = array[k - 1] + num;
						int num2 = Math.Min(Math.Min(val, val2), val3);
						if (j > 1 && k > 1 && source[j - 1] == target[k - 2] && source[j - 2] == target[k - 1])
						{
							num2 = Math.Min(num2, array3[k - 2] + num);
						}
						array2[k] = num2;
					}
					int[] array4 = array;
					int[] array5 = array2;
					int[] array6 = array3;
					array3 = array4;
					array = array5;
					array2 = array6;
				}
				result = array[length2];
			}
			finally
			{
				global::FuzzySearch._levenshteinDistancePool.Return(array);
				global::FuzzySearch._levenshteinDistancePool.Return(array2);
				global::FuzzySearch._levenshteinDistancePool.Return(array3);
			}
			return result;
		}
	}

	// Token: 0x06006F2F RID: 28463 RVA: 0x0027738C File Offset: 0x0027558C
	public static bool IsSimilarWithThreshold(string source, string target, float threshold)
	{
		bool flag = string.IsNullOrEmpty(source);
		bool flag2 = string.IsNullOrEmpty(target);
		if (flag && flag2)
		{
			return true;
		}
		if (flag || flag2)
		{
			return false;
		}
		string text = source.ToLower().Trim();
		string text2 = target.ToLower().Trim();
		int num = global::FuzzySearch.DamerauLevenshteinDistance(text, text2);
		if (num <= 3)
		{
			return true;
		}
		int num2 = Mathf.Max(text.Length, text2.Length);
		return 1f - (float)num / (float)num2 >= threshold;
	}

	// Token: 0x06006F30 RID: 28464 RVA: 0x00277404 File Offset: 0x00275604
	public static bool IsSimilar(string source, string target)
	{
		return global::FuzzySearch.IsSimilarWithThreshold(source, target, global::FuzzySearch.search_similarity_modifier);
	}

	// Token: 0x06006F31 RID: 28465 RVA: 0x00277414 File Offset: 0x00275614
	public static bool IsSimilarFuzzy(this string source, string target)
	{
		return global::FuzzySearch.IsSimilar(source, target);
	}

	// Token: 0x06006F32 RID: 28466 RVA: 0x00277420 File Offset: 0x00275620
	public static bool IsSimilarFuzzy(this string source, string target, float threshold)
	{
		return global::FuzzySearch.IsSimilarWithThreshold(source, target, threshold);
	}

	// Token: 0x0400685D RID: 26717
	[ClientVar(Help = "How similar the server name must be to the search filter to be included in the results. (0 is exact match, 1 is no match at all)")]
	public static float search_similarity_modifier = 0.14f;

	// Token: 0x0400685E RID: 26718
	private static ArrayPool<int> _levenshteinDistancePool;
}
