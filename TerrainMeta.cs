using System;
using System.Collections.Generic;
using Facepunch;
using Oxide.Core;
using Unity.Burst;
using UnityEngine;

// Token: 0x02000DE4 RID: 3556
[ExecuteInEditMode]
public class TerrainMeta : SingletonComponent<global::TerrainMeta>
{
	// Token: 0x1700078E RID: 1934
	// (get) Token: 0x0600627C RID: 25212 RVA: 0x0022E1B0 File Offset: 0x0022C3B0
	// (set) Token: 0x0600627D RID: 25213 RVA: 0x0022E1B8 File Offset: 0x0022C3B8
	public static global::TerrainConfig Config { get; private set; }

	// Token: 0x1700078F RID: 1935
	// (get) Token: 0x0600627E RID: 25214 RVA: 0x0022E1C0 File Offset: 0x0022C3C0
	// (set) Token: 0x0600627F RID: 25215 RVA: 0x0022E1C8 File Offset: 0x0022C3C8
	public static Terrain Terrain { get; private set; }

	// Token: 0x17000790 RID: 1936
	// (get) Token: 0x06006280 RID: 25216 RVA: 0x0022E1D0 File Offset: 0x0022C3D0
	// (set) Token: 0x06006281 RID: 25217 RVA: 0x0022E1D8 File Offset: 0x0022C3D8
	public static Transform Transform { get; private set; }

	// Token: 0x17000791 RID: 1937
	// (get) Token: 0x06006282 RID: 25218 RVA: 0x0022E1E0 File Offset: 0x0022C3E0
	// (set) Token: 0x06006283 RID: 25219 RVA: 0x0022E1E8 File Offset: 0x0022C3E8
	public static Vector3 Position { get; private set; }

	// Token: 0x17000792 RID: 1938
	// (get) Token: 0x06006284 RID: 25220 RVA: 0x0022E1F0 File Offset: 0x0022C3F0
	// (set) Token: 0x06006285 RID: 25221 RVA: 0x0022E1F8 File Offset: 0x0022C3F8
	public static Vector3 Size { get; private set; }

	// Token: 0x17000793 RID: 1939
	// (get) Token: 0x06006286 RID: 25222 RVA: 0x0022E200 File Offset: 0x0022C400
	public static Vector3 Center
	{
		get
		{
			return global::TerrainMeta.Position + global::TerrainMeta.Size * 0.5f;
		}
	}

	// Token: 0x17000794 RID: 1940
	// (get) Token: 0x06006287 RID: 25223 RVA: 0x0022E21C File Offset: 0x0022C41C
	public static Vector3 Max
	{
		get
		{
			return global::TerrainMeta.Position + global::TerrainMeta.Size;
		}
	}

	// Token: 0x17000795 RID: 1941
	// (get) Token: 0x06006288 RID: 25224 RVA: 0x0022E230 File Offset: 0x0022C430
	// (set) Token: 0x06006289 RID: 25225 RVA: 0x0022E238 File Offset: 0x0022C438
	public static Vector3 OneOverSize { get; private set; }

	// Token: 0x17000796 RID: 1942
	// (get) Token: 0x0600628A RID: 25226 RVA: 0x0022E240 File Offset: 0x0022C440
	// (set) Token: 0x0600628B RID: 25227 RVA: 0x0022E248 File Offset: 0x0022C448
	public static Vector3 HighestPoint { get; set; }

	// Token: 0x17000797 RID: 1943
	// (get) Token: 0x0600628C RID: 25228 RVA: 0x0022E250 File Offset: 0x0022C450
	// (set) Token: 0x0600628D RID: 25229 RVA: 0x0022E258 File Offset: 0x0022C458
	public static Vector3 LowestPoint { get; set; }

	// Token: 0x17000798 RID: 1944
	// (get) Token: 0x0600628E RID: 25230 RVA: 0x0022E260 File Offset: 0x0022C460
	// (set) Token: 0x0600628F RID: 25231 RVA: 0x0022E268 File Offset: 0x0022C468
	public static float LootAxisAngle { get; private set; }

	// Token: 0x17000799 RID: 1945
	// (get) Token: 0x06006290 RID: 25232 RVA: 0x0022E270 File Offset: 0x0022C470
	// (set) Token: 0x06006291 RID: 25233 RVA: 0x0022E278 File Offset: 0x0022C478
	public static float BiomeAxisAngle { get; private set; }

	// Token: 0x1700079A RID: 1946
	// (get) Token: 0x06006292 RID: 25234 RVA: 0x0022E280 File Offset: 0x0022C480
	// (set) Token: 0x06006293 RID: 25235 RVA: 0x0022E288 File Offset: 0x0022C488
	public static TerrainData Data { get; private set; }

