using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CompanionServer;
using CompanionServer.Handlers;
using ConVar;
using Development.Attributes;
using Facepunch;
using Facepunch.Network;
using Facepunch.Network.Raknet;
using Facepunch.Rust;
using Facepunch.Rust.Profiling;
using Facepunch.Utility;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Ai;
using Rust.UI;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000A44 RID: 2628
[Development.Attributes.ResetStaticFields]
public class Bootstrap : SingletonComponent<global::Bootstrap>
{
	// Token: 0x17000674 RID: 1652
	// (get) Token: 0x06005352 RID: 21330 RVA: 0x001DCC38 File Offset: 0x001DAE38
	public static bool needsSetup
	{
		get
		{
			return !global::Bootstrap.bootstrapInitRun;
		}
	}

	// Token: 0x17000675 RID: 1653
	// (get) Token: 0x06005353 RID: 21331 RVA: 0x001DCC44 File Offset: 0x001DAE44
	public static bool isPresent
	{
		get
		{
			return global::Bootstrap.bootstrapInitRun || UnityEngine.Object.FindObjectsOfType<global::GameSetup>().Count<global::GameSetup>() > 0;
		}
	}

	// Token: 0x06005354 RID: 21332 RVA: 0x001DCC60 File Offset: 0x001DAE60
	public static void RunDefaults()
	{
		Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
		Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
		UnityEngine.Application.targetFrameRate = 256;
		UnityEngine.Time.fixedDeltaTime = 0.0625f;
		UnityEngine.Time.maximumDeltaTime = 0.125f;
	}

	// Token: 0x06005355 RID: 21333 RVA: 0x001DCCA0 File Offset: 0x001DAEA0
	public static void Init_Tier0()
	{
		global::Bootstrap.RunDefaults();
		global::GameSetup.RunOnce = true;
		global::Bootstrap.bootstrapInitRun = true;
		ConsoleSystem.Index.Initialize(global::ConsoleGen.All);
		ConsoleSystem.Index.Reset();
		UnityButtons.Register();
		Facepunch.Output.Install();
		Facepunch.Pool.ResizeBuffer<NetRead>(16384);
		Facepunch.Pool.ResizeBuffer<NetWrite>(16384);
		Facepunch.Pool.ResizeBuffer<BufferStream>(32768);
		Facepunch.Pool.ResizeBuffer<Networkable>(65536);
		Facepunch.Pool.ResizeBuffer<global::EntityLink>(65536);
		Facepunch.Pool.ResizeBuffer<Facepunch.Rust.EventRecord>(16384);
		Facepunch.Pool.ResizeBuffer<AppMarker.SellOrder>(2048);
		Facepunch.Pool.ResizeBuffer<ListHashSet<global::BaseNetworkable>>(2048);
		Facepunch.Pool.FillBuffer<Networkable>();
		Facepunch.Pool.FillBuffer<global::EntityLink>();
		if (Facepunch.CommandLine.HasSwitch("-nonetworkthread"))
		{
			BaseNetwork.Multithreading = false;
		}
		SteamNetworking.SetDebugFunction();
		if (Facepunch.CommandLine.HasSwitch("-swnet"))
		{
			global::Bootstrap.NetworkInitSteamworks(false);
		}
		else if (Facepunch.CommandLine.HasSwitch("-sdrnet"))
		{
			global::Bootstrap.NetworkInitSteamworks(true);
		}
		else if (Facepunch.CommandLine.HasSwitch("-raknet"))
		{
			global::Bootstrap.NetworkInitRaknet();
		}
		else
		{
			global::Bootstrap.NetworkInitRaknet();
		}
		if (!UnityEngine.Application.isEditor)
		{
			string str = Facepunch.CommandLine.Full.Replace(Facepunch.CommandLine.GetSwitch("-rcon.password", Facepunch.CommandLine.GetSwitch("+rcon.password", "RCONPASSWORD")), "******");
			global::Bootstrap.WriteToLog("Command Line: " + str);
		}
		Interface.Initialize();
		int parentProcessId = Facepunch.CommandLine.GetSwitchInt("-parent-pid", 0);
		if (parentProcessId != 0)
		{
			try
			{
				SynchronizationContext syncContext = SynchronizationContext.Current;
				Process processById = Process.GetProcessById(parentProcessId);
				processById.EnableRaisingEvents = true;
				SendOrPostCallback <>9__1;
				processById.Exited += delegate(object _, EventArgs _)
				{
					SynchronizationContext syncContext = syncContext;
					SendOrPostCallback d;
					if ((d = <>9__1) == null)
					{
						d = (<>9__1 = delegate(object _)
						{
							global::Bootstrap.WriteToLog(string.Format("Parent process ID {0} exited. Exiting the server now...", parentProcessId));
							ConsoleSystem.Run(ConsoleSystem.Option.Server, "quit", Array.Empty<object>());
						});
					}
					syncContext.Post(d, null);
				};
				global::Bootstrap.WriteToLog(string.Format("Watching parent process ID {0}...", parentProcessId));
			}
			catch (ArgumentException)
			{
				global::Bootstrap.WriteToLog(string.Format("Parent process ID {0} has exited during boot! Exiting now...", parentProcessId));
				Rust.Application.Quit();
			}
		}
		global::UnityHookHandler.EnsureCreated();
	}

