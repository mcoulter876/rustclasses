using System;
using System.Runtime.CompilerServices;
using TerrainWaterMapJobs;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;

// Token: 0x02000EC7 RID: 3783
[BurstCompile]
public class WaterSystemBurst
{
	// Token: 0x06006554 RID: 25940 RVA: 0x00248F5C File Offset: 0x0024715C
	[BurstCompile]
	public static void GetHeightArray_Burst(in NativeArray<Vector2> pos, in NativeArray<Vector2> posUV, ref NativeArray<float> shore, ref NativeArray<float> terrainHeight, ref NativeArray<float> waterHeight, in global::TerrainTexturing.ShoreData shoreData, in global::TerrainHeightMap.HeightMapQueryStructure terrainHeightMapData, ref TerrainWaterMapJobs.GetHeightByUVJob terrainWaterMap, in bool isDeepSea, in float deepSeaFloorDepth, in bool hasHeightMap, in bool hasTerrainTexturing, in bool hasWaterAndTopology, in global::TerrainTopologyMap.TopologyQueryStructure topologyQueryStructure, in float OceanLevel, in float MaxOceanLevel, in bool hasWaterSystem, in global::TerrainWaterMap.WaterMapQueryStructure waterMapQueryStruct)
	{
		global::WaterSystemBurst.GetHeightArray_Burst_00006507$BurstDirectCall.Invoke(pos, posUV, ref shore, ref terrainHeight, ref waterHeight, shoreData, terrainHeightMapData, ref terrainWaterMap, isDeepSea, deepSeaFloorDepth, hasHeightMap, hasTerrainTexturing, hasWaterAndTopology, topologyQueryStructure, OceanLevel, MaxOceanLevel, hasWaterSystem, waterMapQueryStruct);
	}

	// Token: 0x06006555 RID: 25941 RVA: 0x00248F90 File Offset: 0x00247190
	[BurstCompile]
	public static void ComputeOceanSimHeight_Burst(in NativeArray<Vector2> pos, in NativeArray<Vector2> posUV, ref NativeArray<float> shore, ref NativeArray<float> waterHeight, in bool isDeepSea, in bool hasWaterAndTopology, in global::TerrainTopologyMap.TopologyQueryStructure topologyQueryStructure, in float OceanLevel, in float MaxOceanLevel, in bool hasWaterSystem, in global::TerrainWaterMap.WaterMapQueryStructure waterMapQueryStruct)
	{
		global::WaterSystemBurst.ComputeOceanSimHeight_Burst_00006508$BurstDirectCall.Invoke(pos, posUV, ref shore, ref waterHeight, isDeepSea, hasWaterAndTopology, topologyQueryStructure, OceanLevel, MaxOceanLevel, hasWaterSystem, waterMapQueryStruct);
	}

	// Token: 0x06006557 RID: 25943 RVA: 0x00248FBC File Offset: 0x002471BC
	[BurstCompile]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void GetHeightArray_Burst$BurstManaged(in NativeArray<Vector2> pos, in NativeArray<Vector2> posUV, ref NativeArray<float> shore, ref NativeArray<float> terrainHeight, ref NativeArray<float> waterHeight, in global::TerrainTexturing.ShoreData shoreData, in global::TerrainHeightMap.HeightMapQueryStructure terrainHeightMapData, ref TerrainWaterMapJobs.GetHeightByUVJob terrainWaterMap, in bool isDeepSea, in float deepSeaFloorDepth, in bool hasHeightMap, in bool hasTerrainTexturing, in bool hasWaterAndTopology, in global::TerrainTopologyMap.TopologyQueryStructure topologyQueryStructure, in float OceanLevel, in float MaxOceanLevel, in bool hasWaterSystem, in global::TerrainWaterMap.WaterMapQueryStructure waterMapQueryStruct)
	{
		if (hasTerrainTexturing)
		{
			int num = 0;
			for (;;)
			{
				int num2 = num;
				NativeArray<Vector2> nativeArray = posUV;
				if (num2 >= nativeArray.Length)
				{
					break;
				}
				int index = num;
				nativeArray = posUV;
				shore[index] = shoreData.GetCoarseDistanceToShore(nativeArray[num]);
				num++;
			}
		}
		else
		{
			NativeArrayUtility.Fill<float>(ref shore, 0f);
		}
		if (!hasHeightMap)
		{
			NativeArrayUtility.Fill<float>(ref terrainHeight, 0f);
			return;
		}
		if (isDeepSea)
		{
			NativeArrayUtility.Fill<float>(ref terrainHeight, deepSeaFloorDepth);
			return;
		}
		int num3 = 0;
		for (;;)
		{
			int num4 = num3;
			NativeArray<Vector2> nativeArray = posUV;
			if (num4 >= nativeArray.Length)
			{
				break;
			}
			int index2 = num3;
			nativeArray = posUV;
			terrainHeight[index2] = terrainHeightMapData.GetHeightFast(nativeArray[num3]);
			num3++;
		}
	}