	// Token: 0x1700079B RID: 1947
	// (get) Token: 0x06006294 RID: 25236 RVA: 0x0022E290 File Offset: 0x0022C490
	// (set) Token: 0x06006295 RID: 25237 RVA: 0x0022E298 File Offset: 0x0022C498
	public static TerrainCollider Collider { get; private set; }

	// Token: 0x1700079C RID: 1948
	// (get) Token: 0x06006296 RID: 25238 RVA: 0x0022E2A0 File Offset: 0x0022C4A0
	// (set) Token: 0x06006297 RID: 25239 RVA: 0x0022E2A8 File Offset: 0x0022C4A8
	public static global::TerrainCollision Collision { get; private set; }

	// Token: 0x1700079D RID: 1949
	// (get) Token: 0x06006298 RID: 25240 RVA: 0x0022E2B0 File Offset: 0x0022C4B0
	// (set) Token: 0x06006299 RID: 25241 RVA: 0x0022E2B8 File Offset: 0x0022C4B8
	public static global::TerrainPhysics Physics { get; private set; }

	// Token: 0x1700079E RID: 1950
	// (get) Token: 0x0600629A RID: 25242 RVA: 0x0022E2C0 File Offset: 0x0022C4C0
	// (set) Token: 0x0600629B RID: 25243 RVA: 0x0022E2C8 File Offset: 0x0022C4C8
	public static global::TerrainColors Colors { get; private set; }

	// Token: 0x1700079F RID: 1951
	// (get) Token: 0x0600629C RID: 25244 RVA: 0x0022E2D0 File Offset: 0x0022C4D0
	// (set) Token: 0x0600629D RID: 25245 RVA: 0x0022E2D8 File Offset: 0x0022C4D8
	public static global::TerrainQuality Quality { get; private set; }

	// Token: 0x170007A0 RID: 1952
	// (get) Token: 0x0600629E RID: 25246 RVA: 0x0022E2E0 File Offset: 0x0022C4E0
	// (set) Token: 0x0600629F RID: 25247 RVA: 0x0022E2E8 File Offset: 0x0022C4E8
	public static global::TerrainPath Path { get; private set; }

	// Token: 0x170007A1 RID: 1953
	// (get) Token: 0x060062A0 RID: 25248 RVA: 0x0022E2F0 File Offset: 0x0022C4F0
	// (set) Token: 0x060062A1 RID: 25249 RVA: 0x0022E2F8 File Offset: 0x0022C4F8
	public static global::TerrainBiomeMap BiomeMap { get; private set; }

	// Token: 0x170007A2 RID: 1954
	// (get) Token: 0x060062A2 RID: 25250 RVA: 0x0022E300 File Offset: 0x0022C500
	// (set) Token: 0x060062A3 RID: 25251 RVA: 0x0022E308 File Offset: 0x0022C508
	public static global::TerrainAlphaMap AlphaMap { get; private set; }

	// Token: 0x170007A3 RID: 1955
	// (get) Token: 0x060062A4 RID: 25252 RVA: 0x0022E310 File Offset: 0x0022C510
	// (set) Token: 0x060062A5 RID: 25253 RVA: 0x0022E318 File Offset: 0x0022C518
	public static global::TerrainBlendMap BlendMap { get; private set; }

	// Token: 0x170007A4 RID: 1956
	// (get) Token: 0x060062A6 RID: 25254 RVA: 0x0022E320 File Offset: 0x0022C520
	// (set) Token: 0x060062A7 RID: 25255 RVA: 0x0022E328 File Offset: 0x0022C528
	public static global::TerrainHeightMap HeightMap { get; private set; }

	// Token: 0x170007A5 RID: 1957
	// (get) Token: 0x060062A8 RID: 25256 RVA: 0x0022E330 File Offset: 0x0022C530
	// (set) Token: 0x060062A9 RID: 25257 RVA: 0x0022E338 File Offset: 0x0022C538
	public static global::TerrainSplatMap SplatMap { get; private set; }

	// Token: 0x170007A6 RID: 1958
	// (get) Token: 0x060062AA RID: 25258 RVA: 0x0022E340 File Offset: 0x0022C540
	// (set) Token: 0x060062AB RID: 25259 RVA: 0x0022E348 File Offset: 0x0022C548
	public static global::TerrainTopologyMap TopologyMap { get; private set; }

