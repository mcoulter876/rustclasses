using System;
using System.Collections.Generic;

// Token: 0x02001287 RID: 4743
public static class CollectionEx
{
	// Token: 0x06006F08 RID: 28424 RVA: 0x0027654C File Offset: 0x0027474C
	public static bool IsNullOrEmpty<T>(this ICollection<T> collection)
	{
		return collection == null || collection.Count == 0;
	}

	// Token: 0x06006F09 RID: 28425 RVA: 0x0027655C File Offset: 0x0027475C
	public static bool IsEmpty<T>(this ICollection<T> collection)
	{
		return collection.Count == 0;
	}
}
