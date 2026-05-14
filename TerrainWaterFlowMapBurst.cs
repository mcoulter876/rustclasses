using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000DDD RID: 3549
[BurstCompile]
public static class TerrainWaterFlowMapBurst
{
	// Token: 0x06006248 RID: 25160 RVA: 0x0022D2B8 File Offset: 0x0022B4B8
	[BurstCompile]
	public static void GetFlowDirections(in NativeArray<Vector3> positions3D, ref NativeArray<float3> results, in NativeArray<byte> source, in int res)
	{
		global::TerrainWaterFlowMapBurst.GetFlowDirections_00006206$BurstDirectCall.Invoke(positions3D, ref results, source, res);
	}

	// Token: 0x06006249 RID: 25161 RVA: 0x0022D2C4 File Offset: 0x0022B4C4
	[BurstCompile]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal unsafe static void GetFlowDirections$BurstManaged(in NativeArray<Vector3> positions3D, ref NativeArray<float3> results, in NativeArray<byte> source, in int res)
	{
		global::TerrainMeta.BurstData burstData = *global::TerrainMeta.sharedBurstData.Data;
		Vector3 position = burstData.Position;
		Vector3 oneOverSize = burstData.OneOverSize;
		int num = 0;
		for (;;)
		{
			int num2 = num;
			NativeArray<Vector3> nativeArray = positions3D;
			if (num2 >= nativeArray.Length)
			{
				break;
			}
			nativeArray = positions3D;
			Vector3 vector = nativeArray[num];
			float num3 = (vector.x - position.x) * oneOverSize.x;
			float num4 = (vector.z - position.z) * oneOverSize.z;
			int num5 = (int)(num3 * (float)(res - 1));
			int num6 = (int)(num4 * (float)(res - 1));
			num5 = math.clamp(num5, 0, res - 1);
			num6 = math.clamp(num6, 0, res - 1);
			NativeArray<byte> nativeArray2 = source;
			float x = global::TerrainWaterFlowMap.ByteToAngle(nativeArray2[num6 * res + num5]);
			results[num] = new float3(math.sin(x), 0f, math.cos(x));
			num++;
		}
	}

	// Token: 0x02000DDE RID: 3550
	// (Invoke) Token: 0x0600624B RID: 25163
	internal delegate void GetFlowDirections_00006206$PostfixBurstDelegate(in NativeArray<Vector3> positions3D, ref NativeArray<float3> results, in NativeArray<byte> source, in int res);

	// Token: 0x02000DDF RID: 3551
	internal static class GetFlowDirections_00006206$BurstDirectCall
	{
		// Token: 0x0600624E RID: 25166 RVA: 0x0022D3B4 File Offset: 0x0022B5B4
		[BurstDiscard]
		private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
		{
			if (global::TerrainWaterFlowMapBurst.GetFlowDirections_00006206$BurstDirectCall.Pointer == 0)
			{
				global::TerrainWaterFlowMapBurst.GetFlowDirections_00006206$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(global::TerrainWaterFlowMapBurst.GetFlowDirections_00006206$BurstDirectCall.DeferredCompilation, methodof(global::TerrainWaterFlowMapBurst.GetFlowDirections$BurstManaged(NativeArray<Vector3>*, NativeArray<float3>*, NativeArray<byte>*, int*)).MethodHandle, typeof(global::TerrainWaterFlowMapBurst.GetFlowDirections_00006206$PostfixBurstDelegate).TypeHandle);
			}
			A_0 = global::TerrainWaterFlowMapBurst.GetFlowDirections_00006206$BurstDirectCall.Pointer;
		}

		// Token: 0x0600624F RID: 25167 RVA: 0x0022D3E0 File Offset: 0x0022B5E0
		private static IntPtr GetFunctionPointer()
		{
			IntPtr result = (IntPtr)0;
			global::TerrainWaterFlowMapBurst.GetFlowDirections_00006206$BurstDirectCall.GetFunctionPointerDiscard(ref result);
			return result;
		}

		// Token: 0x06006250 RID: 25168 RVA: 0x0022D3F8 File Offset: 0x0022B5F8
		public unsafe static void Constructor()
		{
			global::TerrainWaterFlowMapBurst.GetFlowDirections_00006206$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(global::TerrainWaterFlowMapBurst.GetFlowDirections(NativeArray<Vector3>*, NativeArray<float3>*, NativeArray<byte>*, int*)).MethodHandle);
		}

		// Token: 0x06006251 RID: 25169 RVA: 0x0022D40C File Offset: 0x0022B60C
		public static void Initialize()
		{
		}

		// Token: 0x06006252 RID: 25170 RVA: 0x0022D410 File Offset: 0x0022B610
		// Note: this type is marked as 'beforefieldinit'.
		static GetFlowDirections_00006206$BurstDirectCall()
		{
			global::TerrainWaterFlowMapBurst.GetFlowDirections_00006206$BurstDirectCall.Constructor();
		}

		// Token: 0x06006253 RID: 25171 RVA: 0x0022D418 File Offset: 0x0022B618
		public static void Invoke(in NativeArray<Vector3> positions3D, ref NativeArray<float3> results, in NativeArray<byte> source, in int res)
		{
			if (BurstCompiler.IsEnabled)
			{
				IntPtr functionPointer = global::TerrainWaterFlowMapBurst.GetFlowDirections_00006206$BurstDirectCall.GetFunctionPointer();
				if (functionPointer != 0)
				{
					calli(System.Void(Unity.Collections.NativeArray`1<UnityEngine.Vector3>&,Unity.Collections.NativeArray`1<Unity.Mathematics.float3>&,Unity.Collections.NativeArray`1<System.Byte>&,System.Int32&), ref positions3D, ref results, ref source, ref res, functionPointer);
					return;
				}
			}
			global::TerrainWaterFlowMapBurst.GetFlowDirections$BurstManaged(positions3D, ref results, source, res);
		}

		// Token: 0x040050C3 RID: 20675
		private static IntPtr Pointer;

		// Token: 0x040050C4 RID: 20676
		private static IntPtr DeferredCompilation;
	}
}
