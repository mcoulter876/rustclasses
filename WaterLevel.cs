using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Facepunch;
using Rust.Water5;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UtilityJobs;
using WaterLevelJobs;

// Token: 0x02000BAA RID: 2986
public static class WaterLevel
{
	// Token: 0x0600593B RID: 22843 RVA: 0x001F8EAC File Offset: 0x001F70AC
	public static float Factor(Vector3 start, Vector3 end, float radius, bool waves, bool volumes, global::BaseEntity forEntity = null)
	{
		float result;
		using (TimeWarning.New("WaterLevel.Factor", 0))
		{
			global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(start, end, radius, waves, volumes, forEntity);
			result = global::WaterLevel.Factor(waterInfo, start, end, radius);
		}
		return result;
	}

	// Token: 0x0600593C RID: 22844 RVA: 0x001F8EFC File Offset: 0x001F70FC
	public static float Factor(in global::WaterLevel.WaterInfo info, Vector3 start, Vector3 end, float radius)
	{
		if (!info.isValid)
		{
			return 0f;
		}
		return Mathf.InverseLerp(Mathf.Min(start.y, end.y) - radius, Mathf.Max(start.y, end.y) + radius, info.surfaceLevel);
	}

	// Token: 0x0600593D RID: 22845 RVA: 0x001F8F48 File Offset: 0x001F7148
	public static float Factor(Bounds bounds, bool waves, bool volumes, global::BaseEntity forEntity = null)
	{
		float result;
		using (TimeWarning.New("WaterLevel.Factor", 0))
		{
			if (bounds.size == Vector3.zero)
			{
				bounds.size = new Vector3(0.1f, 0.1f, 0.1f);
			}
			global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(bounds, waves, volumes, forEntity);
			result = (waterInfo.isValid ? Mathf.InverseLerp(bounds.min.y, bounds.max.y, waterInfo.surfaceLevel) : 0f);
		}
		return result;
	}

	// Token: 0x0600593E RID: 22846 RVA: 0x001F8FEC File Offset: 0x001F71EC
	public static float Factor(in global::WaterLevel.WaterInfo info, Bounds bounds)
	{
		if (bounds.size == Vector3.zero)
		{
			bounds.size = new Vector3(0.1f, 0.1f, 0.1f);
		}
		if (!info.isValid)
		{
			return 0f;
		}
		return Mathf.InverseLerp(bounds.min.y, bounds.max.y, info.surfaceLevel);
	}

	// Token: 0x0600593F RID: 22847 RVA: 0x001F9058 File Offset: 0x001F7258
	public static bool Test(Vector3 pos, bool waves, bool volumes, global::BaseEntity forEntity = null)
	{
		bool isValid;
		using (TimeWarning.New("WaterLevel.Test", 0))
		{
			isValid = global::WaterLevel.GetWaterInfo(pos, waves, volumes, forEntity).isValid;
		}
		return isValid;
	}

	// Token: 0x06005940 RID: 22848 RVA: 0x001F90A0 File Offset: 0x001F72A0
	public static bool Test(in global::WaterLevel.WaterInfo info, bool volumes, Vector3 pos, global::BaseEntity forEntity = null)
	{
		bool flag = pos.y >= info.terrainHeight - 1f && pos.y <= info.surfaceLevel;
		if (!flag && volumes)
		{
			flag = global::WaterLevel.GetWaterInfoFromVolumes(pos, forEntity).isValid;
		}
		return flag;
	}

	// Token: 0x06005941 RID: 22849 RVA: 0x001F90EC File Offset: 0x001F72EC
	public static ValueTuple<float, float> GetWaterAndTerrainSurface(Vector3 pos, bool waves, bool volumes, global::BaseEntity forEntity = null)
	{
		ValueTuple<float, float> result;
		using (TimeWarning.New("WaterLevel.GetWaterDepth", 0))
		{
			global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(pos, waves, volumes, forEntity);
			result = new ValueTuple<float, float>(waterInfo.surfaceLevel, waterInfo.terrainHeight);
		}
		return result;
	}

	// Token: 0x06005942 RID: 22850 RVA: 0x001F9140 File Offset: 0x001F7340
	public static float GetWaterOrTerrainSurface(Vector3 pos, bool waves, bool volumes, global::BaseEntity forEntity = null)
	{
		float result;
		using (TimeWarning.New("WaterLevel.GetWaterDepth", 0))
		{
			global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(pos, waves, volumes, forEntity);
			result = Mathf.Max(waterInfo.surfaceLevel, waterInfo.terrainHeight);
		}
		return result;
	}

	// Token: 0x06005943 RID: 22851 RVA: 0x001F9194 File Offset: 0x001F7394
	public static float GetWaterSurface(Vector3 pos, bool waves, bool volumes, global::BaseEntity forEntity = null)
	{
		float surfaceLevel;
		using (TimeWarning.New("WaterLevel.GetWaterDepth", 0))
		{
			surfaceLevel = global::WaterLevel.GetWaterInfo(pos, waves, volumes, forEntity).surfaceLevel;
		}
		return surfaceLevel;
	}

	// Token: 0x06005944 RID: 22852 RVA: 0x001F91DC File Offset: 0x001F73DC
	public static float GetWaterDepth(Vector3 pos, bool waves, bool volumes, global::BaseEntity forEntity = null)
	{
		float currentDepth;
		using (TimeWarning.New("WaterLevel.GetWaterDepth", 0))
		{
			currentDepth = global::WaterLevel.GetWaterInfo(pos, waves, volumes, forEntity).currentDepth;
		}
		return currentDepth;
	}

