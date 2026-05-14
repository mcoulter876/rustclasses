using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;

namespace WaterLevelJobs
{
	// Token: 0x020014BD RID: 5309
	[BurstCompile]
	public static class WaterLevelBurst
	{
		// Token: 0x06007780 RID: 30592 RVA: 0x002A196C File Offset: 0x0029FB6C
		[BurstCompile]
		public static void GetBuoyancyWaterInfoBatched(in NativeArray<Vector3> allPositions, in NativeArray<Vector2> allUVPositions, in NativeArray<float> pointTerrainHeightNativeArray, in NativeArray<float> pointWaterHeightNativeArray, in NativeArray<bool> doDeepWaterChecksStateNativeArray, ref NativeArray<global::WaterLevel.WaterInfo> pointWaterInfoNativeArray, in NativeArray<int> instancePointCountNativeArray, in int instanceCount, in global::TerrainTopologyMap.TopologyQueryStructure topologyMap, in NativeArray<bool> waterIgnoreStates, ref NativeArray<bool> needsDeepWaterChecks, bool isDeepSea, out bool hasAnyDeepWaterChecks)
		{
			WaterLevelBurst.GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall.Invoke(allPositions, allUVPositions, pointTerrainHeightNativeArray, pointWaterHeightNativeArray, doDeepWaterChecksStateNativeArray, ref pointWaterInfoNativeArray, instancePointCountNativeArray, instanceCount, topologyMap, waterIgnoreStates, ref needsDeepWaterChecks, isDeepSea, out hasAnyDeepWaterChecks);
		}

		// Token: 0x06007781 RID: 30593 RVA: 0x002A1994 File Offset: 0x0029FB94
		[BurstCompile]
		public static void ConstructDeepWaterCommands(in NativeArray<Vector3> allPositions, in NativeArray<global::WaterLevel.WaterInfo> pointWaterInfoNativeArray, in NativeArray<bool> needsDeepWaterChecks, out NativeList<RaycastCommand> deepWaterCasts, out NativeList<int> raycastPointIndices, Allocator allocator)
		{
			WaterLevelBurst.ConstructDeepWaterCommands_0000771E$BurstDirectCall.Invoke(allPositions, pointWaterInfoNativeArray, needsDeepWaterChecks, out deepWaterCasts, out raycastPointIndices, allocator);
		}

		// Token: 0x06007782 RID: 30594 RVA: 0x002A19A4 File Offset: 0x0029FBA4
		[BurstCompile]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void GetBuoyancyWaterInfoBatched$BurstManaged(in NativeArray<Vector3> allPositions, in NativeArray<Vector2> allUVPositions, in NativeArray<float> pointTerrainHeightNativeArray, in NativeArray<float> pointWaterHeightNativeArray, in NativeArray<bool> doDeepWaterChecksStateNativeArray, ref NativeArray<global::WaterLevel.WaterInfo> pointWaterInfoNativeArray, in NativeArray<int> instancePointCountNativeArray, in int instanceCount, in global::TerrainTopologyMap.TopologyQueryStructure topologyMap, in NativeArray<bool> waterIgnoreStates, ref NativeArray<bool> needsDeepWaterChecks, bool isDeepSea, out bool hasAnyDeepWaterChecks)
		{
			hasAnyDeepWaterChecks = false;
			int num = 0;
			for (int i = 0; i < instanceCount; i++)
			{
				NativeArray<bool> nativeArray = doDeepWaterChecksStateNativeArray;
				bool flag = nativeArray[i];
				NativeArray<float> nativeArray2 = pointTerrainHeightNativeArray;
				float num2 = nativeArray2[i];
				NativeArray<int> nativeArray3 = instancePointCountNativeArray;
				int num3 = nativeArray3[i];
				int num4 = num + num3;
				for (int j = num; j < num4; j++)
				{
					NativeArray<Vector3> nativeArray4 = allPositions;
					Vector3 vector = nativeArray4[j];
					NativeArray<Vector2> nativeArray5 = allUVPositions;
					Vector2 uv = nativeArray5[j];
					nativeArray2 = pointWaterHeightNativeArray;
					float num5 = nativeArray2[j];
					global::WaterLevel.WaterInfo value = default(global::WaterLevel.WaterInfo);
					global::WaterLevel.WaterInfo value2;
					if (vector.y > num5 && global::WaterVolumeBurst.TestBurst(vector, out value2, 100f))
					{
						pointWaterInfoNativeArray[j] = value2;
					}
					else
					{
						bool flag2 = vector.y < num2 - 1f;
						global::WaterLevel.WaterInfo value3;
						if (flag2 && global::WaterVolumeBurst.TestBurst(vector, out value3, 100f))
						{
							pointWaterInfoNativeArray[j] = value3;
						}
						else
						{
							bool flag3 = flag && (vector.y < num5 - 10f || (global::TerrainMeta.OutOfBoundsBurst(vector) && !isDeepSea));
							int topologyFast = topologyMap.GetTopologyFast(uv);
							if (flag2 || flag3 || (topologyFast & 246144) == 0)
							{
								nativeArray = waterIgnoreStates;
								if (nativeArray[j])
								{
									pointWaterInfoNativeArray[j] = value;
									goto IL_1CC;
								}
							}
							if (flag3)
							{
								needsDeepWaterChecks[j] = true;
								hasAnyDeepWaterChecks = true;
							}
							value.isValid = true;
							value.currentDepth = Mathf.Max(0f, num5 - vector.y);
							value.overallDepth = Mathf.Max(0f, num5 - num2);
							value.surfaceLevel = num5;
							value.terrainHeight = num2;
							value.topology = topologyFast;
							pointWaterInfoNativeArray[j] = value;
						}
					}
					IL_1CC:;
				}
				num += num3;
			}
		}