	// Token: 0x06006558 RID: 25944 RVA: 0x00249068 File Offset: 0x00247268
	[BurstCompile]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void ComputeOceanSimHeight_Burst$BurstManaged(in NativeArray<Vector2> pos, in NativeArray<Vector2> posUV, ref NativeArray<float> shore, ref NativeArray<float> waterHeight, in bool isDeepSea, in bool hasWaterAndTopology, in global::TerrainTopologyMap.TopologyQueryStructure topologyQueryStructure, in float OceanLevel, in float MaxOceanLevel, in bool hasWaterSystem, in global::TerrainWaterMap.WaterMapQueryStructure waterMapQueryStruct)
	{
		if (hasWaterAndTopology)
		{
			int num = 0;
			for (;;)
			{
				int num2 = num;
				NativeArray<Vector2> nativeArray = posUV;
				if (num2 >= nativeArray.Length)
				{
					break;
				}
				nativeArray = posUV;
				Vector2 vector = nativeArray[num];
				global::TerrainWaterMap.WaterMapQueryStructure waterMapQueryStructure = waterMapQueryStruct;
				float num3 = waterMapQueryStructure.GetHeightFast(vector, isDeepSea);
				if (num3 < OceanLevel + MaxOceanLevel && (isDeepSea || topologyQueryStructure.GetTopology(vector.x, vector.y, 384)))
				{
					float b = waterHeight[num] + OceanLevel;
					num3 = Mathf.Max(num3, b);
				}
				waterHeight[num] = num3;
				num++;
			}
			return;
		}
		if (hasWaterSystem)
		{
			int num4 = 0;
			for (;;)
			{
				int num5 = num4;
				NativeArray<Vector2> nativeArray = pos;
				if (num5 >= nativeArray.Length)
				{
					break;
				}
				ref NativeArray<float> ptr = ref waterHeight;
				int index = num4;
				ptr[index] += OceanLevel;
				num4++;
			}
			return;
		}
		NativeArrayUtility.Fill<float>(ref waterHeight, OceanLevel);
		NativeArrayUtility.Fill<float>(ref shore, 0f);
	}

	// Token: 0x02000EC8 RID: 3784
	// (Invoke) Token: 0x0600655A RID: 25946
	internal delegate void GetHeightArray_Burst_00006507$PostfixBurstDelegate(in NativeArray<Vector2> pos, in NativeArray<Vector2> posUV, ref NativeArray<float> shore, ref NativeArray<float> terrainHeight, ref NativeArray<float> waterHeight, in global::TerrainTexturing.ShoreData shoreData, in global::TerrainHeightMap.HeightMapQueryStructure terrainHeightMapData, ref TerrainWaterMapJobs.GetHeightByUVJob terrainWaterMap, in bool isDeepSea, in float deepSeaFloorDepth, in bool hasHeightMap, in bool hasTerrainTexturing, in bool hasWaterAndTopology, in global::TerrainTopologyMap.TopologyQueryStructure topologyQueryStructure, in float OceanLevel, in float MaxOceanLevel, in bool hasWaterSystem, in global::TerrainWaterMap.WaterMapQueryStructure waterMapQueryStruct);