	// Token: 0x170007A7 RID: 1959
	// (get) Token: 0x060062AC RID: 25260 RVA: 0x0022E350 File Offset: 0x0022C550
	// (set) Token: 0x060062AD RID: 25261 RVA: 0x0022E358 File Offset: 0x0022C558
	public static global::TerrainWaterMap WaterMap { get; private set; }

	// Token: 0x170007A8 RID: 1960
	// (get) Token: 0x060062AE RID: 25262 RVA: 0x0022E360 File Offset: 0x0022C560
	// (set) Token: 0x060062AF RID: 25263 RVA: 0x0022E368 File Offset: 0x0022C568
	public static global::TerrainWaterFlowMap WaterFlowMap { get; private set; }

	// Token: 0x170007A9 RID: 1961
	// (get) Token: 0x060062B0 RID: 25264 RVA: 0x0022E370 File Offset: 0x0022C570
	// (set) Token: 0x060062B1 RID: 25265 RVA: 0x0022E378 File Offset: 0x0022C578
	public static global::TerrainDistanceMap DistanceMap { get; private set; }

	// Token: 0x170007AA RID: 1962
	// (get) Token: 0x060062B2 RID: 25266 RVA: 0x0022E380 File Offset: 0x0022C580
	// (set) Token: 0x060062B3 RID: 25267 RVA: 0x0022E388 File Offset: 0x0022C588
	public static global::TerrainPlacementMap PlacementMap { get; private set; }

	// Token: 0x170007AB RID: 1963
	// (get) Token: 0x060062B4 RID: 25268 RVA: 0x0022E390 File Offset: 0x0022C590
	// (set) Token: 0x060062B5 RID: 25269 RVA: 0x0022E398 File Offset: 0x0022C598
	public static global::TerrainTexturing Texturing { get; private set; }

	// Token: 0x170007AC RID: 1964
	// (get) Token: 0x060062B6 RID: 25270 RVA: 0x0022E3A0 File Offset: 0x0022C5A0
	public static Vector3 MarginSize
	{
		get
		{
			return global::TerrainMeta.Size * 3f;
		}
	}

	// Token: 0x060062B7 RID: 25271 RVA: 0x0022E3B4 File Offset: 0x0022C5B4
	public static bool OutOfBounds(Vector3 worldPos)
	{
		return worldPos.x < global::TerrainMeta.Position.x || worldPos.z < global::TerrainMeta.Position.z || worldPos.x > global::TerrainMeta.Position.x + global::TerrainMeta.Size.x || worldPos.z > global::TerrainMeta.Position.z + global::TerrainMeta.Size.z;
	}

	// Token: 0x060062B8 RID: 25272 RVA: 0x0022E428 File Offset: 0x0022C628
	public unsafe static bool OutOfBoundsBurst(Vector3 worldPos)
	{
		global::TerrainMeta.BurstData burstData = *global::TerrainMeta.sharedBurstData.Data;
		Vector3 position = burstData.Position;
		Vector3 size = burstData.Size;
		return worldPos.x < position.x || worldPos.z < position.z || worldPos.x > position.x + size.x || worldPos.z > position.z + size.z;
	}

	// Token: 0x060062B9 RID: 25273 RVA: 0x0022E4A0 File Offset: 0x0022C6A0
	public static bool OutOfMargin(Vector3 worldPos)
	{
		return worldPos.x < global::TerrainMeta.Position.x - global::TerrainMeta.Size.x || worldPos.z < global::TerrainMeta.Position.z - global::TerrainMeta.Size.z || worldPos.x > global::TerrainMeta.Position.x + global::TerrainMeta.Size.x + global::TerrainMeta.Size.x || worldPos.z > global::TerrainMeta.Position.z + global::TerrainMeta.Size.z + global::TerrainMeta.Size.z;
	}

	// Token: 0x060062BA RID: 25274 RVA: 0x0022E540 File Offset: 0x0022C740
	public static bool OutOfMarginPlusTutorialBounds(Vector3 worldPos)
	{
		return worldPos.x < global::TerrainMeta.Position.x - global::TerrainMeta.Size.x - global::TutorialIsland.TutorialBoundsSize || worldPos.z < global::TerrainMeta.Position.z - global::TerrainMeta.Size.z - global::TutorialIsland.TutorialBoundsSize || worldPos.x > global::TerrainMeta.Position.x + global::TerrainMeta.Size.x + global::TerrainMeta.Size.x + global::TutorialIsland.TutorialBoundsSize || worldPos.z > global::TerrainMeta.Position.z + global::TerrainMeta.Size.z + global::TerrainMeta.Size.z + global::TutorialIsland.TutorialBoundsSize;
	}