	// Token: 0x06005356 RID: 21334 RVA: 0x001DCE88 File Offset: 0x001DB088
	public static void Init_Systems()
	{
		Rust.Global.Init();
		Translate.Init();
		Integration integration = new Integration();
		integration.OnManifestUpdated += global::CpuAffinity.Apply;
		Facepunch.Application.Initialize(integration);
		Facepunch.Performance.GetMemoryUsage = (() => global::SystemInfoEx.systemMemoryUsed);
	}

	// Token: 0x06005357 RID: 21335 RVA: 0x001DCEE0 File Offset: 0x001DB0E0
	public static void Init_Config()
	{
		global::ConsoleNetwork.Init();
		ConsoleSystem.UpdateValuesFromCommandLine();
		ConsoleSystem.Run(ConsoleSystem.Option.Server, "server.readcfg", Array.Empty<object>());
		global::ServerUsers.Load();
		if (string.IsNullOrEmpty(ConVar.Server.server_id))
		{
			ConVar.Server.server_id = Guid.NewGuid().ToString("N");
			ConsoleSystem.Run(ConsoleSystem.Option.Server, "server.writecfg", Array.Empty<object>());
		}
		if (Facepunch.CommandLine.HasSwitch("-disable-server-occlusion"))
		{
			global::ServerOcclusion.OcclusionEnabled = false;
			global::ServerOcclusion.OcclusionIncludeRocks = false;
		}
		if (Facepunch.CommandLine.HasSwitch("-disable-server-occlusion-rocks"))
		{
			global::ServerOcclusion.OcclusionIncludeRocks = false;
		}
		if (Facepunch.CommandLine.HasSwitch("-enable-new-server-occlusion-groups"))
		{
			global::ServerOcclusion.DisableNewOcclusionGroups = false;
		}
		Facepunch.Rust.HttpManager.UpdateMaxConnections();
		if (!Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling_persist)
		{
			Facepunch.Rust.Profiling.RuntimeProfiler.Disable();
		}
		if (!Facepunch.CommandLine.HasSwitch("-disableconsolelog"))
		{
			ConsoleSystem.loggingEnabled = true;
		}
		ConsoleSystem.IdentityDirectory = ConVar.Server.rootFolder;
	}

	// Token: 0x06005358 RID: 21336 RVA: 0x001DCFB4 File Offset: 0x001DB1B4
	public static void NetworkInitRaknet()
	{
		Network.Net.sv = new Facepunch.Network.Raknet.Server();
	}

	// Token: 0x06005359 RID: 21337 RVA: 0x001DCFC0 File Offset: 0x001DB1C0
	public static void NetworkInitSteamworks(bool enableSteamDatagramRelay)
	{
		Network.Net.sv = new SteamNetworking.Server(enableSteamDatagramRelay);
	}

