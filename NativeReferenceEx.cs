using System;
using System.Runtime.CompilerServices;

namespace Unity.Collections
{
	// Token: 0x02001436 RID: 5174
	public static class NativeReferenceEx
	{
		// Token: 0x060075F7 RID: 30199 RVA: 0x0029919C File Offset: 0x0029739C
		public static void SafeDispose<[IsUnmanaged] T>(this NativeReference<T> reference) where T : struct, ValueType
		{
			if (reference.IsCreated)
			{
				reference.Dispose();
			}
		}
	}
}
