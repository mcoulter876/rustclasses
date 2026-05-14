using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000A9D RID: 2717
[BurstCompile]
public static class EnvironmentVolumeMath
{
	// Token: 0x060054CA RID: 21706 RVA: 0x001E3DA0 File Offset: 0x001E1FA0
	[BurstCompile]
	private static void CalculateTransformationBoundsBurst(in float4x4 transformationMatrix, in bool capsule, out Bounds bounds)
	{
		global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst_000054B4$BurstDirectCall.Invoke(transformationMatrix, capsule, out bounds);
	}

	// Token: 0x060054CB RID: 21707 RVA: 0x001E3DAC File Offset: 0x001E1FAC
	[BurstCompile]
	private static void MultiplyPoint3X4(in float4x4 transformationMatrix, in float3 point, out float3 result)
	{
		global::EnvironmentVolumeMath.MultiplyPoint3X4_000054B5$BurstDirectCall.Invoke(transformationMatrix, point, out result);
	}

	// Token: 0x060054CC RID: 21708 RVA: 0x001E3DB8 File Offset: 0x001E1FB8
	[BurstCompile]
	public static void UpdateVolumeTransformationAndBoundsBurst(in float3 size, in float3 center, in float4x4 localToWorldMatrix, in bool isCapsule, out float4x4 volumeTransformation, out float4x4 volumeTransformationInverse, out float3 volumePosition, out Bounds volumeBounds)
	{
		global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall.Invoke(size, center, localToWorldMatrix, isCapsule, out volumeTransformation, out volumeTransformationInverse, out volumePosition, out volumeBounds);
	}