	// Token: 0x0600535A RID: 21338 RVA: 0x001DCFD0 File Offset: 0x001DB1D0
	private IEnumerator Start()
	{
		global::Bootstrap.WriteToLog("Bootstrap Startup");
		global::Bootstrap.EarlyInitialize();
		BenchmarkTimer.Enabled = Facepunch.Utility.CommandLine.Full.Contains("+autobench");
		Stopwatch timer = BenchmarkTimer.Get("bootstrap");
		Stopwatch stopwatch = timer;
		if (stopwatch != null)
		{
			stopwatch.Start();
		}
		if (!UnityEngine.Application.isEditor)
		{
			BuildInfo buildInfo = BuildInfo.Current;
			if ((buildInfo.Scm.Branch == null || !(buildInfo.Scm.Branch == "experimental/release")) && !(buildInfo.Scm.Branch == "release"))
			{
				ExceptionReporter.InitializeFromUrl("https://0654eb77d1e04d6babad83201b6b6b95:d2098f1d15834cae90501548bd5dbd0d@sentry.io/1836389");
			}
			else
			{
				ExceptionReporter.InitializeFromUrl("https://83df169465e84da091c1a3cd2fbffeee:3671b903f9a840ecb68411cf946ab9b6@sentry.io/51080");
			}
			bool flag = Facepunch.Utility.CommandLine.Full.Contains("-official") || Facepunch.Utility.CommandLine.Full.Contains("-server.official") || Facepunch.Utility.CommandLine.Full.Contains("+official") || Facepunch.Utility.CommandLine.Full.Contains("+server.official");
			bool flag2 = Facepunch.Utility.CommandLine.Full.Contains("-stats") || Facepunch.Utility.CommandLine.Full.Contains("-server.stats") || Facepunch.Utility.CommandLine.Full.Contains("+stats") || Facepunch.Utility.CommandLine.Full.Contains("+server.stats");
			ExceptionReporter.Disabled = (!flag || !flag2);
		}
		BenchmarkTimer.Scope scope;
		if (AssetBundleBackend.Enabled)
		{
			AssetBundleBackend newBackend = new AssetBundleBackend();
			using (BenchmarkTimer.Measure("bootstrap;bundles"))
			{
				yield return base.StartCoroutine(global::Bootstrap.LoadingUpdate(this.openingBundles));
				newBackend.Load("Bundles/Bundles");
				FileSystem.Backend = newBackend;
			}
			scope = default(BenchmarkTimer.Scope);
			if (FileSystem.Backend.isError)
			{
				this.ThrowError(FileSystem.Backend.loadingError);
				yield break;
			}
			using (BenchmarkTimer.Measure("bootstrap;bundlesindex"))
			{
				newBackend.BuildFileIndex();
			}
			while (!FileSystem.Backend.isError)
			{
				float assetSceneProgress = newBackend.GetAssetSceneProgress("AssetScene-bootstrap");
				if (assetSceneProgress >= 1f)
				{
					newBackend = null;
					goto IL_2EA;
				}
				yield return base.StartCoroutine(global::Bootstrap.LoadingUpdate(string.Format("Loading Menu Prefabs {0:0.0}%", assetSceneProgress * 100f)));
			}
			this.ThrowError(FileSystem.Backend.loadingError);
			yield break;
		}
		IL_2EA:
		if (FileSystem.Backend.isError)
		{
			this.ThrowError(FileSystem.Backend.loadingError);
			yield break;
		}
		if (!UnityEngine.Application.isEditor)
		{
			global::Bootstrap.WriteToLog(global::SystemInfoGeneralText.currentInfo);
		}
		UnityEngine.Texture.SetGlobalAnisotropicFilteringLimits(1, 16);
		if (global::Bootstrap.isErrored)
		{
			yield break;
		}
		using (BenchmarkTimer.Measure("bootstrap;gamemanifest"))
		{
			yield return base.StartCoroutine(global::Bootstrap.LoadingUpdate("Loading Game Manifest"));
			global::GameManifest.Load();
			yield return base.StartCoroutine(global::Bootstrap.LoadingUpdate("DONE!"));
		}
		scope = default(BenchmarkTimer.Scope);
		using (BenchmarkTimer.Measure("bootstrap;selfcheck"))
		{
			yield return base.StartCoroutine(global::Bootstrap.LoadingUpdate("Running Self Check"));
			global::SelfCheck.Run();
		}
		scope = default(BenchmarkTimer.Scope);
		if (global::Bootstrap.isErrored)
		{
			yield break;
		}
		yield return base.StartCoroutine(global::Bootstrap.LoadingUpdate("Bootstrap Tier0"));
		using (BenchmarkTimer.Measure("bootstrap;tier0"))
		{
			global::Bootstrap.Init_Tier0();
		}
		using (BenchmarkTimer.Measure("bootstrap;commandlinevalues"))
		{
			ConsoleSystem.UpdateValuesFromCommandLine();
		}
		yield return base.StartCoroutine(global::Bootstrap.LoadingUpdate("Bootstrap Systems"));
		using (BenchmarkTimer.Measure("bootstrap;init_systems"))
		{
			global::Bootstrap.Init_Systems();
		}
		yield return base.StartCoroutine(global::Bootstrap.LoadingUpdate("Bootstrap Config"));
		using (BenchmarkTimer.Measure("bootstrap;init_config"))
		{
			global::Bootstrap.Init_Config();
		}
		using (BenchmarkTimer.Measure("bootstrap;commandlinevalues2"))
		{
			ConsoleSystem.UpdateValuesFromCommandLine();
		}
		if (global::Bootstrap.isErrored)
		{
			yield break;
		}
		yield return base.StartCoroutine(global::Bootstrap.LoadingUpdate("Loading Items"));
		using (BenchmarkTimer.Measure("bootstrap;itemmanager"))
		{
			global::ItemManager.Initialize();
		}
		if (global::Bootstrap.isErrored)
		{
			yield break;
		}
		yield return base.StartCoroutine(this.DedicatedServerStartup());
		Stopwatch stopwatch2 = timer;
		if (stopwatch2 != null)
		{
			stopwatch2.Stop();
		}
		global::GameManager.Destroy(base.gameObject, 0f);
		yield break;
		yield break;
	}

