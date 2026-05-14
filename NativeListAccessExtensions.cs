using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace Facepunch.NativeMeshSimplification
{
	// Token: 0x020015E0 RID: 5600
	public static class NativeListAccessExtensions
	{
		// Token: 0x06007C76 RID: 31862 RVA: 0x002BEF2C File Offset: 0x002BD12C
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private static void ArrayBoundsCheck<[IsUnmanaged] T>(in NativeList<T> list, int i) where T : struct, ValueType
		{
			if (i < 0 || i >= list.Length)
			{
				throw new IndexOutOfRangeException();
			}
		}

		// Token: 0x06007C77 RID: 31863 RVA: 0x002BEF44 File Offset: 0x002BD144
		public unsafe static ref T Get<[IsUnmanaged] T>(this NativeList<T> list, int index) where T : struct, ValueType
		{
			return ref list.GetUnsafePtr<T>()[(IntPtr)index * (IntPtr)sizeof(T) / (IntPtr)sizeof(T)];
		}

		// Token: 0x06007C78 RID: 31864 RVA: 0x002BEF5C File Offset: 0x002BD15C
		public static ref readonly T GetReadonly<[IsUnmanaged] T>(this NativeList<T> list, int index) where T : struct, ValueType
		{
			return list.GetUnsafeReadOnlyPtr<T>() + (IntPtr)index * (IntPtr)sizeof(T) / (IntPtr)sizeof(T);
		}
	}
}