	// Token: 0x06005945 RID: 22853 RVA: 0x001F9224 File Offset: 0x001F7424
	public static float GetOverallWaterDepth(Vector3 pos, bool waves, bool volumes, global::BaseEntity forEntity = null)
	{
		float overallDepth;
		using (TimeWarning.New("WaterLevel.GetOverallWaterDepth", 0))
		{
			overallDepth = global::WaterLevel.GetWaterInfo(pos, waves, volumes, forEntity).overallDepth;
		}
		return overallDepth;
	}

	// Token: 0x06005946 RID: 22854 RVA: 0x001F926C File Offset: 0x001F746C
	public static Vector3 GetWaterFlowDirection(Vector3 worldPosition)
	{
		if (global::TerrainMeta.WaterFlowMap == null)
		{
			return Vector3.zero;
		}
		return global::TerrainMeta.WaterFlowMap.GetFlowDirection(worldPosition);
	}

	// Token: 0x06005947 RID: 22855 RVA: 0x001F928C File Offset: 0x001F748C
	public static Vector3 GetWaterNormal(Vector3 pos)
	{
		return Vector3.up;
	}

	// Token: 0x06005948 RID: 22856 RVA: 0x001F9294 File Offset: 0x001F7494
	public static global::WaterLevel.WaterInfo GetBuoyancyWaterInfo(Vector3 pos, Vector2 posUV, float terrainHeight, float waterHeight, bool doDeepwaterChecks, global::BaseEntity forEntity)
	{
		global::WaterLevel.WaterInfo result;
		using (TimeWarning.New("WaterLevel.GetWaterInfo", 0))
		{
			global::WaterLevel.WaterInfo waterInfo = default(global::WaterLevel.WaterInfo);
			if (pos.y > waterHeight)
			{
				result = global::WaterLevel.GetWaterInfoFromVolumes(pos, forEntity);
			}
			else
			{
				bool flag = pos.y < terrainHeight - 1f;
				if (flag)
				{
					result = global::WaterLevel.GetWaterInfoFromVolumes(pos, forEntity);
				}
				else
				{
					bool flag2 = doDeepwaterChecks && (pos.y < waterHeight - 10f || (global::TerrainMeta.OutOfBounds(pos) && !global::DeepSeaManager.IsInsideDeepSea(pos)));
					int num = global::TerrainMeta.TopologyMap ? global::TerrainMeta.TopologyMap.GetTopologyFast(posUV) : 0;
					if ((flag || flag2 || (num & 246144) == 0) && global::WaterSystem.Collision && global::WaterSystem.Collision.GetIgnore(pos, 0.01f))
					{
						result = waterInfo;
					}
					else
					{
						RaycastHit raycastHit;
						if (flag2 && Physics.Raycast(pos, Vector3.up, out raycastHit, 5f, 16, QueryTriggerInteraction.Collide))
						{
							waterHeight = Mathf.Min(waterHeight, raycastHit.collider.bounds.max.y);
						}
						waterInfo.isValid = true;
						waterInfo.currentDepth = Mathf.Max(0f, waterHeight - pos.y);
						waterInfo.overallDepth = Mathf.Max(0f, waterHeight - terrainHeight);
						waterInfo.surfaceLevel = waterHeight;
						waterInfo.terrainHeight = terrainHeight;
						waterInfo.topology = num;
						result = waterInfo;
					}
				}
			}
		}
		return result;
	}

	// Token: 0x06005949 RID: 22857 RVA: 0x001F9428 File Offset: 0x001F7628
	public static global::WaterLevel.WaterInfo GetWaterInfo(Vector3 pos, bool waves, bool volumes, global::BaseEntity forEntity = null)
	{
		global::WaterLevel.WaterInfo result;
		using (TimeWarning.New("WaterLevel.GetWaterInfo", 0))
		{
			global::WaterLevel.WaterInfo waterInfo = default(global::WaterLevel.WaterInfo);
			float num = global::WaterLevel.GetWaterLevel(pos, waves);
			float num2 = (global::TerrainMeta.HeightMap && global::TerrainMeta.HeightMap.isInitialized) ? global::TerrainMeta.HeightMap.GetHeight(pos) : 0f;
			waterInfo.isValid = true;
			if (pos.y > num)
			{
				waterInfo.isValid = false;
			}
			else if (pos.y < num2 - 1f)
			{
				waterInfo.isValid = false;
			}
			bool flag = false;
			if (!waterInfo.isValid && volumes)
			{
				waterInfo = global::WaterLevel.GetWaterInfoFromVolumes(pos, forEntity);
				if (waterInfo.isValid)
				{
					flag = true;
					num = waterInfo.surfaceLevel;
				}
			}
			if (waterInfo.isValid && global::WaterSystem.Collision && global::WaterSystem.Collision.GetIgnore(pos, 0.01f))
			{
				waterInfo.isValid = false;
				num = -1000f;
			}
			waterInfo.currentDepth = Mathf.Max(0f, num - pos.y);
			if (!flag)
			{
				waterInfo.overallDepth = Mathf.Max(0f, num - num2);
			}
			waterInfo.surfaceLevel = num;
			waterInfo.terrainHeight = num2;
			result = waterInfo;
		}
		return result;
	}

