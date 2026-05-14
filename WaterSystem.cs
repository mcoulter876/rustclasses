using System;
using System.Collections.Generic;
using ConVar;
using Rust;
using Rust.Water5;
using TerrainWaterMapJobs;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using WaterSystemJobs;

// Token: 0x02000EC2 RID: 3778
[ExecuteInEditMode]
public class WaterSystem : MonoBehaviour
{
	// Token: 0x170007C6 RID: 1990
	// (get) Token: 0x06006520 RID: 25888 RVA: 0x002484C0 File Offset: 0x002466C0
	// (set) Token: 0x06006521 RID: 25889 RVA: 0x002484C8 File Offset: 0x002466C8
	public static global::WaterSystem Instance { get; private set; }

	// Token: 0x170007C7 RID: 1991
	// (get) Token: 0x06006522 RID: 25890 RVA: 0x002484D0 File Offset: 0x002466D0
	// (set) Token: 0x06006523 RID: 25891 RVA: 0x002484D8 File Offset: 0x002466D8
	public static global::WaterCollision Collision { get; private set; }

	// Token: 0x170007C8 RID: 1992
	// (get) Token: 0x06006524 RID: 25892 RVA: 0x002484E0 File Offset: 0x002466E0
	// (set) Token: 0x06006525 RID: 25893 RVA: 0x002484E8 File Offset: 0x002466E8
	public static global::WaterBody Ocean { get; private set; }

	// Token: 0x170007C9 RID: 1993
	// (get) Token: 0x06006526 RID: 25894 RVA: 0x002484F0 File Offset: 0x002466F0
	public static Material OceanMaterial
	{
		get
		{
			global::WaterSystem instance = global::WaterSystem.Instance;
			if (instance == null)
			{
				return null;
			}
			return instance.oceanMaterial;
		}
	}

	// Token: 0x170007CA RID: 1994
	// (get) Token: 0x06006527 RID: 25895 RVA: 0x00248504 File Offset: 0x00246704
	public static ListHashSet<global::WaterCamera> WaterCameras { get; } = new ListHashSet<global::WaterCamera>();

	// Token: 0x170007CB RID: 1995
	// (get) Token: 0x06006528 RID: 25896 RVA: 0x0024850C File Offset: 0x0024670C
	public static HashSet<global::WaterBody> WaterBodies { get; } = new HashSet<global::WaterBody>();

	// Token: 0x170007CC RID: 1996
	// (get) Token: 0x06006529 RID: 25897 RVA: 0x00248514 File Offset: 0x00246714
	public static HashSet<global::WaterDepthMask> DepthMasks { get; } = new HashSet<global::WaterDepthMask>();

	// Token: 0x170007CD RID: 1997
	// (get) Token: 0x0600652A RID: 25898 RVA: 0x0024851C File Offset: 0x0024671C
	// (set) Token: 0x0600652B RID: 25899 RVA: 0x00248524 File Offset: 0x00246724
	public static float WaveTime { get; private set; }

	// Token: 0x170007CE RID: 1998
	// (get) Token: 0x0600652C RID: 25900 RVA: 0x0024852C File Offset: 0x0024672C
	public static ComputeShader OceanVFaceShader
	{
		get
		{
			global::WaterSystem instance = global::WaterSystem.Instance;
			if (instance == null)
			{
				return null;
			}
			return instance.oceanVFaceShader;
		}
	}

	// Token: 0x170007CF RID: 1999
	// (get) Token: 0x0600652D RID: 25901 RVA: 0x00248540 File Offset: 0x00246740
	public static bool SuspendProcessing
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007D0 RID: 2000
	// (get) Token: 0x0600652E RID: 25902 RVA: 0x00248544 File Offset: 0x00246744
	// (set) Token: 0x0600652F RID: 25903 RVA: 0x0024854C File Offset: 0x0024674C
	public static float OceanLevel
	{
		get
		{
			return global::WaterSystem.oceanLevel;
		}
		set
		{
			value = Mathf.Max(value, 0f);
			if (!Mathf.Approximately(global::WaterSystem.oceanLevel, value))
			{
				global::WaterSystem.oceanLevel = value;
				global::WaterSystem.UpdateOceanLevel();
			}
		}
	}