	// Token: 0x060062BB RID: 25275 RVA: 0x0022E5F8 File Offset: 0x0022C7F8
	public static float InnerDistToEdge2D(Vector3 worldPos)
	{
		float num = global::TerrainMeta.Position.x - global::TerrainMeta.Size.x;
		float num2 = global::TerrainMeta.Position.x + global::TerrainMeta.Size.x + global::TerrainMeta.Size.x;
		float num3 = global::TerrainMeta.Position.z - global::TerrainMeta.Size.z;
		float num4 = global::TerrainMeta.Position.z + global::TerrainMeta.Size.z + global::TerrainMeta.Size.z;
		float a = Mathf.Abs(worldPos.x - num);
		float a2 = Mathf.Abs(worldPos.x - num2);
		float a3 = Mathf.Abs(worldPos.z - num3);
		float b = Mathf.Abs(worldPos.z - num4);
		return Mathf.Min(a, Mathf.Min(a2, Mathf.Min(a3, b)));
	}

	// Token: 0x060062BC RID: 25276 RVA: 0x0022E6C4 File Offset: 0x0022C8C4
	public static bool IsPointWithinTutorialBounds(Vector3 worldPos)
	{
		float tutorialBoundsSize = global::TutorialIsland.TutorialBoundsSize;
		float maximumPointTutorial = global::ValidBounds.GetMaximumPointTutorial();
		float num = -maximumPointTutorial + tutorialBoundsSize;
		float num2 = maximumPointTutorial - tutorialBoundsSize;
		float num3 = -maximumPointTutorial + tutorialBoundsSize;
		float num4 = maximumPointTutorial - tutorialBoundsSize;
		return worldPos.x < num || worldPos.x > num2 || worldPos.z < num3 || worldPos.z > num4;
	}

	// Token: 0x060062BD RID: 25277 RVA: 0x0022E718 File Offset: 0x0022C918
	public static bool RandomWaterPointInAnnulus(Vector3 centre, float minRadius, float maxRadius, out Vector3 randomPoint)
	{
		for (int i = 0; i < 100; i++)
		{
			Vector3 vector = UnityEngine.Random.insideUnitCircle;
			float d = UnityEngine.Random.Range(minRadius, maxRadius);
			Vector3 vector2 = centre + new Vector3(vector.x, 0f, vector.y) * d;
			float height = global::TerrainMeta.HeightMap.GetHeight(vector2);
			float height2 = global::TerrainMeta.WaterMap.GetHeight(vector2);
			if (height <= height2)
			{
				randomPoint = vector2;
				return true;
			}
		}
		randomPoint = Vector3.zero;
		return false;
	}

	// Token: 0x060062BE RID: 25278 RVA: 0x0022E79C File Offset: 0x0022C99C
	public static Vector3 RandomPointOffshore(bool avoidDeepSeaPortal = false, bool avoidDeepSea = false)
	{
		float num = UnityEngine.Random.Range(-1f, 1f);
		Vector3 vector = new Vector3(Mathf.Min(global::TerrainMeta.Size.x, 4000f) - 100f, 0f, Mathf.Min(global::TerrainMeta.Size.z, 4000f) - 100f);
		avoidDeepSeaPortal = (avoidDeepSeaPortal && global::PointEntity<global::DeepSeaManager>.ServerInstance != null && global::PointEntity<global::DeepSeaManager>.ServerInstance.IsOpen());
		avoidDeepSea = (avoidDeepSea && global::PointEntity<global::DeepSeaManager>.ServerInstance != null);
		List<global::CardinalDirection> list = Pool.Get<List<global::CardinalDirection>>();
		list.Add(global::CardinalDirection.North);
		list.Add(global::CardinalDirection.East);
		list.Add(global::CardinalDirection.South);
		list.Add(global::CardinalDirection.West);
		if (avoidDeepSeaPortal)
		{
			global::CardinalDirection entrancePortalDirection = global::PointEntity<global::DeepSeaManager>.ServerInstance.EntrancePortalDirection;
			list.Remove(entrancePortalDirection);
		}
		if (avoidDeepSea)
		{
			list.Remove(global::CardinalDirection.West);
		}
		Vector3 result;
		switch (list.GetRandom<global::CardinalDirection>())
		{
		case global::CardinalDirection.East:
			result = global::TerrainMeta.Center + new Vector3(vector.x, 0f, num * vector.z);
			goto IL_180;
		case global::CardinalDirection.South:
			result = global::TerrainMeta.Center + new Vector3(num * vector.x, 0f, -vector.z);
			goto IL_180;
		case global::CardinalDirection.West:
			result = global::TerrainMeta.Center + new Vector3(-vector.x, 0f, num * vector.z);
			goto IL_180;
		}
		result = global::TerrainMeta.Center + new Vector3(num * vector.x, 0f, vector.z);
		IL_180:
		Pool.FreeUnmanaged<global::CardinalDirection>(ref list);
		return result;
	}