		// Token: 0x06007783 RID: 30595 RVA: 0x002A1BA0 File Offset: 0x0029FDA0
		[BurstCompile]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void ConstructDeepWaterCommands$BurstManaged(in NativeArray<Vector3> allPositions, in NativeArray<global::WaterLevel.WaterInfo> pointWaterInfoNativeArray, in NativeArray<bool> needsDeepWaterChecks, out NativeList<RaycastCommand> deepWaterCasts, out NativeList<int> raycastPointIndices, Allocator allocator)
		{
			deepWaterCasts = new NativeList<RaycastCommand>(32, allocator);
			raycastPointIndices = new NativeList<int>(32, Allocator.Temp);
			QueryParameters queryParameters = new QueryParameters
			{
				hitTriggers = QueryTriggerInteraction.Collide,
				layerMask = 16
			};
			int num = 0;
			for (;;)
			{
				int num2 = num;
				NativeArray<bool> nativeArray = needsDeepWaterChecks;
				if (num2 >= nativeArray.Length)
				{
					break;
				}
				nativeArray = needsDeepWaterChecks;
				if (nativeArray[num])
				{
					NativeArray<Vector3> nativeArray2 = allPositions;
					Vector3 from = nativeArray2[num];
					RaycastCommand raycastCommand = new RaycastCommand(from, Vector3.up, queryParameters, float.MaxValue);
					deepWaterCasts.Add(raycastCommand);
					raycastPointIndices.Add(num);
				}
				num++;
			}
		}

		// Token: 0x020014BE RID: 5310
		// (Invoke) Token: 0x06007785 RID: 30597
		internal delegate void GetBuoyancyWaterInfoBatched_0000771D$PostfixBurstDelegate(in NativeArray<Vector3> allPositions, in NativeArray<Vector2> allUVPositions, in NativeArray<float> pointTerrainHeightNativeArray, in NativeArray<float> pointWaterHeightNativeArray, in NativeArray<bool> doDeepWaterChecksStateNativeArray, ref NativeArray<global::WaterLevel.WaterInfo> pointWaterInfoNativeArray, in NativeArray<int> instancePointCountNativeArray, in int instanceCount, in global::TerrainTopologyMap.TopologyQueryStructure topologyMap, in NativeArray<bool> waterIgnoreStates, ref NativeArray<bool> needsDeepWaterChecks, bool isDeepSea, out bool hasAnyDeepWaterChecks);

		// Token: 0x020014BF RID: 5311
		internal static class GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall
		{
			// Token: 0x06007788 RID: 30600 RVA: 0x002A1C54 File Offset: 0x0029FE54
			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
			{
				if (WaterLevelBurst.GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall.Pointer == 0)
				{
					WaterLevelBurst.GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(WaterLevelBurst.GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall.DeferredCompilation, methodof(WaterLevelBurst.GetBuoyancyWaterInfoBatched$BurstManaged(NativeArray<Vector3>*, NativeArray<Vector2>*, NativeArray<float>*, NativeArray<float>*, NativeArray<bool>*, NativeArray<global::WaterLevel.WaterInfo>*, NativeArray<int>*, int*, global::TerrainTopologyMap.TopologyQueryStructure*, NativeArray<bool>*, NativeArray<bool>*, bool, bool*)).MethodHandle, typeof(WaterLevelBurst.GetBuoyancyWaterInfoBatched_0000771D$PostfixBurstDelegate).TypeHandle);
				}
				A_0 = WaterLevelBurst.GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall.Pointer;
			}

