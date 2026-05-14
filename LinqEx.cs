using System;
using System.Collections.Generic;

// Token: 0x0200128A RID: 4746
public static class LinqEx
{
	// Token: 0x06006F12 RID: 28434 RVA: 0x00276904 File Offset: 0x00274B04
	public static int MaxIndex<T>(this IEnumerable<T> sequence) where T : IComparable<T>
	{
		int num = -1;
		T other = default(T);
		int num2 = 0;
		foreach (T t in sequence)
		{
			if (t.CompareTo(other) > 0 || num == -1)
			{
				num = num2;
				other = t;
			}
			num2++;
		}
		return num;
	}
}
