using System;

// Token: 0x0200129E RID: 4766
public static class CollectionUtil
{
	// Token: 0x06006F5C RID: 28508 RVA: 0x00278494 File Offset: 0x00276694
	public unsafe static void SortInplace<T>(Span<T> values, Span<int> indices)
	{
		for (int i = 0; i < indices.Length; i++)
		{
			int num = i;
			int num2 = *indices[i];
			if (num2 != -1)
			{
				if (num != num2)
				{
					while (num2 != -1 && num != num2)
					{
						T t = *values[num2];
						*values[num2] = *values[i];
						*values[i] = t;
						*indices[num] = -1;
						num = num2;
						num2 = *indices[num2];
					}
				}
			}
		}
	}

	// Token: 0x06006F5D RID: 28509 RVA: 0x00278520 File Offset: 0x00276720
	public unsafe static void ScatterOutInplace<T>(Span<T> values, ReadOnlySpan<int> indices, T defValue = default(T))
	{
		int i = indices.Length;
		while (i > 0)
		{
			i--;
			int num = *indices[i];
			if (i != num)
			{
				*values[num] = *values[i];
				*values[i] = defValue;
			}
		}
	}

	// Token: 0x06006F5E RID: 28510 RVA: 0x00278578 File Offset: 0x00276778
	public unsafe static void ScatterTo<T>(ReadOnlySpan<T> from, Span<T> to, ReadOnlySpan<int> indicesTo)
	{
		for (int i = 0; i < indicesTo.Length; i++)
		{
			*to[*indicesTo[i]] = *from[i];
		}
	}
}