	// Token: 0x02000EC9 RID: 3785
	internal static class GetHeightArray_Burst_00006507$BurstDirectCall
	{
		// Token: 0x0600655D RID: 25949 RVA: 0x00249160 File Offset: 0x00247360
		[BurstDiscard]
		private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
		{
			if (global::WaterSystemBurst.GetHeightArray_Burst_00006507$BurstDirectCall.Pointer == 0)
			{
				global::WaterSystemBurst.GetHeightArray_Burst_00006507$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(global::WaterSystemBurst.GetHeightArray_Burst_00006507$BurstDirectCall.DeferredCompilation, methodof(global::WaterSystemBurst.GetHeightArray_Burst$BurstManaged(NativeArray<Vector2>*, NativeArray<Vector2>*, NativeArray<float>*, NativeArray<float>*, NativeArray<float>*, global::TerrainTexturing.ShoreData*, global::TerrainHeightMap.HeightMapQueryStructure*, TerrainWaterMapJobs.GetHeightByUVJob*, bool*, float*, bool*, bool*, bool*, global::TerrainTopologyMap.TopologyQueryStructure*, float*, float*, bool*, global::TerrainWaterMap.WaterMapQueryStructure*)).MethodHandle, typeof(global::WaterSystemBurst.GetHeightArray_Burst_00006507$PostfixBurstDelegate).TypeHandle);
			}
			A_0 = global::WaterSystemBurst.GetHeightArray_Burst_00006507$BurstDirectCall.Pointer;
		}

		// Token: 0x0600655E RID: 25950 RVA: 0x0024918C File Offset: 0x0024738C
		private static IntPtr GetFunctionPointer()
		{
			IntPtr result = (IntPtr)0;
			global::WaterSystemBurst.GetHeightArray_Burst_00006507$BurstDirectCall.GetFunctionPointerDiscard(ref result);
			return result;
		}

		// Token: 0x0600655F RID: 25951 RVA: 0x002491A4 File Offset: 0x002473A4
		public unsafe static void Constructor()
		{
			global::WaterSystemBurst.GetHeightArray_Burst_00006507$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(global::WaterSystemBurst.GetHeightArray_Burst(NativeArray<Vector2>*, NativeArray<Vector2>*, NativeArray<float>*, NativeArray<float>*, NativeArray<float>*, global::TerrainTexturing.ShoreData*, global::TerrainHeightMap.HeightMapQueryStructure*, TerrainWaterMapJobs.GetHeightByUVJob*, bool*, float*, bool*, bool*, bool*, global::TerrainTopologyMap.TopologyQueryStructure*, float*, float*, bool*, global::TerrainWaterMap.WaterMapQueryStructure*)).MethodHandle);
		}

		// Token: 0x06006560 RID: 25952 RVA: 0x002491B8 File Offset: 0x002473B8
		public static void Initialize()
		{
		}

		// Token: 0x06006561 RID: 25953 RVA: 0x002491BC File Offset: 0x002473BC
		// Note: this type is marked as 'beforefieldinit'.
		static GetHeightArray_Burst_00006507$BurstDirectCall()
		{
			global::WaterSystemBurst.GetHeightArray_Burst_00006507$BurstDirectCall.Constructor();
		}

