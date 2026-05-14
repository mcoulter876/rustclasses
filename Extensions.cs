using System;
using System.Collections.Generic;

namespace TinyJSON
{
	// Token: 0x020013B4 RID: 5044
	public static class Extensions
	{
		// Token: 0x060073F2 RID: 29682 RVA: 0x0028EE1C File Offset: 0x0028D01C
		public static bool AnyOfType<TSource>(this IEnumerable<TSource> source, Type expectedType)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (expectedType == null)
			{
				throw new ArgumentNullException("expectedType");
			}
			foreach (TSource tsource in source)
			{
				if (expectedType.IsInstanceOfType(tsource))
				{
					return true;
				}
			}
			return false;
		}
	}
}
