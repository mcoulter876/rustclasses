using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;

// Token: 0x02000BAF RID: 2991
[BurstCompile]
public class WaterVolumeBurst
{
	// Token: 0x0600596E RID: 22894 RVA: 0x001FB14C File Offset: 0x001F934C
	[BurstCompile]
	public static bool TestBurst(in Vector3 position, out global::WaterLevel.WaterInfo info, float queryRadius = 100f)
	{
		return global::WaterVolumeBurst.TestBurst_00005937$BurstDirectCall.Invoke(position, out info, queryRadius);
	}

	// Token: 0x06005970 RID: 22896 RVA: 0x001FB160 File Offset: 0x001F9360
	[BurstCompile]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TestBurst$BurstManaged(in Vector3 position, out global::WaterLevel.WaterInfo info, float queryRadius = 100f)
	{
		NativeList<OBB> nativeList = global::WaterVolume.WaterVolumeBoundsGrid.Data.Query(Allocator.Temp, position.x, position.z, queryRadius);
		for (int i = 0; i < nativeList.Length; i++)
		{
			OBB obb = nativeList[i];
			if (obb.Contains(position))
			{
				Plane plane = new Plane(obb.up, obb.position);
				Vector3 a = plane.ClosestPointOnPlane(position);
				float y = (a + obb.up * obb.extents.y).y;
				float y2 = (a + -obb.up * obb.extents.y).y;
				info = default(global::WaterLevel.WaterInfo);
				info.isValid = true;
				info.artificalWater = false;
				info.currentDepth = Mathf.Max(0f, y - position.y);
				info.overallDepth = Mathf.Max(0f, y - y2);
				info.surfaceLevel = y;
				return true;
			}
		}
		info = default(global::WaterLevel.WaterInfo);
		return false;
	}

	// Token: 0x02000BB0 RID: 2992
	// (Invoke) Token: 0x06005972 RID: 22898
	internal delegate bool TestBurst_00005937$PostfixBurstDelegate(in Vector3 position, out global::WaterLevel.WaterInfo info, float queryRadius = 100f);

	// Token: 0x02000BB1 RID: 2993
	internal static class TestBurst_00005937$BurstDirectCall
	{
		// Token: 0x06005975 RID: 22901 RVA: 0x001FB280 File Offset: 0x001F9480
		[BurstDiscard]
		private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
		{
			if (global::WaterVolumeBurst.TestBurst_00005937$BurstDirectCall.Pointer == 0)
			{
				global::WaterVolumeBurst.TestBurst_00005937$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(global::WaterVolumeBurst.TestBurst_00005937$BurstDirectCall.DeferredCompilation, methodof(global::WaterVolumeBurst.TestBurst$BurstManaged(Vector3*, global::WaterLevel.WaterInfo*, float)).MethodHandle, typeof(global::WaterVolumeBurst.TestBurst_00005937$PostfixBurstDelegate).TypeHandle);
			}
			A_0 = global::WaterVolumeBurst.TestBurst_00005937$BurstDirectCall.Pointer;
		}

		// Token: 0x06005976 RID: 22902 RVA: 0x001FB2AC File Offset: 0x001F94AC
		private static IntPtr GetFunctionPointer()
		{
			IntPtr result = (IntPtr)0;
			global::WaterVolumeBurst.TestBurst_00005937$BurstDirectCall.GetFunctionPointerDiscard(ref result);
			return result;
		}

		// Token: 0x06005977 RID: 22903 RVA: 0x001FB2C4 File Offset: 0x001F94C4
		public unsafe static void Constructor()
		{
			global::WaterVolumeBurst.TestBurst_00005937$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(global::WaterVolumeBurst.TestBurst(Vector3*, global::WaterLevel.WaterInfo*, float)).MethodHandle);
		}

		// Token: 0x06005978 RID: 22904 RVA: 0x001FB2D8 File Offset: 0x001F94D8
		public static void Initialize()
		{
		}

		// Token: 0x06005979 RID: 22905 RVA: 0x001FB2DC File Offset: 0x001F94DC
		// Note: this type is marked as 'beforefieldinit'.
		static TestBurst_00005937$BurstDirectCall()
		{
			global::WaterVolumeBurst.TestBurst_00005937$BurstDirectCall.Constructor();
		}

		// Token: 0x0600597A RID: 22906 RVA: 0x001FB2E4 File Offset: 0x001F94E4
		public static bool Invoke(in Vector3 position, out global::WaterLevel.WaterInfo info, float queryRadius = 100f)
		{
			if (BurstCompiler.IsEnabled)
			{
				IntPtr functionPointer = global::WaterVolumeBurst.TestBurst_00005937$BurstDirectCall.GetFunctionPointer();
				if (functionPointer != 0)
				{
					return calli(System.Boolean(UnityEngine.Vector3&,WaterLevel/WaterInfo&,System.Single), ref position, ref info, queryRadius, functionPointer);
				}
			}
			return global::WaterVolumeBurst.TestBurst$BurstManaged(position, out info, queryRadius);
		}

		// Token: 0x040046D9 RID: 18137
		private static IntPtr Pointer;

		// Token: 0x040046DA RID: 18138
		private static IntPtr DeferredCompilation;
	}
}