	// Token: 0x06006530 RID: 25904 RVA: 0x00248578 File Offset: 0x00246778
	public Rust.Water5.OceanSimulation GetOceanSimulation(Vector3 worldPosition)
	{
		return this.oceanSimulationWrapper.GetOceanSimulation(worldPosition);
	}

	// Token: 0x06006531 RID: 25905 RVA: 0x00248588 File Offset: 0x00246788
	public Rust.Water5.OceanSimulation GetOceanSimulation(bool isDeep)
	{
		return this.oceanSimulationWrapper.GetOceanSimulation(isDeep);
	}

	// Token: 0x170007D1 RID: 2001
	// (get) Token: 0x06006532 RID: 25906 RVA: 0x00248598 File Offset: 0x00246798
	// (set) Token: 0x06006533 RID: 25907 RVA: 0x002485A0 File Offset: 0x002467A0
	public bool IsInitialized { get; private set; }

	// Token: 0x170007D2 RID: 2002
	// (get) Token: 0x06006534 RID: 25908 RVA: 0x002485AC File Offset: 0x002467AC
	public int Layer
	{
		get
		{
			return base.gameObject.layer;
		}
	}

	// Token: 0x170007D3 RID: 2003
	// (get) Token: 0x06006535 RID: 25909 RVA: 0x002485BC File Offset: 0x002467BC
	public int Reflections
	{
		get
		{
			return ConVar.Water.reflections;
		}
	}

	// Token: 0x170007D4 RID: 2004
	// (get) Token: 0x06006536 RID: 25910 RVA: 0x002485C4 File Offset: 0x002467C4
	public float WindDirection
	{
		get
		{
			return this.oceanSettings.windDirection;
		}
	}

	// Token: 0x170007D5 RID: 2005
	// (get) Token: 0x06006537 RID: 25911 RVA: 0x002485D4 File Offset: 0x002467D4
	public float[] OctaveScales
	{
		get
		{
			return this.oceanSettings.octaveScales;
		}
	}

	// Token: 0x06006538 RID: 25912 RVA: 0x002485E4 File Offset: 0x002467E4
	private void CheckInstance()
	{
		global::WaterSystem.Instance = ((global::WaterSystem.Instance != null) ? global::WaterSystem.Instance : this);
		global::WaterSystem.Collision = ((global::WaterSystem.Collision != null) ? global::WaterSystem.Collision : base.GetComponent<global::WaterCollision>());
	}

	// Token: 0x06006539 RID: 25913 RVA: 0x00248620 File Offset: 0x00246820
	private void Awake()
	{
		this.CheckInstance();
	}

	// Token: 0x0600653A RID: 25914 RVA: 0x00248628 File Offset: 0x00246828
	private void OnEnable()
	{
		this.CheckInstance();
		this.oceanSimulationWrapper = global::WaterSystem.OceanSimulationWrapper.Init(this.oceanSettings, this.oceanSettings);
		this.IsInitialized = true;
	}

	// Token: 0x0600653B RID: 25915 RVA: 0x00248650 File Offset: 0x00246850
	private void OnDisable()
	{
		if (UnityEngine.Application.isPlaying && Rust.Application.isQuitting)
		{
			return;
		}
		this.oceanSimulationWrapper.Dispose();
		this.oceanSimulationWrapper = default(global::WaterSystem.OceanSimulationWrapper);
		this.IsInitialized = false;
		global::WaterSystem.Instance = null;
	}

	// Token: 0x0600653C RID: 25916 RVA: 0x00248688 File Offset: 0x00246888
	private void Update()
	{
		if (global::WaterSystem.SuspendProcessing)
		{
			return;
		}
		using (TimeWarning.New("UpdateWaves", 0))
		{
			this.UpdateOceanSimulation();
		}
	}

	// Token: 0x0600653D RID: 25917 RVA: 0x002486CC File Offset: 0x002468CC
	public static bool Trace(Ray ray, out Vector3 position, float maxDist = 100f)
	{
		if (global::WaterSystem.Instance == null)
		{
			position = Vector3.zero;
			return false;
		}
		return global::WaterSystem.Instance.GetOceanSimulation(ray.origin).Trace(ray, maxDist, out position) && global::TerrainMeta.TopologyMap.GetTopology(position, 384);
	}

