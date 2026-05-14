using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using CompanionServer;
using ConVar;
using Facepunch;
using Facepunch.Math;
using Facepunch.Models;
using Facepunch.Network;
using Facepunch.Ping;
using Facepunch.Rust;
using Facepunch.Rust.Profiling;
using Ionic.Crc;
using Network;
using Network.Visibility;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Ai.Gen2;
using Steamworks;
using UnityEngine;

// Token: 0x02000F97 RID: 3991
public class ServerMgr : SingletonComponent<global::ServerMgr>, IServerCallback
{
	// Token: 0x1700083A RID: 2106
	// (get) Token: 0x060068A5 RID: 26789 RVA: 0x0025ED98 File Offset: 0x0025CF98
	// (set) Token: 0x060068A6 RID: 26790 RVA: 0x0025EDA0 File Offset: 0x0025CFA0
	public bool runFrameUpdate { get; private set; }

	// Token: 0x1700083B RID: 2107
	// (get) Token: 0x060068A7 RID: 26791 RVA: 0x0025EDAC File Offset: 0x0025CFAC
	// (set) Token: 0x060068A8 RID: 26792 RVA: 0x0025EDB4 File Offset: 0x0025CFB4
	public static int FrameCount { get; private set; }

	// Token: 0x060068A9 RID: 26793 RVA: 0x0025EDBC File Offset: 0x0025CFBC
	public bool Initialize(bool loadSave = true, string saveFile = "", bool allowOutOfDateSaves = false, bool skipInitialSpawn = false)
	{
		Interface.CallHook("OnServerInitialize");
		this.persistance = new global::UserPersistance(ConVar.Server.rootFolder);
		this.playerStateManager = new global::PlayerStateManager(this.persistance);
		global::TutorialIsland.GenerateIslandSpawnPoints(true);
		global::BasePlayer.InitInternalState(32);
		global::TriggerParent.InitInternalState();
		if (SingletonComponent<global::SpawnHandler>.Instance)
		{
			using (TimeWarning.New("SpawnHandler.UpdateDistributions", 0))
			{
				SingletonComponent<global::SpawnHandler>.Instance.UpdateDistributions();
			}
		}
		if (loadSave)
		{
			global::World.LoadedFromSave = true;
			skipInitialSpawn = (global::World.LoadedFromSave = global::SaveRestore.Load(saveFile, allowOutOfDateSaves));
		}
		else
		{
			global::SaveRestore.SaveCreatedTime = DateTime.UtcNow;
			global::World.LoadedFromSave = false;
		}
		if (!global::World.LoadedFromSave)
		{
			global::SaveRestore.SpawnMapEntities(global::SaveRestore.FindMapEntities());
		}
		global::SaveRestore.InitializeWipeId();
		if (SingletonComponent<global::SpawnHandler>.Instance)
		{
			if (!skipInitialSpawn)
			{
				using (TimeWarning.New("SpawnHandler.InitialSpawn", 200))
				{
					SingletonComponent<global::SpawnHandler>.Instance.InitialSpawn();
				}
			}
			using (TimeWarning.New("SpawnHandler.StartSpawnTick", 200))
			{
				SingletonComponent<global::SpawnHandler>.Instance.StartSpawnTick();
			}
		}
		this.CreateImportantEntities();
		this.auth = base.GetComponent<global::ConnectionAuth>();
		Facepunch.Rust.Analytics.StartForServer();
		return global::World.LoadedFromSave;
	}

	// Token: 0x060068AA RID: 26794 RVA: 0x0025EF18 File Offset: 0x0025D118
	public void OpenConnection(bool useSteamServer = true)
	{
		if (ConVar.Server.queryport <= 0 || ConVar.Server.queryport == ConVar.Server.port)
		{
			ConVar.Server.queryport = Math.Max(ConVar.Server.port, Facepunch.RCon.Port) + 1;
		}
		Network.Net.sv.ip = ConVar.Server.ip;
		Network.Net.sv.port = ConVar.Server.port;
		Network.Net.sv.encryption = ConVar.Server.encryption;
		Facepunch.Models.Manifest manifest = Facepunch.Application.Manifest;
		int? num;
		if (manifest == null)
		{
			num = null;
		}
		else
		{
			FeaturesInfo features = manifest.Features;
			num = ((features != null) ? new int?(features.MinimumSecureEncryption) : null);
		}
		int num2 = num ?? 2;
		if (Facepunch.CommandLine.HasSwitch("-insecure"))
		{
			Network.Net.sv.secure = false;
			Network.Net.sv.encryption = Mathf.Clamp(ConVar.Server.encryption, 0, 1);
		}
		if (Network.Net.sv.secure && Network.Net.sv.encryption < num2)
		{
			UnityEngine.Debug.LogWarning(string.Format("A server requires a minimum 'encryption' value of {0} to be secure and visible in the server browser. To remain secure, increase your 'encryption' convar to {1} and restart your server.", num2, num2));
			Network.Net.sv.secure = false;
		}
		if (useSteamServer)
		{
			this.StartSteamServer();
		}
		else
		{
			PlatformService.Instance.Initialize(global::RustPlatformHooks.Instance);
		}
		if (!Network.Net.sv.Start(this))
		{
			UnityEngine.Debug.LogWarning("Couldn't Start Server.");
			this.CloseConnection();
			return;
		}
		Network.Net.sv.cryptography = new global::NetworkCryptographyServer();
		global::EACServer.DoStartup();
		base.InvokeRepeating("DoTick", 1f, 1f / (float)ConVar.Server.tickrate);
		base.InvokeRepeating("DoHeartbeat", 1f, 1f);
		this.runFrameUpdate = true;
		ConsoleSystem.OnReplicatedVarChanged += global::ServerMgr.OnReplicatedVarChanged;
		Interface.CallHook("IOnServerInitialized");
	}

