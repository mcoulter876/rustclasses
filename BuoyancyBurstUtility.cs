using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;

// Token: 0x02000958 RID: 2392
[BurstCompile]
public class BuoyancyBurstUtility
{
	// Token: 0x06004E83 RID: 20099 RVA: 0x001C7FD8 File Offset: 0x001C61D8
	[BurstCompile]
	public static void FillPointData(in int pointIndexOffset, ref NativeArray<Vector2> pointPositionArray, ref NativeArray<Vector2> pointPositionUVArray, in Matrix4x4 rootToWorld, ref NativeArray<global::Buoyancy.BuoyancyPointData> pointData, in Bounds deepSeaBounds, in Vector3 terrainPosition, in Vector3 terrainOneOverSize, in bool isDeepSea, ref NativeArray<Vector3> allPositions3D, out int pointCount)
	{
		global::BuoyancyBurstUtility.FillPointData_00004E83$BurstDirectCall.Invoke(pointIndexOffset, ref pointPositionArray, ref pointPositionUVArray, rootToWorld, ref pointData, deepSeaBounds, terrainPosition, terrainOneOverSize, isDeepSea, ref allPositions3D, out pointCount);
	}

	// Token: 0x06004E85 RID: 20101 RVA: 0x001C8004 File Offset: 0x001C6204
	[BurstCompile]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void FillPointData$BurstManaged(in int pointIndexOffset, ref NativeArray<Vector2> pointPositionArray, ref NativeArray<Vector2> pointPositionUVArray, in Matrix4x4 rootToWorld, ref NativeArray<global::Buoyancy.BuoyancyPointData> pointData, in Bounds deepSeaBounds, in Vector3 terrainPosition, in Vector3 terrainOneOverSize, in bool isDeepSea, ref NativeArray<Vector3> allPositions3D, out int pointCount)
	{
		float x;
		float z;
		float x2;
		float z2;
		if (isDeepSea)
		{
			Bounds bounds = deepSeaBounds;
			x = bounds.min.x;
			bounds = deepSeaBounds;
			z = bounds.min.z;
			bounds = deepSeaBounds;
			x2 = bounds.size.Inverse().x;
			bounds = deepSeaBounds;
			z2 = bounds.size.Inverse().z;
		}
		else
		{
			x = terrainPosition.x;
			z = terrainPosition.z;
			x2 = terrainOneOverSize.x;
			z2 = terrainOneOverSize.z;
		}
		for (int i = 0; i < pointData.Length; i++)
		{
			Matrix4x4 matrix4x = rootToWorld;
			Vector3 vector = matrix4x.MultiplyPoint3x4(pointData[i].rootToPoint);
			float x3 = (vector.x - x) * x2;
			float y = (vector.z - z) * z2;
			pointPositionArray[i + pointIndexOffset] = new Vector2(vector.x, vector.z);
			pointPositionUVArray[i + pointIndexOffset] = new Vector2(x3, y);
			allPositions3D[i + pointIndexOffset] = vector;
		}
		pointCount = pointData.Length;
	}

	// Token: 0x02000959 RID: 2393
	// (Invoke) Token: 0x06004E87 RID: 20103
	internal delegate void FillPointData_00004E83$PostfixBurstDelegate(in int pointIndexOffset, ref NativeArray<Vector2> pointPositionArray, ref NativeArray<Vector2> pointPositionUVArray, in Matrix4x4 rootToWorld, ref NativeArray<global::Buoyancy.BuoyancyPointData> pointData, in Bounds deepSeaBounds, in Vector3 terrainPosition, in Vector3 terrainOneOverSize, in bool isDeepSea, ref NativeArray<Vector3> allPositions3D, out int pointCount);