	// Token: 0x0600653E RID: 25918 RVA: 0x00248728 File Offset: 0x00246928
	public static bool Trace(Ray ray, out Vector3 position, out Vector3 normal, float maxDist = 100f)
	{
		if (global::WaterSystem.Instance == null)
		{
			position = Vector3.zero;
			normal = Vector3.zero;
			return false;
		}
		normal = Vector3.up;
		return global::WaterSystem.Instance.GetOceanSimulation(ray.origin).Trace(ray, maxDist, out position) && global::TerrainMeta.TopologyMap.GetTopology(position, 384);
	}

	// Token: 0x0600653F RID: 25919 RVA: 0x0024879C File Offset: 0x0024699C
	public static JobHandle ScheduleTraceBatchDefer(NativeList<Ray> rays, NativeArray<float> maxDists, NativeArray<bool> hitResults, NativeArray<Vector3> hitPositions, NativeArray<Vector3> hitNormals, NativeList<int> deepIndices, NativeList<int> mainIndices, JobHandle inputDeps)
	{
		if (global::WaterSystem.Instance == null)
		{
			inputDeps = new FillFalseJobDefer
			{
				rays = rays,
				HitResults = hitResults
			}.Schedule(rays, 256, inputDeps);
			return inputDeps;
		}
		NativeArray<Ray> rays2 = rays.AsDeferredJobArray();
		inputDeps = global::WaterSystem.Instance.oceanSimulationWrapper.mainlandSimulation.TraceBatch(mainIndices, rays2, maxDists, hitResults, hitPositions, inputDeps);
		inputDeps = global::WaterSystem.Instance.oceanSimulationWrapper.deepSeaSimulation.TraceBatch(deepIndices, rays2, maxDists, hitResults, hitPositions, inputDeps);
		inputDeps = new AdjustByTopologyJob
		{
			rays = rays,
			hitResults = hitResults,
			hitNormals = hitNormals,
			hitPositions = hitPositions.AsReadOnly(),
			TopologyData = global::TerrainMeta.TopologyMap.src,
			TopologyRes = global::TerrainMeta.TopologyMap.res,
			DataOrigin = new Vector2(global::TerrainMeta.Position.x, global::TerrainMeta.Position.z),
			DataScale = new Vector2(global::TerrainMeta.OneOverSize.x, global::TerrainMeta.OneOverSize.z)
		}.Schedule(rays, 256, inputDeps);
		return inputDeps;
	}

	// Token: 0x06006540 RID: 25920 RVA: 0x002488C8 File Offset: 0x00246AC8
	private static void GetHeightArray_Native(in NativeArray<Vector2> pos, in NativeArray<Vector2> posUV, ref NativeArray<float> shore, ref NativeArray<float> terrainHeight, ref NativeArray<float> waterHeight, in bool isDeepSea)
	{
		global::TerrainTexturing.ShoreData map = global::TerrainTexturing.Instance.GetMap(isDeepSea);
		global::TerrainHeightMap.HeightMapQueryStructure queryStructure = global::TerrainMeta.HeightMap.GetQueryStructure();
		bool flag = global::TerrainTexturing.Instance != null;
		bool flag2 = global::WaterSystem.Instance != null && global::TerrainMeta.WaterMap && global::TerrainMeta.TopologyMap;
		bool flag3 = global::TerrainTexturing.Instance != null;
		Rust.Water5.OceanSimulation oceanSimulation = global::WaterSystem.Instance.GetOceanSimulation(isDeepSea);
		TerrainWaterMapJobs.GetHeightByUVJob getHeightByUVJob = global::TerrainMeta.WaterMap.FetchUVsHeightsJob(posUV, waterHeight);
		global::TerrainTopologyMap.TopologyQueryStructure queryStructure2 = global::TerrainMeta.TopologyMap.GetQueryStructure();
		bool flag4 = global::WaterSystem.Instance != null;
		float num = global::WaterSystem.OceanLevel;
		float num2 = oceanSimulation.MaxLevel();
		global::TerrainWaterMap.WaterMapQueryStructure queryStructure3 = global::TerrainMeta.WaterMap.GetQueryStructure();
		global::WaterSystemBurst.GetHeightArray_Burst(pos, posUV, ref shore, ref terrainHeight, ref waterHeight, map, queryStructure, ref getHeightByUVJob, isDeepSea, global::DeepSeaManager.SeaFloorDepth, flag, flag3, flag2, queryStructure2, num, num2, flag4, queryStructure3);
		ref getHeightByUVJob.RunByRef<TerrainWaterMapJobs.GetHeightByUVJob>();
		oceanSimulation.GetHeightBatch(pos, waterHeight, shore, terrainHeight);
		float num3 = global::WaterSystem.OceanLevel;
		global::WaterSystemBurst.ComputeOceanSimHeight_Burst(pos, posUV, ref shore, ref waterHeight, isDeepSea, flag2, queryStructure2, num3, num2, flag4, queryStructure3);
	}

