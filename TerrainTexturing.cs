using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Rust;
using TerrainTexturingJobs;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UtilityJobs;

// Token: 0x02000DEE RID: 3566
[ExecuteInEditMode]
public class TerrainTexturing : global::TerrainExtension
{
	// Token: 0x060062E4 RID: 25316 RVA: 0x00230068 File Offset: 0x0022E268
	private void ReleaseBasePyramid()
	{
	}

	// Token: 0x060062E5 RID: 25317 RVA: 0x0023006C File Offset: 0x0022E26C
	private void UpdateBasePyramid()
	{
	}

	// Token: 0x060062E6 RID: 25318 RVA: 0x00230070 File Offset: 0x0022E270
	private void InitializeCoarseHeightSlope()
	{
	}

	// Token: 0x060062E7 RID: 25319 RVA: 0x00230074 File Offset: 0x0022E274
	private void ReleaseCoarseHeightSlope()
	{
	}

	// Token: 0x060062E8 RID: 25320 RVA: 0x00230078 File Offset: 0x0022E278
	private void UpdateCoarseHeightSlope()
	{
	}

	// Token: 0x170007AD RID: 1965
	// (get) Token: 0x060062E9 RID: 25321 RVA: 0x0023007C File Offset: 0x0022E27C
	public static global::TerrainTexturing Instance
	{
		get
		{
			return global::TerrainTexturing.instance;
		}
	}

	// Token: 0x170007AE RID: 1966
	// (get) Token: 0x060062EA RID: 25322 RVA: 0x00230084 File Offset: 0x0022E284
	public bool TexturesInitialized
	{
		get
		{
			return this.initialized;
		}
	}

	// Token: 0x060062EB RID: 25323 RVA: 0x0023008C File Offset: 0x0022E28C
	private void CheckInstance()
	{
		global::TerrainTexturing.instance = ((global::TerrainTexturing.instance != null) ? global::TerrainTexturing.instance : this);
	}

	// Token: 0x060062EC RID: 25324 RVA: 0x002300A8 File Offset: 0x0022E2A8
	private void Awake()
	{
		this.CheckInstance();
	}

	// Token: 0x060062ED RID: 25325 RVA: 0x002300B0 File Offset: 0x0022E2B0
	public override void Setup()
	{
		this.CheckInstance();
		this.InitializeShoreVector();
	}

	// Token: 0x060062EE RID: 25326 RVA: 0x002300C0 File Offset: 0x0022E2C0
	public override void PostSetup()
	{
		global::TerrainMeta component = base.GetComponent<global::TerrainMeta>();
		if (component == null || component.config == null)
		{
			Debug.LogError("[TerrainTexturing] Missing TerrainMeta or TerrainConfig not assigned.");
			return;
		}
		this.Shutdown();
		this.InitializeCoarseHeightSlope();
		this.GenerateShoreVector(ref this.MainlandShoreData.ShoreDistances, ref this.MainlandShoreData.ShoreVectors);
		this.InitializeWaterHeight();
		this.initialized = true;
	}

	// Token: 0x060062EF RID: 25327 RVA: 0x0023012C File Offset: 0x0022E32C
	private void Shutdown()
	{
		this.ReleaseBasePyramid();
		this.ReleaseCoarseHeightSlope();
		this.ReleaseShoreVector();
		this.ReleaseWaterHeight();
		this.initialized = false;
	}

	// Token: 0x060062F0 RID: 25328 RVA: 0x00230150 File Offset: 0x0022E350
	public void OnEnable()
	{
		this.CheckInstance();
	}