	// Token: 0x060062BF RID: 25279 RVA: 0x0022E934 File Offset: 0x0022CB34
	public static Vector3 RandomPoint(bool excludeWater = true)
	{
		Vector3 vector = default(Vector3);
		while (vector.Equals(default(Vector3)) || (excludeWater && global::WaterLevel.Test(vector, true, true, null)))
		{
			float x = UnityEngine.Random.Range(0f, global::TerrainMeta.Terrain.terrainData.size.x);
			float z = UnityEngine.Random.Range(0f, global::TerrainMeta.Terrain.terrainData.size.z);
			float height = global::TerrainMeta.HeightMap.GetHeight(new Vector3(x, 0f, z));
			vector = new Vector3(x, height, z);
		}
		return vector;
	}

	// Token: 0x060062C0 RID: 25280 RVA: 0x0022E9CC File Offset: 0x0022CBCC
	public static Vector3 Normalize(Vector3 worldPos)
	{
		float x = (worldPos.x - global::TerrainMeta.Position.x) * global::TerrainMeta.OneOverSize.x;
		float y = (worldPos.y - global::TerrainMeta.Position.y) * global::TerrainMeta.OneOverSize.y;
		float z = (worldPos.z - global::TerrainMeta.Position.z) * global::TerrainMeta.OneOverSize.z;
		return new Vector3(x, y, z);
	}

	// Token: 0x060062C1 RID: 25281 RVA: 0x0022EA38 File Offset: 0x0022CC38
	public static float NormalizeX(float x)
	{
		return (x - global::TerrainMeta.Position.x) * global::TerrainMeta.OneOverSize.x;
	}

	// Token: 0x060062C2 RID: 25282 RVA: 0x0022EA54 File Offset: 0x0022CC54
	public static float NormalizeY(float y)
	{
		return (y - global::TerrainMeta.Position.y) * global::TerrainMeta.OneOverSize.y;
	}

	// Token: 0x060062C3 RID: 25283 RVA: 0x0022EA70 File Offset: 0x0022CC70
	public static float NormalizeZ(float z)
	{
		return (z - global::TerrainMeta.Position.z) * global::TerrainMeta.OneOverSize.z;
	}

	// Token: 0x060062C4 RID: 25284 RVA: 0x0022EA8C File Offset: 0x0022CC8C
	public static Vector3 Denormalize(Vector3 normPos)
	{
		float x = global::TerrainMeta.Position.x + normPos.x * global::TerrainMeta.Size.x;
		float y = global::TerrainMeta.Position.y + normPos.y * global::TerrainMeta.Size.y;
		float z = global::TerrainMeta.Position.z + normPos.z * global::TerrainMeta.Size.z;
		return new Vector3(x, y, z);
	}

	// Token: 0x060062C5 RID: 25285 RVA: 0x0022EAF8 File Offset: 0x0022CCF8
	public static float DenormalizeX(float normX)
	{
		return global::TerrainMeta.Position.x + normX * global::TerrainMeta.Size.x;
	}

	// Token: 0x060062C6 RID: 25286 RVA: 0x0022EB14 File Offset: 0x0022CD14
	public static float DenormalizeY(float normY)
	{
		return global::TerrainMeta.Position.y + normY * global::TerrainMeta.Size.y;
	}

	// Token: 0x060062C7 RID: 25287 RVA: 0x0022EB30 File Offset: 0x0022CD30
	public static float DenormalizeZ(float normZ)
	{
		return global::TerrainMeta.Position.z + normZ * global::TerrainMeta.Size.z;
	}

	// Token: 0x060062C8 RID: 25288 RVA: 0x0022EB4C File Offset: 0x0022CD4C
	protected override void Awake()
	{
		base.Awake();
		if (!UnityEngine.Application.isPlaying)
		{
			return;
		}
		Shader.DisableKeyword("TERRAIN_PAINTING");
	}

