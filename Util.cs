using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;

namespace GamePhysicsJobs
{
	// Token: 0x020015AD RID: 5549
	[BurstCompile]
	internal static class Util
	{
		// Token: 0x06007BD6 RID: 31702 RVA: 0x002BB5FC File Offset: 0x002B97FC
		[BurstCompile]
		public static int FindFreeSlot(int rayInd, in NativeArray<RaycastHit> hits, int maxHitsPerRay, out int endInd)
		{
			return Util.FindFreeSlot_00007B5D$BurstDirectCall.Invoke(rayInd, hits, maxHitsPerRay, out endInd);
		}

		// Token: 0x06007BD7 RID: 31703 RVA: 0x002BB608 File Offset: 0x002B9808
		[BurstCompile]
		public static int FindFreeSlot(int rayInd, in NativeArray<RaycastHit>.ReadOnly hits, int maxHitsPerRay, out int endInd)
		{
			return Util.FindFreeSlot_00007B5E$BurstDirectCall.Invoke(rayInd, hits, maxHitsPerRay, out endInd);
		}

		// Token: 0x06007BD8 RID: 31704 RVA: 0x002BB614 File Offset: 0x002B9814
		[BurstCompile]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static int FindFreeSlot$BurstManaged(int rayInd, in NativeArray<RaycastHit> hits, int maxHitsPerRay, out int endInd)
		{
			int i = rayInd * maxHitsPerRay;
			endInd = i + maxHitsPerRay;
			while (i < endInd)
			{
				NativeArray<RaycastHit> nativeArray = hits;
				if (nativeArray[i].colliderInstanceID == 0)
				{
					break;
				}
				i++;
			}
			return i;
		}

		// Token: 0x06007BD9 RID: 31705 RVA: 0x002BB650 File Offset: 0x002B9850
		[BurstCompile]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static int FindFreeSlot$BurstManaged(int rayInd, in NativeArray<RaycastHit>.ReadOnly hits, int maxHitsPerRay, out int endInd)
		{
			int i = rayInd * maxHitsPerRay;
			endInd = i + maxHitsPerRay;
			while (i < endInd)
			{
				NativeArray<RaycastHit>.ReadOnly readOnly = hits;
				if (readOnly[i].colliderInstanceID == 0)
				{
					break;
				}
				i++;
			}
			return i;
		}

		// Token: 0x020015AE RID: 5550
		// (Invoke) Token: 0x06007BDB RID: 31707
		internal delegate int FindFreeSlot_00007B5D$PostfixBurstDelegate(int rayInd, in NativeArray<RaycastHit> hits, int maxHitsPerRay, out int endInd);

		// Token: 0x020015AF RID: 5551
		internal static class FindFreeSlot_00007B5D$BurstDirectCall
		{
			// Token: 0x06007BDE RID: 31710 RVA: 0x002BB68C File Offset: 0x002B988C
			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
			{
				if (Util.FindFreeSlot_00007B5D$BurstDirectCall.Pointer == 0)
				{
					Util.FindFreeSlot_00007B5D$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(Util.FindFreeSlot_00007B5D$BurstDirectCall.DeferredCompilation, methodof(Util.FindFreeSlot$BurstManaged(int, NativeArray<RaycastHit>*, int, int*)).MethodHandle, typeof(Util.FindFreeSlot_00007B5D$PostfixBurstDelegate).TypeHandle);
				}
				A_0 = Util.FindFreeSlot_00007B5D$BurstDirectCall.Pointer;
			}

			// Token: 0x06007BDF RID: 31711 RVA: 0x002BB6B8 File Offset: 0x002B98B8
			private static IntPtr GetFunctionPointer()
			{
				IntPtr result = (IntPtr)0;
				Util.FindFreeSlot_00007B5D$BurstDirectCall.GetFunctionPointerDiscard(ref result);
				return result;
			}

			// Token: 0x06007BE0 RID: 31712 RVA: 0x002BB6D0 File Offset: 0x002B98D0
			public unsafe static void Constructor()
			{
				Util.FindFreeSlot_00007B5D$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(Util.FindFreeSlot(int, NativeArray<RaycastHit>*, int, int*)).MethodHandle);
			}

			// Token: 0x06007BE1 RID: 31713 RVA: 0x002BB6E4 File Offset: 0x002B98E4
			public static void Initialize()
			{
			}