		// Token: 0x06006562 RID: 25954 RVA: 0x002491C4 File Offset: 0x002473C4
		public static void Invoke(in NativeArray<Vector2> pos, in NativeArray<Vector2> posUV, ref NativeArray<float> shore, ref NativeArray<float> terrainHeight, ref NativeArray<float> waterHeight, in global::TerrainTexturing.ShoreData shoreData, in global::TerrainHeightMap.HeightMapQueryStructure terrainHeightMapData, ref TerrainWaterMapJobs.GetHeightByUVJob terrainWaterMap, in bool isDeepSea, in float deepSeaFloorDepth, in bool hasHeightMap, in bool hasTerrainTexturing, in bool hasWaterAndTopology, in global::TerrainTopologyMap.TopologyQueryStructure topologyQueryStructure, in float OceanLevel, in float MaxOceanLevel, in bool hasWaterSystem, in global::TerrainWaterMap.WaterMapQueryStructure waterMapQueryStruct)
		{
			if (BurstCompiler.IsEnabled)
			{
				IntPtr functionPointer = global::WaterSystemBurst.GetHeightArray_Burst_00006507$BurstDirectCall.GetFunctionPointer();
				if (functionPointer != 0)
				{
					calli(System.Void(Unity.Collections.NativeArray`1<UnityEngine.Vector2>&,Unity.Collections.NativeArray`1<UnityEngine.Vector2>&,Unity.Collections.NativeArray`1<System.Single>&,Unity.Collections.NativeArray`1<System.Single>&,Unity.Collections.NativeArray`1<System.Single>&,TerrainTexturing/ShoreData&,TerrainHeightMap/HeightMapQueryStructure&,TerrainWaterMapJobs.GetHeightByUVJob&,System.Boolean&,System.Single&,System.Boolean&,System.Boolean&,System.Boolean&,TerrainTopologyMap/TopologyQueryStructure&,System.Single&,System.Single&,System.Boolean&,TerrainWaterMap/WaterMapQueryStructure&), ref pos, ref posUV, ref shore, ref terrainHeight, ref waterHeight, ref shoreData, ref terrainHeightMapData, ref terrainWaterMap, ref isDeepSea, ref deepSeaFloorDepth, ref hasHeightMap, ref hasTerrainTexturing, ref hasWaterAndTopology, ref topologyQueryStructure, ref OceanLevel, ref MaxOceanLevel, ref hasWaterSystem, ref waterMapQueryStruct, functionPointer);
					return;
				}
			}
			global::WaterSystemBurst.GetHeightArray_Burst$BurstManaged(pos, posUV, ref shore, ref terrainHeight, ref waterHeight, shoreData, terrainHeightMapData, ref terrainWaterMap, isDeepSea, deepSeaFloorDepth, hasHeightMap, hasTerrainTexturing, hasWaterAndTopology, topologyQueryStructure, OceanLevel, MaxOceanLevel, hasWaterSystem, waterMapQueryStruct);
		}

		// Token: 0x04005495 RID: 21653
		private static IntPtr Pointer;

		// Token: 0x04005496 RID: 21654
		private static IntPtr DeferredCompilation;
	}

	// Token: 0x02000ECA RID: 3786
	// (Invoke) Token: 0x06006564 RID: 25956
	internal delegate void ComputeOceanSimHeight_Burst_00006508$PostfixBurstDelegate(in NativeArray<Vector2> pos, in NativeArray<Vector2> posUV, ref NativeArray<float> shore, ref NativeArray<float> waterHeight, in bool isDeepSea, in bool hasWaterAndTopology, in global::TerrainTopologyMap.TopologyQueryStructure topologyQueryStructure, in float OceanLevel, in float MaxOceanLevel, in bool hasWaterSystem, in global::TerrainWaterMap.WaterMapQueryStructure waterMapQueryStruct);

	// Token: 0x02000ECB RID: 3787
	internal static class ComputeOceanSimHeight_Burst_00006508$BurstDirectCall
	{
		// Token: 0x06006567 RID: 25959 RVA: 0x00249234 File Offset: 0x00247434
		[BurstDiscard]
		private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
		{
			if (global::WaterSystemBurst.ComputeOceanSimHeight_Burst_00006508$BurstDirectCall.Pointer == 0)
			{
				global::WaterSystemBurst.ComputeOceanSimHeight_Burst_00006508$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(global::WaterSystemBurst.ComputeOceanSimHeight_Burst_00006508$BurstDirectCall.DeferredCompilation, methodof(global::WaterSystemBurst.ComputeOceanSimHeight_Burst$BurstManaged(NativeArray<Vector2>*, NativeArray<Vector2>*, NativeArray<float>*, NativeArray<float>*, bool*, bool*, global::TerrainTopologyMap.TopologyQueryStructure*, float*, float*, bool*, global::TerrainWaterMap.WaterMapQueryStructure*)).MethodHandle, typeof(global::WaterSystemBurst.ComputeOceanSimHeight_Burst_00006508$PostfixBurstDelegate).TypeHandle);
			}
			A_0 = global::WaterSystemBurst.ComputeOceanSimHeight_Burst_00006508$BurstDirectCall.Pointer;
		}

		// Token: 0x06006568 RID: 25960 RVA: 0x00249260 File Offset: 0x00247460
		private static IntPtr GetFunctionPointer()
		{
			IntPtr result = (IntPtr)0;
			global::WaterSystemBurst.ComputeOceanSimHeight_Burst_00006508$BurstDirectCall.GetFunctionPointerDiscard(ref result);
			return result;
		}

		// Token: 0x06006569 RID: 25961 RVA: 0x00249278 File Offset: 0x00247478
		public unsafe static void Constructor()
		{
			global::WaterSystemBurst.ComputeOceanSimHeight_Burst_00006508$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(global::WaterSystemBurst.ComputeOceanSimHeight_Burst(NativeArray<Vector2>*, NativeArray<Vector2>*, NativeArray<float>*, NativeArray<float>*, bool*, bool*, global::TerrainTopologyMap.TopologyQueryStructure*, float*, float*, bool*, global::TerrainWaterMap.WaterMapQueryStructure*)).MethodHandle);
		}

		// Token: 0x0600656A RID: 25962 RVA: 0x0024928C File Offset: 0x0024748C
		public static void Initialize()
		{
		}

		// Token: 0x0600656B RID: 25963 RVA: 0x00249290 File Offset: 0x00247490
		// Note: this type is marked as 'beforefieldinit'.
		static ComputeOceanSimHeight_Burst_00006508$BurstDirectCall()
		{
			global::WaterSystemBurst.ComputeOceanSimHeight_Burst_00006508$BurstDirectCall.Constructor();
		}

		// Token: 0x0600656C RID: 25964 RVA: 0x00249298 File Offset: 0x00247498
		public static void Invoke(in NativeArray<Vector2> pos, in NativeArray<Vector2> posUV, ref NativeArray<float> shore, ref NativeArray<float> waterHeight, in bool isDeepSea, in bool hasWaterAndTopology, in global::TerrainTopologyMap.TopologyQueryStructure topologyQueryStructure, in float OceanLevel, in float MaxOceanLevel, in bool hasWaterSystem, in global::TerrainWaterMap.WaterMapQueryStructure waterMapQueryStruct)
		{
			if (BurstCompiler.IsEnabled)
			{
				IntPtr functionPointer = global::WaterSystemBurst.ComputeOceanSimHeight_Burst_00006508$BurstDirectCall.GetFunctionPointer();
				if (functionPointer != 0)
				{
					calli(System.Void(Unity.Collections.NativeArray`1<UnityEngine.Vector2>&,Unity.Collections.NativeArray`1<UnityEngine.Vector2>&,Unity.Collections.NativeArray`1<System.Single>&,Unity.Collections.NativeArray`1<System.Single>&,System.Boolean&,System.Boolean&,TerrainTopologyMap/TopologyQueryStructure&,System.Single&,System.Single&,System.Boolean&,TerrainWaterMap/WaterMapQueryStructure&), ref pos, ref posUV, ref shore, ref waterHeight, ref isDeepSea, ref hasWaterAndTopology, ref topologyQueryStructure, ref OceanLevel, ref MaxOceanLevel, ref hasWaterSystem, ref waterMapQueryStruct, functionPointer);
					return;
				}
			}
			global::WaterSystemBurst.ComputeOceanSimHeight_Burst$BurstManaged(pos, posUV, ref shore, ref waterHeight, isDeepSea, hasWaterAndTopology, topologyQueryStructure, OceanLevel, MaxOceanLevel, hasWaterSystem, waterMapQueryStruct);
		}

		// Token: 0x04005497 RID: 21655
		private static IntPtr Pointer;

		// Token: 0x04005498 RID: 21656
		private static IntPtr DeferredCompilation;
	}
}
