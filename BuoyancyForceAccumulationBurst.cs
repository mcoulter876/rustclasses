using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x0200095B RID: 2395
[BurstCompile]
public static class BuoyancyForceAccumulationBurst
{
	// Token: 0x06004E90 RID: 20112 RVA: 0x001C81F0 File Offset: 0x001C63F0
	[BurstCompile]
	public static void Compute(in NativeArray<global::BuoyancyForceAccumulationBurst.InstanceInput> instances, in NativeArray<float3> allPositions3D, in NativeArray<float> pointShoreDistance, in NativeArray<global::WaterLevel.WaterInfo> pointWaterInfo, in NativeArray<float> pointSize, in NativeArray<float> pointBuoyancyForce, in NativeArray<float> pointRandomOffset, in NativeArray<float> pointWaveFrequency, in NativeArray<float> pointWaveScale, in NativeArray<float3> pointFlowDirection, float time, ref NativeArray<global::BuoyancyForceAccumulationBurst.InstanceOutput> results)
	{
		global::BuoyancyForceAccumulationBurst.Compute_00004E85$BurstDirectCall.Invoke(instances, allPositions3D, pointShoreDistance, pointWaterInfo, pointSize, pointBuoyancyForce, pointRandomOffset, pointWaveFrequency, pointWaveScale, pointFlowDirection, time, ref results);
	}

	// Token: 0x06004E91 RID: 20113 RVA: 0x001C8218 File Offset: 0x001C6418
	[BurstCompile]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void Compute$BurstManaged(in NativeArray<global::BuoyancyForceAccumulationBurst.InstanceInput> instances, in NativeArray<float3> allPositions3D, in NativeArray<float> pointShoreDistance, in NativeArray<global::WaterLevel.WaterInfo> pointWaterInfo, in NativeArray<float> pointSize, in NativeArray<float> pointBuoyancyForce, in NativeArray<float> pointRandomOffset, in NativeArray<float> pointWaveFrequency, in NativeArray<float> pointWaveScale, in NativeArray<float3> pointFlowDirection, float time, ref NativeArray<global::BuoyancyForceAccumulationBurst.InstanceOutput> results)
	{
		int num = 0;
		for (;;)
		{
			int num2 = num;
			NativeArray<global::BuoyancyForceAccumulationBurst.InstanceInput> nativeArray = instances;
			if (num2 >= nativeArray.Length)
			{
				break;
			}
			nativeArray = instances;
			global::BuoyancyForceAccumulationBurst.InstanceInput instanceInput = nativeArray[num];
			int pointStartIndex = instanceInput.pointStartIndex;
			int pointCount = instanceInput.pointCount;
			float wavesEffect = instanceInput.wavesEffect;
			bool flag = wavesEffect < 1f;
			float3 worldCom = instanceInput.worldCom;
			float3 @float = float3.zero;
			float3 float2 = float3.zero;
			int num3 = 0;
			for (int i = 0; i < pointCount; i++)
			{
				int index = pointStartIndex + i;
				NativeArray<float3> nativeArray2 = allPositions3D;
				float3 float3 = nativeArray2[index];
				NativeArray<global::WaterLevel.WaterInfo> nativeArray3 = pointWaterInfo;
				global::WaterLevel.WaterInfo waterInfo = nativeArray3[index];
				if (waterInfo.isValid)
				{
					float surfaceLevel = waterInfo.surfaceLevel;
					float x = waterInfo.currentDepth;
					if (flag)
					{
						x = math.lerp(x, surfaceLevel - float3.y, wavesEffect);
					}
					if (float3.y < surfaceLevel)
					{
						num3++;
						NativeArray<float> nativeArray4 = pointSize;
						float b = nativeArray4[index];
						nativeArray4 = pointBuoyancyForce;
						float num4 = nativeArray4[index];
						nativeArray4 = pointRandomOffset;
						float num5 = nativeArray4[index];
						nativeArray4 = pointWaveFrequency;
						float num6 = nativeArray4[index];
						nativeArray4 = pointWaveScale;
						float num7 = nativeArray4[index];
						float num8 = math.saturate(math.unlerp(0f, b, x));
						float num9 = 1f + Mathf.PerlinNoise(num5 + time * num6, 0f) * num7;
						float num10 = num4 * instanceInput.buoyancyScale;
						if (instanceInput.scaleForceWithMass)
						{
							num10 *= instanceInput.rigidBodyMass;
						}
						float3 float4 = new float3(0f, num9 * num8 * num10, 0f);
						if (!waterInfo.artificalWater && !instanceInput.flowForceDisabled && (waterInfo.topology & 65536) == 0)
						{
							nativeArray4 = pointShoreDistance;
							float x2 = math.abs(nativeArray4[index]);
							float num11 = math.saturate(math.unlerp(60f, 0f, x2));
							if (num11 > 1E-06f)
							{
								num11 = math.pow(num11, 0.5f);
								nativeArray2 = pointFlowDirection;
								float2 xz = nativeArray2[index].xz;
								float num12 = num10 * 0.025f * num11 * instanceInput.flowMovementScale;
								float4.x += xz.x * num12;
								float4.z += xz.y * num12;
							}
						}
						@float += float4;
						float2 += math.cross(float3 - worldCom, float4);
					}
				}
			}
			results[num] = new global::BuoyancyForceAccumulationBurst.InstanceOutput
			{
				netForce = @float,
				netTorque = float2,
				numSubmerged = num3
			};
			num++;
		}
	}