	// Token: 0x06006541 RID: 25921 RVA: 0x002489F4 File Offset: 0x00246BF4
	public static void GetHeightArray_Managed(Vector2[] pos, Vector2[] posUV, float[] shore, float[] terrainHeight, float[] waterHeight, bool isDeepSea)
	{
		if (global::TerrainTexturing.Instance != null)
		{
			global::TerrainTexturing.ShoreData map = global::TerrainTexturing.Instance.GetMap(isDeepSea);
			for (int i = 0; i < posUV.Length; i++)
			{
				shore[i] = map.GetCoarseDistanceToShore(posUV[i]);
			}
		}
		else
		{
			Array.Fill<float>(shore, 0f, 0, posUV.Length);
		}
		if (global::TerrainMeta.HeightMap != null)
		{
			if (isDeepSea)
			{
				Array.Fill<float>(terrainHeight, global::DeepSeaManager.SeaFloorDepth);
			}
			else
			{
				for (int j = 0; j < posUV.Length; j++)
				{
					terrainHeight[j] = global::TerrainMeta.HeightMap.GetHeightFast(posUV[j]);
				}
			}
		}
		else
		{
			Array.Fill<float>(terrainHeight, 0f, 0, posUV.Length);
		}
		if (global::WaterSystem.Instance != null && global::TerrainMeta.WaterMap && global::TerrainMeta.TopologyMap)
		{
			bool flag = false;
			Rust.Water5.OceanSimulation oceanSimulation = global::WaterSystem.Instance.GetOceanSimulation(isDeepSea);
			for (int k = 0; k < posUV.Length; k++)
			{
				Vector2 vector = posUV[k];
				float num = global::TerrainMeta.WaterMap.GetHeightFast(vector, isDeepSea);
				if (num < global::WaterSystem.OceanLevel + oceanSimulation.MaxLevel() && (isDeepSea || global::TerrainMeta.TopologyMap.GetTopology(vector.x, vector.y, 384)))
				{
					if (!flag)
					{
						oceanSimulation.GetHeightBatch(pos, waterHeight, shore, terrainHeight);
						flag = true;
					}
					float b = waterHeight[k] + global::WaterSystem.OceanLevel;
					num = Mathf.Max(num, b);
				}
				waterHeight[k] = num;
			}
			return;
		}
		if (global::WaterSystem.Instance != null)
		{
			global::WaterSystem.Instance.GetOceanSimulation(isDeepSea).GetHeightBatch(pos, waterHeight, shore, terrainHeight);
			for (int l = 0; l < pos.Length; l++)
			{
				waterHeight[l] += global::WaterSystem.OceanLevel;
			}
			return;
		}
		Array.Fill<float>(waterHeight, global::WaterSystem.OceanLevel, 0, pos.Length);
		Array.Fill<float>(shore, 0f, 0, posUV.Length);
	}

	// Token: 0x06006542 RID: 25922 RVA: 0x00248BDC File Offset: 0x00246DDC
	public static void GetHeightArray(Vector2[] pos, Vector2[] posUV, float[] shore, float[] terrainHeight, float[] waterHeight, bool isDeepSea)
	{
		global::WaterSystem.GetHeightArray_Managed(pos, posUV, shore, terrainHeight, waterHeight, isDeepSea);
	}

	// Token: 0x06006543 RID: 25923 RVA: 0x00248BEC File Offset: 0x00246DEC
	public static void GetHeightArray(in NativeArray<Vector2> pos, in NativeArray<Vector2> posUV, ref NativeArray<float> shore, ref NativeArray<float> terrainHeight, ref NativeArray<float> waterHeight, bool isDeepSea)
	{
		global::WaterSystem.GetHeightArray_Native(pos, posUV, ref shore, ref terrainHeight, ref waterHeight, isDeepSea);
	}