	// Token: 0x0600594A RID: 22858 RVA: 0x001F957C File Offset: 0x001F777C
	public static global::WaterLevel.WaterInfo GetWaterInfo(Bounds bounds, bool waves, bool volumes, global::BaseEntity forEntity = null)
	{
		global::WaterLevel.WaterInfo result;
		using (TimeWarning.New("WaterLevel.GetWaterInfo", 0))
		{
			global::WaterLevel.WaterInfo waterInfo = default(global::WaterLevel.WaterInfo);
			float num = global::WaterLevel.GetWaterLevel(bounds.center, waves);
			float num2 = global::TerrainMeta.HeightMap ? global::TerrainMeta.HeightMap.GetHeight(bounds.center) : 0f;
			waterInfo.isValid = true;
			if (bounds.min.y > num)
			{
				waterInfo.isValid = false;
			}
			else if (bounds.max.y < num2 - 1f)
			{
				waterInfo.isValid = false;
			}
			if (!waterInfo.isValid && volumes)
			{
				waterInfo = global::WaterLevel.GetWaterInfoFromVolumes(bounds, forEntity);
				if (waterInfo.isValid)
				{
					num = waterInfo.surfaceLevel;
				}
			}
			if (waterInfo.isValid && global::WaterSystem.Collision && global::WaterSystem.Collision.GetIgnore(bounds))
			{
				waterInfo.isValid = false;
				num = -1000f;
			}
			waterInfo.currentDepth = Mathf.Max(0f, num - bounds.min.y);
			waterInfo.overallDepth = Mathf.Max(0f, num - num2);
			waterInfo.surfaceLevel = num;
			waterInfo.terrainHeight = num2;
			result = waterInfo;
		}
		return result;
	}