	// Token: 0x0200095C RID: 2396
	public struct InstanceInput
	{
		// Token: 0x04003BF6 RID: 15350
		public int pointStartIndex;

		// Token: 0x04003BF7 RID: 15351
		public int pointCount;

		// Token: 0x04003BF8 RID: 15352
		public float buoyancyScale;

		// Token: 0x04003BF9 RID: 15353
		public float rigidBodyMass;

		// Token: 0x04003BFA RID: 15354
		public float wavesEffect;

		// Token: 0x04003BFB RID: 15355
		public bool scaleForceWithMass;

		// Token: 0x04003BFC RID: 15356
		public bool flowForceDisabled;

		// Token: 0x04003BFD RID: 15357
		public float flowMovementScale;

		// Token: 0x04003BFE RID: 15358
		public float3 worldCom;
	}

	// Token: 0x0200095D RID: 2397
	public struct InstanceOutput
	{
		// Token: 0x04003BFF RID: 15359
		public float3 netForce;

		// Token: 0x04003C00 RID: 15360
		public float3 netTorque;

		// Token: 0x04003C01 RID: 15361
		public int numSubmerged;
	}

	// Token: 0x0200095E RID: 2398
	// (Invoke) Token: 0x06004E93 RID: 20115
	internal delegate void Compute_00004E85$PostfixBurstDelegate(in NativeArray<global::BuoyancyForceAccumulationBurst.InstanceInput> instances, in NativeArray<float3> allPositions3D, in NativeArray<float> pointShoreDistance, in NativeArray<global::WaterLevel.WaterInfo> pointWaterInfo, in NativeArray<float> pointSize, in NativeArray<float> pointBuoyancyForce, in NativeArray<float> pointRandomOffset, in NativeArray<float> pointWaveFrequency, in NativeArray<float> pointWaveScale, in NativeArray<float3> pointFlowDirection, float time, ref NativeArray<global::BuoyancyForceAccumulationBurst.InstanceOutput> results);

	// Token: 0x0200095F RID: 2399
	internal static class Compute_00004E85$BurstDirectCall
	{
		// Token: 0x06004E96 RID: 20118 RVA: 0x001C8504 File Offset: 0x001C6704
		[BurstDiscard]
		private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
		{
			if (global::BuoyancyForceAccumulationBurst.Compute_00004E85$BurstDirectCall.Pointer == 0)
			{
				global::BuoyancyForceAccumulationBurst.Compute_00004E85$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(global::BuoyancyForceAccumulationBurst.Compute_00004E85$BurstDirectCall.DeferredCompilation, methodof(global::BuoyancyForceAccumulationBurst.Compute$BurstManaged(NativeArray<global::BuoyancyForceAccumulationBurst.InstanceInput>*, NativeArray<float3>*, NativeArray<float>*, NativeArray<global::WaterLevel.WaterInfo>*, NativeArray<float>*, NativeArray<float>*, NativeArray<float>*, NativeArray<float>*, NativeArray<float>*, NativeArray<float3>*, float, NativeArray<global::BuoyancyForceAccumulationBurst.InstanceOutput>*)).MethodHandle, typeof(global::BuoyancyForceAccumulationBurst.Compute_00004E85$PostfixBurstDelegate).TypeHandle);
			}
			A_0 = global::BuoyancyForceAccumulationBurst.Compute_00004E85$BurstDirectCall.Pointer;
		}