	// Token: 0x06006544 RID: 25924 RVA: 0x00248BFC File Offset: 0x00246DFC
	public static void RegisterBody(global::WaterBody body)
	{
		if (body.Type == global::WaterBodyType.Ocean)
		{
			if (global::WaterSystem.Ocean == null)
			{
				global::WaterSystem.Ocean = body;
				body.Transform.position = body.Transform.position.WithY(global::WaterSystem.OceanLevel);
			}
			else if (global::WaterSystem.Ocean != body)
			{
				Debug.LogWarning("[Water] Ocean body is already registered. Ignoring call because only one is allowed.");
				return;
			}
		}
		global::WaterSystem.WaterBodies.Add(body);
	}

	// Token: 0x06006545 RID: 25925 RVA: 0x00248C6C File Offset: 0x00246E6C
	public static void UnregisterBody(global::WaterBody body)
	{
		if (body == global::WaterSystem.Ocean)
		{
			global::WaterSystem.Ocean = null;
		}
		global::WaterSystem.WaterBodies.Remove(body);
	}

	// Token: 0x06006546 RID: 25926 RVA: 0x00248C90 File Offset: 0x00246E90
	private static void UpdateOceanLevel()
	{
		if (global::WaterSystem.Ocean != null)
		{
			global::WaterSystem.Ocean.Transform.position = global::WaterSystem.Ocean.Transform.position.WithY(global::WaterSystem.OceanLevel);
		}
		foreach (global::WaterBody waterBody in global::WaterSystem.WaterBodies)
		{
			waterBody.OnOceanLevelChanged(global::WaterSystem.OceanLevel);
		}
	}

	// Token: 0x06006547 RID: 25927 RVA: 0x00248D1C File Offset: 0x00246F1C
	private void UpdateOceanSimulation()
	{
		if (ConVar.Water.scaled_time)
		{
			global::WaterSystem.WaveTime += UnityEngine.Time.deltaTime;
		}
		else
		{
			global::WaterSystem.WaveTime = UnityEngine.Time.realtimeSinceStartup;
		}
		if (ConVar.Weather.ocean_time >= 0f)
		{
			global::WaterSystem.WaveTime = ConVar.Weather.ocean_time;
		}
		float beaufort = SingletonComponent<global::Climate>.Instance ? SingletonComponent<global::Climate>.Instance.WeatherState.OceanScale : 4f;
		Rust.Water5.OceanSimulation mainlandSimulation = this.oceanSimulationWrapper.mainlandSimulation;
		if (mainlandSimulation != null)
		{
			mainlandSimulation.Update(global::WaterSystem.WaveTime, UnityEngine.Time.deltaTime, beaufort);
		}
		float beaufort2 = SingletonComponent<global::Climate>.Instance ? SingletonComponent<global::Climate>.Instance.DeepSeaWeatherState.OceanScale : 4f;
		Rust.Water5.OceanSimulation deepSeaSimulation = this.oceanSimulationWrapper.deepSeaSimulation;
		if (deepSeaSimulation == null)
		{
			return;
		}
		deepSeaSimulation.Update(global::WaterSystem.WaveTime, UnityEngine.Time.deltaTime, beaufort2);
	}

	// Token: 0x06006548 RID: 25928 RVA: 0x00248DEC File Offset: 0x00246FEC
	public void Refresh()
	{
		this.oceanSimulationWrapper.Dispose();
		this.oceanSimulationWrapper = global::WaterSystem.OceanSimulationWrapper.Init(this.oceanSettings, this.oceanSettings);
	}

	// Token: 0x06006549 RID: 25929 RVA: 0x00248E10 File Offset: 0x00247010
	private void EditorInitialize()
	{
	}

	// Token: 0x0600654A RID: 25930 RVA: 0x00248E14 File Offset: 0x00247014
	private void EditorShutdown()
	{
	}

	// Token: 0x04005475 RID: 21621
	private static float oceanLevel = 0f;

	// Token: 0x0400547D RID: 21629
	[Header("Ocean Settings")]
	public global::OceanSettings oceanSettings;

	// Token: 0x0400547E RID: 21630
	private global::WaterSystem.OceanSimulationWrapper oceanSimulationWrapper;