			// Token: 0x06007789 RID: 30601 RVA: 0x002A1C80 File Offset: 0x0029FE80
			private static IntPtr GetFunctionPointer()
			{
				IntPtr result = (IntPtr)0;
				WaterLevelBurst.GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall.GetFunctionPointerDiscard(ref result);
				return result;
			}

			// Token: 0x0600778A RID: 30602 RVA: 0x002A1C98 File Offset: 0x0029FE98
			public unsafe static void Constructor()
			{
				WaterLevelBurst.GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(WaterLevelBurst.GetBuoyancyWaterInfoBatched(NativeArray<Vector3>*, NativeArray<Vector2>*, NativeArray<float>*, NativeArray<float>*, NativeArray<bool>*, NativeArray<global::WaterLevel.WaterInfo>*, NativeArray<int>*, int*, global::TerrainTopologyMap.TopologyQueryStructure*, NativeArray<bool>*, NativeArray<bool>*, bool, bool*)).MethodHandle);
			}

			// Token: 0x0600778B RID: 30603 RVA: 0x002A1CAC File Offset: 0x0029FEAC
			public static void Initialize()
			{
			}

			// Token: 0x0600778C RID: 30604 RVA: 0x002A1CB0 File Offset: 0x0029FEB0
			// Note: this type is marked as 'beforefieldinit'.
			static GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall()
			{
				WaterLevelBurst.GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall.Constructor();
			}