	// Token: 0x060068AB RID: 26795 RVA: 0x0025F0D0 File Offset: 0x0025D2D0
	public void CloseConnection()
	{
		if (this.persistance != null)
		{
			this.persistance.Dispose();
			this.persistance = null;
		}
		global::EACServer.DoShutdown();
		Facepunch.Rust.Analytics.ShutdownForServer();
		Network.Net.sv.callbackHandler = null;
		using (TimeWarning.New("sv.Stop", 0))
		{
			Network.Net.sv.Stop("Shutting Down");
		}
		using (TimeWarning.New("RCon.Shutdown", 0))
		{
			Facepunch.RCon.Shutdown();
		}
		using (TimeWarning.New("PlatformService.Shutdown", 0))
		{
			try
			{
				IPlatformService instance = PlatformService.Instance;
				if (instance != null)
				{
					instance.Shutdown();
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
		}
		using (TimeWarning.New("CompanionServer.Shutdown", 0))
		{
			CompanionServer.Server.Shutdown();
		}
		using (TimeWarning.New("NexusServer.Shutdown", 0))
		{
			global::NexusServer.Shutdown();
		}
		using (TimeWarning.New("ServerOcclusion.Dispose", 0))
		{
			if (global::ServerOcclusion.OcclusionEnabled)
			{
				global::ServerOcclusion.Dispose();
			}
		}
		ConsoleSystem.OnReplicatedVarChanged -= global::ServerMgr.OnReplicatedVarChanged;
		global::BasePlayer.DisposeInternalState();
		global::TriggerParent.DisposeInternalState();
	}

	// Token: 0x060068AC RID: 26796 RVA: 0x0025F250 File Offset: 0x0025D450
	private void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		this.CloseConnection();
	}

	// Token: 0x060068AD RID: 26797 RVA: 0x0025F260 File Offset: 0x0025D460
	private void OnApplicationQuit()
	{
		Rust.Application.isQuitting = true;
		this.CloseConnection();
	}

	// Token: 0x060068AE RID: 26798 RVA: 0x0025F270 File Offset: 0x0025D470
	private void CreateImportantEntities()
	{
		this.CreateImportantEntity<global::EnvSync>("assets/bundled/prefabs/system/net_env.prefab", default(Vector3));
		this.CreateImportantEntity<global::CommunityEntity>("assets/bundled/prefabs/system/server/community.prefab", default(Vector3));
		this.CreateImportantEntity<global::ResourceDepositManager>("assets/bundled/prefabs/system/server/resourcedepositmanager.prefab", default(Vector3));
		this.CreateImportantEntity<global::RelationshipManager>("assets/bundled/prefabs/system/server/relationship_manager.prefab", default(Vector3));
		if (ConVar.Clan.enabled)
		{
			this.CreateImportantEntity<global::ClanManager>("assets/bundled/prefabs/system/server/clan_manager.prefab", default(Vector3));
		}
		this.CreateImportantEntity<global::TreeManager>("assets/bundled/prefabs/system/tree_manager.prefab", default(Vector3));
		this.CreateImportantEntity<global::GlobalNetworkHandler>("assets/bundled/prefabs/system/net_global.prefab", default(Vector3));
		this.CreateImportantEntity<global::CopyPasteEntity>("assets/bundled/prefabs/system/copy_paste.prefab", default(Vector3));
		this.CreateImportantEntity<global::BuriedItems>("assets/bundled/prefabs/system/server/buried_items.prefab", default(Vector3));
		this.CreateDeepSea();
	}

	// Token: 0x060068AF RID: 26799 RVA: 0x0025F340 File Offset: 0x0025D540
	public void CreateDeepSea()
	{
		this.CreateImportantEntity<global::DeepSeaManager>("assets/bundled/prefabs/system/deep_sea_manager.prefab", global::DeepSeaManager.DeepSeaBounds.center);
		if (!ConVar.DeepSea.enabled)
		{
			ConVar.Physics.SetBounds(ConVar.Physics.DeepSeaDisabledBounds);
			return;
		}
		ConVar.Physics.SetBounds(ConVar.Physics.DeepSeaEnabledBounds);
	}

	// Token: 0x060068B0 RID: 26800 RVA: 0x0025F374 File Offset: 0x0025D574
	public void CreateImportantEntity<T>(string prefabName, Vector3 position = default(Vector3)) where T : global::BaseEntity
	{
		if (global::BaseNetworkable.serverEntities.OfType<T>().FirstOrDefault<T>())
		{
			return;
		}
		UnityEngine.Debug.LogWarning("Missing " + typeof(T).Name + " - creating");
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(prefabName, position, default(Quaternion), true);
		if (baseEntity == null)
		{
			UnityEngine.Debug.LogWarning("Couldn't create");
			return;
		}
		baseEntity.Spawn();
	}

	// Token: 0x060068B1 RID: 26801 RVA: 0x0025F3F4 File Offset: 0x0025D5F4
	private void StartSteamServer()
	{
		PlatformService.Instance.Initialize(global::RustPlatformHooks.Instance);
		base.InvokeRepeating("UpdateServerInformation", 2f, 30f);
		base.InvokeRepeating("UpdateItemDefinitions", 10f, 3600f);
		DebugEx.Log("SteamServer Initialized", StackTraceLogType.None);
	}

	// Token: 0x060068B2 RID: 26802 RVA: 0x0025F448 File Offset: 0x0025D648
	private void UpdateItemDefinitions()
	{
		UnityEngine.Debug.Log("Checking for new Steam Item Definitions..");
		PlatformService.Instance.RefreshItemDefinitions();
	}

	// Token: 0x060068B3 RID: 26803 RVA: 0x0025F460 File Offset: 0x0025D660
	internal void OnValidateAuthTicketResponse(ulong SteamId, ulong OwnerId, global::AuthResponse Status)
	{
		if (global::Auth_Steam.ValidateConnecting(SteamId, OwnerId, Status))
		{
			return;
		}
		Network.Connection connection = Network.Net.sv.connections.FirstOrDefault((Network.Connection x) => x.userid == SteamId);
		if (connection == null)
		{
			UnityEngine.Debug.LogWarning(string.Format("Steam gave us a {0} ticket response for unconnected id {1}", Status, SteamId));
			return;
		}
		if (Status == global::AuthResponse.OK)
		{
			UnityEngine.Debug.LogWarning(string.Format("Steam gave us a 'ok' ticket response for already connected id {0}", SteamId));
			return;
		}
		if (Status == global::AuthResponse.TimedOut)
		{
			return;
		}
		if ((Status == global::AuthResponse.PublisherBanned || Status == global::AuthResponse.VACBanned) && !this.bannedPlayerNotices.Contains(SteamId))
		{
			Interface.CallHook("IOnPlayerBanned", connection, Status);
			global::ConsoleNetwork.BroadcastToAllClients("chat.add", new object[]
			{
				2,
				0,
				"<color=#fff>SERVER</color> Kicking " + connection.username.EscapeRichText(false) + " (banned by anticheat)"
			});
			this.bannedPlayerNotices.Add(SteamId);
		}
		UnityEngine.Debug.Log(string.Format("Kicking {0}/{1}/{2} (Steam Status \"{3}\")", new object[]
		{
			connection.ipaddress,
			connection.userid,
			connection.username,
			Status.ToString()
		}));
		connection.authStatusSteam = Status.ToString();
		Network.Net.sv.Kick(connection, "Steam: " + Status.ToString(), false);
	}

	// Token: 0x1700083C RID: 2108
	// (get) Token: 0x060068B4 RID: 26804 RVA: 0x0025F5E8 File Offset: 0x0025D7E8
	public int AvailableSlots
	{
		get
		{
			return ConVar.Server.maxplayers - global::BasePlayer.activePlayerList.Count - this.connectionQueue.ReservedCount;
		}
	}

	// Token: 0x060068B5 RID: 26805 RVA: 0x0025F608 File Offset: 0x0025D808
	private void Update()
	{
		if (!this.runFrameUpdate)
		{
			return;
		}
		this.updateTimer.Restart();
		global::ServerMgr.FrameCount = UnityEngine.Time.frameCount;
		Facepunch.Models.Manifest manifest = Facepunch.Application.Manifest;
		if (manifest != null && manifest.Features.ServerAnalytics)
		{
			try
			{
				Facepunch.Rust.PerformanceLogging.server.OnFrame();
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
		}
		using (TimeWarning.New("ServerMgr.Update", 500))
		{
			try
			{
				using (TimeWarning.New("EACServer.DoUpdate", 100))
				{
					global::EACServer.DoUpdate();
				}
			}
			catch (Exception exception2)
			{
				UnityEngine.Debug.LogWarning("Server Exception: EACServer.DoUpdate");
				UnityEngine.Debug.LogException(exception2, this);
			}
			try
			{
				using (TimeWarning.New("BuriedItems.DoUpdate", 100))
				{
					if (global::BuriedItems.Instance)
					{
						global::BuriedItems.Instance.DoUpdate();
					}
				}
			}
			catch (Exception exception3)
			{
				UnityEngine.Debug.LogWarning("Server Exception: BuriedItems.DoUpdate");
				UnityEngine.Debug.LogException(exception3, this);
			}
			try
			{
				using (TimeWarning.New("PlatformService.Update", 100))
				{
					PlatformService.Instance.Update();
				}
			}
			catch (Exception exception4)
			{
				UnityEngine.Debug.LogWarning("Server Exception: Platform Service Update");
				UnityEngine.Debug.LogException(exception4, this);
			}
			try
			{
				using (TimeWarning.New("BaseMountable.PlayerSyncCycle", 0))
				{
					global::BaseMountable.PlayerSyncCycle();
				}
			}
			catch (Exception exception5)
			{
				UnityEngine.Debug.LogWarning("Server Exception: BaseMountable Player Sync Cycle");
				UnityEngine.Debug.LogException(exception5, this);
			}
			try
			{
				using (TimeWarning.New("Net.sv.Cycle", 100))
				{
					this.methodTimer.Restart();
					Network.Net.sv.Cycle();
					Facepunch.Rust.Profiling.RuntimeProfiler.Net_Cycle = this.methodTimer.Elapsed;
				}
			}
			catch (Exception exception6)
			{
				UnityEngine.Debug.LogWarning("Server Exception: Network Cycle");
				UnityEngine.Debug.LogException(exception6, this);
			}
			try
			{
				using (TimeWarning.New("ServerBuildingManager.Cycle", 0))
				{
					global::BuildingManager.server.Cycle();
				}
			}
			catch (Exception exception7)
			{
				UnityEngine.Debug.LogWarning("Server Exception: Building Manager");
				UnityEngine.Debug.LogException(exception7, this);
			}
			try
			{
				using (TimeWarning.New("BasePlayer.ServerCycle", 0))
				{
					bool batchsynctransforms = ConVar.Physics.batchsynctransforms;
					bool autosynctransforms = ConVar.Physics.autosynctransforms;
					if (batchsynctransforms && autosynctransforms)
					{
						UnityEngine.Physics.autoSyncTransforms = false;
					}
					if (!UnityEngine.Physics.autoSyncTransforms)
					{
						this.methodTimer.Restart();
						UnityEngine.Physics.SyncTransforms();
						Facepunch.Rust.Profiling.RuntimeProfiler.Physics_SyncTransforms = this.methodTimer.Elapsed;
					}
					try
					{
						using (TimeWarning.New("CameraRendererManager.Tick", 100))
						{
							CompanionServer.CameraRendererManager instance = SingletonComponent<CompanionServer.CameraRendererManager>.Instance;
							if (instance != null)
							{
								this.methodTimer.Restart();
								instance.Tick();
								Facepunch.Rust.Profiling.RuntimeProfiler.Companion_Tick = this.methodTimer.Elapsed;
							}
						}
					}
					catch (Exception exception8)
					{
						UnityEngine.Debug.LogWarning("Server Exception: CameraRendererManager.Tick");
						UnityEngine.Debug.LogException(exception8, this);
					}
					this.methodTimer.Restart();
					global::BasePlayer.ServerCycle(UnityEngine.Time.deltaTime);
					Facepunch.Rust.Profiling.RuntimeProfiler.BasePlayer_ServerCycle = this.methodTimer.Elapsed;
					try
					{
						using (TimeWarning.New("FlameTurret.BudgetedUpdate", 0))
						{
							global::FlameTurret.updateFlameTurretQueueServer.RunQueue(0.25);
						}
					}
					catch (Exception exception9)
					{
						UnityEngine.Debug.LogWarning("Server Exception: FlameTurret.BudgetedUpdate");
						UnityEngine.Debug.LogException(exception9, this);
					}
					try
					{
						using (TimeWarning.New("AutoTurret.BudgetedUpdate.Scan", 0))
						{
							global::AutoTurret.updateAutoTurretScanQueue.RunList((double)global::AutoTurret.scan_budget_ms);
						}
					}
					catch (Exception exception10)
					{
						UnityEngine.Debug.LogWarning("Server Exception: AutoTurret.BudgetedUpdate.Scan");
						UnityEngine.Debug.LogException(exception10, this);
					}
					try
					{
						using (TimeWarning.New("AutoTurret.BudgetedUpdate.Ammo", 0))
						{
							global::AutoTurret.updateAutoTurretAmmoQueue.RunQueue((double)global::AutoTurret.ammo_update_ms);
						}
					}
					catch (Exception exception11)
					{
						UnityEngine.Debug.LogWarning("Server Exception: AutoTurret.BudgetedUpdate.Ammo");
						UnityEngine.Debug.LogException(exception11, this);
					}
					try
					{
						using (TimeWarning.New("AutoTurret.BudgetedUpdate.Tick", 0))
						{
							global::AutoTurret.updateTurretTick.RunQueue((double)global::AutoTurret.tick_update_ms);
						}
					}
					catch (Exception exception12)
					{
						UnityEngine.Debug.LogWarning("Server Exception: AutoTurret.BudgetedUpdate.Tick");
						UnityEngine.Debug.LogException(exception12, this);
					}
					try
					{
						using (TimeWarning.New("GunTrap.BudgetedUpdate", 0))
						{
							global::GunTrap.updateGunTrapWorkQueue.RunList((double)global::GunTrap.gun_trap_budget_ms);
						}
					}
					catch (Exception exception13)
					{
						UnityEngine.Debug.LogWarning("Server Exception: GunTrap.BudgetedUpdate");
						UnityEngine.Debug.LogException(exception13, this);
					}
					try
					{
						using (TimeWarning.New("BeeSwarmAI.BudgetedUpdate", 0))
						{
							global::BeeSwarmAI.updateBeeSwarmThink.RunQueue((double)global::BeeSwarmAI.think_budget_ms);
						}
					}
					catch (Exception exception14)
					{
						UnityEngine.Debug.LogWarning("Server Exception: BeeSwarmAI.BudgetedUpdate");
						UnityEngine.Debug.LogException(exception14, this);
					}
					try
					{
						using (TimeWarning.New("BaseFishingRod.BudgetedUpdate", 0))
						{
							global::BaseFishingRod.updateFishingRodQueue.RunQueue(1.0);
						}
					}
					catch (Exception exception15)
					{
						UnityEngine.Debug.LogWarning("Server Exception: BaseFishingRod.BudgetedUpdate");
						UnityEngine.Debug.LogException(exception15, this);
					}
					try
					{
						using (TimeWarning.New("DroppedItem.BudgetedUpdate", 0))
						{
							global::DroppedItem.underwaterStatusQueue.RunList((double)global::DroppedItem.underwater_drag_budget_ms);
						}
					}
					catch (Exception exception16)
					{
						UnityEngine.Debug.LogWarning("Server Exception: DroppedItem.BudgetedUpdate");
						UnityEngine.Debug.LogException(exception16, this);
					}
					try
					{
						using (TimeWarning.New("BaseOven.BudgetedUpdate", 0))
						{
							global::BaseOven.cookQueue.RunList((double)ConVar.Server.ovenCookBudgetMs);
						}
					}
					catch (Exception exception17)
					{
						UnityEngine.Debug.LogWarning("Server Exception: BaseOven.BudgetedUpdate");
						UnityEngine.Debug.LogException(exception17, this);
					}
					try
					{
						using (TimeWarning.New("ItemModFoodSpoiling.BudgetedUpdate", 0))
						{
							if (ConVar.Server.foodSpoiling)
							{
								global::ItemModFoodSpoiling.foodSpoilItems.RunList((double)ConVar.Server.foodSpoilingBudgetMs);
							}
						}
					}
					catch (Exception exception18)
					{
						UnityEngine.Debug.LogWarning("Server Exception: ItemModFoodSpoiling.BudgetedUpdate");
						UnityEngine.Debug.LogException(exception18, this);
					}
					try
					{
						using (TimeWarning.New("CCTV_RC.BudgetedUpdate", 0))
						{
							global::CCTV_RC.WorkQueue.RunList((double)global::CCTV_RC.inputBudgetMs);
						}
					}
					catch (Exception exception19)
					{
						UnityEngine.Debug.LogWarning("Server Exception: CCTV_RC.BudgetedUpdate");
						UnityEngine.Debug.LogException(exception19, this);
					}
					try
					{
						using (TimeWarning.New("ElectricBattery.DischargeQueue", 0))
						{
							global::ElectricBattery.DischargeQueue.RunList((double)global::ElectricBattery.DischargeBudgetMs);
						}
					}
					catch (Exception exception20)
					{
						UnityEngine.Debug.LogWarning("Server Exception: ElectricBattery.DischargeQueue");
						UnityEngine.Debug.LogException(exception20, this);
					}
					try
					{
						using (TimeWarning.New("SolarPanel.SunUpdateWorkQueue", 0))
						{
							global::SolarPanel.WorkQueue.RunList((double)global::SolarPanel.sunUpdateBudgetMs);
						}
					}
					catch (Exception exception21)
					{
						UnityEngine.Debug.LogWarning("Server Exception: SolarPanel.SunUpdateWorkQueue");
						UnityEngine.Debug.LogException(exception21, this);
					}
					if (batchsynctransforms && autosynctransforms)
					{
						UnityEngine.Physics.autoSyncTransforms = true;
					}
				}
			}
			catch (Exception exception22)
			{
				UnityEngine.Debug.LogWarning("Server Exception: Player Update");
				UnityEngine.Debug.LogException(exception22, this);
			}
			try
			{
				using (TimeWarning.New("connectionQueue.Cycle", 0))
				{
					this.connectionQueue.Cycle(this.AvailableSlots);
				}
			}
			catch (Exception exception23)
			{
				UnityEngine.Debug.LogWarning("Server Exception: Connection Queue");
				UnityEngine.Debug.LogException(exception23, this);
			}
			try
			{
				using (TimeWarning.New("IOEntity.ProcessQueue", 0))
				{
					global::IOEntity.ProcessQueue();
				}
			}
			catch (Exception exception24)
			{
				UnityEngine.Debug.LogWarning("Server Exception: IOEntity.ProcessQueue");
				UnityEngine.Debug.LogException(exception24, this);
			}
			try
			{
				using (TimeWarning.New("NpcManagers.Tick", 0))
				{
					if (SingletonComponent<global::NpcFireManager>.Instance != null)
					{
						SingletonComponent<global::NpcFireManager>.Instance.Tick();
					}
					if (SingletonComponent<Rust.Ai.Gen2.NpcNoiseManager>.Instance != null)
					{
						SingletonComponent<Rust.Ai.Gen2.NpcNoiseManager>.Instance.Tick();
					}
					if (SingletonComponent<Rust.Ai.Gen2.NpcCoverManager>.Instance != null)
					{
						SingletonComponent<Rust.Ai.Gen2.NpcCoverManager>.Instance.Tick();
					}
				}
			}
			catch (Exception exception25)
			{
				UnityEngine.Debug.LogWarning("Server Exception: NpcManagers.Tick");
				UnityEngine.Debug.LogException(exception25, this);
			}
			try
			{
				using (TimeWarning.New("FSMComponent.BudgetedUpdate", 0))
				{
					Rust.Ai.Gen2.FSMComponent.workQueue.RunList(1.0);
				}
			}
			catch (Exception exception26)
			{
				UnityEngine.Debug.LogWarning("Server Exception: FSMComponent.BudgetedUpdate");
				UnityEngine.Debug.LogException(exception26, this);
			}
			try
			{
				using (TimeWarning.New("LimitedTurnNavAgent.TickSteering", 0))
				{
					Rust.Ai.Gen2.LimitedTurnNavAgent.TickSteering();
				}
			}
			catch (Exception exception27)
			{
				UnityEngine.Debug.LogWarning("Server Exception: LimitedTurnNavAgent.TickSteering");
				UnityEngine.Debug.LogException(exception27, this);
			}
			if (!ConVar.AI.spliceupdates)
			{
				this.aiTick = global::AIThinkManager.QueueType.Human;
			}
			else
			{
				this.aiTick = ((this.aiTick == global::AIThinkManager.QueueType.Human) ? global::AIThinkManager.QueueType.Animal : global::AIThinkManager.QueueType.Human);
			}
			if (this.aiTick == global::AIThinkManager.QueueType.Human)
			{
				try
				{
					using (TimeWarning.New("AIThinkManager.ProcessQueue", 0))
					{
						global::AIThinkManager.ProcessQueue(global::AIThinkManager.QueueType.Human);
					}
				}
				catch (Exception exception28)
				{
					UnityEngine.Debug.LogWarning("Server Exception: AIThinkManager.ProcessQueue");
					UnityEngine.Debug.LogException(exception28, this);
				}
				if (!ConVar.AI.spliceupdates)
				{
					this.aiTick = global::AIThinkManager.QueueType.Animal;
				}
			}
			if (this.aiTick == global::AIThinkManager.QueueType.Animal)
			{
				try
				{
					using (TimeWarning.New("AIThinkManager.ProcessAnimalQueue", 0))
					{
						global::AIThinkManager.ProcessQueue(global::AIThinkManager.QueueType.Animal);
					}
				}
				catch (Exception exception29)
				{
					UnityEngine.Debug.LogWarning("Server Exception: AIThinkManager.ProcessAnimalQueue");
					UnityEngine.Debug.LogException(exception29, this);
				}
			}
			try
			{
				using (TimeWarning.New("AIThinkManager.ProcessPetQueue", 0))
				{
					global::AIThinkManager.ProcessQueue(global::AIThinkManager.QueueType.Pets);
				}
			}
			catch (Exception exception30)
			{
				UnityEngine.Debug.LogWarning("Server Exception: AIThinkManager.ProcessPetQueue");
				UnityEngine.Debug.LogException(exception30, this);
			}
			try
			{
				using (TimeWarning.New("AIThinkManager.ProcessPetMovementQueue", 0))
				{
					global::BasePet.ProcessMovementQueue();
				}
			}
			catch (Exception exception31)
			{
				UnityEngine.Debug.LogWarning("Server Exception: AIThinkManager.ProcessPetMovementQueue");
				UnityEngine.Debug.LogException(exception31, this);
			}
			try
			{
				using (TimeWarning.New("BaseSculpture.ProcessGridUpdates", 0))
				{
					global::BaseSculpture.ProcessGridUpdates();
				}
			}
			catch (Exception exception32)
			{
				UnityEngine.Debug.LogWarning("Server Exception: BaseSculpture.ProcessGridUpdates");
				UnityEngine.Debug.LogException(exception32, this);
			}
			try
			{
				using (TimeWarning.New("GrowableEntity.BudgetedUpdate", 0))
				{
					global::GrowableEntity.growableEntityUpdateQueue.RunQueue((double)global::GrowableEntity.framebudgetms);
				}
			}
			catch (Exception exception33)
			{
				UnityEngine.Debug.LogWarning("Server Exception: GrowableEntity.BudgetedUpdate");
				UnityEngine.Debug.LogException(exception33, this);
			}
			try
			{
				using (TimeWarning.New("BasePlayer.BudgetedLifeStoryUpdate", 0))
				{
					global::BasePlayer.lifeStoryQueue.RunQueue((double)global::BasePlayer.lifeStoryFramebudgetms);
				}
			}
			catch (Exception exception34)
			{
				UnityEngine.Debug.LogWarning("Server Exception: BasePlayer.BudgetedLifeStoryUpdate");
				UnityEngine.Debug.LogException(exception34, this);
			}
			try
			{
				using (TimeWarning.New("JunkPileWater.UpdateNearbyPlayers", 0))
				{
					global::JunkPileWater.junkpileWaterWorkQueue.RunList((double)global::JunkPileWater.framebudgetms);
				}
			}
			catch (Exception exception35)
			{
				UnityEngine.Debug.LogWarning("Server Exception: JunkPileWater.UpdateNearbyPlayers");
				UnityEngine.Debug.LogException(exception35, this);
			}
			try
			{
				using (TimeWarning.New("IndustrialEntity.RunQueue", 0))
				{
					if (!global::SaveRestore.IsSaving || !ConVar.Server.pauseindustrialduringsave)
					{
						global::IndustrialEntity.Queue.RunQueue((double)ConVar.Server.industrialFrameBudgetMs);
					}
				}
			}
			catch (Exception exception36)
			{
				UnityEngine.Debug.LogWarning("Server Exception: IndustrialEntity.RunQueue");
				UnityEngine.Debug.LogException(exception36, this);
			}
			try
			{
				using (TimeWarning.New("Hopper.WorkQueue", 0))
				{
					global::Hopper.WorkQueue.RunList((double)ConVar.Server.hopperAnimationBudgetMs);
				}
			}
			catch (Exception exception37)
			{
				UnityEngine.Debug.LogWarning("Server Exception: Hopper.WorkQueue");
				UnityEngine.Debug.LogException(exception37, this);
			}
			try
			{
				using (TimeWarning.New("AntiHack.Cycle", 0))
				{
					global::AntiHack.Cycle();
				}
			}
			catch (Exception exception38)
			{
				UnityEngine.Debug.LogWarning("Server Exception: AntiHack.Cycle");
				UnityEngine.Debug.LogException(exception38, this);
			}
			try
			{
				using (TimeWarning.New("TreeManager.SendPendingTrees", 0))
				{
					global::TreeManager.server.SendPendingTrees();
				}
			}
			catch (Exception exception39)
			{
				UnityEngine.Debug.LogWarning("Server Exception: TreeManager.SendPendingTrees");
				UnityEngine.Debug.LogException(exception39, this);
			}
			try
			{
				using (TimeWarning.New("ChickenCoop.CoopWorkQueue", 0))
				{
					global::ChickenCoop.CoopWorkQueue.RunQueue(0.10000000149011612);
				}
			}
			catch (Exception exception40)
			{
				UnityEngine.Debug.LogWarning("Server Exception: ChickenCoop.CoopWorkQueue");
				UnityEngine.Debug.LogException(exception40, this);
			}
			try
			{
				using (TimeWarning.New("FarmableAnimal.NeedsWorkQueue", 0))
				{
					global::FarmableAnimal.NeedsWorkQueue.RunQueue(0.10000000149011612);
				}
			}
			catch (Exception exception41)
			{
				UnityEngine.Debug.LogWarning("Server Exception: FarmableAnimal.NeedsWorkQueue");
				UnityEngine.Debug.LogException(exception41, this);
			}
			try
			{
				using (TimeWarning.New("Chicken.EggWorkQueue", 0))
				{
					global::Chicken.EggWorkQueue.RunQueue(0.10000000149011612);
				}
			}
			catch (Exception exception42)
			{
				UnityEngine.Debug.LogWarning("Server Exception: Chicken.EggWorkQueue");
				UnityEngine.Debug.LogException(exception42, this);
			}
			try
			{
				using (TimeWarning.New("IndustrialStorageAdaptor.SortQueue", 0))
				{
					global::IndustrialStorageAdaptor.SortQueue.RunQueue(0.10000000149011612);
				}
			}
			catch (Exception exception43)
			{
				UnityEngine.Debug.LogWarning("Server Exception: IndustrialStorageAdaptor.SortQueue");
				UnityEngine.Debug.LogException(exception43, this);
			}
			try
			{
				using (TimeWarning.New("BasePlayer.RelationshipUpdateQueue", 0))
				{
					if (global::RelationshipManager.contacts)
					{
						global::BasePlayer.relationshipUpdateQueue.RunList((double)global::BasePlayer.relationshipUpdateQueueFrameBudgetMs);
					}
				}
			}
			catch (Exception exception44)
			{
				UnityEngine.Debug.LogWarning("Server Exception: BasePlayer.RelationshipUpdateQueue");
				UnityEngine.Debug.LogException(exception44, this);
				throw;
			}
			try
			{
				using (TimeWarning.New("TriggerParent.RunOnTick", 0))
				{
					global::TriggerParent.RunOnTick();
				}
			}
			catch (Exception exception45)
			{
				UnityEngine.Debug.LogWarning("Server Exception: TriggerParent.RunOnTick");
				UnityEngine.Debug.LogException(exception45, this);
			}
			try
			{
				using (TimeWarning.New("BaseMission.UpdateMissionValidStateWorkQueue", 0))
				{
					global::BaseMission.updateMissionValidStateWorkQueue.RunQueue((double)global::BaseMission.missionValidStateWorkQueueBudget);
				}
			}
			catch (Exception exception46)
			{
				UnityEngine.Debug.LogWarning("Server Exception: BaseMission.UpdateMissionValidStateWorkQueue");
				UnityEngine.Debug.LogException(exception46, this);
			}
		}
		try
		{
			using (TimeWarning.New("BoatAI.BoatWorkQueue", 0))
			{
				global::BoatAI.BoatWorkQueue.RunQueue((double)global::BoatAI.boat_ai_frame_budget_ms);
			}
		}
		catch (Exception exception47)
		{
			UnityEngine.Debug.LogWarning("Server Exception: BoatAI.BoatWorkQueue");
			UnityEngine.Debug.LogException(exception47, this);
		}
		Facepunch.Rust.Profiling.RuntimeProfiler.ServerMgr_Update = this.updateTimer.Elapsed;
	}

	// Token: 0x060068B6 RID: 26806 RVA: 0x00260B3C File Offset: 0x0025ED3C
	private void LateUpdate()
	{
		if (!this.runFrameUpdate)
		{
			return;
		}
		using (TimeWarning.New("ServerMgr.LateUpdate", 500))
		{
			if (Facepunch.Network.SteamNetworking.steamnagleflush)
			{
				try
				{
					using (TimeWarning.New("Connection.Flush", 0))
					{
						for (int i = 0; i < Network.Net.sv.connections.Count; i++)
						{
							Network.Net.sv.Flush(Network.Net.sv.connections[i]);
						}
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogWarning("Server Exception: Connection.Flush");
					UnityEngine.Debug.LogException(exception, this);
				}
			}
		}
	}

	// Token: 0x060068B7 RID: 26807 RVA: 0x00260C00 File Offset: 0x0025EE00
	private void FixedUpdate()
	{
		using (TimeWarning.New("ServerMgr.FixedUpdate", 0))
		{
			try
			{
				using (TimeWarning.New("BaseMountable.FixedUpdateCycle", 0))
				{
					global::BaseMountable.FixedUpdateCycle();
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogWarning("Server Exception: Mountable Cycle");
				UnityEngine.Debug.LogException(exception, this);
			}
			try
			{
				using (TimeWarning.New("Buoyancy.Cycle", 0))
				{
					global::Buoyancy.Cycle();
				}
			}
			catch (Exception exception2)
			{
				UnityEngine.Debug.LogWarning("Server Exception: Buoyancy Cycle");
				UnityEngine.Debug.LogException(exception2, this);
			}
		}
	}

	// Token: 0x060068B8 RID: 26808 RVA: 0x00260CC8 File Offset: 0x0025EEC8
	private void DoTick()
	{
		Interface.CallHook("OnTick");
		Facepunch.RCon.Update();
		CompanionServer.Server.Update();
		global::NexusServer.Update();
		for (int i = 0; i < Network.Net.sv.connections.Count; i++)
		{
			Network.Connection connection = Network.Net.sv.connections[i];
			if (!connection.isAuthenticated && connection.GetSecondsConnected() >= (float)ConVar.Server.authtimeout)
			{
				Network.Net.sv.Kick(connection, "Authentication Timed Out", false);
			}
		}
		float num = Mathf.Max(ConVar.Server.premiumRecheckInterval, 60f);
		if (ConVar.Server.premium && this.sinceLastPremiumRecheck > (double)num)
		{
			this.sinceLastPremiumRecheck = 0.0;
			this.RecheckPremiumStatus();
		}
	}

	// Token: 0x060068B9 RID: 26809 RVA: 0x00260D84 File Offset: 0x0025EF84
	private void DoHeartbeat()
	{
		global::ItemManager.Heartbeat();
	}

	// Token: 0x060068BA RID: 26810 RVA: 0x00260D8C File Offset: 0x0025EF8C
	private void RecheckPremiumStatus()
	{
		float num = Mathf.Clamp(ConVar.Server.premiumRecheckMinSeconds, 60f, 1800f);
		double num2 = UnityEngine.Time.realtimeSinceStartupAsDouble - (double)num;
		List<Network.Connection> list = Facepunch.Pool.Get<List<Network.Connection>>();
		foreach (Network.Connection connection in Network.Net.sv.connections)
		{
			if (connection.connected && connection.lastPremiumCheckTime < num2)
			{
				list.Add(connection);
			}
		}
		if (list.Count == 0)
		{
			Facepunch.Pool.FreeUnmanaged<Network.Connection>(ref list);
			return;
		}
		list.Sort((Network.Connection x, Network.Connection y) => x.lastPremiumCheckTime.CompareTo(y.lastPremiumCheckTime));
		int num3 = Mathf.Clamp(ConVar.Server.premiumRecheckMaxBatchSize, 10, 500);
		if (list.Count > num3)
		{
			list.RemoveRange(num3, list.Count - num3);
		}
		global::ServerMgr.<RecheckPremiumStatus>g__RecheckPremiumStatusImpl|35_1(list);
	}

	// Token: 0x1700083D RID: 2109
	// (get) Token: 0x060068BB RID: 26811 RVA: 0x00260E84 File Offset: 0x0025F084
	private string AssemblyHash
	{
		get
		{
			if (this._AssemblyHash == null)
			{
				string location = typeof(global::ServerMgr).Assembly.Location;
				if (!string.IsNullOrEmpty(location))
				{
					byte[] array = File.ReadAllBytes(location);
					CRC32 crc = new CRC32();
					crc.SlurpBlock(array, 0, array.Length);
					this._AssemblyHash = crc.Crc32Result.ToString("x");
				}
				else
				{
					this._AssemblyHash = "il2cpp";
				}
			}
			return this._AssemblyHash;
		}
	}

	// Token: 0x060068BC RID: 26812 RVA: 0x00260EFC File Offset: 0x0025F0FC
	private static global::BaseGameMode Gamemode()
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (!(activeGameMode != null))
		{
			return null;
		}
		return activeGameMode;
	}

	// Token: 0x060068BD RID: 26813 RVA: 0x00260F1C File Offset: 0x0025F11C
	public static string GamemodeName()
	{
		global::BaseGameMode baseGameMode = global::ServerMgr.Gamemode();
		return ((baseGameMode != null) ? baseGameMode.shortname : null) ?? "rust";
	}

	// Token: 0x060068BE RID: 26814 RVA: 0x00260F38 File Offset: 0x0025F138
	public static string GamemodeTitle()
	{
		global::BaseGameMode baseGameMode = global::ServerMgr.Gamemode();
		return ((baseGameMode != null) ? baseGameMode.gamemodeTitle : null) ?? "Survival";
	}

	// Token: 0x060068BF RID: 26815 RVA: 0x00260F54 File Offset: 0x0025F154
	private void UpdateServerInformation()
	{
		if (!SteamServer.IsValid)
		{
			return;
		}
		using (TimeWarning.New("UpdateServerInformation", 0))
		{
			SteamServer.ServerName = ConVar.Server.hostname;
			SteamServer.MaxPlayers = ConVar.Server.maxplayers;
			SteamServer.Passworded = false;
			SteamServer.MapName = global::World.GetServerBrowserMapName();
			string value = "stok";
			if (this.Restarting)
			{
				value = "strst";
			}
			string text = string.Format("born{0}", Epoch.FromDateTime(global::SaveRestore.SaveCreatedTime));
			string text2 = string.Format("gm{0}", global::ServerMgr.GamemodeName());
			if (text2 != "gmrust" && text2 != "gmvanilla")
			{
				ConVar.Server.tags = ConVar.Server.tags.Replace("vanilla", "");
			}
			string text3 = ConVar.Server.pve ? ",pve" : string.Empty;
			string tags = ConVar.Server.tags;
			string text4 = ((tags != null) ? tags.Trim(',') : null) ?? "";
			string text5 = (!string.IsNullOrWhiteSpace(text4)) ? ("," + text4) : "";
			BuildInfo buildInfo = BuildInfo.Current;
			string text6;
			if (buildInfo == null)
			{
				text6 = null;
			}
			else
			{
				BuildInfo.ScmInfo scm = buildInfo.Scm;
				text6 = ((scm != null) ? scm.ChangeId : null);
			}
			string text7 = text6 ?? "0";
			string text8 = ConVar.Server.premium ? ",premium" : "";
			string text9 = PingEstimater.GetCachedClosestRegion().Code;
			if (!string.IsNullOrEmpty(ConVar.Server.ping_region_code_override))
			{
				text9 = ConVar.Server.ping_region_code_override;
			}
			SteamServer.GameTags = ServerTagCompressor.CompressTags(string.Format("mp{0},cp{1},pt{2},qp{3},$r{4},v{5}{6}{7},{8},{9},cs{10}{11},ts{12}", new object[]
			{
				ConVar.Server.maxplayers,
				global::BasePlayer.activePlayerList.Count,
				Network.Net.sv.ProtocolId,
				SingletonComponent<global::ServerMgr>.Instance.connectionQueue.Queued,
				text9,
				2621,
				text3,
				text5,
				text,
				text2,
				text7,
				text8,
				global::RelationshipManager.maxTeamSize
			}));
			if (ConVar.Server.description != null && ConVar.Server.description.Length > 100)
			{
				string[] array = ConVar.Server.description.SplitToChunks(100).ToArray<string>();
				for (int i = 0; i < 16; i++)
				{
					if (i < array.Length)
					{
						SteamServer.SetKey(string.Format("description_{0:00}", i), array[i]);
					}
					else
					{
						SteamServer.SetKey(string.Format("description_{0:00}", i), string.Empty);
					}
				}
			}
			else
			{
				SteamServer.SetKey("description_0", ConVar.Server.description);
				for (int j = 1; j < 16; j++)
				{
					SteamServer.SetKey(string.Format("description_{0:00}", j), string.Empty);
				}
			}
			SteamServer.SetKey("hash", this.AssemblyHash);
			SteamServer.SetKey("status", value);
			string value2 = global::World.Seed.ToString();
			if (!ConVar.Server.mapenabled || ConVar.Server.fogofwar)
			{
				value2 = "0";
			}
			SteamServer.SetKey("world.seed", value2);
			SteamServer.SetKey("world.size", global::World.Size.ToString());
			SteamServer.SetKey("pve", ConVar.Server.pve.ToString());
			SteamServer.SetKey("headerimage", ConVar.Server.headerimage);
			SteamServer.SetKey("logoimage", ConVar.Server.logoimage);
			SteamServer.SetKey("url", ConVar.Server.url);
			SteamServer.SetKey("map_image_url", global::MapUploader.ImageUrl);
			SteamServer.SetKey("level_url", ConVar.Server.levelurl);
			if (!string.IsNullOrWhiteSpace(ConVar.Server.favoritesEndpoint))
			{
				SteamServer.SetKey("favendpoint", ConVar.Server.favoritesEndpoint);
			}
			SteamServer.SetKey("gmn", global::ServerMgr.GamemodeName());
			SteamServer.SetKey("gmt", global::ServerMgr.GamemodeTitle());
			SteamServer.SetKey("uptime", ((int)UnityEngine.Time.realtimeSinceStartup).ToString());
			SteamServer.SetKey("gc_mb", global::Performance.report.memoryAllocations.ToString());
			SteamServer.SetKey("gc_cl", global::Performance.report.memoryCollections.ToString());
			SteamServer.SetKey("ram_sys", (global::Performance.report.memoryUsageSystem / 1000000L).ToString());
			SteamServer.SetKey("fps", global::Performance.report.frameRate.ToString());
			SteamServer.SetKey("fps_avg", global::Performance.report.frameRateAverage.ToString("0.00"));
			SteamServer.SetKey("ent_cnt", global::BaseNetworkable.serverEntities.Count.ToString());
			SteamServer.SetKey("build", BuildInfo.Current.Scm.ChangeId);
		}
		Interface.CallHook("OnServerInformationUpdated");
	}

	// Token: 0x060068C0 RID: 26816 RVA: 0x00261418 File Offset: 0x0025F618
	public void OnDisconnected(string strReason, Network.Connection connection)
	{
		Facepunch.Rust.Analytics.Azure.OnPlayerDisconnected(connection, strReason);
		global::GlobalNetworkHandler.server.OnClientDisconnected(connection);
		this.connectionQueue.TryAddReservedSlot(connection);
		this.connectionQueue.RemoveConnection(connection);
		global::ConnectionAuth.OnDisconnect(connection);
		if (connection.authStatusSteam == "ok")
		{
			PlatformService.Instance.EndPlayerSession(connection.userid);
		}
		global::EACServer.OnLeaveGame(connection);
		global::BasePlayer basePlayer = connection.player as global::BasePlayer;
		if (basePlayer != null)
		{
			Interface.CallHook("OnPlayerDisconnected", basePlayer, strReason);
			basePlayer.OnDisconnected();
		}
		if (connection.authStatusNexus == "ok")
		{
			global::NexusServer.Logout(connection.userid);
		}
	}

	// Token: 0x060068C1 RID: 26817 RVA: 0x002614C4 File Offset: 0x0025F6C4
	public static void OnEnterVisibility(Network.Connection connection, Group group)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.GroupEnter);
		netWrite.GroupID(group.ID);
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			PacketProfiler.LogDetailedOutbound(Message.Type.GroupEnter, NetworkableId.EmptyId, null, (int)netWrite.Length, null, Epoch.Current, true, "Group: " + group.ID.ToString());
		}
		netWrite.Send(new SendInfo(connection));
	}