	// Token: 0x0400547F RID: 21631
	public global::WaterQuality Quality = global::WaterQuality.High;

	// Token: 0x04005480 RID: 21632
	public Material oceanMaterial;

	// Token: 0x04005481 RID: 21633
	public global::WaterSystem.RenderingSettings Rendering = new global::WaterSystem.RenderingSettings();

	// Token: 0x04005482 RID: 21634
	public ComputeShader oceanVFaceShader;

	// Token: 0x04005483 RID: 21635
	public global::OceanVariantMaterial TropicalMaterial;

	// Token: 0x04005484 RID: 21636
	public int patchSize = 100;

	// Token: 0x04005485 RID: 21637
	public int patchCount = 4;

	// Token: 0x04005486 RID: 21638
	public float patchScale = 1f;

	// Token: 0x04005487 RID: 21639
	public bool forceDeepSea;

	// Token: 0x02000EC3 RID: 3779
	[Serializable]
	public class RenderingSettings
	{
		// Token: 0x04005489 RID: 21641
		public Vector4[] TessellationQuality;

		// Token: 0x0400548A RID: 21642
		public global::WaterSystem.RenderingSettings.SkyProbe SkyReflections;

		// Token: 0x0400548B RID: 21643
		public global::WaterSystem.RenderingSettings.SSR ScreenSpaceReflections;

		// Token: 0x02000EC4 RID: 3780
		[Serializable]
		public class SkyProbe
		{
			// Token: 0x0400548C RID: 21644
			public float ProbeUpdateInterval = 1f;

			// Token: 0x0400548D RID: 21645
			public bool TimeSlicing = true;
		}

		// Token: 0x02000EC5 RID: 3781
		[Serializable]
		public class SSR
		{
			// Token: 0x0400548E RID: 21646
			public float FresnelCutoff = 0.02f;

			// Token: 0x0400548F RID: 21647
			public float ThicknessMin = 1f;

			// Token: 0x04005490 RID: 21648
			public float ThicknessMax = 20f;

			// Token: 0x04005491 RID: 21649
			public float ThicknessStartDist = 40f;

			// Token: 0x04005492 RID: 21650
			public float ThicknessEndDist = 100f;
		}
	}

	// Token: 0x02000EC6 RID: 3782
	private struct OceanSimulationWrapper : IDisposable
	{
		// Token: 0x06006550 RID: 25936 RVA: 0x00248EDC File Offset: 0x002470DC
		internal static global::WaterSystem.OceanSimulationWrapper Init(global::OceanSettings mainland, global::OceanSettings deepsea)
		{
			return new global::WaterSystem.OceanSimulationWrapper
			{
				mainlandSimulation = new Rust.Water5.OceanSimulation(mainland),
				deepSeaSimulation = new Rust.Water5.OceanSimulation(deepsea)
			};
		}

		// Token: 0x06006551 RID: 25937 RVA: 0x00248F0C File Offset: 0x0024710C
		public Rust.Water5.OceanSimulation GetOceanSimulation(Vector3 worldPosition)
		{
			if (!global::DeepSeaManager.IsInsideDeepSea(worldPosition))
			{
				return this.mainlandSimulation;
			}
			return this.deepSeaSimulation;
		}

		// Token: 0x06006552 RID: 25938 RVA: 0x00248F24 File Offset: 0x00247124
		public Rust.Water5.OceanSimulation GetOceanSimulation(bool isDeepSea)
		{
			if (!isDeepSea)
			{
				return this.mainlandSimulation;
			}
			return this.deepSeaSimulation;
		}

		// Token: 0x06006553 RID: 25939 RVA: 0x00248F38 File Offset: 0x00247138
		public void Dispose()
		{
			Rust.Water5.OceanSimulation oceanSimulation = this.mainlandSimulation;
			if (oceanSimulation != null)
			{
				oceanSimulation.Dispose();
			}
			Rust.Water5.OceanSimulation oceanSimulation2 = this.deepSeaSimulation;
			if (oceanSimulation2 == null)
			{
				return;
			}
			oceanSimulation2.Dispose();
		}

		// Token: 0x04005493 RID: 21651
		internal Rust.Water5.OceanSimulation mainlandSimulation;

		// Token: 0x04005494 RID: 21652
		internal Rust.Water5.OceanSimulation deepSeaSimulation;
	}
}