			// Token: 0x0600778D RID: 30605 RVA: 0x002A1CB8 File Offset: 0x0029FEB8
			public static void Invoke(in NativeArray<Vector3> allPositions, in NativeArray<Vector2> allUVPositions, in NativeArray<float> pointTerrainHeightNativeArray, in NativeArray<float> pointWaterHeightNativeArray, in NativeArray<bool> doDeepWaterChecksStateNativeArray, ref NativeArray<global::WaterLevel.WaterInfo> pointWaterInfoNativeArray, in NativeArray<int> instancePointCountNativeArray, in int instanceCount, in global::TerrainTopologyMap.TopologyQueryStructure topologyMap, in NativeArray<bool> waterIgnoreStates, ref NativeArray<bool> needsDeepWaterChecks, bool isDeepSea, out bool hasAnyDeepWaterChecks)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = WaterLevelBurst.GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall.GetFunctionPointer();
					if (functionPointer != 0)
					{
						calli(System.Void(Unity.Collections.NativeArray`1<UnityEngine.Vector3>&,Unity.Collections.NativeArray`1<UnityEngine.Vector2>&,Unity.Collections.NativeArray`1<System.Single>&,Unity.Collections.NativeArray`1<System.Single>&,Unity.Collections.NativeArray`1<System.Boolean>&,Unity.Collections.NativeArray`1<WaterLevel/WaterInfo>&,Unity.Collections.NativeArray`1<System.Int32>&,System.Int32&,TerrainTopologyMap/TopologyQueryStructure&,Unity.Collections.NativeArray`1<System.Boolean>&,Unity.Collections.NativeArray`1<System.Boolean>&,System.Boolean,System.Boolean&), ref allPositions, ref allUVPositions, ref pointTerrainHeightNativeArray, ref pointWaterHeightNativeArray, ref doDeepWaterChecksStateNativeArray, ref pointWaterInfoNativeArray, ref instancePointCountNativeArray, ref instanceCount, ref topologyMap, ref waterIgnoreStates, ref needsDeepWaterChecks, isDeepSea, ref hasAnyDeepWaterChecks, functionPointer);
						return;
					}
				}
				WaterLevelBurst.GetBuoyancyWaterInfoBatched$BurstManaged(allPositions, allUVPositions, pointTerrainHeightNativeArray, pointWaterHeightNativeArray, doDeepWaterChecksStateNativeArray, ref pointWaterInfoNativeArray, instancePointCountNativeArray, instanceCount, topologyMap, waterIgnoreStates, ref needsDeepWaterChecks, isDeepSea, out hasAnyDeepWaterChecks);
			}

			// Token: 0x040071ED RID: 29165
			private static IntPtr Pointer;

			// Token: 0x040071EE RID: 29166
			private static IntPtr DeferredCompilation;
		}

		// Token: 0x020014C0 RID: 5312
		// (Invoke) Token: 0x0600778F RID: 30607
		internal delegate void ConstructDeepWaterCommands_0000771E$PostfixBurstDelegate(in NativeArray<Vector3> allPositions, in NativeArray<global::WaterLevel.WaterInfo> pointWaterInfoNativeArray, in NativeArray<bool> needsDeepWaterChecks, out NativeList<RaycastCommand> deepWaterCasts, out NativeList<int> raycastPointIndices, Allocator allocator);

		// Token: 0x020014C1 RID: 5313
		internal static class ConstructDeepWaterCommands_0000771E$BurstDirectCall
		{
			// Token: 0x06007792 RID: 30610 RVA: 0x002A1D14 File Offset: 0x0029FF14
			[BurstDiscard]
			private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
			{
				if (WaterLevelBurst.ConstructDeepWaterCommands_0000771E$BurstDirectCall.Pointer == 0)
				{
					WaterLevelBurst.ConstructDeepWaterCommands_0000771E$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(WaterLevelBurst.ConstructDeepWaterCommands_0000771E$BurstDirectCall.DeferredCompilation, methodof(WaterLevelBurst.ConstructDeepWaterCommands$BurstManaged(NativeArray<Vector3>*, NativeArray<global::WaterLevel.WaterInfo>*, NativeArray<bool>*, NativeList<RaycastCommand>*, NativeList<int>*, Allocator)).MethodHandle, typeof(WaterLevelBurst.ConstructDeepWaterCommands_0000771E$PostfixBurstDelegate).TypeHandle);
				}
				A_0 = WaterLevelBurst.ConstructDeepWaterCommands_0000771E$BurstDirectCall.Pointer;
			}

			// Token: 0x06007793 RID: 30611 RVA: 0x002A1D40 File Offset: 0x0029FF40
			private static IntPtr GetFunctionPointer()
			{
				IntPtr result = (IntPtr)0;
				WaterLevelBurst.ConstructDeepWaterCommands_0000771E$BurstDirectCall.GetFunctionPointerDiscard(ref result);
				return result;
			}

			// Token: 0x06007794 RID: 30612 RVA: 0x002A1D58 File Offset: 0x0029FF58
			public unsafe static void Constructor()
			{
				WaterLevelBurst.ConstructDeepWaterCommands_0000771E$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(WaterLevelBurst.ConstructDeepWaterCommands(NativeArray<Vector3>*, NativeArray<global::WaterLevel.WaterInfo>*, NativeArray<bool>*, NativeList<RaycastCommand>*, NativeList<int>*, Allocator)).MethodHandle);
			}

			// Token: 0x06007795 RID: 30613 RVA: 0x002A1D6C File Offset: 0x0029FF6C
			public static void Initialize()
			{
			}

			// Token: 0x06007796 RID: 30614 RVA: 0x002A1D70 File Offset: 0x0029FF70
			// Note: this type is marked as 'beforefieldinit'.
			static ConstructDeepWaterCommands_0000771E$BurstDirectCall()
			{
				WaterLevelBurst.ConstructDeepWaterCommands_0000771E$BurstDirectCall.Constructor();
			}

			// Token: 0x06007797 RID: 30615 RVA: 0x002A1D78 File Offset: 0x0029FF78
			public static void Invoke(in NativeArray<Vector3> allPositions, in NativeArray<global::WaterLevel.WaterInfo> pointWaterInfoNativeArray, in NativeArray<bool> needsDeepWaterChecks, out NativeList<RaycastCommand> deepWaterCasts, out NativeList<int> raycastPointIndices, Allocator allocator)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = WaterLevelBurst.ConstructDeepWaterCommands_0000771E$BurstDirectCall.GetFunctionPointer();
					if (functionPointer != 0)
					{
						calli(System.Void(Unity.Collections.NativeArray`1<UnityEngine.Vector3>&,Unity.Collections.NativeArray`1<WaterLevel/WaterInfo>&,Unity.Collections.NativeArray`1<System.Boolean>&,Unity.Collections.NativeList`1<UnityEngine.RaycastCommand>&,Unity.Collections.NativeList`1<System.Int32>&,Unity.Collections.Allocator), ref allPositions, ref pointWaterInfoNativeArray, ref needsDeepWaterChecks, ref deepWaterCasts, ref raycastPointIndices, allocator, functionPointer);
						return;
					}
				}
				WaterLevelBurst.ConstructDeepWaterCommands$BurstManaged(allPositions, pointWaterInfoNativeArray, needsDeepWaterChecks, out deepWaterCasts, out raycastPointIndices, allocator);
			}

			// Token: 0x040071EF RID: 29167
			private static IntPtr Pointer;

			// Token: 0x040071F0 RID: 29168
			private static IntPtr DeferredCompilation;
		}
	}
}