	// Token: 0x060054CD RID: 21709 RVA: 0x001E3DCC File Offset: 0x001E1FCC
	[BurstCompile]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal unsafe static void CalculateTransformationBoundsBurst$BurstManaged(in float4x4 transformationMatrix, in bool capsule, out Bounds bounds)
	{
		float3 @float = new float3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
		float3 float2 = new float3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
		IntPtr intPtr = stackalloc byte[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(float3))];
		*intPtr = new float3(-0.5f, -0.5f, -0.5f);
		*(intPtr + (IntPtr)sizeof(float3)) = new float3(0.5f, -0.5f, -0.5f);
		*(intPtr + (IntPtr)2 * (IntPtr)sizeof(float3)) = new float3(0.5f, 0.5f, -0.5f);
		*(intPtr + (IntPtr)3 * (IntPtr)sizeof(float3)) = new float3(-0.5f, 0.5f, -0.5f);
		*(intPtr + (IntPtr)4 * (IntPtr)sizeof(float3)) = new float3(-0.5f, -0.5f, 0.5f);
		*(intPtr + (IntPtr)5 * (IntPtr)sizeof(float3)) = new float3(0.5f, -0.5f, 0.5f);
		*(intPtr + (IntPtr)6 * (IntPtr)sizeof(float3)) = new float3(0.5f, 0.5f, 0.5f);
		*(intPtr + (IntPtr)7 * (IntPtr)sizeof(float3)) = new float3(-0.5f, 0.5f, 0.5f);
		ReadOnlySpan<float3> readOnlySpan = new Span<float3>(intPtr, 8);
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			float3 y;
			global::EnvironmentVolumeMath.MultiplyPoint3X4(transformationMatrix, readOnlySpan[i], out y);
			@float = math.min(@float, y);
			float2 = math.max(float2, y);
		}
		if (capsule)
		{
			float num = math.abs(float2.y - @float.y) * 0.5f;
			@float.y -= num;
			float2.y += num;
		}
		bounds = new Bounds(Vector3.zero, Vector3.one);
		bounds.SetMinMax(@float, float2);
	}

	// Token: 0x060054CE RID: 21710 RVA: 0x001E3FC4 File Offset: 0x001E21C4
	[BurstCompile]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void MultiplyPoint3X4$BurstManaged(in float4x4 transformationMatrix, in float3 point, out float3 result)
	{
		result.x = transformationMatrix.c0.x * point.x + transformationMatrix.c1.x * point.y + transformationMatrix.c2.x * point.z + transformationMatrix.c3.x;
		result.y = transformationMatrix.c0.y * point.x + transformationMatrix.c1.y * point.y + transformationMatrix.c2.y * point.z + transformationMatrix.c3.y;
		result.z = transformationMatrix.c0.z * point.x + transformationMatrix.c1.z * point.y + transformationMatrix.c2.z * point.z + transformationMatrix.c3.z;
	}

	// Token: 0x060054CF RID: 21711 RVA: 0x001E40B0 File Offset: 0x001E22B0
	[BurstCompile]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void UpdateVolumeTransformationAndBoundsBurst$BurstManaged(in float3 size, in float3 center, in float4x4 localToWorldMatrix, in bool isCapsule, out float4x4 volumeTransformation, out float4x4 volumeTransformationInverse, out float3 volumePosition, out Bounds volumeBounds)
	{
		float3 scales = size + new float3(0.001f, 0.001f, 0.001f);
		float4x4 b = math.mul(float4x4.Translate(center), float4x4.Scale(scales));
		volumeTransformation = math.mul(localToWorldMatrix, b);
		volumeTransformationInverse = math.inverse(volumeTransformation);
		volumePosition = volumeTransformation.ToPosition();
		global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst(volumeTransformation, isCapsule, out volumeBounds);
	}

	// Token: 0x02000A9E RID: 2718
	// (Invoke) Token: 0x060054D1 RID: 21713
	internal delegate void CalculateTransformationBoundsBurst_000054B4$PostfixBurstDelegate(in float4x4 transformationMatrix, in bool capsule, out Bounds bounds);

	// Token: 0x02000A9F RID: 2719
	internal static class CalculateTransformationBoundsBurst_000054B4$BurstDirectCall
	{
		// Token: 0x060054D4 RID: 21716 RVA: 0x001E4138 File Offset: 0x001E2338
		[BurstDiscard]
		private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
		{
			if (global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst_000054B4$BurstDirectCall.Pointer == 0)
			{
				global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst_000054B4$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst_000054B4$BurstDirectCall.DeferredCompilation, methodof(global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst$BurstManaged(float4x4*, bool*, Bounds*)).MethodHandle, typeof(global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst_000054B4$PostfixBurstDelegate).TypeHandle);
			}
			A_0 = global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst_000054B4$BurstDirectCall.Pointer;
		}

		// Token: 0x060054D5 RID: 21717 RVA: 0x001E4164 File Offset: 0x001E2364
		private static IntPtr GetFunctionPointer()
		{
			IntPtr result = (IntPtr)0;
			global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst_000054B4$BurstDirectCall.GetFunctionPointerDiscard(ref result);
			return result;
		}

		// Token: 0x060054D6 RID: 21718 RVA: 0x001E417C File Offset: 0x001E237C
		public unsafe static void Constructor()
		{
			global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst_000054B4$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst(float4x4*, bool*, Bounds*)).MethodHandle);
		}

		// Token: 0x060054D7 RID: 21719 RVA: 0x001E4190 File Offset: 0x001E2390
		public static void Initialize()
		{
		}

		// Token: 0x060054D8 RID: 21720 RVA: 0x001E4194 File Offset: 0x001E2394
		// Note: this type is marked as 'beforefieldinit'.
		static CalculateTransformationBoundsBurst_000054B4$BurstDirectCall()
		{
			global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst_000054B4$BurstDirectCall.Constructor();
		}

		// Token: 0x060054D9 RID: 21721 RVA: 0x001E419C File Offset: 0x001E239C
		public static void Invoke(in float4x4 transformationMatrix, in bool capsule, out Bounds bounds)
		{
			if (BurstCompiler.IsEnabled)
			{
				IntPtr functionPointer = global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst_000054B4$BurstDirectCall.GetFunctionPointer();
				if (functionPointer != 0)
				{
					calli(System.Void(Unity.Mathematics.float4x4&,System.Boolean&,UnityEngine.Bounds&), ref transformationMatrix, ref capsule, ref bounds, functionPointer);
					return;
				}
			}
			global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst$BurstManaged(transformationMatrix, capsule, out bounds);
		}

		// Token: 0x04004289 RID: 17033
		private static IntPtr Pointer;

		// Token: 0x0400428A RID: 17034
		private static IntPtr DeferredCompilation;
	}

	// Token: 0x02000AA0 RID: 2720
	// (Invoke) Token: 0x060054DB RID: 21723
	internal delegate void MultiplyPoint3X4_000054B5$PostfixBurstDelegate(in float4x4 transformationMatrix, in float3 point, out float3 result);

	// Token: 0x02000AA1 RID: 2721
	internal static class MultiplyPoint3X4_000054B5$BurstDirectCall
	{
		// Token: 0x060054DE RID: 21726 RVA: 0x001E41D4 File Offset: 0x001E23D4
		[BurstDiscard]
		private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
		{
			if (global::EnvironmentVolumeMath.MultiplyPoint3X4_000054B5$BurstDirectCall.Pointer == 0)
			{
				global::EnvironmentVolumeMath.MultiplyPoint3X4_000054B5$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(global::EnvironmentVolumeMath.MultiplyPoint3X4_000054B5$BurstDirectCall.DeferredCompilation, methodof(global::EnvironmentVolumeMath.MultiplyPoint3X4$BurstManaged(float4x4*, float3*, float3*)).MethodHandle, typeof(global::EnvironmentVolumeMath.MultiplyPoint3X4_000054B5$PostfixBurstDelegate).TypeHandle);
			}
			A_0 = global::EnvironmentVolumeMath.MultiplyPoint3X4_000054B5$BurstDirectCall.Pointer;
		}

		// Token: 0x060054DF RID: 21727 RVA: 0x001E4200 File Offset: 0x001E2400
		private static IntPtr GetFunctionPointer()
		{
			IntPtr result = (IntPtr)0;
			global::EnvironmentVolumeMath.MultiplyPoint3X4_000054B5$BurstDirectCall.GetFunctionPointerDiscard(ref result);
			return result;
		}

		// Token: 0x060054E0 RID: 21728 RVA: 0x001E4218 File Offset: 0x001E2418
		public unsafe static void Constructor()
		{
			global::EnvironmentVolumeMath.MultiplyPoint3X4_000054B5$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(global::EnvironmentVolumeMath.MultiplyPoint3X4(float4x4*, float3*, float3*)).MethodHandle);
		}

		// Token: 0x060054E1 RID: 21729 RVA: 0x001E422C File Offset: 0x001E242C
		public static void Initialize()
		{
		}

		// Token: 0x060054E2 RID: 21730 RVA: 0x001E4230 File Offset: 0x001E2430
		// Note: this type is marked as 'beforefieldinit'.
		static MultiplyPoint3X4_000054B5$BurstDirectCall()
		{
			global::EnvironmentVolumeMath.MultiplyPoint3X4_000054B5$BurstDirectCall.Constructor();
		}

		// Token: 0x060054E3 RID: 21731 RVA: 0x001E4238 File Offset: 0x001E2438
		public static void Invoke(in float4x4 transformationMatrix, in float3 point, out float3 result)
		{
			if (BurstCompiler.IsEnabled)
			{
				IntPtr functionPointer = global::EnvironmentVolumeMath.MultiplyPoint3X4_000054B5$BurstDirectCall.GetFunctionPointer();
				if (functionPointer != 0)
				{
					calli(System.Void(Unity.Mathematics.float4x4&,Unity.Mathematics.float3&,Unity.Mathematics.float3&), ref transformationMatrix, ref point, ref result, functionPointer);
					return;
				}
			}
			global::EnvironmentVolumeMath.MultiplyPoint3X4$BurstManaged(transformationMatrix, point, out result);
		}

		// Token: 0x0400428B RID: 17035
		private static IntPtr Pointer;

		// Token: 0x0400428C RID: 17036
		private static IntPtr DeferredCompilation;
	}

	// Token: 0x02000AA2 RID: 2722
	// (Invoke) Token: 0x060054E5 RID: 21733
	internal delegate void UpdateVolumeTransformationAndBoundsBurst_000054B6$PostfixBurstDelegate(in float3 size, in float3 center, in float4x4 localToWorldMatrix, in bool isCapsule, out float4x4 volumeTransformation, out float4x4 volumeTransformationInverse, out float3 volumePosition, out Bounds volumeBounds);

	// Token: 0x02000AA3 RID: 2723
	internal static class UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall
	{
		// Token: 0x060054E8 RID: 21736 RVA: 0x001E4270 File Offset: 0x001E2470
		[BurstDiscard]
		private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
		{
			if (global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall.Pointer == 0)
			{
				global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall.DeferredCompilation, methodof(global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst$BurstManaged(float3*, float3*, float4x4*, bool*, float4x4*, float4x4*, float3*, Bounds*)).MethodHandle, typeof(global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst_000054B6$PostfixBurstDelegate).TypeHandle);
			}
			A_0 = global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall.Pointer;
		}

		// Token: 0x060054E9 RID: 21737 RVA: 0x001E429C File Offset: 0x001E249C
		private static IntPtr GetFunctionPointer()
		{
			IntPtr result = (IntPtr)0;
			global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall.GetFunctionPointerDiscard(ref result);
			return result;
		}

		// Token: 0x060054EA RID: 21738 RVA: 0x001E42B4 File Offset: 0x001E24B4
		public unsafe static void Constructor()
		{
			global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst(float3*, float3*, float4x4*, bool*, float4x4*, float4x4*, float3*, Bounds*)).MethodHandle);
		}

		// Token: 0x060054EB RID: 21739 RVA: 0x001E42C8 File Offset: 0x001E24C8
		public static void Initialize()
		{
		}

		// Token: 0x060054EC RID: 21740 RVA: 0x001E42CC File Offset: 0x001E24CC
		// Note: this type is marked as 'beforefieldinit'.
		static UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall()
		{
			global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall.Constructor();
		}

		// Token: 0x060054ED RID: 21741 RVA: 0x001E42D4 File Offset: 0x001E24D4
		public static void Invoke(in float3 size, in float3 center, in float4x4 localToWorldMatrix, in bool isCapsule, out float4x4 volumeTransformation, out float4x4 volumeTransformationInverse, out float3 volumePosition, out Bounds volumeBounds)
		{
			if (BurstCompiler.IsEnabled)
			{
				IntPtr functionPointer = global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall.GetFunctionPointer();
				if (functionPointer != 0)
				{
					calli(System.Void(Unity.Mathematics.float3&,Unity.Mathematics.float3&,Unity.Mathematics.float4x4&,System.Boolean&,Unity.Mathematics.float4x4&,Unity.Mathematics.float4x4&,Unity.Mathematics.float3&,UnityEngine.Bounds&), ref size, ref center, ref localToWorldMatrix, ref isCapsule, ref volumeTransformation, ref volumeTransformationInverse, ref volumePosition, ref volumeBounds, functionPointer);
					return;
				}
			}
			global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst$BurstManaged(size, center, localToWorldMatrix, isCapsule, out volumeTransformation, out volumeTransformationInverse, out volumePosition, out volumeBounds);
		}

		// Token: 0x0400428D RID: 17037
		private static IntPtr Pointer;

		// Token: 0x0400428E RID: 17038
		private static IntPtr DeferredCompilation;
	}
}
