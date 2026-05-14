using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Unity.Collections
{
	// Token: 0x02001435 RID: 5173
	public static class NativeArrayEx
	{
		// Token: 0x060075EC RID: 30188 RVA: 0x00298FA8 File Offset: 0x002971A8
		public static void Add<[IsUnmanaged] T>(this NativeArray<T> array, T item, ref int size) where T : struct, ValueType
		{
			if (size >= array.Length)
			{
				ref array.Expand(array.Length * 2, NativeArrayOptions.ClearMemory, true, false);
			}
			array[size] = item;
			size++;
		}

		// Token: 0x060075ED RID: 30189 RVA: 0x00298FD4 File Offset: 0x002971D4
		public static void RemoveUnordered<[IsUnmanaged] T>(this NativeArray<T> array, int index, ref int count) where T : struct, ValueType
		{
			int num = count - 1;
			if (index != num)
			{
				array[index] = array[num];
			}
			count--;
		}

		// Token: 0x060075EE RID: 30190 RVA: 0x00299000 File Offset: 0x00297200
		public static void Expand<T>(this NativeArray<T> array, int newCapacity, NativeArrayOptions options = NativeArrayOptions.ClearMemory, bool copyContents = true, bool usePowerOfTwo = false) where T : struct
		{
			if (newCapacity > array.Length)
			{
				NativeArray<T> nativeArray = new NativeArray<T>(usePowerOfTwo ? Mathf.NextPowerOfTwo(newCapacity) : newCapacity, Allocator.Persistent, options);
				if (array.IsCreated)
				{
					if (copyContents)
					{
						array.CopyTo(nativeArray.GetSubArray(0, array.Length));
					}
					array.Dispose();
				}
				array = nativeArray;
			}
		}

		// Token: 0x060075EF RID: 30191 RVA: 0x00299058 File Offset: 0x00297258
		public static void SafeDispose<[IsUnmanaged] T>(this NativeArray<T> array) where T : struct, ValueType
		{
			if (array.IsCreated)
			{
				array.Dispose();
			}
		}

		// Token: 0x060075F0 RID: 30192 RVA: 0x00299068 File Offset: 0x00297268
		public unsafe static void MemClear<T>(this NativeArray<T> array) where T : struct
		{
			void* unsafeBufferPointerWithoutChecks = NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<T>(array);
			int num = UnsafeUtility.SizeOf<T>();
			NativeArray<T> nativeArray = array;
			UnsafeUtility.MemClear(unsafeBufferPointerWithoutChecks, (long)(num * nativeArray.Length));
		}

		// Token: 0x060075F1 RID: 30193 RVA: 0x0029909C File Offset: 0x0029729C
		public unsafe static void MemSet<T>(this NativeArray<T> array, byte value) where T : struct
		{
			void* unsafeBufferPointerWithoutChecks = NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<T>(array);
			int num = UnsafeUtility.SizeOf<T>();
			NativeArray<T> nativeArray = array;
			UnsafeUtility.MemSet(unsafeBufferPointerWithoutChecks, value, (long)(num * nativeArray.Length));
		}

		// Token: 0x060075F2 RID: 30194 RVA: 0x002990D0 File Offset: 0x002972D0
		public static NativeBitArray AsBitArray<T>(this NativeArray<T> array) where T : struct
		{
			return NativeBitArrayUnsafeUtility.ConvertExistingDataToNativeBitArray(NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<T>(array), array.Length, Allocator.None);
		}

		// Token: 0x060075F3 RID: 30195 RVA: 0x002990F0 File Offset: 0x002972F0
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private static void CheckReinterpretLoadRange<U, T>(this NativeArray<T>.ReadOnly array, int sourceIndex) where U : struct where T : struct
		{
		}

		// Token: 0x060075F4 RID: 30196 RVA: 0x002990F4 File Offset: 0x002972F4
		public unsafe static U ReinterpretLoad<U, T>(this NativeArray<T>.ReadOnly array, int sourceIndex) where U : struct where T : struct
		{
			return UnsafeUtility.ReadArrayElement<U>((void*)((byte*)array.GetUnsafeReadOnlyPtr<T>() + (long)UnsafeUtility.SizeOf<T>() * (long)sourceIndex), 0);
		}

		// Token: 0x060075F5 RID: 30197 RVA: 0x00299114 File Offset: 0x00297314
		public static bool TryFindRegion<T>(this NativeArray<T> array, T value, ref int index, ref int length) where T : struct, IEquatable<T>
		{
			index += length;
			while (index < array.Length && !EqualityComparer<T>.Default.Equals(array[index], value))
			{
				index++;
			}
			if (index == array.Length)
			{
				return false;
			}
			length = 1;
			while (index + length < array.Length && EqualityComparer<T>.Default.Equals(array[index + length], value))
			{
				length++;
			}
			return true;
		}

		// Token: 0x060075F6 RID: 30198 RVA: 0x0029918C File Offset: 0x0029738C
		public static bool GenericEquals<T>(T a, T b) where T : IEquatable<T>
		{
			return a.Equals(b);
		}
	}
}
