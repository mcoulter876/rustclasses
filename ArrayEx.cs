using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001285 RID: 4741
public static class ArrayEx
{
	// Token: 0x06006EF7 RID: 28407 RVA: 0x00275D68 File Offset: 0x00273F68
	public static T[] New<T>(int length)
	{
		if (length == 0)
		{
			return Array.Empty<T>();
		}
		return new T[length];
	}

	// Token: 0x06006EF8 RID: 28408 RVA: 0x00275D7C File Offset: 0x00273F7C
	public static T GetRandom<T>(this T[] array)
	{
		if (array == null || array.Length == 0)
		{
			return default(T);
		}
		return array[UnityEngine.Random.Range(0, array.Length)];
	}

	// Token: 0x06006EF9 RID: 28409 RVA: 0x00275DAC File Offset: 0x00273FAC
	public static T GetRandom<T>(this T[] array, uint seed)
	{
		if (array == null || array.Length == 0)
		{
			return default(T);
		}
		return array[SeedRandom.Range(ref seed, 0, array.Length)];
	}

	// Token: 0x06006EFA RID: 28410 RVA: 0x00275DDC File Offset: 0x00273FDC
	public static T GetRandom<T>(this T[] array, ref uint seed)
	{
		if (array == null || array.Length == 0)
		{
			return default(T);
		}
		return array[SeedRandom.Range(ref seed, 0, array.Length)];
	}

	// Token: 0x06006EFB RID: 28411 RVA: 0x00275E0C File Offset: 0x0027400C
	public static void Shuffle<T>(this T[] array, uint seed)
	{
		array.Shuffle(ref seed);
	}

	// Token: 0x06006EFC RID: 28412 RVA: 0x00275E18 File Offset: 0x00274018
	public static void Shuffle<T>(this T[] array, ref uint seed)
	{
		for (int i = 0; i < array.Length; i++)
		{
			int num = SeedRandom.Range(ref seed, 0, array.Length);
			int num2 = SeedRandom.Range(ref seed, 0, array.Length);
			T t = array[num];
			array[num] = array[num2];
			array[num2] = t;
		}
	}

	// Token: 0x06006EFD RID: 28413 RVA: 0x00275E68 File Offset: 0x00274068
	public static void BubbleSort<T>(this T[] array) where T : IComparable<T>
	{
		for (int i = 1; i < array.Length; i++)
		{
			T t = array[i];
			for (int j = i - 1; j >= 0; j--)
			{
				T t2 = array[j];
				if (t.CompareTo(t2) >= 0)
				{
					break;
				}
				array[j + 1] = t2;
				array[j] = t;
			}
		}
	}

	// Token: 0x06006EFE RID: 28414 RVA: 0x00275EC4 File Offset: 0x002740C4
	public static int BinarySearch<TElement, TNeedle>(this TElement[] array, Func<TElement, TNeedle> selector, TNeedle needle, IComparer<TNeedle> comparer = null)
	{
		if (comparer == null)
		{
			comparer = Comparer<TNeedle>.Default;
		}
		int i = 0;
		int num = array.Length - 1;
		while (i <= num)
		{
			int num2 = i + (num - i) / 2;
			TNeedle x = selector(array[num2]);
			int num3 = comparer.Compare(x, needle);
			if (num3 == 0)
			{
				return num2;
			}
			if (num3 < 0)
			{
				i = num2 + 1;
			}
			else
			{
				num = num2 - 1;
			}
		}
		return ~i;
	}
}