		// Token: 0x06004E97 RID: 20119 RVA: 0x001C8530 File Offset: 0x001C6730
		private static IntPtr GetFunctionPointer()
		{
			IntPtr result = (IntPtr)0;
			global::BuoyancyForceAccumulationBurst.Compute_00004E85$BurstDirectCall.GetFunctionPointerDiscard(ref result);
			return result;
		}

		// Token: 0x06004E98 RID: 20120 RVA: 0x001C8548 File Offset: 0x001C6748
		public unsafe static void Constructor()
		{
			global::BuoyancyForceAccumulationBurst.Compute_00004E85$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(global::BuoyancyForceAccumulationBurst.Compute(NativeArray<global::BuoyancyForceAccumulationBurst.InstanceInput>*, NativeArray<float3>*, NativeArray<float>*, NativeArray<global::WaterLevel.WaterInfo>*, NativeArray<float>*, NativeArray<float>*, NativeArray<float>*, NativeArray<float>*, NativeArray<float>*, NativeArray<float3>*, float, NativeArray<global::BuoyancyForceAccumulationBurst.InstanceOutput>*)).MethodHandle);
		}

		// Token: 0x06004E99 RID: 20121 RVA: 0x001C855C File Offset: 0x001C675C
		public static void Initialize()
		{
		}

		// Token: 0x06004E9A RID: 20122 RVA: 0x001C8560 File Offset: 0x001C6760
		// Note: this type is marked as 'beforefieldinit'.
		static Compute_00004E85$BurstDirectCall()
		{
			global::BuoyancyForceAccumulationBurst.Compute_00004E85$BurstDirectCall.Constructor();
		}

		// Token: 0x06004E9B RID: 20123 RVA: 0x001C8568 File Offset: 0x001C6768
		public static void Invoke(in NativeArray<global::BuoyancyForceAccumulationBurst.InstanceInput> instances, in NativeArray<float3> allPositions3D, in NativeArray<float> pointShoreDistance, in NativeArray<global::WaterLevel.WaterInfo> pointWaterInfo, in NativeArray<float> pointSize, in NativeArray<float> pointBuoyancyForce, in NativeArray<float> pointRandomOffset, in NativeArray<float> pointWaveFrequency, in NativeArray<float> pointWaveScale, in NativeArray<float3> pointFlowDirection, float time, ref NativeArray<global::BuoyancyForceAccumulationBurst.InstanceOutput> results)
		{
			if (BurstCompiler.IsEnabled)
			{
				IntPtr functionPointer = global::BuoyancyForceAccumulationBurst.Compute_00004E85$BurstDirectCall.GetFunctionPointer();
				if (functionPointer != 0)
				{
					calli(System.Void(Unity.Collections.NativeArray`1<BuoyancyForceAccumulationBurst/InstanceInput>&,Unity.Collections.NativeArray`1<Unity.Mathematics.float3>&,Unity.Collections.NativeArray`1<System.Single>&,Unity.Collections.NativeArray`1<WaterLevel/WaterInfo>&,Unity.Collections.NativeArray`1<System.Single>&,Unity.Collections.NativeArray`1<System.Single>&,Unity.Collections.NativeArray`1<System.Single>&,Unity.Collections.NativeArray`1<System.Single>&,Unity.Collections.NativeArray`1<System.Single>&,Unity.Collections.NativeArray`1<Unity.Mathematics.float3>&,System.Single,Unity.Collections.NativeArray`1<BuoyancyForceAccumulationBurst/InstanceOutput>&), ref instances, ref allPositions3D, ref pointShoreDistance, ref pointWaterInfo, ref pointSize, ref pointBuoyancyForce, ref pointRandomOffset, ref pointWaveFrequency, ref pointWaveScale, ref pointFlowDirection, time, ref results, functionPointer);
					return;
				}
			}
			global::BuoyancyForceAccumulationBurst.Compute$BurstManaged(instances, allPositions3D, pointShoreDistance, pointWaterInfo, pointSize, pointBuoyancyForce, pointRandomOffset, pointWaveFrequency, pointWaveScale, pointFlowDirection, time, ref results);
		}

		// Token: 0x04003C02 RID: 15362
		private static IntPtr Pointer;

		// Token: 0x04003C03 RID: 15363
		private static IntPtr DeferredCompilation;
	}
}