	// Token: 0x060062F1 RID: 25329 RVA: 0x00230158 File Offset: 0x0022E358
	private void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		this.Shutdown();
	}

	// Token: 0x060062F2 RID: 25330 RVA: 0x00230168 File Offset: 0x0022E368
	private void Update()
	{
		if (!this.initialized)
		{
			return;
		}
		this.UpdateBasePyramid();
		this.UpdateCoarseHeightSlope();
		this.UpdateWaterHeight();
		this.UpdateDeepSeaShoreVectorTexture();
	}

	// Token: 0x060062F3 RID: 25331 RVA: 0x0023018C File Offset: 0x0022E38C
	internal global::TerrainTexturing.ShoreData GetMap(Vector3 position)
	{
		if (!global::DeepSeaManager.IsInsideDeepSea(position))
		{
			return this.MainlandShoreData;
		}
		return this.DeepSeaShoreData;
	}

	// Token: 0x060062F4 RID: 25332 RVA: 0x002301A4 File Offset: 0x0022E3A4
	internal global::TerrainTexturing.ShoreData GetMap(bool isDeepSea)
	{
		if (!isDeepSea)
		{
			return this.MainlandShoreData;
		}
		return this.DeepSeaShoreData;
	}

	// Token: 0x060062F5 RID: 25333 RVA: 0x002301B8 File Offset: 0x0022E3B8
	private void InitializeShoreVector()
	{
		int num = Mathf.ClosestPowerOfTwo(this.terrain.terrainData.heightmapResolution) >> 1;
		this.terrainSize = Mathf.Max(this.terrain.terrainData.size.x, this.terrain.terrainData.size.z);
		this.deepSeaSize = global::DeepSeaManager.DeepSeaBounds.size.XZ2D().Max();
		this.MainlandShoreData = new global::TerrainTexturing.ShoreData
		{
			ShoreMapSize = num,
			ShoreDistanceScale = this.terrainSize / (float)num,
			ShoreDistances = new NativeArray<float>(num * num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
			ShoreVectors = new NativeArray<float4>(num * num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
			Position = global::TerrainMeta.Position,
			Size = global::TerrainMeta.Size,
			OneOverSize = global::TerrainMeta.OneOverSize,
			DefaultDistance = 10000f,
			DefaultVector = new float4(1f, 1f, 1f, 0f)
		};
		this.MainlandShoreData.FillWithDefault();
		int shoreMapSize = this.MainlandShoreData.ShoreMapSize;
		this.DeepSeaShoreData = new global::TerrainTexturing.ShoreData
		{
			ShoreMapSize = shoreMapSize,
			ShoreDistanceScale = this.deepSeaSize / (float)shoreMapSize,
			ShoreDistances = new NativeArray<float>(shoreMapSize * shoreMapSize, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
			ShoreVectors = new NativeArray<float4>(shoreMapSize * shoreMapSize, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
			Position = global::DeepSeaManager.DeepSeaBounds.min,
			Size = global::DeepSeaManager.DeepSeaBounds.size,
			OneOverSize = global::DeepSeaManager.DeepSeaBounds.size.Inverse(),
			DefaultDistance = 10000f,
			DefaultVector = new float4(1f, 1f, 1f, 1f)
		};
		this.DeepSeaShoreData.FillWithDefault();
		this.deepSeaShoreDataDirty = true;
		this.islandPositionsXZ = new List<Vector2>();
	}

	// Token: 0x060062F6 RID: 25334 RVA: 0x002303A8 File Offset: 0x0022E5A8
	private void GenerateShoreVector(ref NativeArray<float> shoreDistances, ref NativeArray<float4> shoreVectors)
	{
		using (TimeWarning.New("GenerateShoreVector", 500))
		{
			float[] array;
			Vector4[] array2;
			this.GenerateShoreVector(out array, out array2);
			if (!shoreDistances.IsCreated)
			{
				shoreDistances = new NativeArray<float>(array, Allocator.Persistent);
			}
			else
			{
				shoreDistances.CopyFrom(array);
			}
			if (!shoreVectors.IsCreated)
			{
				shoreVectors = new NativeArray<float4>(array2.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			}
			for (int i = 0; i < array2.Length; i++)
			{
				shoreVectors[i] = array2[i];
			}
			if (!this.DeepSeaShoreData.ShoreDistances.IsCreated)
			{
				this.DeepSeaShoreData.ShoreDistances = new NativeArray<float>(this.DeepSeaShoreData.Len, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			}
			if (!this.DeepSeaShoreData.ShoreVectors.IsCreated)
			{
				this.DeepSeaShoreData.ShoreVectors = new NativeArray<float4>(this.DeepSeaShoreData.Len, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			}
			this.DeepSeaShoreData.FillWithDefault();
		}
	}

	// Token: 0x060062F7 RID: 25335 RVA: 0x002304AC File Offset: 0x0022E6AC
	private void UpdateDeepSeaShoreVectorTexture()
	{
		if (this.deepSeaShoreDataDirty)
		{
			this.deepSeaShoreDataDirty = false;
			if (this.islandPositionsXZ.Count > 0)
			{
				global::TerrainTexturing.ShoreData deepSeaShoreData = this.DeepSeaShoreData;
				int res = deepSeaShoreData.ShoreMapSize;
				Vector3 size = deepSeaShoreData.Size;
				Vector3 position = deepSeaShoreData.Position;
				NativeArray<float> dist = deepSeaShoreData.ShoreDistances;
				NativeArray<float4> vec = deepSeaShoreData.ShoreVectors;
				Parallel.For(0, res, delegate(int z)
				{
					float y = (float)z / (float)res * size.z + position.z;
					for (int i = 0; i < res; i++)
					{
						float num = dist[z * res + i];
						float x = (float)i / (float)res * size.x + position.x;
						Vector2 a;
						float num2;
						this.NearestIslandPos(new Vector2(x, y), out a, out num2);
						if (num2 < num)
						{
							dist[z * res + i] = num2;
							float4 @float = vec[z * res + i];
							vec[z * res + i] = new float4((a - new Vector2(x, y)).normalized, @float.z, @float.w);
						}
					}
				});
			}
		}
	}

	// Token: 0x060062F8 RID: 25336 RVA: 0x00230540 File Offset: 0x0022E740
	private void NearestIslandPos(Vector2 worldXZ, out Vector2 pos, out float dist)
	{
		pos = Vector2.zero;
		dist = float.MaxValue;
		for (int i = 0; i < this.islandPositionsXZ.Count; i++)
		{
			float num = Vector2.Distance(worldXZ, this.islandPositionsXZ[i]) + 50f;
			if (num < dist)
			{
				dist = num;
				pos = this.islandPositionsXZ[i];
			}
		}
	}

	// Token: 0x060062F9 RID: 25337 RVA: 0x002305A8 File Offset: 0x0022E7A8
	private void OnDestroy()
	{
		this.ReleaseShoreVector();
	}

	// Token: 0x060062FA RID: 25338 RVA: 0x002305B0 File Offset: 0x0022E7B0
	private void ReleaseShoreVector()
	{
		this.MainlandShoreData.Dispose();
		this.DeepSeaShoreData.Dispose();
	}

	// Token: 0x060062FB RID: 25339 RVA: 0x002305C8 File Offset: 0x0022E7C8
	public void GenerateShoreVector(out float[] distances, out Vector4[] vectors)
	{
		global::TerrainTexturing.<>c__DisplayClass42_0 CS$<>8__locals1 = new global::TerrainTexturing.<>c__DisplayClass42_0();
		using (TimeWarning.New("GenerateShoreVector", 0))
		{
			CS$<>8__locals1.shoreMapSize = this.MainlandShoreData.ShoreMapSize;
			CS$<>8__locals1.upscaleCoords = this.terrainSize / (float)CS$<>8__locals1.shoreMapSize;
			CS$<>8__locals1.terrainPosition = this.terrain.GetPosition();
			byte[] array = new byte[CS$<>8__locals1.shoreMapSize * CS$<>8__locals1.shoreMapSize];
			distances = new float[CS$<>8__locals1.shoreMapSize * CS$<>8__locals1.shoreMapSize];
			vectors = new Vector4[CS$<>8__locals1.shoreMapSize * CS$<>8__locals1.shoreMapSize];
			using (TimeWarning.New("WaterDepth", 0))
			{
				NativeArray<Vector3> nativeArray = new NativeArray<Vector3>(CS$<>8__locals1.shoreMapSize * CS$<>8__locals1.shoreMapSize, Allocator.TempJob, NativeArrayOptions.ClearMemory);
				NativeArray<int> nativeArray2 = new NativeArray<int>(CS$<>8__locals1.shoreMapSize * CS$<>8__locals1.shoreMapSize, Allocator.TempJob, NativeArrayOptions.ClearMemory);
				NativeArray<float> nativeArray3 = new NativeArray<float>(CS$<>8__locals1.shoreMapSize * CS$<>8__locals1.shoreMapSize, Allocator.TempJob, NativeArrayOptions.ClearMemory);
				NativeArray<float> heights = new NativeArray<float>(CS$<>8__locals1.shoreMapSize * CS$<>8__locals1.shoreMapSize, Allocator.TempJob, NativeArrayOptions.ClearMemory);
				int i = 0;
				int num = 0;
				while (i < CS$<>8__locals1.shoreMapSize)
				{
					int j = 0;
					while (j < CS$<>8__locals1.shoreMapSize)
					{
						float x = ((float)j + 0.5f) * CS$<>8__locals1.upscaleCoords;
						float z2 = ((float)i + 0.5f) * CS$<>8__locals1.upscaleCoords;
						Vector3 value = new Vector3(CS$<>8__locals1.terrainPosition.x, 0f, CS$<>8__locals1.terrainPosition.z) + new Vector3(x, 0f, z2);
						nativeArray[num] = value;
						nativeArray2[num] = num;
						j++;
						num++;
					}
					i++;
				}
				if (global::TerrainMeta.HeightMap && global::TerrainMeta.HeightMap.isInitialized)
				{
					global::TerrainMeta.HeightMap.GetHeights(nativeArray.AsReadOnly(), nativeArray3).Complete();
				}
				else
				{
					new UtilityJobs.FillJob<float>
					{
						Value = 0f,
						Values = nativeArray3
					}.Run<UtilityJobs.FillJob<float>>();
				}
				global::WaterLevel.GetWaterLevels(nativeArray.AsReadOnly(), nativeArray2.AsReadOnly(), false, heights);
				for (int k = 0; k < CS$<>8__locals1.shoreMapSize * CS$<>8__locals1.shoreMapSize; k++)
				{
					bool flag = Mathf.Max(heights[k] - nativeArray3[k], 0f) <= 0f;
					array[k] = (flag ? byte.MaxValue : 0);
					distances[k] = (float)(flag ? 256 : 0);
				}
				nativeArray.Dispose(default(JobHandle));
				nativeArray2.Dispose(default(JobHandle));
				nativeArray3.Dispose(default(JobHandle));
				heights.Dispose(default(JobHandle));
			}
			using (TimeWarning.New("DistanceField.XXX", 0))
			{
				global::TerrainTexturing.<>c__DisplayClass42_0 CS$<>8__locals2 = CS$<>8__locals1;
				byte b = 127;
				global::DistanceField.Generate(CS$<>8__locals2.shoreMapSize, b, array, ref distances);
				global::DistanceField.ApplyGaussianBlur(CS$<>8__locals1.shoreMapSize, distances, 1);
				global::DistanceField.GenerateVectors(CS$<>8__locals1.shoreMapSize, distances, ref vectors);
			}
			using (TimeWarning.New("Parallel.For", 0))
			{
				if (!(global::TerrainMeta.TopologyMap != null) || !global::TerrainMeta.TopologyMap.isInitialized || !(global::TerrainMeta.HeightMap != null) || !global::TerrainMeta.HeightMap.isInitialized)
				{
					for (int l = 0; l < vectors.Length; l++)
					{
						Vector4 vector = vectors[l];
						vector.w = -1f;
						vectors[l] = vector;
					}
				}
				else
				{
					CS$<>8__locals1.positions = new NativeArray<Vector3>(CS$<>8__locals1.shoreMapSize * CS$<>8__locals1.shoreMapSize, Allocator.TempJob, NativeArrayOptions.ClearMemory);
					CS$<>8__locals1.radii = new NativeArray<float>(CS$<>8__locals1.shoreMapSize * CS$<>8__locals1.shoreMapSize, Allocator.TempJob, NativeArrayOptions.ClearMemory);
					CS$<>8__locals1.topologies = new NativeArray<int>(CS$<>8__locals1.shoreMapSize * CS$<>8__locals1.shoreMapSize, Allocator.TempJob, NativeArrayOptions.ClearMemory);
					Parallel.For(0, CS$<>8__locals1.shoreMapSize, delegate(int z)
					{
						float z3 = ((float)z + 0.5f) * CS$<>8__locals1.upscaleCoords;
						for (int m = 0; m < CS$<>8__locals1.shoreMapSize; m++)
						{
							float x2 = ((float)m + 0.5f) * CS$<>8__locals1.upscaleCoords;
							Vector3 vector2 = new Vector3(CS$<>8__locals1.terrainPosition.x, 0f, CS$<>8__locals1.terrainPosition.z) + new Vector3(x2, 0f, z3);
							float height = global::TerrainMeta.HeightMap.GetHeight(vector2);
							float t = Mathf.InverseLerp(4f, 0f, height);
							float value2 = Mathf.Lerp(16f, 32f, t);
							CS$<>8__locals1.positions[z * CS$<>8__locals1.shoreMapSize + m] = vector2;
							CS$<>8__locals1.radii[z * CS$<>8__locals1.shoreMapSize + m] = value2;
						}
					});
					global::TerrainMeta.TopologyMap.GetTopologiesIndirect(CS$<>8__locals1.positions.AsReadOnly(), CS$<>8__locals1.radii.AsReadOnly(), CS$<>8__locals1.topologies);
					CS$<>8__locals1.captureVec = vectors;
					Parallel.For(0, CS$<>8__locals1.shoreMapSize, delegate(int z)
					{
						for (int m = 0; m < CS$<>8__locals1.shoreMapSize; m++)
						{
							Vector4 vector2 = CS$<>8__locals1.captureVec[z * CS$<>8__locals1.shoreMapSize + m];
							int num2 = CS$<>8__locals1.topologies[z * CS$<>8__locals1.shoreMapSize + m];
							if ((num2 & 384) != 0)
							{
								vector2.w = 1f;
							}
							else if ((num2 & 204800) != 0)
							{
								vector2.w = 2f;
							}
							else if ((num2 & 49152) != 0)
							{
								vector2.w = 3f;
							}
							CS$<>8__locals1.captureVec[z * CS$<>8__locals1.shoreMapSize + m] = vector2;
						}
					});
					CS$<>8__locals1.positions.Dispose(default(JobHandle));
					CS$<>8__locals1.radii.Dispose(default(JobHandle));
					CS$<>8__locals1.topologies.Dispose(default(JobHandle));
				}
			}
		}
	}

	// Token: 0x060062FC RID: 25340 RVA: 0x00230AC0 File Offset: 0x0022ECC0
	public float GetCoarseDistanceToShore(Vector3 pos)
	{
		return this.GetMap(pos).GetCoarseDistanceToShore(pos);
	}

	// Token: 0x060062FD RID: 25341 RVA: 0x00230AE0 File Offset: 0x0022ECE0
	[return: TupleElementNames(new string[]
	{
		"shoreDir",
		"shoreDist"
	})]
	public ValueTuple<Vector3, float> GetCoarseVectorToShore(Vector3 pos)
	{
		return this.GetMap(pos).GetCoarseVectorToShore(pos);
	}

	// Token: 0x060062FE RID: 25342 RVA: 0x00230B00 File Offset: 0x0022ED00
	[return: TupleElementNames(new string[]
	{
		"shoreDir",
		"shoreDist"
	})]
	public ValueTuple<Vector3, float> GetMainlandCoarseVectorToShore(float normX, float normY)
	{
		return this.MainlandShoreData.GetCoarseVectorToShore(new Vector2(normX, normY));
	}

	// Token: 0x060062FF RID: 25343 RVA: 0x00230B14 File Offset: 0x0022ED14
	public Vector4 GetRawShoreVector(Vector3 pos)
	{
		return this.GetMap(pos).GetRawShoreVector(pos);
	}

	// Token: 0x06006300 RID: 25344 RVA: 0x00230B34 File Offset: 0x0022ED34
	public global::TerrainTexturing.ShoreVectorQueryStructure GetShoreVectorQueryStructure()
	{
		return new global::TerrainTexturing.ShoreVectorQueryStructure(this.MainlandShoreData, this.DeepSeaShoreData, global::DeepSeaManager.DeepSeaBounds);
	}

	// Token: 0x06006301 RID: 25345 RVA: 0x00230B4C File Offset: 0x0022ED4C
	public void GetCoarseDistancesToShoreIndirect(NativeArray<Vector3>.ReadOnly positions, NativeArray<int>.ReadOnly indices, NativeArray<float> results)
	{
		TerrainTexturingJobs.GetCoarseDistsToShoreJobIndirect getCoarseDistsToShoreJobIndirect = new TerrainTexturingJobs.GetCoarseDistsToShoreJobIndirect
		{
			Dists = results,
			Positions = positions,
			Indices = indices,
			QueryStructure = this.GetShoreVectorQueryStructure()
		};
		ref getCoarseDistsToShoreJobIndirect.RunByRef<TerrainTexturingJobs.GetCoarseDistsToShoreJobIndirect>();
	}

	// Token: 0x06006302 RID: 25346 RVA: 0x00230B90 File Offset: 0x0022ED90
	public void ApplyBakedDeepSeaVectors(global::BakedShoreVectors bakedShoreVectors, Transform t)
	{
		using (TimeWarning.New("ApplyBakedDeepSeaVectors", 0))
		{
			if (!(bakedShoreVectors.ShoreVectorData == null))
			{
				if (bakedShoreVectors.ShoreVectorData.Distances != null)
				{
					global::ShoreVectorData shoreVectorData = bakedShoreVectors.ShoreVectorData;
					float worldSize = shoreVectorData.WorldSize;
					int shoreMapSize = this.DeepSeaShoreData.ShoreMapSize;
					NativeArray<float> deepSeaShoreDistances = this.DeepSeaShoreData.ShoreDistances;
					NativeArray<float4> deepSeaShoreVectors = this.DeepSeaShoreData.ShoreVectors;
					Vector3 vector;
					Quaternion quaternion;
					t.GetPositionAndRotation(out vector, out quaternion);
					this.islandPositionsXZ.Add(vector.XZ2D());
					float y = quaternion.eulerAngles.y;
					Bounds deepSeaBounds = global::DeepSeaManager.DeepSeaBounds;
					Vector3 min = deepSeaBounds.min;
					Vector3 vector2 = deepSeaBounds.size.Inverse();
					float normX = (vector.x - min.x) * vector2.x;
					float normZ = (vector.z - min.z) * vector2.z;
					float[] srcDistances = shoreVectorData.Distances;
					Vector4[] srcVectors = shoreVectorData.Vectors;
					Quaternion quat = Quaternion.Euler(0f, y, 0f);
					global::TerrainTexturing.BlitBakedData(worldSize, shoreVectorData.ShoreVectorDimension, deepSeaBounds, shoreMapSize, normX, normZ, y, delegate(int si, int di)
					{
						float num = srcDistances[si];
						float num2 = deepSeaShoreDistances[di];
						if (num < num2)
						{
							deepSeaShoreDistances[di] = srcDistances[si];
							Vector4 vector3 = srcVectors[si];
							Vector3 vector4 = new Vector3(vector3.x, 0f, vector3.y);
							vector4 = quat * vector4;
							vector3 = new Vector4(vector4.x, vector4.z, vector3.z, vector3.w);
							deepSeaShoreVectors[di] = vector3;
						}
					});
					short[] srcHeightData = shoreVectorData.HeightData;
					short[] srcHeightData2 = srcHeightData;
					if (srcHeightData2 != null && srcHeightData2.Length != 0)
					{
						float srcPositionY = shoreVectorData.HeightInfo.x;
						float srcSizeY = shoreVectorData.HeightInfo.y;
						global::TerrainTexturing.BlitBakedData(worldSize, shoreVectorData.HeightDimension, deepSeaBounds, global::TerrainMeta.HeightMap.res, normX, normZ, y, delegate(int si, int di)
						{
							float num = BitUtility.Short2Float((int)srcHeightData[si]);
							short num2 = BitUtility.Float2Short(global::TerrainMeta.NormalizeY(srcPositionY + num * srcSizeY));
							short num3 = global::TerrainMeta.HeightMap.deepSeaHeights[di];
							if (num2 > num3)
							{
								global::TerrainMeta.HeightMap.deepSeaHeights[di] = num2;
							}
						});
					}
				}
			}
		}
	}

	// Token: 0x06006303 RID: 25347 RVA: 0x00230D84 File Offset: 0x0022EF84
	private static void BlitBakedData(float worldSize, int dimension, Bounds deepSeaBounds, int dstMapSize, float normX, float normZ, float yaw, Action<int, int> action)
	{
		using (TimeWarning.New("BlitBakedData", 0))
		{
			float scaleMod = worldSize / (float)dimension / (deepSeaBounds.size.XZ2D().Max() / (float)dstMapSize);
			Vector2 destCenterPx = new Vector2(normX * (float)dstMapSize, normZ * (float)dstMapSize);
			Vector2 vector = new Vector2((float)dimension * scaleMod, (float)dimension * scaleMod);
			int left = Mathf.FloorToInt(destCenterPx.x - vector.x * 0.5f);
			int right = Mathf.CeilToInt(destCenterPx.x + vector.x * 0.5f);
			int num = Mathf.FloorToInt(destCenterPx.y - vector.y * 0.5f);
			int num2 = Mathf.CeilToInt(destCenterPx.y + vector.y * 0.5f);
			Debug.Assert(left >= 0 || right >= 0 || num >= 0 || num2 >= 0);
			Debug.Assert(left <= dstMapSize - 1 || right <= dstMapSize - 1 || num <= dstMapSize - 1 || num2 <= dstMapSize - 1);
			left = Mathf.Clamp(left, 0, dstMapSize - 1);
			right = Mathf.Clamp(right, 0, dstMapSize - 1);
			num = Mathf.Clamp(num, 0, dstMapSize - 1);
			num2 = Mathf.Clamp(num2, 0, dstMapSize - 1);
			float f = yaw * 0.017453292f;
			float cosA = Mathf.Cos(f);
			float sinA = Mathf.Sin(f);
			Vector2 srcPivotPx = new Vector2((float)dimension * 0.5f, (float)dimension * 0.5f);
			Parallel.For(num, num2, delegate(int z)
			{
				for (int i = left; i <= right; i++)
				{
					float num3 = (float)i + 0.5f - destCenterPx.x;
					float num4 = (float)z + 0.5f - destCenterPx.y;
					float num5 = (cosA * num3 - sinA * num4) / scaleMod;
					float num6 = (sinA * num3 + cosA * num4) / scaleMod;
					int num7 = (int)(srcPivotPx.x + num5);
					num7 = Mathf.Clamp(num7, 0, dimension - 1);
					int num8 = Mathf.Clamp((int)(srcPivotPx.y + num6), 0, dimension - 1);
					int arg = z * dstMapSize + i;
					int arg2 = num8 * dimension + num7;
					action(arg2, arg);
				}
			});
		}
	}

	// Token: 0x06006304 RID: 25348 RVA: 0x00230FEC File Offset: 0x0022F1EC
	public void ClearDeepSeaData()
	{
		this.islandPositionsXZ.Clear();
		this.DeepSeaShoreData.FillWithDefault();
		this.deepSeaShoreDataDirty = true;
	}

	// Token: 0x06006305 RID: 25349 RVA: 0x0023100C File Offset: 0x0022F20C
	private void InitializeWaterHeight()
	{
	}

	// Token: 0x06006306 RID: 25350 RVA: 0x00231010 File Offset: 0x0022F210
	private void ReleaseWaterHeight()
	{
	}

	// Token: 0x06006307 RID: 25351 RVA: 0x00231014 File Offset: 0x0022F214
	private void UpdateWaterHeight()
	{
	}

	// Token: 0x04005136 RID: 20790
	public bool debugFoliageDisplacement;

	// Token: 0x04005137 RID: 20791
	private bool initialized;

	// Token: 0x04005138 RID: 20792
	private static global::TerrainTexturing instance;

	// Token: 0x04005139 RID: 20793
	private int afCached;

	// Token: 0x0400513A RID: 20794
	private int globalTextureMipmapLimitCached;

	// Token: 0x0400513B RID: 20795
	private int anisotropicFilteringCached;

	// Token: 0x0400513C RID: 20796
	private bool streamingMipmapsActiveCached;

	// Token: 0x0400513D RID: 20797
	private bool billboardsFaceCameraPositionCached;

	// Token: 0x0400513E RID: 20798
	public const int ShoreVectorDownscale = 1;

	// Token: 0x0400513F RID: 20799
	private const int ShoreVectorBlurPasses = 1;

	// Token: 0x04005140 RID: 20800
	private float terrainSize;

	// Token: 0x04005141 RID: 20801
	private float deepSeaSize;

	// Token: 0x04005142 RID: 20802
	private global::TerrainTexturing.ShoreData MainlandShoreData;

	// Token: 0x04005143 RID: 20803
	private global::TerrainTexturing.ShoreData DeepSeaShoreData;

	// Token: 0x04005144 RID: 20804
	private bool deepSeaShoreDataDirty;

	// Token: 0x04005145 RID: 20805
	private List<Vector2> islandPositionsXZ;

	// Token: 0x02000DEF RID: 3567
	public struct ShoreData : IDisposable
	{
		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06006309 RID: 25353 RVA: 0x00231020 File Offset: 0x0022F220
		public int Len
		{
			get
			{
				return this.ShoreMapSize * this.ShoreMapSize;
			}
		}

		// Token: 0x0600630A RID: 25354 RVA: 0x00231030 File Offset: 0x0022F230
		public void FillWithDefault()
		{
			new UtilityJobs.FillJob<float>
			{
				Value = this.DefaultDistance,
				Values = this.ShoreDistances
			}.Run<UtilityJobs.FillJob<float>>();
			new UtilityJobs.FillJob<float4>
			{
				Value = this.DefaultVector,
				Values = this.ShoreVectors
			}.Run<UtilityJobs.FillJob<float4>>();
		}

		// Token: 0x0600630B RID: 25355 RVA: 0x00231090 File Offset: 0x0022F290
		[BurstDiscard]
		public Texture2D CreateTexture(string name)
		{
			Texture2D texture2D = new Texture2D(this.ShoreMapSize, this.ShoreMapSize, TextureFormat.RGBAHalf, false, true);
			texture2D.name = name;
			texture2D.filterMode = FilterMode.Bilinear;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			Color[] array = new Color[this.Len];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new Color(this.ShoreVectors[i].x, this.ShoreVectors[i].y, this.ShoreDistances[i], this.ShoreVectors[i].w);
			}
			texture2D.SetPixels(array);
			texture2D.Apply(false, true);
			return texture2D;
		}

		// Token: 0x0600630C RID: 25356 RVA: 0x00231140 File Offset: 0x0022F340
		public float GetCoarseDistanceToShore(Vector3 pos)
		{
			Vector2 uv;
			uv.x = (pos.x - this.Position.x) * this.OneOverSize.x;
			uv.y = (pos.z - this.Position.z) * this.OneOverSize.z;
			return this.GetCoarseDistanceToShore(uv);
		}

		// Token: 0x0600630D RID: 25357 RVA: 0x002311A0 File Offset: 0x0022F3A0
		[return: TupleElementNames(new string[]
		{
			"shoreDir",
			"shoreDist"
		})]
		public ValueTuple<Vector3, float> GetCoarseVectorToShore(Vector3 pos)
		{
			Vector2 uv;
			uv.x = (pos.x - this.Position.x) * this.OneOverSize.x;
			uv.y = (pos.z - this.Position.z) * this.OneOverSize.z;
			return this.GetCoarseVectorToShore(uv);
		}

		// Token: 0x0600630E RID: 25358 RVA: 0x00231200 File Offset: 0x0022F400
		[return: TupleElementNames(new string[]
		{
			"shoreDir",
			"shoreDist"
		})]
		public ValueTuple<Vector3, float> GetCoarseVectorToShore(Vector2 uv)
		{
			int shoreMapSize = this.ShoreMapSize;
			int num = shoreMapSize - 1;
			float num2 = uv.x * (float)num;
			float num3 = uv.y * (float)num;
			int num4 = (int)num2;
			int num5 = (int)num3;
			float num6 = num2 - (float)num4;
			float num7 = num3 - (float)num5;
			num4 = ((num4 >= 0) ? num4 : 0);
			num5 = ((num5 >= 0) ? num5 : 0);
			num4 = ((num4 <= num) ? num4 : num);
			num5 = ((num5 <= num) ? num5 : num);
			int num8 = (num2 < (float)num) ? 1 : 0;
			int num9 = (num3 < (float)num) ? shoreMapSize : 0;
			int num10 = num5 * shoreMapSize + num4;
			int index = num10 + num8;
			int num11 = num10 + num9;
			int index2 = num11 + num8;
			float3 xyz = this.ShoreVectors[num10].xyz;
			float3 xyz2 = this.ShoreVectors[index].xyz;
			float3 xyz3 = this.ShoreVectors[num11].xyz;
			float3 xyz4 = this.ShoreVectors[index2].xyz;
			Vector3 vector;
			vector.x = (xyz2.x - xyz.x) * num6 + xyz.x;
			vector.y = (xyz2.y - xyz.y) * num6 + xyz.y;
			vector.z = (xyz2.z - xyz.z) * num6 + xyz.z;
			Vector3 vector2;
			vector2.x = (xyz4.x - xyz3.x) * num6 + xyz3.x;
			vector2.y = (xyz4.y - xyz3.y) * num6 + xyz3.y;
			vector2.z = (xyz4.z - xyz3.z) * num6 + xyz3.z;
			float x = (vector2.x - vector.x) * num7 + vector.x;
			float z = (vector2.y - vector.y) * num7 + vector.y;
			float num12 = (vector2.z - vector.z) * num7 + vector.z;
			return new ValueTuple<Vector3, float>(new Vector3(x, 0f, z), num12 * this.ShoreDistanceScale);
		}

		// Token: 0x0600630F RID: 25359 RVA: 0x00231430 File Offset: 0x0022F630
		[return: TupleElementNames(new string[]
		{
			"shoreDir",
			"shoreDist"
		})]
		public ValueTuple<Vector3, float> GetCoarseVectorToShore(float normX, float normY)
		{
			return this.GetCoarseVectorToShore(new Vector2(normX, normY));
		}

		// Token: 0x06006310 RID: 25360 RVA: 0x00231440 File Offset: 0x0022F640
		public Vector4 GetRawShoreVector(Vector3 pos)
		{
			Vector2 uv;
			uv.x = (pos.x - this.Position.x) * this.OneOverSize.x;
			uv.y = (pos.z - this.Position.z) * this.OneOverSize.z;
			return this.GetRawShoreVector(uv);
		}

		// Token: 0x06006311 RID: 25361 RVA: 0x002314A0 File Offset: 0x0022F6A0
		public Vector4 GetRawShoreVector(Vector2 uv)
		{
			int shoreMapSize = this.ShoreMapSize;
			int num = shoreMapSize - 1;
			float num2 = uv.x * (float)num;
			int num3 = (int)(uv.y * (float)num);
			int num4 = (int)num2;
			int num5 = num3;
			num4 = ((num4 >= 0) ? num4 : 0);
			num5 = ((num5 >= 0) ? num5 : 0);
			num4 = ((num4 <= num) ? num4 : num);
			num5 = ((num5 <= num) ? num5 : num);
			return this.ShoreVectors[num5 * shoreMapSize + num4];
		}

		// Token: 0x06006312 RID: 25362 RVA: 0x00231514 File Offset: 0x0022F714
		public readonly float GetCoarseDistanceToShore(Vector2 uv)
		{
			int shoreMapSize = this.ShoreMapSize;
			int num = shoreMapSize - 1;
			float num2 = uv.x * (float)num;
			float num3 = uv.y * (float)num;
			int num4 = (int)num2;
			int num5 = (int)num3;
			float num6 = num2 - (float)num4;
			float num7 = num3 - (float)num5;
			num4 = ((num4 >= 0) ? num4 : 0);
			num5 = ((num5 >= 0) ? num5 : 0);
			num4 = ((num4 <= num) ? num4 : num);
			num5 = ((num5 <= num) ? num5 : num);
			int num8 = (num2 < (float)num) ? 1 : 0;
			int num9 = (num3 < (float)num) ? shoreMapSize : 0;
			int num10 = num5 * shoreMapSize + num4;
			int index = num10 + num8;
			int num11 = num10 + num9;
			int index2 = num11 + num8;
			NativeArray<float> shoreDistances = this.ShoreDistances;
			float num12 = shoreDistances[num10];
			shoreDistances = this.ShoreDistances;
			float num13 = shoreDistances[index];
			shoreDistances = this.ShoreDistances;
			float num14 = shoreDistances[num11];
			shoreDistances = this.ShoreDistances;
			float num15 = shoreDistances[index2];
			float num16 = (num13 - num12) * num6 + num12;
			return (((num15 - num14) * num6 + num14 - num16) * num7 + num16) * this.ShoreDistanceScale;
		}

		// Token: 0x06006313 RID: 25363 RVA: 0x00231620 File Offset: 0x0022F820
		public void Dispose()
		{
			ref this.ShoreDistances.SafeDispose<float>();
			ref this.ShoreVectors.SafeDispose<float4>();
		}

		// Token: 0x04005146 RID: 20806
		public int ShoreMapSize;

		// Token: 0x04005147 RID: 20807
		public float ShoreDistanceScale;

		// Token: 0x04005148 RID: 20808
		public Vector3 Position;

		// Token: 0x04005149 RID: 20809
		public Vector3 Size;

		// Token: 0x0400514A RID: 20810
		public Vector3 OneOverSize;

		// Token: 0x0400514B RID: 20811
		[Unity.Collections.ReadOnly]
		public NativeArray<float> ShoreDistances;

		// Token: 0x0400514C RID: 20812
		[Unity.Collections.ReadOnly]
		public NativeArray<float4> ShoreVectors;

		// Token: 0x0400514D RID: 20813
		public float4 DefaultVector;

		// Token: 0x0400514E RID: 20814
		public float DefaultDistance;
	}

	// Token: 0x02000DF0 RID: 3568
	public struct ShoreVectorQueryStructure
	{
		// Token: 0x06006314 RID: 25364 RVA: 0x00231638 File Offset: 0x0022F838
		internal ShoreVectorQueryStructure(global::TerrainTexturing.ShoreData mainlandData, global::TerrainTexturing.ShoreData deepSeaData, Bounds deepSeaBounds)
		{
			this.mainlandData = mainlandData;
			this.deepSeaData = deepSeaData;
			this.deepSeaBounds = deepSeaBounds;
		}

		// Token: 0x06006315 RID: 25365 RVA: 0x00231650 File Offset: 0x0022F850
		public float GetCoarseDistanceToShore(Vector3 pos)
		{
			return (this.deepSeaBounds.Contains(pos) ? this.deepSeaData : this.mainlandData).GetCoarseDistanceToShore(pos);
		}

		// Token: 0x0400514F RID: 20815
		private global::TerrainTexturing.ShoreData mainlandData;

		// Token: 0x04005150 RID: 20816
		private global::TerrainTexturing.ShoreData deepSeaData;

		// Token: 0x04005151 RID: 20817
		private Bounds deepSeaBounds;
	}
}