	// Token: 0x0600594B RID: 22859 RVA: 0x001F96D4 File Offset: 0x001F78D4
	public static void InitInternalState(int initCap)
	{
		global::WaterLevel.DisposeInternalState();
		global::WaterLevel.CounterRef = new NativeReference<int>(Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.DeepCounterRef = new NativeReference<int>(Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.Centers = new NativeArray<Vector3>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.WaterHeights = new NativeArray<float>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.TerrainHeights = new NativeArray<float>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.Indices = new NativeArray<int>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.DeepIndices = new NativeArray<int>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.GetIgnoreResults = new NativeArray<bool>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.GetIgnoreHeadStarts = new NativeArray<Vector3>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.GetIgnoreHeadRadii = new NativeArray<float>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.UVs = new NativeArray<Vector2>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.Topologies = new NativeArray<int>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.ShoreDists = new NativeArray<float>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.WaveHeights = new NativeArray<float>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::WaterLevel.WaterLevels = new NativeArray<float>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
	}

	// Token: 0x0600594C RID: 22860 RVA: 0x001F97B4 File Offset: 0x001F79B4
	public static void DisposeInternalState()
	{
		ref global::WaterLevel.CounterRef.SafeDispose<int>();
		ref global::WaterLevel.DeepCounterRef.SafeDispose<int>();
		ref global::WaterLevel.Centers.SafeDispose<Vector3>();
		ref global::WaterLevel.WaterHeights.SafeDispose<float>();
		ref global::WaterLevel.TerrainHeights.SafeDispose<float>();
		ref global::WaterLevel.Indices.SafeDispose<int>();
		ref global::WaterLevel.DeepIndices.SafeDispose<int>();
		ref global::WaterLevel.GetIgnoreResults.SafeDispose<bool>();
		ref global::WaterLevel.GetIgnoreHeadStarts.SafeDispose<Vector3>();
		ref global::WaterLevel.GetIgnoreHeadRadii.SafeDispose<float>();
		ref global::WaterLevel.UVs.SafeDispose<Vector2>();
		ref global::WaterLevel.Topologies.SafeDispose<int>();
		ref global::WaterLevel.ShoreDists.SafeDispose<float>();
		ref global::WaterLevel.WaveHeights.SafeDispose<float>();
		ref global::WaterLevel.WaterLevels.SafeDispose<float>();
	}

	// Token: 0x0600594D RID: 22861 RVA: 0x001F9858 File Offset: 0x001F7A58
	public static void GetWaterInfos(NativeArray<Vector3>.ReadOnly starts, NativeArray<Vector3>.ReadOnly ends, NativeArray<float>.ReadOnly radii, ReadOnlySpan<global::BaseEntity> entities, NativeArray<int>.ReadOnly indices, bool waves, bool volumes, NativeArray<global::WaterLevel.WaterInfo> results)
	{
		using (TimeWarning.New("GetWaterInfos", 0))
		{
			ref global::WaterLevel.Centers.Expand(starts.Length, NativeArrayOptions.UninitializedMemory, false, false);
			WaterLevelJobs.CalcCenterJobIndirect calcCenterJobIndirect = new WaterLevelJobs.CalcCenterJobIndirect
			{
				Results = global::WaterLevel.Centers,
				Starts = starts,
				Ends = ends,
				Indices = indices
			};
			ref calcCenterJobIndirect.RunByRef<WaterLevelJobs.CalcCenterJobIndirect>();
			ref global::WaterLevel.WaterHeights.Expand(starts.Length, NativeArrayOptions.UninitializedMemory, false, false);
			global::WaterLevel.GetWaterLevels(global::WaterLevel.Centers.AsReadOnly(), indices, waves, global::WaterLevel.WaterHeights);
			ref global::WaterLevel.TerrainHeights.Expand(starts.Length, NativeArrayOptions.UninitializedMemory, false, false);
			global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
			if (heightMap != null)
			{
				heightMap.GetHeightsIndirect(global::WaterLevel.Centers.AsReadOnly(), indices, global::WaterLevel.TerrainHeights);
			}
			ref global::WaterLevel.Indices.Expand(starts.Length, NativeArrayOptions.UninitializedMemory, false, false);
			WaterLevelJobs.InitialValidateInfoJobIndirect initialValidateInfoJobIndirect = new WaterLevelJobs.InitialValidateInfoJobIndirect
			{
				Results = results,
				Starts = starts,
				Ends = ends,
				Radii = radii,
				WaterHeights = global::WaterLevel.WaterHeights.AsReadOnly(),
				TerrainHeights = global::WaterLevel.TerrainHeights.AsReadOnly(),
				Indices = indices
			};
			ref initialValidateInfoJobIndirect.RunByRef<WaterLevelJobs.InitialValidateInfoJobIndirect>();
			if (volumes)
			{
				using (TimeWarning.New("WaterTestFromVolumes", 0))
				{
					WaterLevelJobs.GatherInvalidInfosJobIndirect gatherInvalidInfosJobIndirect = new WaterLevelJobs.GatherInvalidInfosJobIndirect
					{
						InvalidIndices = global::WaterLevel.Indices,
						InvalidIndexCount = global::WaterLevel.CounterRef,
						Infos = results.AsReadOnly(),
						Indices = indices
					};
					ref gatherInvalidInfosJobIndirect.RunByRef<WaterLevelJobs.GatherInvalidInfosJobIndirect>();
					int value = global::WaterLevel.CounterRef.Value;
					if (value > 0)
					{
						NativeArray<int> subArray = global::WaterLevel.Indices.GetSubArray(0, value);
						global::BaseEntity.WaterTestFromVolumesIndirect(entities, starts, ends, radii, subArray, results);
						WaterLevelJobs.UpdateWaterHeightsJobIndirect updateWaterHeightsJobIndirect = new WaterLevelJobs.UpdateWaterHeightsJobIndirect
						{
							WaterHeights = global::WaterLevel.WaterHeights,
							Infos = results,
							Indices = subArray
						};
						ref updateWaterHeightsJobIndirect.RunByRef<WaterLevelJobs.UpdateWaterHeightsJobIndirect>();
					}
				}
			}
			if (global::WaterSystem.Collision)
			{
				using (TimeWarning.New("WaterSystem.Collision", 0))
				{
					WaterLevelJobs.GatherValidInfosJobIndirect gatherValidInfosJobIndirect = new WaterLevelJobs.GatherValidInfosJobIndirect
					{
						ValidIndices = global::WaterLevel.Indices,
						ValidIndexCount = global::WaterLevel.CounterRef,
						Infos = results.AsReadOnly(),
						Indices = indices
					};
					ref gatherValidInfosJobIndirect.RunByRef<WaterLevelJobs.GatherValidInfosJobIndirect>();
					int value2 = global::WaterLevel.CounterRef.Value;
					if (value2 > 0)
					{
						using (TimeWarning.New("WaterSystem.Collision.Entity", 0))
						{
							NativeArray<int> subArray2 = global::WaterLevel.Indices.GetSubArray(0, value2);
							ref global::WaterLevel.GetIgnoreResults.Expand(starts.Length, NativeArrayOptions.UninitializedMemory, false, false);
							global::WaterSystem.Collision.GetIgnoreIndirect(starts, ends, radii, subArray2.AsReadOnly(), global::WaterLevel.GetIgnoreResults);
							ref global::WaterLevel.GetIgnoreHeadStarts.Expand(starts.Length, NativeArrayOptions.UninitializedMemory, false, false);
							ref global::WaterLevel.GetIgnoreHeadRadii.Expand(starts.Length, NativeArrayOptions.UninitializedMemory, false, false);
							WaterLevelJobs.SetupHeadQueryJobIndirect setupHeadQueryJobIndirect = new WaterLevelJobs.SetupHeadQueryJobIndirect
							{
								Indices = subArray2,
								QueryIndexCount = global::WaterLevel.CounterRef,
								QueryStarts = global::WaterLevel.GetIgnoreHeadStarts,
								QueryRadii = global::WaterLevel.GetIgnoreHeadRadii,
								ValidInfos = global::WaterLevel.GetIgnoreResults.AsReadOnly(),
								Starts = starts,
								Ends = ends,
								Radii = radii
							};
							ref setupHeadQueryJobIndirect.RunByRef<WaterLevelJobs.SetupHeadQueryJobIndirect>();
							int value3 = global::WaterLevel.CounterRef.Value;
							if (value3 > 0)
							{
								using (TimeWarning.New("WaterSystem.Collision.Head", 0))
								{
									NativeArray<int> subArray3 = global::WaterLevel.Indices.GetSubArray(0, value3);
									global::WaterSystem.Collision.GetIgnoreIndirect(global::WaterLevel.GetIgnoreHeadStarts.AsReadOnly(), global::WaterLevel.GetIgnoreHeadRadii.AsReadOnly(), subArray3.AsReadOnly(), global::WaterLevel.GetIgnoreResults);
									WaterLevelJobs.ApplyHeadQueryResultsJobIndirect applyHeadQueryResultsJobIndirect = new WaterLevelJobs.ApplyHeadQueryResultsJobIndirect
									{
										WaterHeights = global::WaterLevel.WaterHeights,
										Infos = results,
										Indices = subArray3.AsReadOnly(),
										ValidInfos = global::WaterLevel.GetIgnoreResults.AsReadOnly(),
										Starts = global::WaterLevel.GetIgnoreHeadStarts.AsReadOnly()
									};
									ref applyHeadQueryResultsJobIndirect.RunByRef<WaterLevelJobs.ApplyHeadQueryResultsJobIndirect>();
								}
							}
						}
					}
				}
			}
			WaterLevelJobs.ResolveWaterInfosJobIndirect resolveWaterInfosJobIndirect = new WaterLevelJobs.ResolveWaterInfosJobIndirect
			{
				Infos = results,
				Starts = starts,
				Ends = ends,
				Radii = radii,
				WaterHeights = global::WaterLevel.WaterHeights.AsReadOnly(),
				TerrainHeights = global::WaterLevel.TerrainHeights.AsReadOnly(),
				Indices = indices
			};
			ref resolveWaterInfosJobIndirect.RunByRef<WaterLevelJobs.ResolveWaterInfosJobIndirect>();
		}
	}

	// Token: 0x0600594E RID: 22862 RVA: 0x001F9D7C File Offset: 0x001F7F7C
	public static global::WaterLevel.WaterInfo GetWaterInfo(Vector3 start, Vector3 end, float radius, bool waves, bool volumes, global::BaseEntity forEntity = null)
	{
		global::WaterLevel.WaterInfo result;
		using (TimeWarning.New("WaterLevel.GetWaterInfo", 0))
		{
			Vector3 vector = (start + end) * 0.5f;
			float num = Mathf.Min(start.y, end.y) - radius;
			float num2 = Mathf.Max(start.y, end.y) + radius;
			float num3 = global::WaterLevel.GetWaterLevel(vector, waves);
			float num4 = global::TerrainMeta.HeightMap ? global::TerrainMeta.HeightMap.GetHeight(vector) : 0f;
			global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.InitialValidate(num, num2, num3, num4);
			if (!waterInfo.isValid && volumes)
			{
				waterInfo = global::WaterLevel.GetWaterInfoFromVolumes(start, end, radius, forEntity);
				if (waterInfo.isValid)
				{
					num3 = waterInfo.surfaceLevel;
				}
			}
			if (waterInfo.isValid && global::WaterSystem.Collision && global::WaterSystem.Collision.GetIgnore(start, end, radius))
			{
				Vector3 vector2 = vector.WithY(Mathf.Lerp(num, num2, 0.75f));
				if (!global::WaterSystem.Collision.GetIgnore(vector2, 0.01f))
				{
					num3 = Mathf.Min(num3, vector2.y);
				}
				else
				{
					waterInfo.isValid = false;
					num3 = -1000f;
				}
			}
			waterInfo.currentDepth = Mathf.Max(0f, num3 - num);
			waterInfo.overallDepth = Mathf.Max(0f, num3 - num4);
			waterInfo.surfaceLevel = num3;
			waterInfo.terrainHeight = num4;
			result = waterInfo;
		}
		return result;
	}

	// Token: 0x0600594F RID: 22863 RVA: 0x001F9F0C File Offset: 0x001F810C
	public static global::WaterLevel.WaterInfo GetWaterInfo(Camera cam, bool waves, bool volumes, global::BaseEntity forEntity = null)
	{
		global::WaterLevel.WaterInfo waterInfo;
		using (TimeWarning.New("WaterLevel.GetWaterInfo", 0))
		{
			waves = (waves && global::WaterSystem.Instance != null);
			float num = global::WaterSystem.OceanLevel;
			if (waves)
			{
				num += global::WaterSystem.Instance.GetOceanSimulation(cam.transform.position).MinLevel();
			}
			if (cam.transform.position.y < num - 1f)
			{
				waterInfo = global::WaterLevel.GetWaterInfo(cam.transform.position, waves, volumes, forEntity);
			}
			else
			{
				waterInfo = global::WaterLevel.GetWaterInfo(cam.transform.position - Vector3.up, waves, volumes, forEntity);
			}
		}
		return waterInfo;
	}

	// Token: 0x06005950 RID: 22864 RVA: 0x001F9FC8 File Offset: 0x001F81C8
	public static float GetWaterLevel(Vector3 pos, bool waves)
	{
		waves = (waves && global::WaterSystem.Instance != null);
		float normX = global::TerrainMeta.NormalizeX(pos.x);
		float normZ = global::TerrainMeta.NormalizeZ(pos.z);
		float num = global::TerrainMeta.WaterMap ? global::TerrainMeta.WaterMap.GetHeight(pos) : global::TerrainMeta.Position.y;
		float num2 = global::WaterSystem.OceanLevel;
		Rust.Water5.OceanSimulation oceanSimulation = waves ? global::WaterSystem.Instance.GetOceanSimulation(pos) : null;
		if (waves)
		{
			num2 += oceanSimulation.MaxLevel();
		}
		if (num < num2 && (!global::TerrainMeta.TopologyMap || global::TerrainMeta.TopologyMap.GetTopology(normX, normZ, 384)))
		{
			float num3 = global::WaterSystem.OceanLevel;
			if (waves)
			{
				num3 += oceanSimulation.GetHeight(pos);
			}
			return Mathf.Max(num, num3);
		}
		return num;
	}

	// Token: 0x06005951 RID: 22865 RVA: 0x001FA094 File Offset: 0x001F8294
	public static float RaycastWaterColliders(Vector3 pos)
	{
		RaycastHit raycastHit;
		if (!Physics.Raycast(pos.WithY(global::TerrainMeta.Max.y), Vector3.down, out raycastHit, global::TerrainMeta.Size.y, 16, QueryTriggerInteraction.Collide))
		{
			return global::WaterSystem.OceanLevel;
		}
		return raycastHit.point.y;
	}

	// Token: 0x06005952 RID: 22866 RVA: 0x001FA0E0 File Offset: 0x001F82E0
	public static void GetWaterLevels(NativeArray<Vector3>.ReadOnly positions, NativeArray<int>.ReadOnly indices, bool waves, NativeArray<float> heights)
	{
		using (TimeWarning.New("WaterLevels", 0))
		{
			waves = (waves && global::WaterSystem.Instance != null);
			ref global::WaterLevel.WaterLevels.Expand(positions.Length, NativeArrayOptions.UninitializedMemory, false, false);
			if (waves)
			{
				WaterLevelJobs.GatherMaxWaterLevelsJob gatherMaxWaterLevelsJob = new WaterLevelJobs.GatherMaxWaterLevelsJob
				{
					WaterLevels = global::WaterLevel.WaterLevels,
					Positions = positions,
					DeepSeaBounds = global::DeepSeaManager.DeepSeaBounds,
					waterLevelMain = global::WaterSystem.Instance.GetOceanSimulation(false).MaxLevel() + global::WaterSystem.OceanLevel,
					waterLevelDeep = global::WaterSystem.Instance.GetOceanSimulation(true).MaxLevel() + global::WaterSystem.OceanLevel
				};
				ref gatherMaxWaterLevelsJob.RunByRef<WaterLevelJobs.GatherMaxWaterLevelsJob>();
			}
			else
			{
				UtilityJobs.FillJob<float> fillJob = new UtilityJobs.FillJob<float>
				{
					Value = global::WaterSystem.OceanLevel,
					Values = global::WaterLevel.WaterLevels
				};
				ref fillJob.RunByRef<UtilityJobs.FillJob<float>>();
			}
			ref global::WaterLevel.UVs.Expand(positions.Length, NativeArrayOptions.UninitializedMemory, false, false);
			NativeArray<Vector2> subArray = global::WaterLevel.UVs.GetSubArray(0, positions.Length);
			WaterLevelJobs.ToUVJobIndirect toUVJobIndirect = new WaterLevelJobs.ToUVJobIndirect
			{
				UV = subArray,
				Pos = positions,
				Indices = indices,
				TerrainPos = global::TerrainMeta.Position.XZ2D(),
				TerrainOneOverSize = global::TerrainMeta.OneOverSize.XZ2D()
			};
			ref toUVJobIndirect.RunByRef<WaterLevelJobs.ToUVJobIndirect>();
			if (global::TerrainMeta.WaterMap)
			{
				global::TerrainMeta.WaterMap.GetHeightsIndirect(subArray.AsReadOnly(), indices, heights);
			}
			else
			{
				UtilityJobs.FillJob<float> fillJob2 = new UtilityJobs.FillJob<float>
				{
					Values = heights,
					Value = global::TerrainMeta.Position.y
				};
				ref fillJob2.RunByRef<UtilityJobs.FillJob<float>>();
			}
			ref global::WaterLevel.Topologies.Expand(positions.Length, NativeArrayOptions.UninitializedMemory, false, false);
			NativeArray<int> subArray2 = global::WaterLevel.Topologies.GetSubArray(0, positions.Length);
			if (global::TerrainMeta.TopologyMap)
			{
				global::TerrainMeta.TopologyMap.GetTopologiesIndirect(subArray.AsReadOnly(), indices, subArray2);
			}
			else
			{
				UtilityJobs.FillJob<int> fillJob3 = new UtilityJobs.FillJob<int>
				{
					Values = subArray2,
					Value = 384
				};
				ref fillJob3.RunByRef<UtilityJobs.FillJob<int>>();
			}
			if (!waves)
			{
				WaterLevelJobs.ApplyMaxHeightsJobIndirect applyMaxHeightsJobIndirect = new WaterLevelJobs.ApplyMaxHeightsJobIndirect
				{
					Heights = heights,
					Topologies = subArray2.AsReadOnly(),
					Indices = indices,
					WaterLevels = global::WaterLevel.WaterLevels.AsReadOnly(),
					OceanLevel = global::WaterSystem.OceanLevel
				};
				ref applyMaxHeightsJobIndirect.RunByRef<WaterLevelJobs.ApplyMaxHeightsJobIndirect>();
			}
			else
			{
				ref global::WaterLevel.Indices.Expand(positions.Length, NativeArrayOptions.UninitializedMemory, false, false);
				WaterLevelJobs.GatherWavesIndicesJobIndirect gatherWavesIndicesJobIndirect = new WaterLevelJobs.GatherWavesIndicesJobIndirect
				{
					WaveIndices = global::WaterLevel.Indices,
					WaveIndexCount = global::WaterLevel.CounterRef,
					DeepWaveIndices = global::WaterLevel.DeepIndices,
					DeepWaveIndexCount = global::WaterLevel.DeepCounterRef,
					Positions = positions,
					Topologies = subArray2.AsReadOnly(),
					Heights = heights.AsReadOnly(),
					Indices = indices,
					WaterLevels = global::WaterLevel.WaterLevels.AsReadOnly()
				};
				ref gatherWavesIndicesJobIndirect.RunByRef<WaterLevelJobs.GatherWavesIndicesJobIndirect>();
				int value = global::WaterLevel.CounterRef.Value;
				int value2 = global::WaterLevel.DeepCounterRef.Value;
				if (value != 0 || value2 != 0)
				{
					using (TimeWarning.New("Waves", 0))
					{
						ref global::WaterLevel.TerrainHeights.Expand(positions.Length, NativeArrayOptions.UninitializedMemory, false, false);
						ref global::WaterLevel.ShoreDists.Expand(positions.Length, NativeArrayOptions.UninitializedMemory, false, false);
						ref global::WaterLevel.WaveHeights.Expand(positions.Length, NativeArrayOptions.UninitializedMemory, false, false);
						NativeArray<int>.ReadOnly indices2 = global::WaterLevel.Indices.GetSubArray(0, value).AsReadOnly();
						NativeArray<int>.ReadOnly indices3 = global::WaterLevel.DeepIndices.GetSubArray(0, value2).AsReadOnly();
						if (global::TerrainMeta.HeightMap)
						{
							if (value > 0)
							{
								global::TerrainMeta.HeightMap.GetHeightsFastIndirect(subArray.AsReadOnly(), indices2, global::WaterLevel.TerrainHeights);
							}
							if (value2 > 0)
							{
								global::TerrainMeta.HeightMap.GetHeightsFastIndirect(subArray.AsReadOnly(), indices3, global::WaterLevel.TerrainHeights);
							}
						}
						else
						{
							UtilityJobs.FillJob<float> fillJob4 = new UtilityJobs.FillJob<float>
							{
								Values = global::WaterLevel.TerrainHeights,
								Value = 0f
							};
							ref fillJob4.RunByRef<UtilityJobs.FillJob<float>>();
						}
						if (global::TerrainTexturing.Instance)
						{
							if (value > 0)
							{
								global::TerrainTexturing.Instance.GetCoarseDistancesToShoreIndirect(positions, indices2, global::WaterLevel.ShoreDists);
							}
							if (value2 > 0)
							{
								global::TerrainTexturing.Instance.GetCoarseDistancesToShoreIndirect(positions, indices3, global::WaterLevel.ShoreDists);
							}
						}
						else
						{
							UtilityJobs.FillJob<float> fillJob5 = new UtilityJobs.FillJob<float>
							{
								Values = global::WaterLevel.ShoreDists,
								Value = 0f
							};
							ref fillJob5.RunByRef<UtilityJobs.FillJob<float>>();
						}
						if (value > 0)
						{
							global::WaterSystem.Instance.GetOceanSimulation(false).GetHeightsIndirect(positions, global::WaterLevel.ShoreDists.AsReadOnly(), global::WaterLevel.TerrainHeights.AsReadOnly(), indices2, global::WaterLevel.WaveHeights);
							WaterLevelJobs.SelectMaxWaterLevelJobIndirect selectMaxWaterLevelJobIndirect = new WaterLevelJobs.SelectMaxWaterLevelJobIndirect
							{
								Heights = heights,
								DynamicHeights = global::WaterLevel.WaveHeights.AsReadOnly(),
								Indices = indices2,
								OceanLevel = global::WaterSystem.OceanLevel
							};
							ref selectMaxWaterLevelJobIndirect.RunByRef<WaterLevelJobs.SelectMaxWaterLevelJobIndirect>();
						}
						if (value2 > 0)
						{
							global::WaterSystem.Instance.GetOceanSimulation(true).GetHeightsIndirect(positions, global::WaterLevel.ShoreDists.AsReadOnly(), global::WaterLevel.TerrainHeights.AsReadOnly(), indices3, global::WaterLevel.WaveHeights);
							WaterLevelJobs.SelectMaxWaterLevelJobIndirect selectMaxWaterLevelJobIndirect2 = new WaterLevelJobs.SelectMaxWaterLevelJobIndirect
							{
								Heights = heights,
								DynamicHeights = global::WaterLevel.WaveHeights.AsReadOnly(),
								Indices = indices3,
								OceanLevel = global::WaterSystem.OceanLevel
							};
							ref selectMaxWaterLevelJobIndirect2.RunByRef<WaterLevelJobs.SelectMaxWaterLevelJobIndirect>();
						}
					}
				}
			}
		}
	}

	// Token: 0x06005953 RID: 22867 RVA: 0x001FA680 File Offset: 0x001F8880
	private static global::WaterLevel.WaterInfo GetWaterInfoFromVolumes(Bounds bounds, global::BaseEntity forEntity)
	{
		global::WaterLevel.WaterInfo result = default(global::WaterLevel.WaterInfo);
		if (forEntity == null)
		{
			List<global::WaterVolume> list = Pool.Get<List<global::WaterVolume>>();
			global::Vis.Components<global::WaterVolume>(new OBB(bounds), list, 262144, QueryTriggerInteraction.Collide);
			using (List<global::WaterVolume>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Test(bounds, out result))
					{
						break;
					}
				}
			}
			Pool.FreeUnmanaged<global::WaterVolume>(ref list);
			return result;
		}
		forEntity.WaterTestFromVolumes(bounds, out result);
		return result;
	}