	// Token: 0x060068C2 RID: 26818 RVA: 0x00261540 File Offset: 0x0025F740
	public static void OnLeaveVisibility(Network.Connection connection, Group group)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.GroupLeave);
		netWrite.GroupID(group.ID);
		netWrite.Send(new SendInfo(connection));
		NetWrite netWrite2 = Network.Net.sv.StartWrite();
		netWrite2.PacketID(Message.Type.GroupDestroy);
		netWrite2.GroupID(group.ID);
		netWrite2.Send(new SendInfo(connection));
	}

	// Token: 0x060068C3 RID: 26819 RVA: 0x002615AC File Offset: 0x0025F7AC
	public static global::BasePlayer.SpawnPoint FindSpawnPoint(global::BasePlayer forPlayer = null, ulong teamId = 0UL)
	{
		object obj = Interface.CallHook("OnFindSpawnPoint", forPlayer, teamId);
		if (obj is global::BasePlayer.SpawnPoint)
		{
			return (global::BasePlayer.SpawnPoint)obj;
		}
		bool flag = false;
		if (forPlayer != null && forPlayer.IsInTutorial)
		{
			global::TutorialIsland currentTutorialIsland = forPlayer.GetCurrentTutorialIsland();
			if (currentTutorialIsland != null)
			{
				global::BasePlayer.SpawnPoint spawnPoint = new global::BasePlayer.SpawnPoint();
				if (forPlayer.CurrentTutorialAllowance > global::BasePlayer.TutorialItemAllowance.Level1_HatchetPickaxe)
				{
					spawnPoint.pos = currentTutorialIsland.MidMissionSpawnPoint.position;
					spawnPoint.rot = currentTutorialIsland.MidMissionSpawnPoint.rotation;
				}
				else
				{
					spawnPoint.pos = currentTutorialIsland.InitialSpawnPoint.position;
					spawnPoint.rot = currentTutorialIsland.InitialSpawnPoint.rotation;
				}
				return spawnPoint;
			}
		}
		global::BaseGameMode baseGameMode = global::ServerMgr.Gamemode();
		if (baseGameMode && baseGameMode.useCustomSpawns)
		{
			global::BasePlayer.SpawnPoint playerSpawn = baseGameMode.GetPlayerSpawn(forPlayer);
			if (playerSpawn != null)
			{
				return playerSpawn;
			}
		}
		if (SingletonComponent<global::SpawnHandler>.Instance != null & !flag)
		{
			global::BasePlayer.SpawnPoint spawnPointForTeam = global::SpawnHandler.GetSpawnPointForTeam(teamId);
			if (spawnPointForTeam != null)
			{
				spawnPointForTeam.isProcedualSpawn = true;
				return spawnPointForTeam;
			}
			global::BasePlayer.SpawnPoint spawnPoint2 = global::SpawnHandler.GetSpawnPoint();
			if (spawnPoint2 != null)
			{
				spawnPoint2.isProcedualSpawn = true;
				return spawnPoint2;
			}
		}
		global::BasePlayer.SpawnPoint spawnPoint3 = new global::BasePlayer.SpawnPoint();
		if (forPlayer != null && forPlayer.IsInTutorial)
		{
			global::TutorialIsland currentTutorialIsland2 = forPlayer.GetCurrentTutorialIsland();
			if (currentTutorialIsland2 != null)
			{
				spawnPoint3.pos = currentTutorialIsland2.InitialSpawnPoint.position;
				spawnPoint3.rot = currentTutorialIsland2.InitialSpawnPoint.rotation;
				return spawnPoint3;
			}
		}
		GameObject[] array = GameObject.FindGameObjectsWithTag("spawnpoint");
		if (array.Length != 0)
		{
			GameObject gameObject = array[UnityEngine.Random.Range(0, array.Length)];
			spawnPoint3.pos = gameObject.transform.position;
			spawnPoint3.rot = gameObject.transform.rotation;
		}
		else
		{
			UnityEngine.Debug.Log("Couldn't find an appropriate spawnpoint for the player - so spawning at camera");
			if (global::MainCamera.mainCamera != null)
			{
				spawnPoint3.pos = global::MainCamera.position;
				spawnPoint3.rot = global::MainCamera.rotation;
			}
		}
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(new Ray(spawnPoint3.pos, Vector3.down), out raycastHit, 32f, 1537286401))
		{
			spawnPoint3.pos = raycastHit.point;
		}
		return spawnPoint3;
	}

	// Token: 0x060068C4 RID: 26820 RVA: 0x002617BC File Offset: 0x0025F9BC
	public void JoinGame(Network.Connection connection)
	{
		using (Approval approval = Facepunch.Pool.Get<Approval>())
		{
			uint num = (uint)Network.Net.sv.encryption;
			if (num > 1U && connection.os == "editor" && global::DeveloperList.Contains(connection.ownerid))
			{
				num = 1U;
			}
			if (num > 1U && !Network.Net.sv.secure)
			{
				num = 1U;
			}
			approval.level = UnityEngine.Application.loadedLevelName;
			approval.levelConfig = global::World.Config.JsonString;
			approval.levelTransfer = global::World.Transfer;
			approval.levelUrl = global::World.Url;
			approval.levelSeed = global::World.Seed;
			approval.levelSize = global::World.Size;
			approval.checksum = global::World.Checksum;
			approval.hostname = ConVar.Server.hostname;
			approval.official = ConVar.Server.official;
			approval.encryption = num;
			approval.version = BuildInfo.Current.Scm.Branch + "#" + BuildInfo.Current.Scm.ChangeId;
			approval.nexus = global::World.Nexus;
			approval.nexusEndpoint = ConVar.Nexus.endpoint;
			approval.nexusId = global::NexusServer.NexusId.GetValueOrDefault();
			approval.dnsEndpoint = ConVar.Server.favoritesEndpoint;
			NetWrite netWrite = Network.Net.sv.StartWrite();
			netWrite.PacketID(Message.Type.Approved);
			approval.WriteToStream(netWrite, false, 2097152);
			netWrite.Send(new SendInfo(connection));
			connection.encryptionLevel = num;
		}
		connection.connected = true;
	}

	// Token: 0x1700083E RID: 2110
	// (get) Token: 0x060068C5 RID: 26821 RVA: 0x00261944 File Offset: 0x0025FB44
	public bool Restarting
	{
		get
		{
			return this.restartCoroutine != null;
		}
	}

	// Token: 0x060068C6 RID: 26822 RVA: 0x00261950 File Offset: 0x0025FB50
	internal void Shutdown()
	{
		Interface.CallHook("IOnServerShutdown");
		global::BasePlayer[] array = global::BasePlayer.activePlayerList.ToArray<global::BasePlayer>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Kick("Server Shutting Down", true);
		}
		ConsoleSystem.Run(ConsoleSystem.Option.Server, "server.save", Array.Empty<object>());
		ConsoleSystem.Run(ConsoleSystem.Option.Server, "server.writecfg", Array.Empty<object>());
	}

	// Token: 0x060068C7 RID: 26823 RVA: 0x002619BC File Offset: 0x0025FBBC
	private static void ShowToastToAllClients(global::GameTip.Styles style, Translate.Phrase phrase, bool overlay = false, params string[] arguments)
	{
		global::ConsoleNetwork.BroadcastToAllClients("gametip.showtoast_translated", new object[]
		{
			(int)style,
			phrase.token,
			phrase.english,
			overlay,
			arguments
		});
	}

	// Token: 0x060068C8 RID: 26824 RVA: 0x002619F8 File Offset: 0x0025FBF8
	private IEnumerator ServerRestartWarning(string info, int iSeconds)
	{
		if (iSeconds < 0)
		{
			yield break;
		}
		int j;
		for (int i = iSeconds; i > 0; i = j - 1)
		{
			if (i == iSeconds || i % 60 == 0 || (i < 300 && i % 30 == 0) || (i < 60 && i % 10 == 0) || i < 10)
			{
				global::ConsoleNetwork.BroadcastToAllClients("baseplayer.showserverrestartwarning", new object[]
				{
					i,
					info
				});
				UnityEngine.Debug.Log(string.Format("Restarting in {0} seconds", i));
			}
			yield return UnityEngine.CoroutineEx.waitForSeconds(1f);
			j = i;
		}
		global::ServerMgr.ShowToastToAllClients(global::GameTip.Styles.Server_Event, global::ServerMgr.SERVER_RESTARTING, false, Array.Empty<string>());
		yield return UnityEngine.CoroutineEx.waitForSeconds(2f);
		global::BasePlayer[] array = global::BasePlayer.activePlayerList.ToArray<global::BasePlayer>();
		for (j = 0; j < array.Length; j++)
		{
			array[j].Kick("Server Restarting", true);
		}
		yield return UnityEngine.CoroutineEx.waitForSeconds(1f);
		ConsoleSystem.Run(ConsoleSystem.Option.Server, "quit", Array.Empty<object>());
		yield break;
	}

	// Token: 0x060068C9 RID: 26825 RVA: 0x00261A10 File Offset: 0x0025FC10
	public static void RestartServer(string strNotice, int iSeconds)
	{
		if (SingletonComponent<global::ServerMgr>.Instance == null)
		{
			return;
		}
		if (SingletonComponent<global::ServerMgr>.Instance.restartCoroutine != null)
		{
			if (Interface.CallHook("OnServerRestartInterrupt") != null)
			{
				return;
			}
			global::ServerMgr.ShowToastToAllClients(global::GameTip.Styles.Server_Event, global::ServerMgr.RESTART_INTERRUPTED_PHRASE, false, Array.Empty<string>());
			SingletonComponent<global::ServerMgr>.Instance.StopCoroutine(SingletonComponent<global::ServerMgr>.Instance.restartCoroutine);
			SingletonComponent<global::ServerMgr>.Instance.restartCoroutine = null;
		}
		if (Interface.CallHook("OnServerRestart", strNotice, iSeconds) != null)
		{
			return;
		}
		SingletonComponent<global::ServerMgr>.Instance.restartCoroutine = SingletonComponent<global::ServerMgr>.Instance.ServerRestartWarning(strNotice, iSeconds);
		SingletonComponent<global::ServerMgr>.Instance.StartCoroutine(SingletonComponent<global::ServerMgr>.Instance.restartCoroutine);
		SingletonComponent<global::ServerMgr>.Instance.UpdateServerInformation();
	}

	// Token: 0x060068CA RID: 26826 RVA: 0x00261AC0 File Offset: 0x0025FCC0
	public static void SendReplicatedVars(string filter)
	{
		NetWrite netWrite = Network.Net.sv.StartWrite();
		List<Network.Connection> list = Facepunch.Pool.Get<List<Network.Connection>>();
		foreach (Network.Connection connection in Network.Net.sv.connections)
		{
			if (connection.connected)
			{
				list.Add(connection);
			}
		}
		List<ConsoleSystem.Command> list2 = Facepunch.Pool.Get<List<ConsoleSystem.Command>>();
		foreach (ConsoleSystem.Command command in ConsoleSystem.Index.Server.Replicated)
		{
			if (command.FullName.StartsWith(filter))
			{
				list2.Add(command);
			}
		}
		netWrite.PacketID(Message.Type.ConsoleReplicatedVars);
		netWrite.Int32(list2.Count);
		foreach (ConsoleSystem.Command command2 in list2)
		{
			netWrite.String(command2.FullName, false);
			netWrite.String(command2.String, false);
		}
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			PacketProfiler.LogDetailedOutbound(Message.Type.ConsoleReplicatedVars, NetworkableId.EmptyId, null, (int)netWrite.Length, null, Epoch.Current, true, "");
		}
		netWrite.Send(new SendInfo(list));
		Facepunch.Pool.FreeUnmanaged<ConsoleSystem.Command>(ref list2);
		Facepunch.Pool.FreeUnmanaged<Network.Connection>(ref list);
	}

	// Token: 0x060068CB RID: 26827 RVA: 0x00261C38 File Offset: 0x0025FE38
	public static void SendReplicatedVars(Network.Connection connection)
	{
		NetWrite netWrite = Network.Net.sv.StartWrite();
		List<ConsoleSystem.Command> replicated = ConsoleSystem.Index.Server.Replicated;
		netWrite.PacketID(Message.Type.ConsoleReplicatedVars);
		netWrite.Int32(replicated.Count);
		foreach (ConsoleSystem.Command command in replicated)
		{
			netWrite.String(command.FullName, false);
			netWrite.String(command.String, false);
		}
		netWrite.Send(new SendInfo(connection));
	}

	// Token: 0x060068CC RID: 26828 RVA: 0x00261CCC File Offset: 0x0025FECC
	private static void OnReplicatedVarChanged(string fullName, string value)
	{
		NetWrite netWrite = Network.Net.sv.StartWrite();
		List<Network.Connection> list = Facepunch.Pool.Get<List<Network.Connection>>();
		foreach (Network.Connection connection in Network.Net.sv.connections)
		{
			if (connection.connected)
			{
				list.Add(connection);
			}
		}
		netWrite.PacketID(Message.Type.ConsoleReplicatedVars);
		netWrite.Int32(1);
		netWrite.String(fullName, false);
		netWrite.String(value, false);
		netWrite.Send(new SendInfo(list));
		Facepunch.Pool.FreeUnmanaged<Network.Connection>(ref list);
	}

	// Token: 0x060068CD RID: 26829 RVA: 0x00261D70 File Offset: 0x0025FF70
	void IServerCallback.RequestSave(Stream stream)
	{
		global::SaveRestore.RequestSave(stream);
	}

	// Token: 0x060068CE RID: 26830 RVA: 0x00261D78 File Offset: 0x0025FF78
	void IServerCallback.AddOnSaveCallback(Action<Stream> callback)
	{
		global::SaveRestore.AddOnSaveCallback(callback);
	}

	// Token: 0x060068CF RID: 26831 RVA: 0x00261D80 File Offset: 0x0025FF80
	void IServerCallback.RemoveOnSaveCallback(Action<Stream> callback)
	{
		global::SaveRestore.RemoveOnSaveCallback(callback);
	}

	// Token: 0x060068D0 RID: 26832 RVA: 0x00261D88 File Offset: 0x0025FF88
	Network.ServerInfo IServerCallback.GetServerInfo()
	{
		Network.ServerInfo result = default(Network.ServerInfo);
		result.NetworkVersion = 2621;
		BuildInfo buildInfo = BuildInfo.Current;
		string text;
		if (buildInfo == null)
		{
			text = null;
		}
		else
		{
			BuildInfo.ScmInfo scm = buildInfo.Scm;
			text = ((scm != null) ? scm.ChangeId : null);
		}
		result.Changeset = (text ?? "0");
		result.Hostname = ConVar.Server.hostname;
		result.Seed = global::World.Seed;
		result.WorldSize = global::World.Size;
		result.Level = global::LevelManager.CurrentLevelName;
		result.LevelUrl = global::World.Url;
		result.Checksum = global::World.Checksum;
		return result;
	}

	// Token: 0x060068D1 RID: 26833 RVA: 0x00261E20 File Offset: 0x00260020
	private void Log(Exception e)
	{
		if (ConVar.Global.developer > 0)
		{
			UnityEngine.Debug.LogException(e);
		}
	}

	// Token: 0x060068D2 RID: 26834 RVA: 0x00261E30 File Offset: 0x00260030
	public void OnNetworkMessage(Message packet)
	{
		if (ConVar.Server.packetlog_enabled)
		{
			this.packetHistory.Increment(packet.type);
		}
		if (PacketProfiler.enabled)
		{
			PacketProfiler.LogSimpleInbound(packet.type, (int)packet.read.Length);
		}
		Message.Type type = packet.type;
		if (type != Message.Type.Ready)
		{
			switch (type)
			{
			case Message.Type.RPCMessage:
				if (!packet.connection.connected)
				{
					return;
				}
				if (packet.connection.GetPacketsPerSecond(packet.type) >= (ulong)((long)ConVar.Server.maxpacketspersecond_rpc))
				{
					Network.Net.sv.Kick(packet.connection, "Packet Flooding: RPC Message", false);
					return;
				}
				using (TimeWarning.New("OnRPCMessage", 20))
				{
					try
					{
						this.OnRPCMessage(packet);
					}
					catch (Exception e)
					{
						this.Log(e);
						Network.Net.sv.Kick(packet.connection, "Invalid Packet: RPC Message", false);
					}
				}
				packet.connection.AddPacketsPerSecond(packet.type);
				return;
			case Message.Type.EntityPosition:
			case Message.Type.ConsoleMessage:
			case Message.Type.Effect:
				break;
			case Message.Type.ConsoleCommand:
				if (!packet.connection.connected)
				{
					return;
				}
				if (packet.connection.GetPacketsPerSecond(packet.type) >= (ulong)((long)ConVar.Server.maxpacketspersecond_command))
				{
					Network.Net.sv.Kick(packet.connection, "Packet Flooding: Client Command", packet.connection.connected);
					return;
				}
				using (TimeWarning.New("OnClientCommand", 20))
				{
					try
					{
						global::ConsoleNetwork.OnClientCommand(packet);
					}
					catch (Exception e2)
					{
						this.Log(e2);
						Network.Net.sv.Kick(packet.connection, "Invalid Packet: Client Command", false);
					}
				}
				packet.connection.AddPacketsPerSecond(packet.type);
				return;
			case Message.Type.DisconnectReason:
				if (!packet.connection.connected)
				{
					return;
				}
				if (packet.connection.GetPacketsPerSecond(packet.type) >= 1UL)
				{
					Network.Net.sv.Kick(packet.connection, "Packet Flooding: Disconnect Reason", packet.connection.connected);
					return;
				}
				using (TimeWarning.New("ReadDisconnectReason", 20))
				{
					try
					{
						this.ReadDisconnectReason(packet);
						Network.Net.sv.Disconnect(packet.connection);
					}
					catch (Exception e3)
					{
						this.Log(e3);
						Network.Net.sv.Kick(packet.connection, "Invalid Packet: Disconnect Reason", false);
					}
				}
				packet.connection.AddPacketsPerSecond(packet.type);
				return;
			case Message.Type.Tick:
				if (!packet.connection.connected)
				{
					return;
				}
				if (packet.connection.GetPacketsPerSecond(packet.type) >= (ulong)((long)ConVar.Server.maxpacketspersecond_tick))
				{
					Network.Net.sv.Kick(packet.connection, "Packet Flooding: Player Tick", packet.connection.connected);
					return;
				}
				using (TimeWarning.New("OnPlayerTick", 20))
				{
					try
					{
						this.OnPlayerTick(packet);
					}
					catch (Exception e4)
					{
						this.Log(e4);
						Network.Net.sv.Kick(packet.connection, "Invalid Packet: Player Tick", false);
					}
				}
				packet.connection.AddPacketsPerSecond(packet.type);
				return;
			default:
				switch (type)
				{
				case Message.Type.GiveUserInformation:
					if (packet.connection.GetPacketsPerSecond(packet.type) >= 1UL)
					{
						Network.Net.sv.Kick(packet.connection, "Packet Flooding: User Information", packet.connection.connected);
						return;
					}
					using (TimeWarning.New("GiveUserInformation", 20))
					{
						try
						{
							this.OnGiveUserInformation(packet);
						}
						catch (Exception e5)
						{
							this.Log(e5);
							Network.Net.sv.Kick(packet.connection, "Invalid Packet: User Information", false);
						}
					}
					packet.connection.AddPacketsPerSecond(packet.type);
					return;
				case Message.Type.VoiceData:
					if (!packet.connection.connected)
					{
						return;
					}
					if (packet.connection.GetPacketsPerSecond(packet.type) >= (ulong)((long)ConVar.Server.maxpacketspersecond_voice))
					{
						Network.Net.sv.Kick(packet.connection, "Packet Flooding: Disconnect Reason", packet.connection.connected);
						return;
					}
					using (TimeWarning.New("OnPlayerVoice", 20))
					{
						try
						{
							this.OnPlayerVoice(packet);
						}
						catch (Exception e6)
						{
							this.Log(e6);
							Network.Net.sv.Kick(packet.connection, "Invalid Packet: Player Voice", false);
						}
					}
					packet.connection.AddPacketsPerSecond(packet.type);
					return;
				case Message.Type.EAC:
					using (TimeWarning.New("OnEACMessage", 20))
					{
						try
						{
							global::EACServer.OnMessageReceived(packet);
						}
						catch (Exception e7)
						{
							this.Log(e7);
							Network.Net.sv.Kick(packet.connection, "Invalid Packet: EAC", false);
						}
					}
					return;
				case Message.Type.World:
					if (!global::World.Transfer)
					{
						return;
					}
					if (!packet.connection.connected)
					{
						return;
					}
					if (packet.connection.GetPacketsPerSecond(packet.type) >= (ulong)((long)ConVar.Server.maxpacketspersecond_world))
					{
						Network.Net.sv.Kick(packet.connection, "Packet Flooding: World", packet.connection.connected);
						return;
					}
					using (TimeWarning.New("OnWorldMessage", 20))
					{
						try
						{
							global::WorldNetworking.OnMessageReceived(packet);
						}
						catch (Exception e8)
						{
							this.Log(e8);
							Network.Net.sv.Kick(packet.connection, "Invalid Packet: World", false);
						}
					}
					return;
				}
				break;
			}
			this.ProcessUnhandledPacket(packet);
			return;
		}
		if (!packet.connection.connected)
		{
			return;
		}
		if (packet.connection.GetPacketsPerSecond(packet.type) >= 1UL)
		{
			Network.Net.sv.Kick(packet.connection, "Packet Flooding: Client Ready", packet.connection.connected);
			return;
		}
		using (TimeWarning.New("ClientReady", 20))
		{
			try
			{
				this.ClientReady(packet);
			}
			catch (Exception e9)
			{
				this.Log(e9);
				Network.Net.sv.Kick(packet.connection, "Invalid Packet: Client Ready", false);
			}
		}
		packet.connection.AddPacketsPerSecond(packet.type);
	}

	// Token: 0x060068D3 RID: 26835 RVA: 0x002624B4 File Offset: 0x002606B4
	public void ProcessUnhandledPacket(Message packet)
	{
		if (ConVar.Global.developer > 0)
		{
			UnityEngine.Debug.LogWarning("[SERVER][UNHANDLED] " + packet.type.ToString());
		}
		Network.Net.sv.Kick(packet.connection, "Sent Unhandled Message", false);
	}

	// Token: 0x060068D4 RID: 26836 RVA: 0x002624F4 File Offset: 0x002606F4
	public void ReadDisconnectReason(Message packet)
	{
		string text = packet.read.String(4096, false);
		string text2 = packet.connection.ToString();
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			Interface.CallHook("OnClientDisconnect", packet.connection, text);
			DebugEx.Log(text2 + " disconnecting: " + text, StackTraceLogType.None);
		}
	}

	// Token: 0x060068D5 RID: 26837 RVA: 0x00262554 File Offset: 0x00260754
	private global::BasePlayer SpawnPlayerSleeping(Network.Connection connection)
	{
		global::BasePlayer basePlayer = global::BasePlayer.FindSleeping(connection.userid);
		if (basePlayer == null)
		{
			return null;
		}
		if (!basePlayer.IsSleeping())
		{
			UnityEngine.Debug.LogWarning("Player spawning into sleeper that isn't sleeping!");
			basePlayer.Kill(global::BaseNetworkable.DestroyMode.None);
			return null;
		}
		basePlayer.PlayerInit(connection);
		basePlayer.inventory.SendSnapshot();
		DebugEx.Log(string.Concat(new string[]
		{
			basePlayer.net.connection.ToString(),
			" joined [",
			basePlayer.net.connection.os,
			"/",
			basePlayer.net.connection.ownerid.ToString(),
			"]"
		}), StackTraceLogType.None);
		return basePlayer;
	}

	// Token: 0x060068D6 RID: 26838 RVA: 0x00262610 File Offset: 0x00260810
	public global::BasePlayer SpawnNewPlayer(Network.Connection connection)
	{
		global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindPlayersTeam(connection.userid);
		global::BasePlayer.SpawnPoint spawnPoint = global::ServerMgr.FindSpawnPoint(null, (playerTeam != null) ? playerTeam.teamID : 0UL);
		global::BasePlayer basePlayer = global::GameManager.server.CreateEntity("assets/prefabs/player/player.prefab", spawnPoint.pos, spawnPoint.rot, true).ToPlayer();
		if (Interface.CallHook("OnPlayerSpawn", basePlayer, connection) != null)
		{
			return spawnPoint;
		}
		basePlayer.health = 0f;
		basePlayer.lifestate = global::BaseCombatEntity.LifeState.Dead;
		basePlayer.ResetLifeStateOnSpawn = false;
		basePlayer.limitNetworking = true;
		if (connection == null)
		{
			basePlayer.EnableTransferProtection();
		}
		basePlayer.Spawn();
		basePlayer.limitNetworking = false;
		if (connection != null)
		{
			basePlayer.PlayerInit(connection);
			bool flag = !basePlayer.HasRespawnOptions() && !basePlayer.hasPreviousLife;
			if (global::BaseGameMode.GetActiveGameMode(true))
			{
				global::BaseGameMode.GetActiveGameMode(true).OnNewPlayer(basePlayer, flag);
			}
			else if (flag)
			{
				basePlayer.Respawn();
			}
			DebugEx.Log(string.Format("{0} with steamid {1} joined from ip {2}", basePlayer.displayName, basePlayer.userID.Get(), basePlayer.net.connection.ipaddress), StackTraceLogType.None);
			DebugEx.Log(string.Format("\tNetworkId {0} is {1} ({2})", basePlayer.userID.Get(), basePlayer.net.ID, basePlayer.displayName), StackTraceLogType.None);
			if (basePlayer.net.connection.ownerid != 0UL && basePlayer.net.connection.ownerid != basePlayer.net.connection.userid)
			{
				DebugEx.Log(string.Format("\t{0} is sharing the account {1}", basePlayer, basePlayer.net.connection.ownerid), StackTraceLogType.None);
			}
		}
		if (playerTeam != null && playerTeam.usePartySpawn && spawnPoint.isProcedualSpawn && playerTeam.firstSpawnLocation == default(Vector3))
		{
			playerTeam.firstSpawnLocation = spawnPoint.pos;
		}
		return basePlayer;
	}

	// Token: 0x060068D7 RID: 26839 RVA: 0x002627F0 File Offset: 0x002609F0
	private void ClientReady(Message packet)
	{
		if (packet.connection.state != Network.Connection.State.Welcoming)
		{
			Network.Net.sv.Kick(packet.connection, "Invalid connection state", false);
			return;
		}
		using (ClientReady clientReady = packet.read.Proto<ClientReady>(null))
		{
			foreach (ClientReady.ClientInfo clientInfo in clientReady.clientInfo)
			{
				Interface.CallHook("OnPlayerSetInfo", packet.connection, clientInfo.name, clientInfo.value);
				packet.connection.info.Set(clientInfo.name, clientInfo.value);
			}
			packet.connection.globalNetworking = clientReady.globalNetworking;
			this.connectionQueue.JoinedGame(packet.connection);
			Facepunch.Rust.Analytics.Azure.OnPlayerConnected(packet.connection);
			this.AddPartyMembersToTeam(packet.connection, clientReady.party);
			using (TimeWarning.New("ClientReady", 0))
			{
				global::BasePlayer basePlayer;
				using (TimeWarning.New("SpawnPlayerSleeping", 0))
				{
					basePlayer = this.SpawnPlayerSleeping(packet.connection);
				}
				if (basePlayer == null)
				{
					using (TimeWarning.New("SpawnNewPlayer", 0))
					{
						basePlayer = this.SpawnNewPlayer(packet.connection);
					}
				}
				basePlayer.SendRespawnOptions();
				basePlayer.LoadClanInfo();
				if (basePlayer != null)
				{
					CompanionServer.Util.SendSignedInNotification(basePlayer);
				}
			}
		}
		global::ServerMgr.SendReplicatedVars(packet.connection);
	}

	// Token: 0x060068D8 RID: 26840 RVA: 0x002629FC File Offset: 0x00260BFC
	private void AddPartyMembersToTeam(Network.Connection connection, PartyData party)
	{
		if (party == null || party.members == null || party.members.Count == 0)
		{
			return;
		}
		global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindByJoinKey(party.joinKey);
		if (playerTeam == null)
		{
			foreach (PartyMemberData partyMemberData in party.members)
			{
				if (!global::RelationshipManager.ServerInstance.IsPlayerInTeam(partyMemberData.steamId))
				{
					SingletonComponent<global::ServerMgr>.Instance.persistance.SetDefaultPlayerName(partyMemberData.steamId, partyMemberData.name);
					if (playerTeam == null)
					{
						playerTeam = global::RelationshipManager.ServerInstance.CreatePartyTeam(party.joinKey);
					}
					playerTeam.AddPlayer(partyMemberData.steamId, false);
					if (playerTeam.members.Count == 1 || partyMemberData.isLeader)
					{
						playerTeam.teamLeader = partyMemberData.steamId;
					}
				}
			}
			return;
		}
		if (global::RelationshipManager.ServerInstance.IsPlayerInTeam(connection.userid))
		{
			return;
		}
		playerTeam.AddPlayer(connection.userid, false);
	}

	// Token: 0x060068D9 RID: 26841 RVA: 0x00262B0C File Offset: 0x00260D0C
	private void OnRPCMessage(Message packet)
	{
		this.timer.Restart();
		NetworkableId uid = packet.read.EntityID();
		uint num = packet.read.UInt32();
		if (ConVar.Server.rpclog_enabled)
		{
			this.rpcHistory.Increment(num);
		}
		global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(uid) as global::BaseEntity;
		if (baseEntity == null)
		{
			return;
		}
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			PacketProfiler.LogDetailedInbound(Message.Type.RPCMessage, baseEntity.net.ID, baseEntity.PrefabName, (int)packet.read.Length, null, Epoch.Current, true, global::StringPool.Get(num));
		}
		baseEntity.SendDemoTransientEntity();
		baseEntity.SV_RPCMessage(num, packet);
		if (this.timer.Elapsed > Facepunch.Rust.Profiling.RuntimeProfiler.RpcWarningThreshold)
		{
			Facepunch.Rust.Profiling.LagSpikeProfiler.RPC(this.timer.Elapsed, packet, baseEntity, num);
		}
	}

	// Token: 0x060068DA RID: 26842 RVA: 0x00262BDC File Offset: 0x00260DDC
	private void OnPlayerTick(Message packet)
	{
		global::BasePlayer basePlayer = packet.Player();
		if (basePlayer == null)
		{
			return;
		}
		basePlayer.OnReceivedTick(packet.read);
	}

	// Token: 0x060068DB RID: 26843 RVA: 0x00262C08 File Offset: 0x00260E08
	private void OnPlayerVoice(Message packet)
	{
		global::BasePlayer basePlayer = packet.Player();
		if (basePlayer == null)
		{
			return;
		}
		basePlayer.OnReceivedVoice(packet.read.BytesWithSize(10485760U, false));
	}

	// Token: 0x060068DC RID: 26844 RVA: 0x00262C40 File Offset: 0x00260E40
	private void OnGiveUserInformation(Message packet)
	{
		if (packet.connection.state != Network.Connection.State.Unconnected)
		{
			Network.Net.sv.Kick(packet.connection, "Invalid connection state", false);
			return;
		}
		packet.connection.state = Network.Connection.State.Connecting;
		if (packet.read.UInt8() != 228)
		{
			Network.Net.sv.Kick(packet.connection, "Invalid Connection Protocol", false);
			return;
		}
		packet.connection.userid = packet.read.UInt64();
		packet.connection.protocol = packet.read.UInt32();
		packet.connection.os = packet.read.String(128, false);
		packet.connection.username = packet.read.String(256, false);
		if (string.IsNullOrEmpty(packet.connection.os))
		{
			throw new Exception("Invalid OS");
		}
		if (string.IsNullOrEmpty(packet.connection.username))
		{
			Network.Net.sv.Kick(packet.connection, "Invalid Username", false);
			return;
		}
		packet.connection.username = packet.connection.username.Replace('\n', ' ').Replace('\r', ' ').Replace('\t', ' ').Trim();
		if (string.IsNullOrEmpty(packet.connection.username))
		{
			Network.Net.sv.Kick(packet.connection, "Invalid Username", false);
			return;
		}
		string text = string.Empty;
		string branch = ConVar.Server.branch;
		if (packet.read.Unread >= 4)
		{
			text = packet.read.String(128, false);
		}
		Interface.CallHook("OnClientAuth", packet.connection);
		if (branch != string.Empty && branch != text)
		{
			string[] array = new string[7];
			array[0] = "Kicking ";
			int num = 1;
			Network.Connection connection = packet.connection;
			array[num] = ((connection != null) ? connection.ToString() : null);
			array[2] = " - their branch is '";
			array[3] = text;
			array[4] = "' not '";
			array[5] = branch;
			array[6] = "'";
			DebugEx.Log(string.Concat(array), StackTraceLogType.None);
			Network.Net.sv.Kick(packet.connection, "Wrong Steam Beta: Requires '" + branch + "' branch!", false);
			return;
		}
		if (packet.connection.protocol > 2621U)
		{
			string[] array2 = new string[6];
			array2[0] = "Kicking ";
			int num2 = 1;
			Network.Connection connection2 = packet.connection;
			array2[num2] = ((connection2 != null) ? connection2.ToString() : null);
			array2[2] = " - their protocol is ";
			array2[3] = packet.connection.protocol.ToString();
			array2[4] = " not ";
			array2[5] = 2621.ToString();
			DebugEx.Log(string.Concat(array2), StackTraceLogType.None);
			Network.Net.sv.Kick(packet.connection, "Wrong Connection Protocol: Server update required!", false);
			return;
		}
		if (packet.connection.protocol < 2621U)
		{
			string[] array3 = new string[6];
			array3[0] = "Kicking ";
			int num3 = 1;
			Network.Connection connection3 = packet.connection;
			array3[num3] = ((connection3 != null) ? connection3.ToString() : null);
			array3[2] = " - their protocol is ";
			array3[3] = packet.connection.protocol.ToString();
			array3[4] = " not ";
			array3[5] = 2621.ToString();
			DebugEx.Log(string.Concat(array3), StackTraceLogType.None);
			Network.Net.sv.Kick(packet.connection, "Wrong Connection Protocol: Client update required!", false);
			return;
		}
		packet.connection.token = packet.read.BytesWithSize(512U, false);
		if (packet.connection.token == null || packet.connection.token.Length < 1)
		{
			Network.Net.sv.Kick(packet.connection, "Invalid Token", false);
			return;
		}
		packet.connection.anticheatId = packet.read.StringRaw(128, false);
		packet.connection.anticheatToken = packet.read.StringRaw(2048, false);
		packet.connection.clientChangeset = packet.read.Int32();
		packet.connection.clientBuildTime = packet.read.Int64();
		packet.connection.language = packet.read.String(256, false);
		this.auth.OnNewConnection(packet.connection);
	}

	// Token: 0x060068DF RID: 26847 RVA: 0x00263108 File Offset: 0x00261308
	[CompilerGenerated]
	internal static void <RecheckPremiumStatus>g__RecheckPremiumStatusImpl|35_1(List<Network.Connection> connections)
	{
		global::ServerMgr.<<RecheckPremiumStatus>g__RecheckPremiumStatusImpl|35_1>d <<RecheckPremiumStatus>g__RecheckPremiumStatusImpl|35_1>d;
		<<RecheckPremiumStatus>g__RecheckPremiumStatusImpl|35_1>d.<>t__builder = AsyncVoidMethodBuilder.Create();
		<<RecheckPremiumStatus>g__RecheckPremiumStatusImpl|35_1>d.connections = connections;
		<<RecheckPremiumStatus>g__RecheckPremiumStatusImpl|35_1>d.<>1__state = -1;
		<<RecheckPremiumStatus>g__RecheckPremiumStatusImpl|35_1>d.<>t__builder.Start<global::ServerMgr.<<RecheckPremiumStatus>g__RecheckPremiumStatusImpl|35_1>d>(ref <<RecheckPremiumStatus>g__RecheckPremiumStatusImpl|35_1>d);
	}

	// Token: 0x040058B8 RID: 22712
	public const string BYPASS_PROCEDURAL_SPAWN_PREF = "bypassProceduralSpawn";

	// Token: 0x040058B9 RID: 22713
	private global::ConnectionAuth auth;

	// Token: 0x040058BC RID: 22716
	public global::UserPersistance persistance;

	// Token: 0x040058BD RID: 22717
	public global::PlayerStateManager playerStateManager;

	// Token: 0x040058BE RID: 22718
	private global::AIThinkManager.QueueType aiTick;

	// Token: 0x040058BF RID: 22719
	private Stopwatch methodTimer = new Stopwatch();

	// Token: 0x040058C0 RID: 22720
	private Stopwatch updateTimer = new Stopwatch();

	// Token: 0x040058C1 RID: 22721
	private global::RealTimeSinceEx sinceLastPremiumRecheck = 0.0;

	// Token: 0x040058C2 RID: 22722
	private List<ulong> bannedPlayerNotices = new List<ulong>();

	// Token: 0x040058C3 RID: 22723
	private string _AssemblyHash;

	// Token: 0x040058C4 RID: 22724
	public IEnumerator restartCoroutine;

	// Token: 0x040058C5 RID: 22725
	public static readonly Translate.Phrase SERVER_RESTARTING = new Translate.Phrase("server.restarting", "Server Restarting!");

	// Token: 0x040058C6 RID: 22726
	public static readonly Translate.Phrase RESTART_INTERRUPTED_PHRASE = new Translate.Phrase("server.restart_interrupted", "Server Restart interrupted!");

	// Token: 0x040058C7 RID: 22727
	public global::ConnectionQueue connectionQueue = new global::ConnectionQueue();

	// Token: 0x040058C8 RID: 22728
	public TimeAverageValueLookup<Message.Type> packetHistory = new TimeAverageValueLookup<Message.Type>();

	// Token: 0x040058C9 RID: 22729
	public TimeAverageValueLookup<uint> rpcHistory = new TimeAverageValueLookup<uint>();

	// Token: 0x040058CA RID: 22730
	private Stopwatch timer = new Stopwatch();
}