			// Token: 0x06007BE2 RID: 31714 RVA: 0x002BB6E8 File Offset: 0x002B98E8
			// Note: this type is marked as 'beforefieldinit'.
			static FindFreeSlot_00007B5D$BurstDirectCall()
			{
				Util.FindFreeSlot_00007B5D$BurstDirectCall.Constructor();
			}

			// Token: 0x06007BE3 RID: 31715 RVA: 0x002BB6F0 File Offset: 0x002B98F0
			public static int Invoke(int rayInd, in NativeArray<RaycastHit> hits, int maxHitsPerRay, out int endInd)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = Util.FindFreeSlot_00007B5D$BurstDirectCall.GetFunctionPointer();
					if (functionPointer != 0)
					{
						return calli(System.Int32(System.Int32,Unity.Collections.NativeArray`1<UnityEngine.RaycastHit>&,System.Int32,System.Int32&), rayInd, ref hits, maxHitsPerRay, ref endInd, functionPointer);
					}
				}
				return Util.FindFreeSlot$BurstManaged(rayInd, hits, maxHitsPerRay, out endInd);
			}

			// Token: 0x0400769A RID: 30362
			private static IntPtr Pointer;

			// Token: 0x0400769B RID: 30363
			private static IntPtr DeferredCompilation;
		}

		// Token: 0x020015B0 RID: 5552
		// (Invoke) Token: 0x06007BE5 RID: 31717
		internal delegate int FindFreeSlot_00007B5E$PostfixBurstDelegate(int rayInd, in NativeArray<RaycastHit>.ReadOnly hits, int maxHitsPerRay, out int endInd);

		// Token: 0x020015B1 RID: 5553
		internal static class FindFreeSlot_00007B5E$BurstDirectCall
		{
			// Token: 0x06007BE8 RID: 31720 RVA: 0x002BB728 File Offset: 0x002B9928
			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
			{
				if (Util.FindFreeSlot_00007B5E$BurstDirectCall.Pointer == 0)
				{
					Util.FindFreeSlot_00007B5E$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(Util.FindFreeSlot_00007B5E$BurstDirectCall.DeferredCompilation, methodof(Util.FindFreeSlot$BurstManaged(int, NativeArray<RaycastHit>.ReadOnly*, int, int*)).MethodHandle, typeof(Util.FindFreeSlot_00007B5E$PostfixBurstDelegate).TypeHandle);
				}
				A_0 = Util.FindFreeSlot_00007B5E$BurstDirectCall.Pointer;
			}

			// Token: 0x06007BE9 RID: 31721 RVA: 0x002BB754 File Offset: 0x002B9954
			private static IntPtr GetFunctionPointer()
			{
				IntPtr result = (IntPtr)0;
				Util.FindFreeSlot_00007B5E$BurstDirectCall.GetFunctionPointerDiscard(ref result);
				return result;
			}

			// Token: 0x06007BEA RID: 31722 RVA: 0x002BB76C File Offset: 0x002B996C
			public unsafe static void Constructor()
			{
				Util.FindFreeSlot_00007B5E$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(Util.FindFreeSlot(int, NativeArray<RaycastHit>.ReadOnly*, int, int*)).MethodHandle);
			}

			// Token: 0x06007BEB RID: 31723 RVA: 0x002BB780 File Offset: 0x002B9980
			public static void Initialize()
			{
			}

			// Token: 0x06007BEC RID: 31724 RVA: 0x002BB784 File Offset: 0x002B9984
			// Note: this type is marked as 'beforefieldinit'.
			static FindFreeSlot_00007B5E$BurstDirectCall()
			{
				Util.FindFreeSlot_00007B5E$BurstDirectCall.Constructor();
			}

			// Token: 0x06007BED RID: 31725 RVA: 0x002BB78C File Offset: 0x002B998C
			public static int Invoke(int rayInd, in NativeArray<RaycastHit>.ReadOnly hits, int maxHitsPerRay, out int endInd)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = Util.FindFreeSlot_00007B5E$BurstDirectCall.GetFunctionPointer();
					if (functionPointer != 0)
					{
						return calli(System.Int32(System.Int32,Unity.Collections.NativeArray`1/ReadOnly<UnityEngine.RaycastHit>&,System.Int32,System.Int32&), rayInd, ref hits, maxHitsPerRay, ref endInd, functionPointer);
					}
				}
				return Util.FindFreeSlot$BurstManaged(rayInd, hits, maxHitsPerRay, out endInd);
			}

			// Token: 0x0400769C RID: 30364
			private static IntPtr Pointer;

			// Token: 0x0400769D RID: 30365
			private static IntPtr DeferredCompilation;
		}
	}
}
