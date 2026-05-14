using System;
using System.Runtime.CompilerServices;

namespace Unity.Collections
{
	// Token: 0x02001437 RID: 5175
	public static class NativeListEx
	{
		// Token: 0x060075F8 RID: 30200 RVA: 0x002991AC File Offset: 0x002973AC
		public static void Expand<[IsUnmanaged] T>(this NativeList<T> list, int newCapacity, bool copyContents = true) where T : struct, ValueType
		{
			if (!list.IsCreated || newCapacity > list.Capacity)
			{
				if (list.IsCreated)
				{
					if (copyContents)
					{
						list.Capacity = newCapacity;
					}
					else
					{
						list.Dispose();
						list = new NativeList<T>(newCapacity, Allocator.Persistent);
					}
				}
				else
				{
					list = new NativeList<T>(newCapacity, Allocator.Persistent);
				}
			}
			if (!copyContents)
			{
				list.Clear();
			}
		}

		// Token: 0x060075F9 RID: 30201 RVA: 0x00299214 File Offset: 0x00297414
		public static void SafeDispose<[IsUnmanaged] T>(this NativeList<T> list) where T : struct, ValueType
		{
			if (list.IsCreated)
			{
				list.Dispose();
			}
		}

		// Token: 0x060075FA RID: 30202 RVA: 0x00299224 File Offset: 0x00297424
		public static void CopyFrom<[IsUnmanaged] T>(this NativeList<T> list, in NativeArray<T>.ReadOnly from) where T : struct, ValueType
		{
			NativeArray<T>.ReadOnly readOnly = from;
			list.Resize(readOnly.Length, NativeArrayOptions.UninitializedMemory);
			readOnly = from;
			readOnly.CopyTo(list.AsArray());
		}
	}
}