	// Token: 0x0600535B RID: 21339 RVA: 0x001DCFE0 File Offset: 0x001DB1E0
	private IEnumerator DedicatedServerStartup()
	{
		Rust.Application.isLoading = true;
		UnityEngine.Application.backgroundLoadingPriority = UnityEngine.ThreadPriority.High;
		global::Bootstrap.WriteToLog("Skinnable Warmup");
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		global::GameManifest.LoadAssets();
		global::Bootstrap.WriteToLog("Initializing Nexus");
		yield return base.StartCoroutine(global::Bootstrap.StartNexusServer());
		global::Bootstrap.WriteToLog("Loading Scene");
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		UnityEngine.Physics.defaultSolverIterations = 3;
		int @int = PlayerPrefs.GetInt("UnityGraphicsQuality");
		QualitySettings.SetQualityLevel(0);
		PlayerPrefs.SetInt("UnityGraphicsQuality", @int);
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		UnityEngine.Object.DontDestroyOnLoad(global::GameManager.server.CreatePrefab("assets/bundled/prefabs/system/server_console.prefab", true));
		this.StartupShared();
		global::World.InitSize(ConVar.Server.worldsize);
		global::World.InitSeed(ConVar.Server.seed);
		global::World.InitSalt(ConVar.Server.salt);
		global::World.Url = ConVar.Server.levelurl;
		global::World.Transfer = ConVar.Server.leveltransfer;
		yield return global::LevelManager.LoadLevelAsync(ConVar.Server.level, true, true);
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return base.StartCoroutine(global::FileSystem_Warmup.Run(new Action<string>(global::Bootstrap.WriteToLog), "Asset Warmup ({0}/{1})", default(CancellationToken)));
		yield return base.StartCoroutine(global::Bootstrap.StartServer(!Facepunch.CommandLine.HasSwitch("-skipload"), "", false));
		if (!UnityEngine.Object.FindObjectOfType<global::Performance>())
		{
			UnityEngine.Object.DontDestroyOnLoad(global::GameManager.server.CreatePrefab("assets/bundled/prefabs/system/performance.prefab", true));
		}
		Rust.GC.Collect();
		Rust.Application.isLoading = false;
		yield break;
	}