	// Token: 0x06005954 RID: 22868 RVA: 0x001FA710 File Offset: 0x001F8910
	private static global::WaterLevel.WaterInfo GetWaterInfoFromVolumes(Vector3 pos, global::BaseEntity forEntity)
	{
		global::WaterLevel.WaterInfo result = default(global::WaterLevel.WaterInfo);
		if (forEntity == null)
		{
			List<global::WaterVolume> list = Pool.Get<List<global::WaterVolume>>();
			global::Vis.Components<global::WaterVolume>(pos, 0.1f, list, 262144, QueryTriggerInteraction.Collide);
			foreach (global::WaterVolume waterVolume in list)
			{
				if (waterVolume.Test(pos, out result))
				{
					result.artificalWater = !waterVolume.naturalSource;
					break;
				}
			}
			Pool.FreeUnmanaged<global::WaterVolume>(ref list);
			return result;
		}
		forEntity.WaterTestFromVolumes(pos, out result);
		return result;
	}

	// Token: 0x06005955 RID: 22869 RVA: 0x001FA7B4 File Offset: 0x001F89B4
	private static global::WaterLevel.WaterInfo GetWaterInfoFromVolumes(Vector3 start, Vector3 end, float radius, global::BaseEntity forEntity)
	{
		global::WaterLevel.WaterInfo result = default(global::WaterLevel.WaterInfo);
		if (forEntity == null)
		{
			List<global::WaterVolume> list = Pool.Get<List<global::WaterVolume>>();
			global::Vis.Components<global::WaterVolume>(start, end, radius, list, 262144, QueryTriggerInteraction.Collide);
			using (List<global::WaterVolume>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Test(start, end, radius, out result))
					{
						break;
					}
				}
			}
			Pool.FreeUnmanaged<global::WaterVolume>(ref list);
			return result;
		}
		forEntity.WaterTestFromVolumes(start, end, radius, out result);
		return result;
	}

	// Token: 0x06005956 RID: 22870 RVA: 0x001FA844 File Offset: 0x001F8A44
	public static global::WaterLevel.WaterInfo InitialValidate(float minY, float maxY, float waterHeight, float terrainHeight)
	{
		global::WaterLevel.WaterInfo waterInfo = default(global::WaterLevel.WaterInfo);
		waterInfo.isValid = true;
		if (minY > waterHeight)
		{
			waterInfo.isValid = false;
		}
		else if (maxY < terrainHeight - 1f)
		{
			waterInfo.isValid = false;
		}
		if (waterInfo.isValid && terrainHeight >= waterHeight + 0.015f)
		{
			waterInfo.isValid = false;
		}
		return waterInfo;
	}

	// Token: 0x040046B8 RID: 18104
	public const float InvalidWaterHeight = -1000f;

	// Token: 0x040046B9 RID: 18105
	private static NativeReference<int> CounterRef;

	// Token: 0x040046BA RID: 18106
	private static NativeReference<int> DeepCounterRef;

	// Token: 0x040046BB RID: 18107
	private static NativeArray<Vector3> Centers;

	// Token: 0x040046BC RID: 18108
	private static NativeArray<float> WaterHeights;

	// Token: 0x040046BD RID: 18109
	private static NativeArray<float> TerrainHeights;

	// Token: 0x040046BE RID: 18110
	private static NativeArray<int> Indices;

	// Token: 0x040046BF RID: 18111
	private static NativeArray<int> DeepIndices;

	// Token: 0x040046C0 RID: 18112
	private static NativeArray<bool> GetIgnoreResults;

	// Token: 0x040046C1 RID: 18113
	private static NativeArray<Vector3> GetIgnoreHeadStarts;

	// Token: 0x040046C2 RID: 18114
	private static NativeArray<float> GetIgnoreHeadRadii;

	// Token: 0x040046C3 RID: 18115
	private static NativeArray<Vector2> UVs;

	// Token: 0x040046C4 RID: 18116
	private static NativeArray<int> Topologies;

	// Token: 0x040046C5 RID: 18117
	private static NativeArray<float> ShoreDists;

	// Token: 0x040046C6 RID: 18118
	private static NativeArray<float> WaveHeights;

	// Token: 0x040046C7 RID: 18119
	private static NativeArray<float> WaterLevels;

	// Token: 0x02000BAB RID: 2987
	public struct WaterInfo
	{
		// Token: 0x06005957 RID: 22871 RVA: 0x001FA89C File Offset: 0x001F8A9C
		public static bool ApproxEquals(in global::WaterLevel.WaterInfo left, in global::WaterLevel.WaterInfo right, float epsilon = 1E-05f)
		{
			float num = left.currentDepth - right.currentDepth;
			float num2 = left.overallDepth - right.overallDepth;
			float num3 = left.surfaceLevel - right.surfaceLevel;
			float num4 = left.terrainHeight - right.terrainHeight;
			float num5 = epsilon * epsilon;
			return left.isValid == right.isValid && num * num < num5 && num2 * num2 < num5 && num3 * num3 < num5 && num4 * num4 < num5 && left.artificalWater == right.artificalWater && left.topology == right.topology;
		}

		// Token: 0x040046C8 RID: 18120
		[MarshalAs(UnmanagedType.U1)]
		public bool isValid;

		// Token: 0x040046C9 RID: 18121
		public float currentDepth;

		// Token: 0x040046CA RID: 18122
		public float overallDepth;

		// Token: 0x040046CB RID: 18123
		public float surfaceLevel;

		// Token: 0x040046CC RID: 18124
		public float terrainHeight;

		// Token: 0x040046CD RID: 18125
		[MarshalAs(UnmanagedType.U1)]
		public bool artificalWater;

		// Token: 0x040046CE RID: 18126
		public int topology;
	}
}
