using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using ConVar;
using Rust;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000E99 RID: 3737
public class WorldSetup : SingletonComponent<global::WorldSetup>
{
	// Token: 0x0600649B RID: 25755 RVA: 0x00244020 File Offset: 0x00242220
	public void OnValidate()
	{
		if (this.terrain == null)
		{
			UnityEngine.Terrain terrain = UnityEngine.Object.FindObjectOfType<UnityEngine.Terrain>();
			if (terrain != null)
			{
				this.terrain = terrain.gameObject;
			}
		}
	}

	// Token: 0x0600649C RID: 25756 RVA: 0x00244058 File Offset: 0x00242258
	protected override void Awake()
	{
		base.Awake();
		foreach (global::Prefab prefab in global::Prefab.Load("assets/bundled/prefabs/world", null, null, false, false))
		{
			if (prefab.Object.GetComponent<global::BaseEntity>() != null)
			{
				prefab.SpawnEntity(Vector3.zero, Quaternion.identity, true).Spawn();
			}
			else
			{
				prefab.Spawn(Vector3.zero, Quaternion.identity, true);
			}
		}
		SingletonComponent[] array2 = UnityEngine.Object.FindObjectsOfType<SingletonComponent>();
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].SingletonSetup();
		}
		if (this.terrain)
		{
			if (this.terrain.GetComponent<global::TerrainGenerator>())
			{
				global::World.Procedural = true;
			}
			else
			{
				global::World.Procedural = false;
				this.terrainMeta = this.terrain.GetComponent<global::TerrainMeta>();
				this.terrainMeta.Init(null, null);
				this.terrainMeta.SetupComponents();
				this.terrainMeta.BindShaderProperties();
				this.terrainMeta.PostSetupComponents();
				global::World.InitSize(Mathf.RoundToInt(global::TerrainMeta.Size.x));
				this.CreateObject(this.decorPrefab);
				this.CreateObject(this.grassPrefab);
				this.CreateObject(this.spawnPrefab);
			}
		}
		global::World.Serialization = new WorldSerialization();
		global::World.Cached = false;
		global::World.CleanupOldFiles();
		global::World.SpawnedPrefabs.Clear();
		if (!string.IsNullOrEmpty(this.EditorConfigString))
		{
			ConVar.World.configString = this.EditorConfigString;
		}
		if (!string.IsNullOrEmpty(this.EditorConfigFile))
		{
			ConVar.World.configFile = this.EditorConfigFile;
		}
		if (this.AutomaticallySetup)
		{
			base.StartCoroutine(this.InitCoroutine(default(CancellationToken)));
		}
	}

	// Token: 0x0600649D RID: 25757 RVA: 0x002441FC File Offset: 0x002423FC
	public void CreateObject(GameObject prefab)
	{
		if (prefab == null)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab);
		if (gameObject != null)
		{
			gameObject.SetActive(true);
		}
	}

	// Token: 0x0600649E RID: 25758 RVA: 0x0024422C File Offset: 0x0024242C
	public IEnumerator InitCoroutine(CancellationToken ct = default(CancellationToken))
	{
		if (global::World.CanLoadFromUrl())
		{
			Debug.Log("Loading custom map from " + global::World.Url);
		}
		else
		{
			Debug.Log("Generating procedural map of size " + global::World.Size.ToString() + " with seed " + global::World.Seed.ToString());
		}
		global::World.Config = new global::WorldConfig();
		global::World.Config.LoadScriptableConfigs();
		if (!string.IsNullOrEmpty(ConVar.World.configString))
		{
			Debug.Log("Loading custom world config from world.configstring convar");
			global::World.Config.LoadFromJsonString(ConVar.World.configString);
		}
		else if (!string.IsNullOrEmpty(ConVar.World.configFile))
		{
			string text = ConVar.Server.rootFolder + "/" + ConVar.World.configFile;
			Debug.Log("Loading custom world config from world.configfile convar: " + text);
			global::World.Config.LoadFromJsonFile(text);
		}
		global::World.ResetTiming();
		global::ProceduralComponent[] components = base.GetComponentsInChildren<global::ProceduralComponent>(true);
		bool shouldRetry = false;
		int retryCount = 0;
		bool downloadedWorld = false;
		for (;;)
		{
			shouldRetry = false;
			if (global::World.Procedural && !global::World.CanLoadFromDisk() && global::World.CanLoadFromUrl())
			{
				yield return this.DownloadWorld(ct);
				downloadedWorld = true;
			}
			string mapFileName = global::World.MapFolderName + "/" + global::World.MapFileName;
			global::Timing loadTimer = global::Timing.Start("Loading World");
			if (global::World.Procedural && !global::World.Cached && global::World.CanLoadFromDisk())
			{
				global::LoadingScreen.Update("LOADING WORLD");
				yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
				yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
				yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
				global::World.Serialization.Load(mapFileName);
				global::World.Cached = true;
			}
			loadTimer.End();
			if (!global::World.Cached || 10U == global::World.Serialization.Version)
			{
				goto IL_36B;
			}
			Debug.LogWarning("World cache version mismatch: " + 10U.ToString() + " != " + global::World.Serialization.Version.ToString());
			global::World.Serialization.Clear();
			global::World.Cached = false;
			if (!global::World.CanLoadFromUrl())
			{
				goto IL_36B;
			}
			if (retryCount == 0 && !downloadedWorld && global::World.Procedural && global::World.CanLoadFromDisk())
			{
				try
				{
					Debug.LogWarning("Cached map had incorrect version, redownloading");
					File.Delete(mapFileName);
					int num = retryCount;
					retryCount = num + 1;
					shouldRetry = true;
					goto IL_3AF;
				}
				catch (Exception arg)
				{
					Debug.LogError(string.Format("Failed to delete cached map: {0}\n{1}", mapFileName, arg));
				}
				break;
			}
			break;
			IL_3AF:
			if (retryCount > 1 || !shouldRetry)
			{
				goto Block_19;
			}
			continue;
			IL_36B:
			if (global::World.Cached && string.IsNullOrEmpty(global::World.Checksum))
			{
				global::World.Checksum = global::World.Serialization.Checksum;
			}
			global::World.Timestamp = global::World.Serialization.Timestamp;
			mapFileName = null;
			loadTimer = default(global::Timing);
			goto IL_3AF;
		}
		this.CancelSetup("World File Outdated: " + global::World.Name);
		yield break;
		Block_19:
		if (global::World.Cached)
		{
			global::World.InitSize(global::World.Serialization.world.size);
		}
		if (global::WaterSystem.Collision != null)
		{
			global::WaterSystem.Collision.Setup();
		}
		if (this.terrain)
		{
			global::TerrainGenerator component2 = this.terrain.GetComponent<global::TerrainGenerator>();
			if (component2)
			{
				if (global::World.Cached)
				{
					int cachedHeightMapResolution = global::World.GetCachedHeightMapResolution();
					int cachedSplatMapResolution = global::World.GetCachedSplatMapResolution();
					this.terrain = component2.CreateTerrain(cachedHeightMapResolution, cachedSplatMapResolution);
				}
				else
				{
					this.terrain = component2.CreateTerrain();
				}
				this.terrainMeta = this.terrain.GetComponent<global::TerrainMeta>();
				this.terrainMeta.Init(null, null);
				this.terrainMeta.SetupComponents();
				this.CreateObject(this.decorPrefab);
				this.CreateObject(this.grassPrefab);
				this.CreateObject(this.spawnPrefab);
			}
		}
		global::Timing spawnTimer = global::Timing.Start("Spawning World");
		if (global::World.Cached)
		{
			global::LoadingScreen.Update("SPAWNING WORLD");
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			if (ct.IsCancellationRequested || global::TerrainMeta.HeightMap == null)
			{
				yield break;
			}
			global::TerrainMeta.HeightMap.FromByteArray(global::World.GetMap("terrain"));
			global::TerrainMeta.SplatMap.FromByteArray(global::World.GetMap("splat"));
			global::TerrainMeta.BiomeMap.FromByteArray(global::World.GetMap("biome"));
			global::TerrainMeta.TopologyMap.FromByteArray(global::World.GetMap("topology"));
			global::TerrainMeta.AlphaMap.FromByteArray(global::World.GetMap("alpha"));
			global::TerrainMeta.WaterMap.FromByteArray(global::World.GetMap("water"));
			IEnumerator worldSpawn = global::World.Spawn(0.2f, new Action<string>(global::LoadingScreen.Update), ct);
			while (worldSpawn.MoveNext())
			{
				if (ct.IsCancellationRequested)
				{
					yield break;
				}
				yield return worldSpawn.Current;
			}
			global::TerrainMeta.Path.Clear();
			global::TerrainMeta.Path.Roads.AddRange(global::World.GetPaths("Road"));
			global::TerrainMeta.Path.AddRoad(global::TerrainMeta.Path.Roads, false);
			global::TerrainMeta.Path.Rivers.AddRange(global::World.GetPaths("River"));
			global::TerrainMeta.Path.Powerlines.AddRange(global::World.GetPaths("Powerline"));
			global::TerrainMeta.Path.Rails.AddRange(global::World.GetPaths("Rail"));
			worldSpawn = null;
		}
		if (global::TerrainMeta.Path != null)
		{
			foreach (global::DungeonBaseLink dungeonBaseLink in global::TerrainMeta.Path.DungeonBaseLinks)
			{
				if (dungeonBaseLink != null)
				{
					dungeonBaseLink.Initialize();
				}
			}
		}
		spawnTimer.End();
		global::Timing loadPrefabsTimer = global::Timing.Start("Loading Monument Prefabs");
		AssetBundleBackend assetBundleBackend;
		if (!global::World.Cached && global::World.Procedural)
		{
			FileSystemBackend backend = FileSystem.Backend;
			assetBundleBackend = (backend as AssetBundleBackend);
			if (assetBundleBackend != null)
			{
				List<string> requiredAssetScenes = AssetSceneManifest.Current.MonumentScenes;
				IEnumerator worldSpawn = assetBundleBackend.LoadAssetScenes(requiredAssetScenes);
				bool wantsCancel = false;
				float lastProgress = 0f;
				while (worldSpawn.MoveNext())
				{
					if (!wantsCancel && ct.IsCancellationRequested)
					{
						wantsCancel = true;
						Debug.LogWarning("Cancel was requested but must wait for asset scenes to finish loading");
					}
					float assetSceneProgress = assetBundleBackend.GetAssetSceneProgress(requiredAssetScenes);
					if (!Mathf.Approximately(assetSceneProgress, lastProgress))
					{
						lastProgress = assetSceneProgress;
						global::LoadingScreen.Update(string.Format("Loading Monument Prefabs {0:0.0}%", assetSceneProgress * 100f));
					}
					yield return worldSpawn.Current;
				}
				requiredAssetScenes = null;
				worldSpawn = null;
			}
		}
		assetBundleBackend = null;
		loadPrefabsTimer.End();
		global::Timing procgenTimer = global::Timing.Start("Processing World");
		if (components.Length != 0)
		{
			int num;
			for (int i = 0; i < components.Length; i = num + 1)
			{
				global::ProceduralComponent component = components[i];
				if (component && component.ShouldRun())
				{
					if (ct.IsCancellationRequested)
					{
						yield break;
					}
					uint seed = (uint)((ulong)global::World.Seed + (ulong)((long)i));
					global::LoadingScreen.Update(component.Description.ToUpper());
					yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
					yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
					yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
					global::Timing timing = global::Timing.Start(component.Description);
					if (component)
					{
						component.Process(seed);
					}
					timing.End();
					component = null;
				}
				num = i;
			}
		}
		procgenTimer.End();
		global::Timing saveTimer = global::Timing.Start("Saving World");
		if (ConVar.World.cache && global::World.Procedural && !global::World.Cached)
		{
			global::LoadingScreen.Update("SAVING WORLD");
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			global::World.Serialization.world.size = global::World.Size;
			global::World.AddPaths(global::TerrainMeta.Path.Roads);
			global::World.AddPaths(global::TerrainMeta.Path.Rivers);
			global::World.AddPaths(global::TerrainMeta.Path.Powerlines);
			global::World.AddPaths(global::TerrainMeta.Path.Rails);
			global::World.Serialization.Save(global::World.MapFolderName + "/" + global::World.MapFileName);
		}
		saveTimer.End();
		global::Timing checksumTimer = global::Timing.Start("Calculating Checksum");
		if (string.IsNullOrEmpty(global::World.Serialization.Checksum))
		{
			global::LoadingScreen.Update("CALCULATING CHECKSUM");
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			global::World.Serialization.CalculateChecksum();
		}
		checksumTimer.End();
		if (string.IsNullOrEmpty(global::World.Checksum))
		{
			global::World.Checksum = global::World.Serialization.Checksum;
		}
		global::Timing oceanTimer = global::Timing.Start("Ocean Patrol Paths");
		global::LoadingScreen.Update("OCEAN PATROL PATHS");
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		if ((global::BaseBoat.generate_paths && global::TerrainMeta.Path != null) || this.ForceGenerateOceanPatrols)
		{
			global::TerrainMeta.Path.OceanPatrolFar = global::BaseBoat.GenerateOceanPatrolPath(200f, 8f);
		}
		else
		{
			Debug.Log("Skipping ocean patrol paths, baseboat.generate_paths == false");
		}
		oceanTimer.End();
		global::Timing finalizeTimer = global::Timing.Start("Finalizing World");
		global::LoadingScreen.Update("FINALIZING WORLD");
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		if (this.terrainMeta)
		{
			if (global::World.Procedural)
			{
				this.terrainMeta.BindShaderProperties();
				this.terrainMeta.PostSetupComponents();
			}
			global::TerrainMargin.Create();
		}
		finalizeTimer.End();
		global::Timing cleaningTimer = global::Timing.Start("Cleaning Up");
		global::LoadingScreen.Update("CLEANING UP");
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		global::WorldSetup.<>c__DisplayClass19_0 CS$<>8__locals1 = new global::WorldSetup.<>c__DisplayClass19_0();
		CS$<>8__locals1.invalidAssets = FileSystem.Backend.UnloadBundles("monuments");
		AssetBundleBackend assetBundleBackend2 = FileSystem.Backend as AssetBundleBackend;
		if (assetBundleBackend2 != null)
		{
			List<string> unloadableScenes = AssetSceneManifest.Current.UnloadableScenes;
			yield return assetBundleBackend2.UnloadAssetScenes(unloadableScenes, delegate(string sceneName, Dictionary<string, GameObject> prefabs)
			{
				foreach (KeyValuePair<string, GameObject> keyValuePair in prefabs)
				{
					string text3;
					GameObject gameObject;
					keyValuePair.Deconstruct(out text3, out gameObject);
					string item = text3;
					CS$<>8__locals1.invalidAssets.Add(item);
				}
			});
		}
		foreach (string text2 in CS$<>8__locals1.invalidAssets)
		{
			global::GameManager.server.preProcessed.Invalidate(text2);
			global::GameManifest.Invalidate(text2);
			global::PrefabAttribute.server.Invalidate(global::StringPool.Get(text2));
		}
		CS$<>8__locals1 = null;
		Resources.UnloadUnusedAssets();
		cleaningTimer.End();
		global::LoadingScreen.Update("DONE");
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		if (this)
		{
			global::GameManager.Destroy(base.gameObject, 0f);
		}
		yield break;
	}

	// Token: 0x0600649F RID: 25759 RVA: 0x00244244 File Offset: 0x00242444
	private IEnumerator DownloadWorld(CancellationToken ct)
	{
		if (!global::World.Procedural || !global::World.CanLoadFromUrl())
		{
			Debug.LogError("Cannot download world - not procedural or no url set");
			yield break;
		}
		global::Timing downloadTimer = global::Timing.Start("Downloading World");
		global::LoadingScreen.Update("DOWNLOADING WORLD");
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		UnityWebRequest request = UnityWebRequest.Get(global::World.Url);
		request.downloadHandler = new DownloadHandlerBuffer();
		request.Send();
		float lastProgress = 0f;
		while (!request.isDone)
		{
			if (ct.IsCancellationRequested)
			{
				yield break;
			}
			float downloadProgress = request.downloadProgress;
			if (!Mathf.Approximately(downloadProgress, lastProgress))
			{
				lastProgress = downloadProgress;
				global::LoadingScreen.Update(string.Format("DOWNLOADING WORLD {0:0.0}%", downloadProgress * 100f));
			}
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		}
		if (!request.isHttpError && !request.isNetworkError)
		{
			global::World.Serialization.Load(request.downloadHandler.data);
			global::World.Serialization.Save(global::World.MapFolderName + "/" + global::World.MapFileName);
			global::World.Cached = true;
		}
		else
		{
			this.CancelSetup(string.Concat(new string[]
			{
				"Couldn't Download Level: ",
				global::World.Name,
				" (",
				request.error,
				")"
			}));
		}
		downloadTimer.End();
		yield break;
	}

	// Token: 0x060064A0 RID: 25760 RVA: 0x0024425C File Offset: 0x0024245C
	private void CancelSetup(string msg)
	{
		Debug.LogError(msg);
		Rust.Application.Quit();
	}

	// Token: 0x040053A9 RID: 21417
	public bool AutomaticallySetup;

	// Token: 0x040053AA RID: 21418
	public bool BypassProceduralSpawn;

	// Token: 0x040053AB RID: 21419
	public bool ForceGenerateOceanPatrols;

	// Token: 0x040053AC RID: 21420
	public GameObject terrain;

	// Token: 0x040053AD RID: 21421
	public GameObject decorPrefab;

	// Token: 0x040053AE RID: 21422
	public GameObject grassPrefab;

	// Token: 0x040053AF RID: 21423
	public GameObject spawnPrefab;

	// Token: 0x040053B0 RID: 21424
	private global::TerrainMeta terrainMeta;

	// Token: 0x040053B1 RID: 21425
	public uint EditorSeed;

	// Token: 0x040053B2 RID: 21426
	public uint EditorSalt;

	// Token: 0x040053B3 RID: 21427
	public uint EditorSize;

	// Token: 0x040053B4 RID: 21428
	public string EditorUrl = string.Empty;

	// Token: 0x040053B5 RID: 21429
	public string EditorConfigFile = string.Empty;

	// Token: 0x040053B6 RID: 21430
	[TextArea]
	public string EditorConfigString = string.Empty;

	// Token: 0x040053B7 RID: 21431
	public List<global::ProceduralObject> ProceduralObjects = new List<global::ProceduralObject>();

	// Token: 0x040053B8 RID: 21432
	internal List<global::MonumentNode> MonumentNodes = new List<global::MonumentNode>();
}