	// Token: 0x0600535C RID: 21340 RVA: 0x001DCFF0 File Offset: 0x001DB1F0
	private static void EnsureRootFolderCreated()
	{
		try
		{
			Directory.CreateDirectory(ConVar.Server.rootFolder);
		}
		catch (Exception arg)
		{
			UnityEngine.Debug.LogWarning(string.Format("Failed to automatically create the save directory: {0}\n\n{1}", ConVar.Server.rootFolder, arg));
		}
	}

	// Token: 0x0600535D RID: 21341 RVA: 0x001DD034 File Offset: 0x001DB234
	public static IEnumerator StartNexusServer()
	{
		global::Bootstrap.EnsureRootFolderCreated();
		yield return global::NexusServer.Initialize();
		if (global::NexusServer.FailedToStart)
		{
			UnityEngine.Debug.LogError("Nexus server failed to start, terminating");
			Rust.Application.Quit();
		}
		yield break;
	}

	// Token: 0x0600535E RID: 21342 RVA: 0x001DD03C File Offset: 0x001DB23C
	public static IEnumerator StartServer(bool doLoad, string saveFileOverride, bool allowOutOfDateSaves)
	{
		float timeScale = UnityEngine.Time.timeScale;
		if (ConVar.Time.pausewhileloading)
		{
			UnityEngine.Time.timeScale = 0f;
		}
		Facepunch.RCon.Initialize();
		global::BaseEntity.Query.Server = new global::BaseEntity.Query.EntityTree(8096f);
		global::Bootstrap.EnsureRootFolderCreated();
		if (SingletonComponent<global::WorldSetup>.Instance)
		{
			yield return SingletonComponent<global::WorldSetup>.Instance.StartCoroutine(SingletonComponent<global::WorldSetup>.Instance.InitCoroutine(default(CancellationToken)));
		}
		if (SingletonComponent<global::DynamicNavMesh>.Instance && SingletonComponent<global::DynamicNavMesh>.Instance.enabled && !Rust.Ai.AiManager.nav_disable)
		{
			yield return SingletonComponent<global::DynamicNavMesh>.Instance.StartCoroutine(SingletonComponent<global::DynamicNavMesh>.Instance.UpdateNavMeshAndWait());
		}
		if (SingletonComponent<Rust.Ai.AiManager>.Instance && SingletonComponent<Rust.Ai.AiManager>.Instance.enabled)
		{
			SingletonComponent<Rust.Ai.AiManager>.Instance.Initialize();
			if (!Rust.Ai.AiManager.nav_disable && ConVar.AI.npc_enable && global::TerrainMeta.Path != null)
			{
				foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
				{
					if (monumentInfo.HasNavmesh)
					{
						yield return monumentInfo.StartCoroutine(monumentInfo.GetMonumentNavMesh().UpdateNavMeshAndWait());
					}
				}
				List<global::MonumentInfo>.Enumerator enumerator = default(List<global::MonumentInfo>.Enumerator);
				HashSet<GameObject> roots;
				if (global::TerrainMeta.Path && global::World.SpawnedPrefabs.TryGetValue("Dungeon", out roots))
				{
					global::DungeonNavmesh dungeonNavmesh = new GameObject("DungeonGridNavMesh").AddComponent<global::DungeonNavmesh>();
					dungeonNavmesh.NavMeshCollectGeometry = NavMeshCollectGeometry.PhysicsColliders;
					dungeonNavmesh.LayerMask = 65537;
					yield return dungeonNavmesh.StartCoroutine(dungeonNavmesh.UpdateNavMeshAndWait(roots));
				}
				else
				{
					UnityEngine.Debug.LogWarning("Failed to find DungeonGridRoot, NOT generating Dungeon navmesh");
				}
				HashSet<GameObject> roots2;
				if (global::TerrainMeta.Path && global::World.SpawnedPrefabs.TryGetValue("DungeonBase", out roots2))
				{
					global::DungeonNavmesh dungeonNavmesh2 = new GameObject("DungeonBaseNavMesh").AddComponent<global::DungeonNavmesh>();
					dungeonNavmesh2.NavmeshResolutionModifier = 0.3f;
					dungeonNavmesh2.NavMeshCollectGeometry = NavMeshCollectGeometry.PhysicsColliders;
					dungeonNavmesh2.LayerMask = 65537;
					yield return dungeonNavmesh2.StartCoroutine(dungeonNavmesh2.UpdateNavMeshAndWait(roots2));
				}
				else
				{
					UnityEngine.Debug.LogWarning("Failed to find DungeonBaseRoot , NOT generating Dungeon navmesh");
				}
				global::GenerateDungeonBase.SetupAI();
			}
		}
		UnityEngine.Object.DontDestroyOnLoad(global::GameManager.server.CreatePrefab("assets/bundled/prefabs/system/shared.prefab", true));
		GameObject gameObject = global::GameManager.server.CreatePrefab("assets/bundled/prefabs/system/server.prefab", true);
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		global::ServerMgr serverMgr = gameObject.GetComponent<global::ServerMgr>();
		bool saveWasLoaded = serverMgr.Initialize(doLoad, saveFileOverride, allowOutOfDateSaves, false);
		yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(0.1f);
		global::SaveRestore.InitializeEntityLinks();
		yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(0.1f);
		global::SaveRestore.InitializeEntitySupports();
		yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(0.1f);
		global::SaveRestore.InitializeEntityConditionals();
		yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(0.1f);
		global::SaveRestore.GetSaveCache();
		yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(0.1f);
		global::BaseGameMode.CreateGameMode("");
		yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(0.1f);
		global::MissionManifest.Get();
		yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(0.1f);
		if (ConVar.Clan.enabled)
		{
			global::Bootstrap.<>c__DisplayClass22_0 CS$<>8__locals1 = new global::Bootstrap.<>c__DisplayClass22_0();
			global::ClanManager clanManager = global::ClanManager.ServerInstance;
			if (clanManager == null)
			{
				UnityEngine.Debug.LogError("ClanManager was not spawned!");
				Rust.Application.Quit();
				yield break;
			}
			CS$<>8__locals1.initializeTask = clanManager.Initialize();
			yield return new WaitUntil(() => CS$<>8__locals1.initializeTask.IsCompleted);
			CS$<>8__locals1.initializeTask.Wait();
			clanManager.LoadClanInfoForSleepers();
			CS$<>8__locals1 = null;
			clanManager = null;
		}
		yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(0.1f);
		if (global::ServerOcclusion.OcclusionEnabled)
		{
			global::ServerOcclusion.SetupGrid();
		}
		yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(0.1f);
		if (global::NexusServer.Started)
		{
			global::NexusServer.UploadMapImage(false);
			if (saveWasLoaded)
			{
				global::NexusServer.RestoreUnsavedState();
			}
			global::NexusServer.ZoneClient.StartListening();
		}
		if (ConVar.Server.autoUploadMap)
		{
			Task uploadTask = global::MapUploader.UploadMap();
			while (!uploadTask.IsCompleted)
			{
				yield return null;
			}
			if (!uploadTask.IsCompletedSuccessfully)
			{
				UnityEngine.Debug.LogError("Failed to upload map file:");
				UnityEngine.Debug.LogException(uploadTask.Exception);
			}
			uploadTask = null;
		}
		serverMgr.OpenConnection(true);
		CompanionServer.Server.Initialize(false);
		if (ConVar.Server.autoUploadMapImages && CompanionServer.Handlers.Map.ImageData != null)
		{
			global::MapUploader.UploadMapImage(CompanionServer.Handlers.Map.ImageData);
		}
		using (BenchmarkTimer.Measure("Boombox.LoadStations"))
		{
			global::BoomBox.LoadStations();
		}
		global::RustEmojiLibrary.FindAllServerEmoji();
		if (ConVar.Time.pausewhileloading)
		{
			UnityEngine.Time.timeScale = timeScale;
		}
		global::Bootstrap.WriteToLog("Server startup complete");
		Rust.Application.isServerStarted = true;
		yield break;
		yield break;
	}