	// Token: 0x060062C9 RID: 25289 RVA: 0x0022EB68 File Offset: 0x0022CD68
	public void Init(Terrain terrainOverride = null, global::TerrainConfig configOverride = null)
	{
		if (terrainOverride != null)
		{
			this.terrain = terrainOverride;
		}
		if (configOverride != null)
		{
			this.config = configOverride;
		}
		global::TerrainMeta.Terrain = this.terrain;
		global::TerrainMeta.Config = this.config;
		global::TerrainMeta.Transform = this.terrain.transform;
		global::TerrainMeta.Data = this.terrain.terrainData;
		global::TerrainMeta.Size = this.terrain.terrainData.size;
		global::TerrainMeta.OneOverSize = global::TerrainMeta.Size.Inverse();
		global::TerrainMeta.Position = this.terrain.GetPosition();
		global::TerrainMeta.Collider = this.terrain.GetComponent<TerrainCollider>();
		global::TerrainMeta.Collision = this.terrain.GetComponent<global::TerrainCollision>();
		global::TerrainMeta.Physics = this.terrain.GetComponent<global::TerrainPhysics>();
		global::TerrainMeta.Colors = this.terrain.GetComponent<global::TerrainColors>();
		global::TerrainMeta.Quality = this.terrain.GetComponent<global::TerrainQuality>();
		global::TerrainMeta.Path = this.terrain.GetComponent<global::TerrainPath>();
		global::TerrainMeta.BiomeMap = this.terrain.GetComponent<global::TerrainBiomeMap>();
		global::TerrainMeta.AlphaMap = this.terrain.GetComponent<global::TerrainAlphaMap>();
		global::TerrainMeta.BlendMap = this.terrain.GetComponent<global::TerrainBlendMap>();
		global::TerrainMeta.HeightMap = this.terrain.GetComponent<global::TerrainHeightMap>();
		global::TerrainMeta.SplatMap = this.terrain.GetComponent<global::TerrainSplatMap>();
		global::TerrainMeta.TopologyMap = this.terrain.GetComponent<global::TerrainTopologyMap>();
		global::TerrainMeta.WaterMap = this.terrain.GetComponent<global::TerrainWaterMap>();
		global::TerrainMeta.WaterFlowMap = this.terrain.GetComponent<global::TerrainWaterFlowMap>();
		global::TerrainMeta.DistanceMap = this.terrain.GetComponent<global::TerrainDistanceMap>();
		global::TerrainMeta.PlacementMap = this.terrain.GetComponent<global::TerrainPlacementMap>();
		global::TerrainMeta.Texturing = this.terrain.GetComponent<global::TerrainTexturing>();
		this.terrain.drawInstanced = false;
		global::TerrainMeta.HighestPoint = new Vector3(global::TerrainMeta.Position.x, global::TerrainMeta.Position.y + global::TerrainMeta.Size.y, global::TerrainMeta.Position.z);
		global::TerrainMeta.LowestPoint = new Vector3(global::TerrainMeta.Position.x, global::TerrainMeta.Position.y, global::TerrainMeta.Position.z);
		global::TerrainExtension[] components = base.GetComponents<global::TerrainExtension>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].Init(this.terrain, this.config);
		}
		uint seed = global::World.Seed;
		int num = SeedRandom.Range(ref seed, 0, 4) * 90;
		int num2 = SeedRandom.Range(ref seed, -45, 46);
		int num3 = SeedRandom.Sign(ref seed);
		global::TerrainMeta.LootAxisAngle = (float)num;
		global::TerrainMeta.BiomeAxisAngle = (float)(num + num2 + num3 * 90);
		global::TerrainMeta.InitBurstData();
	}

	// Token: 0x060062CA RID: 25290 RVA: 0x0022EDE4 File Offset: 0x0022CFE4
	private unsafe static void InitBurstData()
	{
		*global::TerrainMeta.sharedBurstData.Data = new global::TerrainMeta.BurstData
		{
			Position = global::TerrainMeta.Position,
			Size = global::TerrainMeta.Size,
			OneOverSize = global::TerrainMeta.OneOverSize
		};
	}

	// Token: 0x060062CB RID: 25291 RVA: 0x0022EE30 File Offset: 0x0022D030
	public static void InitNoTerrain(bool createPath = false)
	{
		global::TerrainMeta.Size = new Vector3(4096f, 4096f, 4096f);
		global::TerrainMeta.OneOverSize = global::TerrainMeta.Size.Inverse();
		global::TerrainMeta.Position = -0.5f * global::TerrainMeta.Size;
		global::TerrainMeta.InitBurstData();
	}

	// Token: 0x060062CC RID: 25292 RVA: 0x0022EE80 File Offset: 0x0022D080
	public void SetupComponents()
	{
		foreach (global::TerrainExtension terrainExtension in base.GetComponents<global::TerrainExtension>())
		{
			terrainExtension.Setup();
			terrainExtension.isInitialized = true;
		}
	}

	// Token: 0x060062CD RID: 25293 RVA: 0x0022EEB4 File Offset: 0x0022D0B4
	public void PostSetupComponents()
	{
		global::TerrainExtension[] components = base.GetComponents<global::TerrainExtension>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].PostSetup();
		}
		Interface.CallHook("OnTerrainInitialized");
	}

	// Token: 0x060062CE RID: 25294 RVA: 0x0022EEEC File Offset: 0x0022D0EC
	public void BindShaderProperties()
	{
		if (this.config)
		{
			Shader.SetGlobalTexture("Terrain_AlbedoArray", this.config.AlbedoArray);
			Shader.SetGlobalTexture("Terrain_NormalArray", this.config.NormalArray);
			Shader.SetGlobalVector("Terrain_TexelSize", new Vector2(1f / this.config.GetMinSplatTiling(), 1f / this.config.GetMinSplatTiling()));
			Shader.SetGlobalVector("Terrain_TexelSize0", new Vector4(1f / this.config.Splats[0].SplatTiling, 1f / this.config.Splats[1].SplatTiling, 1f / this.config.Splats[2].SplatTiling, 1f / this.config.Splats[3].SplatTiling));
			Shader.SetGlobalVector("Terrain_TexelSize1", new Vector4(1f / this.config.Splats[4].SplatTiling, 1f / this.config.Splats[5].SplatTiling, 1f / this.config.Splats[6].SplatTiling, 1f / this.config.Splats[7].SplatTiling));
			Shader.SetGlobalVector("Splat0_UVMIX", new Vector3(this.config.Splats[0].UVMIXMult, this.config.Splats[0].UVMIXStart, 1f / this.config.Splats[0].UVMIXDist));
			Shader.SetGlobalVector("Splat1_UVMIX", new Vector3(this.config.Splats[1].UVMIXMult, this.config.Splats[1].UVMIXStart, 1f / this.config.Splats[1].UVMIXDist));
			Shader.SetGlobalVector("Splat2_UVMIX", new Vector3(this.config.Splats[2].UVMIXMult, this.config.Splats[2].UVMIXStart, 1f / this.config.Splats[2].UVMIXDist));
			Shader.SetGlobalVector("Splat3_UVMIX", new Vector3(this.config.Splats[3].UVMIXMult, this.config.Splats[3].UVMIXStart, 1f / this.config.Splats[3].UVMIXDist));
			Shader.SetGlobalVector("Splat4_UVMIX", new Vector3(this.config.Splats[4].UVMIXMult, this.config.Splats[4].UVMIXStart, 1f / this.config.Splats[4].UVMIXDist));
			Shader.SetGlobalVector("Splat5_UVMIX", new Vector3(this.config.Splats[5].UVMIXMult, this.config.Splats[5].UVMIXStart, 1f / this.config.Splats[5].UVMIXDist));
			Shader.SetGlobalVector("Splat6_UVMIX", new Vector3(this.config.Splats[6].UVMIXMult, this.config.Splats[6].UVMIXStart, 1f / this.config.Splats[6].UVMIXDist));
			Shader.SetGlobalVector("Splat7_UVMIX", new Vector3(this.config.Splats[7].UVMIXMult, this.config.Splats[7].UVMIXStart, 1f / this.config.Splats[7].UVMIXDist));
		}
		if (global::TerrainMeta.HeightMap)
		{
			Shader.SetGlobalVector("_Terrain_HeightParams", new Vector4(global::TerrainMeta.Position.y, global::TerrainMeta.Size.y, global::TerrainMeta.OneOverSize.y, 0f));
			Shader.SetGlobalTexture("Terrain_Normal", global::TerrainMeta.HeightMap.NormalTexture);
		}
		if (global::TerrainMeta.AlphaMap)
		{
			Shader.SetGlobalTexture("Terrain_Alpha", global::TerrainMeta.AlphaMap.AlphaTexture);
		}
		if (global::TerrainMeta.BiomeMap)
		{
			Shader.SetGlobalTexture("Terrain_Biome", global::TerrainMeta.BiomeMap.BiomeTexture);
		}
		if (global::TerrainMeta.SplatMap)
		{
			Shader.SetGlobalTexture("Terrain_Control0", global::TerrainMeta.SplatMap.SplatTexture0);
			Shader.SetGlobalTexture("Terrain_Control1", global::TerrainMeta.SplatMap.SplatTexture1);
		}
		global::TerrainMeta.WaterMap;
		global::TerrainMeta.DistanceMap;
		if (this.terrain)
		{
			Shader.SetGlobalVector("Terrain_Position", global::TerrainMeta.Position);
			Shader.SetGlobalVector("Terrain_Size", global::TerrainMeta.Size);
			Shader.SetGlobalVector("Terrain_RcpSize", global::TerrainMeta.OneOverSize);
			Shader.SetGlobalVector("Terrain_Global_Position", global::TerrainMeta.Position);
			Shader.SetGlobalVector("Terrain_Global_Size", global::TerrainMeta.Size);
			Shader.SetGlobalVector("Terrain_Global_RcpSize", global::TerrainMeta.OneOverSize);
			if (this.terrain.materialTemplate)
			{
				if (this.terrain.materialTemplate.IsKeywordEnabled("_TERRAIN_BLEND_LINEAR"))
				{
					this.terrain.materialTemplate.DisableKeyword("_TERRAIN_BLEND_LINEAR");
				}
				if (this.terrain.materialTemplate.IsKeywordEnabled("_TERRAIN_VERTEX_NORMALS"))
				{
					this.terrain.materialTemplate.DisableKeyword("_TERRAIN_VERTEX_NORMALS");
				}
			}
		}
	}

	// Token: 0x040050CF RID: 20687
	public Terrain terrain;

	// Token: 0x040050D0 RID: 20688
	public global::TerrainConfig config;

	// Token: 0x040050D1 RID: 20689
	public global::TerrainMeta.PaintMode paint;

	// Token: 0x040050D2 RID: 20690
	[HideInInspector]
	public global::TerrainMeta.PaintMode currentPaintMode;

	// Token: 0x040050D3 RID: 20691
	public static readonly SharedStatic<global::TerrainMeta.BurstData> sharedBurstData = SharedStatic<global::TerrainMeta.BurstData>.GetOrCreateUnsafe(0U, 5411825963348367585L, -2546176521858529784L);

	// Token: 0x02000DE5 RID: 3557
	public enum PaintMode
	{
		// Token: 0x040050F1 RID: 20721
		None,
		// Token: 0x040050F2 RID: 20722
		Splats,
		// Token: 0x040050F3 RID: 20723
		Biomes,
		// Token: 0x040050F4 RID: 20724
		Alpha,
		// Token: 0x040050F5 RID: 20725
		Blend,
		// Token: 0x040050F6 RID: 20726
		Field,
		// Token: 0x040050F7 RID: 20727
		Cliff,
		// Token: 0x040050F8 RID: 20728
		Summit,
		// Token: 0x040050F9 RID: 20729
		Beachside,
		// Token: 0x040050FA RID: 20730
		Beach,
		// Token: 0x040050FB RID: 20731
		Forest,
		// Token: 0x040050FC RID: 20732
		Forestside,
		// Token: 0x040050FD RID: 20733
		Ocean,
		// Token: 0x040050FE RID: 20734
		Oceanside,
		// Token: 0x040050FF RID: 20735
		Decor,
		// Token: 0x04005100 RID: 20736
		Monument,
		// Token: 0x04005101 RID: 20737
		Road,
		// Token: 0x04005102 RID: 20738
		Roadside,
		// Token: 0x04005103 RID: 20739
		Swamp,
		// Token: 0x04005104 RID: 20740
		River,
		// Token: 0x04005105 RID: 20741
		Riverside,
		// Token: 0x04005106 RID: 20742
		Lake,
		// Token: 0x04005107 RID: 20743
		Lakeside,
		// Token: 0x04005108 RID: 20744
		Offshore,
		// Token: 0x04005109 RID: 20745
		Rail,
		// Token: 0x0400510A RID: 20746
		Railside,
		// Token: 0x0400510B RID: 20747
		Building,
		// Token: 0x0400510C RID: 20748
		Cliffside,
		// Token: 0x0400510D RID: 20749
		Mountain,
		// Token: 0x0400510E RID: 20750
		Clutter,
		// Token: 0x0400510F RID: 20751
		Alt,
		// Token: 0x04005110 RID: 20752
		Tier0,
		// Token: 0x04005111 RID: 20753
		Tier1,
		// Token: 0x04005112 RID: 20754
		Tier2,
		// Token: 0x04005113 RID: 20755
		Mainland,
		// Token: 0x04005114 RID: 20756
		Hilltop
	}

	// Token: 0x02000DE6 RID: 3558
	public struct BurstData
	{
		// Token: 0x04005115 RID: 20757
		public Vector3 Position;

		// Token: 0x04005116 RID: 20758
		public Vector3 Size;

		// Token: 0x04005117 RID: 20759
		public Vector3 OneOverSize;
	}
}