	// Token: 0x0200095A RID: 2394
	internal static class FillPointData_00004E83$BurstDirectCall
	{
		// Token: 0x06004E8A RID: 20106 RVA: 0x001C8138 File Offset: 0x001C6338
		[BurstDiscard]
		private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
		{
			if (global::BuoyancyBurstUtility.FillPointData_00004E83$BurstDirectCall.Pointer == 0)
			{
				global::BuoyancyBurstUtility.FillPointData_00004E83$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(global::BuoyancyBurstUtility.FillPointData_00004E83$BurstDirectCall.DeferredCompilation, methodof(global::BuoyancyBurstUtility.FillPointData$BurstManaged(int*, NativeArray<Vector2>*, NativeArray<Vector2>*, Matrix4x4*, NativeArray<global::Buoyancy.BuoyancyPointData>*, Bounds*, Vector3*, Vector3*, bool*, NativeArray<Vector3>*, int*)).MethodHandle, typeof(global::BuoyancyBurstUtility.FillPointData_00004E83$PostfixBurstDelegate).TypeHandle);
			}
			A_0 = global::BuoyancyBurstUtility.FillPointData_00004E83$BurstDirectCall.Pointer;
		}

		// Token: 0x06004E8B RID: 20107 RVA: 0x001C8164 File Offset: 0x001C6364
		private static IntPtr GetFunctionPointer()
		{
			IntPtr result = (IntPtr)0;
			global::BuoyancyBurstUtility.FillPointData_00004E83$BurstDirectCall.GetFunctionPointerDiscard(ref result);
			return result;
		}

		// Token: 0x06004E8C RID: 20108 RVA: 0x001C817C File Offset: 0x001C637C
		public unsafe static void Constructor()
		{
			global::BuoyancyBurstUtility.FillPointData_00004E83$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(global::BuoyancyBurstUtility.FillPointData(int*, NativeArray<Vector2>*, NativeArray<Vector2>*, Matrix4x4*, NativeArray<global::Buoyancy.BuoyancyPointData>*, Bounds*, Vector3*, Vector3*, bool*, NativeArray<Vector3>*, int*)).MethodHandle);
		}

		// Token: 0x06004E8D RID: 20109 RVA: 0x001C8190 File Offset: 0x001C6390
		public static void Initialize()
		{
		}

		// Token: 0x06004E8E RID: 20110 RVA: 0x001C8194 File Offset: 0x001C6394
		// Note: this type is marked as 'beforefieldinit'.
		static FillPointData_00004E83$BurstDirectCall()
		{
			global::BuoyancyBurstUtility.FillPointData_00004E83$BurstDirectCall.Constructor();
		}

		// Token: 0x06004E8F RID: 20111 RVA: 0x001C819C File Offset: 0x001C639C
		public static void Invoke(in int pointIndexOffset, ref NativeArray<Vector2> pointPositionArray, ref NativeArray<Vector2> pointPositionUVArray, in Matrix4x4 rootToWorld, ref NativeArray<global::Buoyancy.BuoyancyPointData> pointData, in Bounds deepSeaBounds, in Vector3 terrainPosition, in Vector3 terrainOneOverSize, in bool isDeepSea, ref NativeArray<Vector3> allPositions3D, out int pointCount)
		{
			if (BurstCompiler.IsEnabled)
			{
				IntPtr functionPointer = global::BuoyancyBurstUtility.FillPointData_00004E83$BurstDirectCall.GetFunctionPointer();
				if (functionPointer != 0)
				{
					calli(System.Void(System.Int32&,Unity.Collections.NativeArray`1<UnityEngine.Vector2>&,Unity.Collections.NativeArray`1<UnityEngine.Vector2>&,UnityEngine.Matrix4x4&,Unity.Collections.NativeArray`1<Buoyancy/BuoyancyPointData>&,UnityEngine.Bounds&,UnityEngine.Vector3&,UnityEngine.Vector3&,System.Boolean&,Unity.Collections.NativeArray`1<UnityEngine.Vector3>&,System.Int32&), ref pointIndexOffset, ref pointPositionArray, ref pointPositionUVArray, ref rootToWorld, ref pointData, ref deepSeaBounds, ref terrainPosition, ref terrainOneOverSize, ref isDeepSea, ref allPositions3D, ref pointCount, functionPointer);
					return;
				}
			}
			global::BuoyancyBurstUtility.FillPointData$BurstManaged(pointIndexOffset, ref pointPositionArray, ref pointPositionUVArray, rootToWorld, ref pointData, deepSeaBounds, terrainPosition, terrainOneOverSize, isDeepSea, ref allPositions3D, out pointCount);
		}

		// Token: 0x04003BF4 RID: 15348
		private static IntPtr Pointer;

		// Token: 0x04003BF5 RID: 15349
		private static IntPtr DeferredCompilation;
	}
}