	// Token: 0x0600535F RID: 21343 RVA: 0x001DD05C File Offset: 0x001DB25C
	private void StartupShared()
	{
		Interface.CallHook("InitLogging");
		global::ItemManager.Initialize();
	}

	// Token: 0x06005360 RID: 21344 RVA: 0x001DD070 File Offset: 0x001DB270
	public bool RetrySteam()
	{
		return Facepunch.CommandLine.HasSwitch("-nosteam") || !PlatformService.Initialize(global::RustPlatformHooks.Instance);
	}

	// Token: 0x06005361 RID: 21345 RVA: 0x001DD090 File Offset: 0x001DB290
	public void ThrowError(string error)
	{
		global::Bootstrap.isErrored = true;
	}

	// Token: 0x06005362 RID: 21346 RVA: 0x001DD098 File Offset: 0x001DB298
	public void ClearError()
	{
		global::Bootstrap.isErrored = false;
	}

	// Token: 0x06005363 RID: 21347 RVA: 0x001DD0A0 File Offset: 0x001DB2A0
	public void ThrowSteamError()
	{
		global::Bootstrap.isErrored = true;
	}

	// Token: 0x06005364 RID: 21348 RVA: 0x001DD0A8 File Offset: 0x001DB2A8
	public void ExitGame()
	{
		UnityEngine.Debug.Log("Exiting due to Exit Game button on bootstrap error panel");
		Rust.Application.Quit();
	}

