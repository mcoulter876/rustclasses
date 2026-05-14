using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using GenerateErosionJobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000E26 RID: 3622
public class GenerateErosion : global::ProceduralComponent
{
	// Token: 0x0600638D RID: 25485 RVA: 0x00236D30 File Offset: 0x00234F30
	public override void Process(uint seed)
	{
		if (global::World.Networked)
		{
			return;
		}
		this.GridErosion(seed);
	}

	// Token: 0x0600638E RID: 25486 RVA: 0x00236D44 File Offset: 0x00234F44
	private static int GetBatchSize(int length)
	{
		int num = length / JobsUtility.JobWorkerCount;
		if (num < 64)
		{
			return 64;
		}
		return num;
	}

	// Token: 0x0600638F RID: 25487 RVA: 0x00236D64 File Offset: 0x00234F64
	private void GridErosion(uint seed)
	{
		using (TimeWarning.New("GridErosion", 0))
		{
			global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
			heightMap.Push();
			NativeArray<short> src = heightMap.src;
			NativeArray<short> dst = heightMap.dst;
			NativeArray<float> minTerrainHeightMap = new NativeArray<float>(heightMap.src.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float> waterMap = new NativeArray<float>(heightMap.src.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			NativeList<int> nativeList = new NativeList<int>(heightMap.src.Length, Allocator.Persistent);
			NativeArray<float4> fluxMap = new NativeArray<float4>(heightMap.src.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			NativeArray<float2> velocityMap = new NativeArray<float2>(heightMap.src.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			NativeArray<float> nativeArray = new NativeArray<float>(heightMap.src.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			NativeArray<float> copyTarget = new NativeArray<float>(heightMap.src.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			NativeArray<float> angleMap = new NativeArray<float>(heightMap.src.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			Debug.Assert(waterMap.Length == heightMap.src.Length);
			Debug.Assert(fluxMap.Length == heightMap.src.Length);
			Debug.Assert(velocityMap.Length == heightMap.src.Length);
			Debug.Assert(nativeArray.Length == heightMap.src.Length);
			float num = global::TerrainMeta.Size.x / (float)heightMap.res * global::TerrainMeta.Size.z / (float)heightMap.res;
			float invGridCellSquareSize = 1f / num;
			float pipeLength = 1f;
			float pipeArea = 1f;
			JobHandle jobHandle = default(JobHandle);
			NativeArray<float> nativeArray2 = new NativeArray<float>(src.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			NativeArray<float> nativeArray3 = new NativeArray<float>(nativeArray2, Allocator.Persistent);
			jobHandle = new PrepareMapJob
			{
				HeightMapAsShort = src.AsReadOnly(),
				HeightMapAsFloat = nativeArray2,
				OceanIndicesWriter = nativeList.AsParallelWriter(),
				OceanLevel = global::WaterSystem.OceanLevel,
				TerrainPositionY = global::TerrainMeta.Position.y,
				TerrainSizeY = global::TerrainMeta.Size.y
			}.Schedule(src.Length, global::GenerateErosion.GetBatchSize(src.Length), jobHandle);
			new CalcMinHeightMapJob
			{
				TerrainHeightMap = nativeArray2.AsReadOnly(),
				MinTerrainHeightMap = minTerrainHeightMap,
				HeightMapRes = global::TerrainMeta.HeightMap.res,
				TopologyMap = global::TerrainMeta.TopologyMap.src.AsReadOnly(),
				TopologyMapRes = global::TerrainMeta.TopologyMap.res,
				OceanHeight = global::WaterSystem.OceanLevel,
				TerrainOneOverSizeX = global::TerrainMeta.OneOverSize.x
			}.Schedule(nativeArray2.Length, global::GenerateErosion.GetBatchSize(nativeArray2.Length), jobHandle).Complete();
			jobHandle = default(JobHandle);
			NativeArray<float> copyTarget2 = new NativeArray<float>(src.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			CopyArrayJob<float> jobData = new CopyArrayJob<float>
			{
				CopyTarget = copyTarget2,
				CopySource = nativeArray2
			};
			CopyArrayJob<float> jobData2 = new CopyArrayJob<float>
			{
				CopyTarget = nativeArray3,
				CopySource = nativeArray2
			};
			jobHandle = JobHandle.CombineDependencies(jobData.Schedule(jobHandle), jobData2.Schedule(jobHandle));
			int num2 = 32;
			int num3 = 32;
			int num4 = (heightMap.res + num2 - 1) / num2;
			int num5 = (heightMap.res + num3 - 1) / num3;
			int num6 = num4 * num5;
			for (int i = 0; i < 512; i++)
			{
				RefillOceanJob refillOceanJob = new RefillOceanJob
				{
					OceanIndices = nativeList.AsReadOnly(),
					HeightMap = nativeArray2.AsReadOnly(),
					OceanLevel = global::WaterSystem.OceanLevel,
					WaterMap = waterMap
				};
				jobHandle = ref refillOceanJob.ScheduleByRef(nativeList.Length, global::GenerateErosion.GetBatchSize(nativeList.Length), jobHandle);
				WaterIncrementationJob waterIncrementationJob = new WaterIncrementationJob
				{
					WaterMap = waterMap,
					WaterFillRate = 0.04f,
					DT = 0.06f
				};
				jobHandle = ref waterIncrementationJob.ScheduleByRef(waterMap.Length, global::GenerateErosion.GetBatchSize(waterMap.Length), jobHandle);
				CalculateOutputFluxJob calculateOutputFluxJob = new CalculateOutputFluxJob
				{
					TerrainHeightMapFloatVal = nativeArray2.AsReadOnly(),
					WaterMap = waterMap.AsReadOnly(),
					FluxMap = fluxMap,
					Res = heightMap.res,
					DT = 0.06f,
					GridCellSquareSize = num,
					PipeLength = pipeLength,
					PipeArea = pipeArea
				};
				jobHandle = ref calculateOutputFluxJob.ScheduleByRef(fluxMap.Length, global::GenerateErosion.GetBatchSize(fluxMap.Length), jobHandle);
				AdjustWaterHeightByFluxJob adjustWaterHeightByFluxJob = new AdjustWaterHeightByFluxJob
				{
					WaterMap = waterMap,
					VelocityMap = velocityMap,
					FluxMap = fluxMap.AsReadOnly(),
					Res = heightMap.res,
					DT = 0.06f,
					InvGridCellSquareSize = invGridCellSquareSize
				};
				jobHandle = ref adjustWaterHeightByFluxJob.ScheduleByRef(waterMap.Length, global::GenerateErosion.GetBatchSize(waterMap.Length), jobHandle);
				TileCalculateAngleMap tileCalculateAngleMap = new TileCalculateAngleMap
				{
					AngleMap = angleMap,
					TerrainHeightMapSrcFloat = nativeArray2.AsReadOnly(),
					NormY = heightMap.normY,
					Res = heightMap.res,
					TileSizeX = num2,
					TileSizeZ = num3,
					NumXTiles = num4
				};
				jobHandle = ref tileCalculateAngleMap.ScheduleByRef(num6, num6 / JobsUtility.JobWorkerCount, jobHandle);
				ErosionAndDepositionJob erosionAndDepositionJob = new ErosionAndDepositionJob
				{
					SedimentMap = nativeArray,
					MinTerrainHeightMap = minTerrainHeightMap.AsReadOnly(),
					TerrainHeightMapSrcFloat = nativeArray2.AsReadOnly(),
					TerrainHeightMapDstFloat = nativeArray3,
					WaterMap = waterMap,
					VelocityMap = velocityMap.AsReadOnly(),
					AngleMap = angleMap.AsReadOnly(),
					DT = 0.06f
				};
				jobHandle = ref erosionAndDepositionJob.ScheduleByRef(nativeArray.Length, global::GenerateErosion.GetBatchSize(nativeArray.Length), jobHandle);
				CopyArrayJob<float> copyArrayJob = new CopyArrayJob<float>
				{
					CopyTarget = copyTarget,
					CopySource = nativeArray
				};
				jobHandle = ref copyArrayJob.ScheduleByRef(jobHandle);
				CopyArrayJob<float> copyArrayJob2 = new CopyArrayJob<float>
				{
					CopyTarget = nativeArray2,
					CopySource = nativeArray3
				};
				TransportSedimentJob transportSedimentJob = new TransportSedimentJob
				{
					SedimentMap = nativeArray,
					SedimentReadOnlyMap = copyTarget.AsReadOnly(),
					VelocityMap = velocityMap.AsReadOnly(),
					Res = heightMap.res,
					DT = 0.06f
				};
				jobHandle = JobHandle.CombineDependencies(ref copyArrayJob2.ScheduleByRef(jobHandle), ref transportSedimentJob.ScheduleByRef(nativeArray.Length, global::GenerateErosion.GetBatchSize(nativeArray.Length), jobHandle));
				EvaporationJob evaporationJob = new EvaporationJob
				{
					WaterMap = waterMap,
					DT = 0.06f,
					EvaporationRate = 0.015f
				};
				jobHandle = ref evaporationJob.ScheduleByRef(waterMap.Length, global::GenerateErosion.GetBatchSize(waterMap.Length), jobHandle);
			}
			CopyBackFloatHeightToShortHeightJob copyBackFloatHeightToShortHeightJob = new CopyBackFloatHeightToShortHeightJob
			{
				HeightMapAsFloat = nativeArray2.AsReadOnly(),
				HeightMapAsShort = dst,
				TerrainOneOverSizeY = global::TerrainMeta.OneOverSize.y,
				TerrainPositionY = global::TerrainMeta.Position.y
			};
			jobHandle = ref copyBackFloatHeightToShortHeightJob.ScheduleByRef(nativeArray2.Length, global::GenerateErosion.GetBatchSize(nativeArray2.Length), jobHandle);
			NativeArray<float> nativeArray4 = new NativeArray<float>(nativeArray2.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			PopulateDeltaHeightJob populateDeltaHeightJob = new PopulateDeltaHeightJob
			{
				HeightMapOriginal = copyTarget2.AsReadOnly(),
				HeightMap = nativeArray2.AsReadOnly(),
				DeltaHeightMap = nativeArray4
			};
			jobHandle = ref populateDeltaHeightJob.ScheduleByRef(nativeArray4.Length, global::GenerateErosion.GetBatchSize(nativeArray4.Length), jobHandle);
			minTerrainHeightMap.Dispose(jobHandle);
			waterMap.Dispose(jobHandle);
			fluxMap.Dispose(jobHandle);
			velocityMap.Dispose(jobHandle);
			nativeArray.Dispose(jobHandle);
			copyTarget.Dispose(jobHandle);
			nativeArray2.Dispose(jobHandle);
			nativeArray3.Dispose(jobHandle);
			nativeList.Dispose(jobHandle);
			copyTarget2.Dispose(jobHandle);
			jobHandle.Complete();
			heightMap.Pop();
			global::GenerateErosion.splatPaintingData = new global::GenerateErosion.SplatPaintingData(nativeArray4, angleMap);
		}
	}

	// Token: 0x06006390 RID: 25488 RVA: 0x002375C0 File Offset: 0x002357C0
	private void OnDestroy()
	{
		if (global::GenerateErosion.splatPaintingData.IsValid)
		{
			global::GenerateErosion.splatPaintingData.Dispose();
		}
	}

	// Token: 0x06006391 RID: 25489 RVA: 0x002375D8 File Offset: 0x002357D8
	private void OldErosion(uint seed)
	{
		global::TerrainTopologyMap topologyMap = global::TerrainMeta.TopologyMap;
		global::TerrainHeightMap heightmap = global::TerrainMeta.HeightMap;
		global::TerrainSplatMap splatmap = global::TerrainMeta.SplatMap;
		int erosion_res = heightmap.res;
		float[] erosion = new float[erosion_res * erosion_res];
		int deposit_res = splatmap.res;
		float[] deposit = new float[deposit_res * deposit_res];
		for (float num = global::TerrainMeta.Position.z; num < global::TerrainMeta.Position.z + global::TerrainMeta.Size.z; num += 10f)
		{
			for (float num2 = global::TerrainMeta.Position.x; num2 < global::TerrainMeta.Position.x + global::TerrainMeta.Size.x; num2 += 10f)
			{
				Vector3 vector = new Vector3(num2, 0f, num);
				float num3 = vector.y = heightmap.GetHeight(vector);
				if (vector.y > 15f)
				{
					Vector3 normal = heightmap.GetNormal(vector);
					if (normal.y > 0.01f && normal.y < 0.99f)
					{
						Vector2 normalized = normal.XZ2D().normalized;
						Vector2 v = normalized;
						float num4 = 0f;
						float num5 = 0f;
						for (int i = 0; i < 300; i++)
						{
							vector.x += normalized.x;
							vector.z += normalized.y;
							if (Vector3.Angle(normalized, v) > 90f)
							{
								break;
							}
							float num6 = global::TerrainMeta.NormalizeX(vector.x);
							float num7 = global::TerrainMeta.NormalizeZ(vector.z);
							int topology = topologyMap.GetTopology(num6, num7);
							if ((topology & 739728) != 0)
							{
								break;
							}
							float height = heightmap.GetHeight(num6, num7);
							if (height > num3 + 8f)
							{
								break;
							}
							float num8 = Mathf.Min(height, num3);
							vector.y = Mathf.Lerp(vector.y, num8, 0.5f);
							normal = heightmap.GetNormal(vector);
							normalized = Vector2.Lerp(normalized, normal.XZ2D().normalized, 0.5f).normalized;
							num3 = num8;
							float num9 = 0f;
							float target = 0f;
							if ((topology & 8389632) == 0)
							{
								float value = Vector3.Angle(Vector3.up, normal);
								num9 = Mathf.InverseLerp(5f, 15f, value);
								target = 1f;
								if ((topology & 32768) == 0)
								{
									target = num9;
								}
							}
							num4 = Mathf.MoveTowards(num4, num9, 0.05f);
							num5 = Mathf.MoveTowards(num5, target, 0.05f);
							if ((topologyMap.GetTopology(num6, num7, 10f) & 2) == 0)
							{
								int num10 = Mathf.Clamp((int)(num6 * (float)erosion_res), 0, erosion_res - 1);
								int num11 = Mathf.Clamp((int)(num7 * (float)erosion_res), 0, erosion_res - 1);
								int num12 = Mathf.Clamp((int)(num6 * (float)deposit_res), 0, deposit_res - 1);
								int num13 = Mathf.Clamp((int)(num7 * (float)deposit_res), 0, deposit_res - 1);
								erosion[num11 * erosion_res + num10] += num4;
								deposit[num13 * deposit_res + num12] += num5;
							}
						}
					}
				}
			}
		}
		Parallel.For(1, erosion_res - 1, delegate(int z)
		{
			for (int j = 1; j < erosion_res - 1; j++)
			{
				float t = global::GenerateErosion.<OldErosion>g__CalculateDelta|6_0(erosion, erosion_res, j, z, 1f, 0.8f, 0.6f);
				float delta = -Mathf.Lerp(0f, 0.25f, t) * global::TerrainMeta.OneOverSize.y;
				heightmap.AddHeight(j, z, delta);
			}
		});
		Parallel.For(1, deposit_res - 1, delegate(int z)
		{
			for (int j = 1; j < deposit_res - 1; j++)
			{
				float splat = splatmap.GetSplat(j, z, 2);
				float splat2 = splatmap.GetSplat(j, z, 4);
				if (splat > 0.1f || splat2 > 0.1f)
				{
					float num14 = global::GenerateErosion.<OldErosion>g__CalculateDelta|6_0(deposit, deposit_res, j, z, 1f, 0.4f, 0.2f);
					num14 = Mathf.InverseLerp(1f, 3f, num14);
					num14 = Mathf.Lerp(0f, 0.5f, num14);
					splatmap.AddSplat(j, z, 128, num14);
				}
				else
				{
					float num15 = global::GenerateErosion.<OldErosion>g__CalculateDelta|6_0(deposit, deposit_res, j, z, 1f, 0.2f, 0.1f);
					float num16 = global::GenerateErosion.<OldErosion>g__CalculateDelta|6_0(deposit, deposit_res, j, z, 1f, 0.8f, 0.4f);
					num15 = Mathf.InverseLerp(1f, 3f, num15);
					num16 = Mathf.InverseLerp(1f, 3f, num16);
					num15 = Mathf.Lerp(0f, 1f, num15);
					num16 = Mathf.Lerp(0f, 1f, num16);
					splatmap.AddSplat(j, z, 1, num16 * 0.5f);
					splatmap.AddSplat(j, z, 64, num15 * 0.7f);
					splatmap.AddSplat(j, z, 128, num15 * 0.5f);
				}
			}
		});
	}

	// Token: 0x06006393 RID: 25491 RVA: 0x002379C8 File Offset: 0x00235BC8
	[CompilerGenerated]
	internal static float <OldErosion>g__CalculateDelta|6_0(float[] data, int res, int x, int z, float cntr, float side, float diag)
	{
		int num = x - 1;
		int num2 = x + 1;
		int num3 = z - 1;
		int num4 = z + 1;
		side /= 4f;
		diag /= 4f;
		float num5 = data[z * res + x];
		float num6 = data[z * res + num] + data[z * res + num2] + data[num4 * res + x] + data[num4 * res + x];
		float num7 = data[num3 * res + num] + data[num3 * res + num2] + data[num4 * res + num] + data[num4 * res + num2];
		return cntr * num5 + side * num6 + diag * num7;
	}

	// Token: 0x040051EE RID: 20974
	public static global::GenerateErosion.SplatPaintingData splatPaintingData;

	// Token: 0x02000E27 RID: 3623
	public struct SplatPaintingData : IDisposable
	{
		// Token: 0x06006394 RID: 25492 RVA: 0x00237A58 File Offset: 0x00235C58
		public SplatPaintingData(NativeArray<float> heightMapDelta, NativeArray<float> angleMap)
		{
			this.HeightMapDelta = heightMapDelta;
			this.AngleMap = angleMap;
			this.IsValid = true;
		}

		// Token: 0x06006395 RID: 25493 RVA: 0x00237A70 File Offset: 0x00235C70
		public void Dispose()
		{
			this.IsValid = false;
			if (this.HeightMapDelta.IsCreated)
			{
				this.HeightMapDelta.Dispose();
			}
			if (this.AngleMap.IsCreated)
			{
				this.AngleMap.Dispose();
			}
		}

		// Token: 0x06006396 RID: 25494 RVA: 0x00237AC0 File Offset: 0x00235CC0
		public void Dispose(JobHandle inputDeps)
		{
			this.IsValid = false;
			if (this.HeightMapDelta.IsCreated)
			{
				this.HeightMapDelta.Dispose(inputDeps);
			}
			if (this.AngleMap.IsCreated)
			{
				this.AngleMap.Dispose(inputDeps);
			}
		}

		// Token: 0x040051EF RID: 20975
		public bool IsValid;

		// Token: 0x040051F0 RID: 20976
		public readonly NativeArray<float> HeightMapDelta;

		// Token: 0x040051F1 RID: 20977
		public readonly NativeArray<float> AngleMap;
	}
}