	// Token: 0x06005365 RID: 21349 RVA: 0x001DD0BC File Offset: 0x001DB2BC
	public static IEnumerator LoadingUpdate(Translate.Phrase phrase)
	{
		if (!SingletonComponent<global::Bootstrap>.Instance)
		{
			yield break;
		}
		SingletonComponent<global::Bootstrap>.Instance.currentLoadingPhrase = phrase;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield break;
	}

	// Token: 0x06005366 RID: 21350 RVA: 0x001DD0CC File Offset: 0x001DB2CC
	public static void WriteToLog(string str)
	{
		if (global::Bootstrap.lastWrittenValue == str)
		{
			return;
		}
		DebugEx.Log(str, StackTraceLogType.None);
		global::Bootstrap.lastWrittenValue = str;
	}

	// Token: 0x06005367 RID: 21351 RVA: 0x001DD0EC File Offset: 0x001DB2EC
	private static void EarlyInitialize()
	{
	}

	// Token: 0x0400412A RID: 16682
	internal static bool bootstrapInitRun;

	// Token: 0x0400412B RID: 16683
	public static bool isErrored;

	// Token: 0x0400412C RID: 16684
	public Translate.Phrase currentLoadingPhrase;

	// Token: 0x0400412D RID: 16685
	public CanvasGroup BootstrapUiCanvas;

	// Token: 0x0400412E RID: 16686
	public GameObject errorPanel;

	// Token: 0x0400412F RID: 16687
	public RustText errorText;

	// Token: 0x04004130 RID: 16688
	public RustText statusText;

	// Token: 0x04004131 RID: 16689
	private Translate.Phrase openingBundles = new Translate.Phrase("bootstrap.openingbundles", "Opening Bundles");

	// Token: 0x04004132 RID: 16690
	private static string lastWrittenValue;
}
