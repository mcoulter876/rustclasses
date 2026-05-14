using System;
using System.Collections;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Network.Visibility;
using ProtoBuf;
using UnityEngine;

// Token: 0x020002F6 RID: 758
public class TutorialIsland : global::BaseEntity, global::IEntityPingSource
{
	// Token: 0x060030E4 RID: 12516 RVA: 0x0013854C File Offset: 0x0013674C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("TutorialIsland.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060030E5 RID: 12517 RVA: 0x0013858C File Offset: 0x0013678C
	public static ListHashSet<global::TutorialIsland> GetTutorialList(bool isServer)
	{
		if (isServer)
		{
			return global::TutorialIsland.ActiveIslandsServer;
		}
		return null;
	}

	// Token: 0x060030E6 RID: 12518 RVA: 0x00138598 File Offset: 0x00136798
	public static uint GetTutorialGroupId(int index)
	{
		return (uint)(100 + index);
	}

	// Token: 0x060030E7 RID: 12519 RVA: 0x001385A0 File Offset: 0x001367A0
	public static bool IsTutorialNetworkGroup(uint grp)
	{
		return grp >= 100U && grp < 1000U;
	}

	// Token: 0x17000375 RID: 885
	// (get) Token: 0x060030E8 RID: 12520 RVA: 0x001385B4 File Offset: 0x001367B4
	public static float TutorialWorldStart
	{
		get
		{
			if (global::TutorialIsland._tutorialWorldStart <= 0f)
			{
				global::TutorialIsland._tutorialWorldStart = global::ValidBounds.GetMaximumPoint() - global::TutorialIsland.TutorialBoundsSize;
			}
			return global::TutorialIsland._tutorialWorldStart;
		}
	}

	// Token: 0x17000376 RID: 886
	// (get) Token: 0x060030E9 RID: 12521 RVA: 0x001385D8 File Offset: 0x001367D8
	public static float TutorialWorldNetworkThreshold
	{
		get
		{
			return global::TutorialIsland.TutorialWorldStart - global::TutorialIsland.TutorialBoundsSize;
		}
	}

	// Token: 0x17000377 RID: 887
	// (get) Token: 0x060030EA RID: 12522 RVA: 0x001385E8 File Offset: 0x001367E8
	public static int MaxTutorialIslandCount
	{
		get
		{
			List<Vector3> list = global::TutorialIsland.islandSpawnLocations;
			if (list == null)
			{
				return 0;
			}
			return list.Count;
		}
	}

	// Token: 0x17000378 RID: 888
	// (get) Token: 0x060030EB RID: 12523 RVA: 0x001385FC File Offset: 0x001367FC
	public TimeSpan TutorialDuration
	{
		get
		{
			return TimeSpan.FromSeconds((double)this.tutorialDuration);
		}
	}

	// Token: 0x17000379 RID: 889
	// (get) Token: 0x060030EC RID: 12524 RVA: 0x0013860C File Offset: 0x0013680C
	public float DisconnectTimeOutDuration
	{
		get
		{
			if (global::TutorialIsland.AvailableIslandCount() > 0)
			{
				return 900f;
			}
			return 300f;
		}
	}

	// Token: 0x060030ED RID: 12525 RVA: 0x00138624 File Offset: 0x00136824
	public static void GenerateIslandSpawnPoints(bool loadingSave = false)
	{
		if (global::TutorialIsland.islandSpawnLocations != null && global::TutorialIsland.islandSpawnLocations.Count > 0)
		{
			return;
		}
		Vector3 cellSize = new Vector3(400f, 0f, 400f);
		Vector3 vector = new Vector3(-global::ValidBounds.GetMaximumPointTutorial(), 0f, -global::ValidBounds.GetMaximumPointTutorial());
		Vector3 a = new Vector3(global::ValidBounds.GetMaximumPointTutorial(), 0f, global::ValidBounds.GetMaximumPointTutorial());
		global::TutorialIsland.islandSpawnLocations = new List<Vector3>();
		global::TutorialIslandSpawner.GetEdgeSpawnPoints(global::TutorialIsland.islandSpawnLocations, vector, a - vector, cellSize, 1, out global::TutorialIsland.WorldBoundsMinusTutorialIslands);
		for (int i = 0; i < global::TutorialIsland.islandSpawnLocations.Count; i++)
		{
			Bounds bounds = new OBB(global::TutorialIsland.islandSpawnLocations[i], Quaternion.identity, new Bounds(new Vector3(0f, 25f, 0f), new Vector3(400f, 80f, 400f))).ToBounds();
			if (global::DeepSeaManager.IsInsideDeepSea(bounds))
			{
				global::TutorialIsland.islandSpawnLocations.RemoveAt(i);
				i--;
			}
			else if (global::TutorialIsland.IsOnDeepSeaPortalSide(bounds))
			{
				global::TutorialIsland.islandSpawnLocations.RemoveAt(i);
				i--;
			}
			else
			{
				Group tutorialGroup = global::TutorialIsland.GetTutorialGroup(i);
				tutorialGroup.bounds = bounds;
				tutorialGroup.restricted = true;
			}
		}
		global::TutorialIsland.freeIslandLocations = new List<int>();
		for (int j = 0; j < global::TutorialIsland.islandSpawnLocations.Count; j++)
		{
			global::TutorialIsland.freeIslandLocations.Add(j);
		}
	}

	// Token: 0x060030EE RID: 12526 RVA: 0x0013878C File Offset: 0x0013698C
	public static bool IsOnDeepSeaPortalSide(Bounds bounds)
	{
		global::CardinalDirection entrancePortalDirection = global::DeepSeaManager.GetEntrancePortalDirection();
		if (entrancePortalDirection == global::CardinalDirection.None)
		{
			return false;
		}
		switch (entrancePortalDirection)
		{
		case global::CardinalDirection.North:
			return bounds.center.z >= 0f;
		case global::CardinalDirection.East:
			return bounds.center.x >= 0f;
		case global::CardinalDirection.South:
			return bounds.center.z <= 0f;
		case global::CardinalDirection.West:
			return bounds.center.x <= 0f;
		default:
			return false;
		}
	}

	// Token: 0x060030EF RID: 12527 RVA: 0x0013881C File Offset: 0x00136A1C
	public static Group GetTutorialGroup(int index)
	{
		return Network.Net.sv.visibility.Get((uint)(100 + index));
	}

	// Token: 0x060030F0 RID: 12528 RVA: 0x00138834 File Offset: 0x00136A34
	public static int AvailableIslandCount()
	{
		return global::TutorialIsland.freeIslandLocations.Count;
	}

	// Token: 0x060030F1 RID: 12529 RVA: 0x00138840 File Offset: 0x00136A40
	public static bool ShouldPlayerResumeTutorial(global::BasePlayer player)
	{
		return !(player == null) && player.IsInTutorial;
	}

	// Token: 0x060030F2 RID: 12530 RVA: 0x00138854 File Offset: 0x00136A54
	public static bool ShouldPlayerBeAskedToStartTutorial(global::BasePlayer player)
	{
		if (!ConVar.Server.tutorialEnabled)
		{
			return false;
		}
		if (player.IsNpc || player.IsBot)
		{
			return false;
		}
		if (player.IsInTutorial)
		{
			return false;
		}
		if (!global::TutorialIsland.SpawnTutorialIslandForNewPlayer)
		{
			return false;
		}
		if (!global::TutorialIsland.HasAvailableTutorialIsland)
		{
			return false;
		}
		bool infoBool = player.GetInfoBool("client.hasdeclinedtutorial", false);
		return !player.GetInfoBool("client.hascompletedtutorial", false) && !infoBool;
	}

	// Token: 0x060030F3 RID: 12531 RVA: 0x001388BC File Offset: 0x00136ABC
	public static global::TutorialIsland RestoreOrCreateIslandForPlayer(global::BasePlayer player, bool triggerAnalytics)
	{
		if (player.IsNpc || player.IsBot)
		{
			return null;
		}
		bool flag = !player.HasPlayerFlag(global::BasePlayer.PlayerFlags.IsInTutorial);
		global::TutorialIsland tutorialIsland = flag ? global::TutorialIsland.CreateIslandForPlayer(player) : player.GetCurrentTutorialIsland();
		if (!flag && tutorialIsland != null)
		{
			global::TutorialIsland.SetupGroup(tutorialIsland.SpawnLocationIndex, tutorialIsland.transform.position, tutorialIsland.transform.rotation);
		}
		if (tutorialIsland == null)
		{
			return null;
		}
		tutorialIsland.UpdateNetworkGroup();
		player.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsInTutorial, true);
		if (flag)
		{
			player.net.SwitchGroup(tutorialIsland.net.group);
			player.Teleport(tutorialIsland.InitialSpawnPoint.position);
			player.transform.rotation = tutorialIsland.InitialSpawnPoint.rotation;
			player.OnStartedTutorial();
			player.inventory.GiveDefaultItems();
			if (triggerAnalytics)
			{
				Facepunch.Rust.Analytics.Azure.OnTutorialStarted(player);
			}
		}
		else
		{
			player.net.SwitchGroup(global::BaseNetworkable.LimboNetworkGroup);
			player.UpdateNetworkGroup();
			foreach (global::BaseEntity baseEntity in tutorialIsland.children)
			{
				global::TutorialContainer tutorialContainer = baseEntity as global::TutorialContainer;
				if (tutorialContainer != null)
				{
					tutorialIsland.TutorialContainer = tutorialContainer;
				}
			}
		}
		player.UpdateNetworkGroup();
		player.SendNetworkUpdateImmediate();
		player.ClientRPC(global::RpcTarget.Player("OnTutorialStarted", player), tutorialIsland.TimeOfDay, tutorialIsland.Weather.name);
		tutorialIsland.TestMission = null;
		if (flag)
		{
			if (tutorialIsland.TestMission == null)
			{
				SingletonComponent<InvokeHandler>.Instance.Invoke(new Action(tutorialIsland.StartInitialConversation), 1.5f);
			}
			else
			{
				Debug.LogWarning("Starting test mission instead of initial conversation, clear TestMission field to test actual tutorial");
				global::BaseMission.AssignMission(player, tutorialIsland.StartTutorialNPC, tutorialIsland.TestMission);
			}
		}
		Debug.Log(player.displayName + " is being placed on a tutorial island");
		return tutorialIsland;
	}

	// Token: 0x1700037A RID: 890
	// (get) Token: 0x060030F4 RID: 12532 RVA: 0x00138AA0 File Offset: 0x00136CA0
	public static bool HasAvailableTutorialIsland
	{
		get
		{
			return ConVar.Server.tutorialEnabled && global::TutorialIsland.freeIslandLocations.Count > 0;
		}
	}

	// Token: 0x060030F5 RID: 12533 RVA: 0x00138AB8 File Offset: 0x00136CB8
	private static global::TutorialIsland CreateIslandForPlayer(global::BasePlayer player)
	{
		Vector3 vector;
		Quaternion quaternion;
		int unusedTutorialIslandLocationRotation = global::TutorialIsland.GetUnusedTutorialIslandLocationRotation(out vector, out quaternion);
		if (unusedTutorialIslandLocationRotation == -1)
		{
			return null;
		}
		Group group = global::TutorialIsland.SetupGroup(unusedTutorialIslandLocationRotation, vector, quaternion);
		global::TutorialIsland tutorialIsland = global::GameManager.server.CreateEntity("assets/prefabs/missions/tutorialisland/tutorialisland.prefab", vector, quaternion, true) as global::TutorialIsland;
		tutorialIsland.SpawnLocationIndex = unusedTutorialIslandLocationRotation;
		tutorialIsland.GenerateNavMesh();
		global::TutorialIsland.ActiveIslandsServer.Add(tutorialIsland);
		global::TutorialIsland.AddIslandBounds(tutorialIsland.WorldSpaceBounds(), group.ID, true);
		tutorialIsland.ForPlayer.Set(player);
		tutorialIsland.Spawn();
		return tutorialIsland;
	}

	// Token: 0x060030F6 RID: 12534 RVA: 0x00138B3C File Offset: 0x00136D3C
	private static Group SetupGroup(int spawnLocationIndex, Vector3 worldPos, Quaternion worldRot)
	{
		Group tutorialGroup = global::TutorialIsland.GetTutorialGroup(spawnLocationIndex);
		tutorialGroup.bounds = new OBB(worldPos, worldRot, new Bounds(new Vector3(0f, 25f, 0f), new Vector3(400f, 80f, 400f))).ToBounds();
		tutorialGroup.restricted = true;
		return tutorialGroup;
	}

	// Token: 0x060030F7 RID: 12535 RVA: 0x00138B98 File Offset: 0x00136D98
	private static int GetUnusedTutorialIslandLocationRotation(out Vector3 worldPos, out Quaternion worldRot)
	{
		worldRot = Quaternion.identity;
		worldPos = Vector3.zero;
		if (global::TutorialIsland.AvailableIslandCount() == 0)
		{
			return -1;
		}
		if (global::TutorialIsland.OverrideTutorialLocation != Vector3.zero)
		{
			int num = -1;
			float num2 = float.MaxValue;
			for (int i = 0; i < global::TutorialIsland.freeIslandLocations.Count; i++)
			{
				float num3 = Vector3.Distance(global::TutorialIsland.OverrideTutorialLocation, global::TutorialIsland.islandSpawnLocations[global::TutorialIsland.freeIslandLocations[i]]);
				if (num3 < num2)
				{
					num = i;
					num2 = num3;
				}
			}
			worldPos = global::TutorialIsland.islandSpawnLocations[num];
			global::TutorialIsland.freeIslandLocations.RemoveAt(num);
			return num;
		}
		int num4 = global::TutorialIsland.freeIslandLocations[0];
		worldPos = global::TutorialIsland.islandSpawnLocations[num4];
		global::TutorialIsland.freeIslandLocations.RemoveAt(0);
		float height = global::TerrainMeta.HeightMap.GetHeight(worldPos);
		if (worldPos.y < height)
		{
			worldPos.y = height;
		}
		return num4;
	}

	// Token: 0x060030F8 RID: 12536 RVA: 0x00138C8C File Offset: 0x00136E8C
	public static void AddIslandFromSave(global::TutorialIsland island)
	{
		Debug.Log("Island being added! Location index: " + island.SpawnLocationIndex.ToString());
		if (global::TutorialIsland.ActiveIslandsServer.Contains(island))
		{
			Debug.Log("Warning, attempting to add duplicate Island!");
			return;
		}
		global::TutorialIsland.ActiveIslandsServer.Add(island);
		global::TutorialIsland.AddIslandBounds(island.WorldSpaceBounds(), global::TutorialIsland.GetTutorialGroupId(island.SpawnLocationIndex), true);
		global::TutorialIsland.freeIslandLocations.Remove(island.SpawnLocationIndex);
		Debug.Log("Free locations remaining: " + global::TutorialIsland.freeIslandLocations.Count.ToString() + ". Next Index: " + global::TutorialIsland.freeIslandLocations[0].ToString());
		island.GenerateNavMesh();
	}

	// Token: 0x060030F9 RID: 12537 RVA: 0x00138D40 File Offset: 0x00136F40
	public void GenerateNavMesh()
	{
		if (this.MonumentNavMesh == null)
		{
			return;
		}
		base.StartCoroutine(this.UpdateNavMesh());
	}

	// Token: 0x060030FA RID: 12538 RVA: 0x00138D60 File Offset: 0x00136F60
	public IEnumerator UpdateNavMesh()
	{
		yield return base.StartCoroutine(this.MonumentNavMesh.UpdateNavMeshAndWait());
		yield break;
	}

	// Token: 0x060030FB RID: 12539 RVA: 0x00138D70 File Offset: 0x00136F70
	private void StartInitialConversation()
	{
		global::BasePlayer basePlayer = this.ForPlayer.Get(base.isServer);
		if (basePlayer != null && (basePlayer.IsSleeping() || basePlayer.IsDucked()))
		{
			base.Invoke(new Action(this.StartInitialConversation), 0.1f);
			return;
		}
		if (!this.readyToStartConversation)
		{
			this.readyToStartConversation = true;
			base.Invoke(new Action(this.StartInitialConversation), 0.5f);
			return;
		}
		this.StartTutorialNPC.Server_BeginTalking(this.ForPlayer.Get(base.isServer));
	}

	// Token: 0x060030FC RID: 12540 RVA: 0x00138E04 File Offset: 0x00137004
	public override void ServerInit()
	{
		base.ServerInit();
		base.Invoke(new Action(this.InitSpawnGroups), 1f);
		base.InvokeRandomized(new Action(this.Tick), this.tickRate, this.tickRate, 0.1f);
	}

	// Token: 0x060030FD RID: 12541 RVA: 0x00138E54 File Offset: 0x00137054
	private void InitSpawnGroups()
	{
		List<global::SpawnGroup> list = Facepunch.Pool.Get<List<global::SpawnGroup>>();
		base.gameObject.GetComponentsInChildren<global::SpawnGroup>(list);
		foreach (global::SpawnGroup spawnGroup in list)
		{
			if (spawnGroup != null)
			{
				spawnGroup.Spawn();
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::SpawnGroup>(ref list);
	}

	// Token: 0x060030FE RID: 12542 RVA: 0x00138EC4 File Offset: 0x001370C4
	public void OnPlayerBuiltConstruction(global::BasePlayer player)
	{
		base.ClientRPC(global::RpcTarget.Player("ClientOnPlayerBuiltConstruction", player));
	}

	// Token: 0x060030FF RID: 12543 RVA: 0x00138ED8 File Offset: 0x001370D8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.tutorialIsland == null)
		{
			info.msg.tutorialIsland = Facepunch.Pool.Get<ProtoBuf.TutorialIsland>();
		}
		ProtoBuf.TutorialIsland tutorialIsland = info.msg.tutorialIsland;
		tutorialIsland.targetPlayer = this.ForPlayer.uid;
		tutorialIsland.disconnectDuration = this.disconnectedDuration;
		tutorialIsland.spawnLocationIndex = this.SpawnLocationIndex;
		if (info.forDisk)
		{
			tutorialIsland.tutorialDuration = this.tutorialDuration;
		}
	}

	// Token: 0x06003100 RID: 12544 RVA: 0x00138F54 File Offset: 0x00137154
	public void GetBuildTargets(List<global::TutorialBuildTarget> targetList, uint targetPrefab)
	{
		foreach (global::TutorialBuildTarget tutorialBuildTarget in this.buildTargets)
		{
			if (tutorialBuildTarget.TargetPrefab.isValid && tutorialBuildTarget.TargetPrefab.Get().prefabID == targetPrefab)
			{
				targetList.Add(tutorialBuildTarget);
			}
		}
	}

	// Token: 0x06003101 RID: 12545 RVA: 0x00138FA4 File Offset: 0x001371A4
	public Vector3 GetWorldPosOfBuildTarget(int index)
	{
		if (this.buildTargets.Length != 0)
		{
			return this.buildTargets[index].transform.position;
		}
		return base.transform.position;
	}

	// Token: 0x06003102 RID: 12546 RVA: 0x00138FD0 File Offset: 0x001371D0
	public void StartEndingCinematic(global::BasePlayer player)
	{
		global::BaseMountable mounted = player.GetMounted();
		Vector3 pos = player.transform.position.WithY(ConVar.Env.oceanlevel);
		if (mounted != null && mounted.VehicleParent() != null)
		{
			this.kayakToAnchor = (mounted.VehicleParent() as global::Kayak);
			if (this.kayakToAnchor != null)
			{
				this.kayakToAnchor.PrepareForTutorialCinematic(this.KayakPoint.rotation);
				this.kayakAnchorPoint = pos;
				this.kayakToAnchor.rigidBody.isKinematic = true;
				this.kayakToAnchor.rigidBody.useGravity = false;
				base.InvokeRepeating(new Action(this.AnchorKayak), 0f, 0f);
			}
		}
		global::CinematicScenePlaybackEntity cinematicScenePlaybackEntity = global::GameManager.server.CreateEntity("assets/prefabs/missions/tutorialisland/endtutorialcinematic.prefab", pos, this.KayakPoint.rotation, true) as global::CinematicScenePlaybackEntity;
		cinematicScenePlaybackEntity.AssignPlayer(player);
		cinematicScenePlaybackEntity.Spawn();
	}

	// Token: 0x06003103 RID: 12547 RVA: 0x001390BC File Offset: 0x001372BC
	private void AnchorKayak()
	{
		if (this.kayakToAnchor != null)
		{
			this.kayakToAnchor.transform.position = this.kayakAnchorPoint;
		}
	}

	// Token: 0x06003104 RID: 12548 RVA: 0x001390E4 File Offset: 0x001372E4
	public void OnPlayerCompletedTutorial(global::BasePlayer player, bool isQuit, bool triggerAnalytics)
	{
		if (this.ForPlayer.Get(true) != player)
		{
			Debug.LogWarning(string.Format("Attempting to complete tutorial for non-matching player {0} != {1}", this.ForPlayer.Get(true), player));
			return;
		}
		bool isInTutorial = player.IsInTutorial;
		if (triggerAnalytics)
		{
			if (isQuit)
			{
				global::BaseMission.MissionInstance activeMissionInstance = player.GetActiveMissionInstance();
				Facepunch.Rust.Analytics.Azure.OnTutorialQuit(player, (activeMissionInstance != null && activeMissionInstance.GetMission() != null) ? activeMissionInstance.GetMission().shortname : "NULL");
			}
			else
			{
				Facepunch.Rust.Analytics.Azure.OnTutorialCompleted(player, this.tutorialDuration);
				player.GiveAchievement("COMPLETE_TUTORIAL", true);
			}
		}
		base.Invoke(new Action(this.KillPlayerAtEndOfTutorial), 0.1f);
		base.InvokeRepeating(new Action(this.DelayedCompleteTutorial), 0.5f, 0.5f);
	}

	// Token: 0x06003105 RID: 12549 RVA: 0x001391AC File Offset: 0x001373AC
	private void KillPlayerAtEndOfTutorial()
	{
		Debug.Log("Kill player");
		global::BasePlayer basePlayer = this.ForPlayer.Get(true);
		basePlayer.ClientRPC(global::RpcTarget.Player("NotifyTutorialCompleted", basePlayer));
		basePlayer.ClearTutorial();
		global::ServerMgr.SendReplicatedVars(basePlayer.Connection);
		PlayerLifeStory.DeathInfo deathInfo = Facepunch.Pool.Get<PlayerLifeStory.DeathInfo>();
		deathInfo.attackerName = "scientistnpc_full_any";
		if (basePlayer.IsGod())
		{
			basePlayer.net.connection.info.Set("global.god", "0");
		}
		basePlayer.SetOverrideDeathBlow(deathInfo);
		basePlayer.Hurt(9999f);
		if (basePlayer.IsGod())
		{
			Debug.LogWarning("Attempting to kill player " + basePlayer.displayName + " at end of tutorial but god mode is active!");
		}
		basePlayer.ClearTutorial_PostDeath();
	}

	// Token: 0x06003106 RID: 12550 RVA: 0x00139264 File Offset: 0x00137464
	private void DelayedCompleteTutorial()
	{
		global::BasePlayer basePlayer = this.ForPlayer.Get(true);
		if (basePlayer != null && basePlayer.IsDead())
		{
			return;
		}
		this.ForPlayer.Set(null);
		this.Return();
	}

	// Token: 0x06003107 RID: 12551 RVA: 0x001392A4 File Offset: 0x001374A4
	public void Return()
	{
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(this.WorldSpaceBounds(), list, -1, QueryTriggerInteraction.Collide);
		foreach (global::BaseEntity baseEntity in list)
		{
			if (!(baseEntity is global::BasePlayer) && !(baseEntity is global::TutorialIsland) && !baseEntity.isClient && !baseEntity.IsDestroyed)
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		global::BasePlayer basePlayer = this.ForPlayer.Get(true);
		if (basePlayer != null)
		{
			basePlayer.AbandonActiveMission();
		}
		this.ForPlayer.Set(null);
		global::TutorialIsland.ReturnIsland(this);
		this.disconnectedDuration = 0f;
	}

	// Token: 0x06003108 RID: 12552 RVA: 0x00139368 File Offset: 0x00137568
	private static void ReturnIsland(global::TutorialIsland island)
	{
		global::TutorialIsland.freeIslandLocations.Add(island.SpawnLocationIndex);
		island.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06003109 RID: 12553 RVA: 0x00139384 File Offset: 0x00137584
	public void Tick()
	{
		this.TickPlayerConnectionStatus();
	}

	// Token: 0x0600310A RID: 12554 RVA: 0x0013938C File Offset: 0x0013758C
	private void TickPlayerConnectionStatus()
	{
		global::BasePlayer basePlayer = this.ForPlayer.Get(base.isServer);
		this.tutorialDuration += this.tickRate;
		if (basePlayer == null || basePlayer.IsSleeping())
		{
			this.disconnectedDuration += this.tickRate;
			if (this.disconnectedDuration >= this.DisconnectTimeOutDuration)
			{
				if (basePlayer != null)
				{
					basePlayer.ClearTutorial();
					basePlayer.Hurt(99999f);
					basePlayer.ClearTutorial_PostDeath();
					basePlayer.ClientRPCPlayer(null, basePlayer, "NotifyTutorialCompleted");
				}
				this.Return();
				return;
			}
		}
		else
		{
			this.disconnectedDuration = 0f;
			if (basePlayer != null && this.rockDefinition != null && this.rockCheck > 10f)
			{
				this.rockCheck = 0f;
				if (!this.SearchPlayerForItem(this.rockDefinition, basePlayer) && basePlayer.inventory.HasEmptySlotInBeltOrMain())
				{
					global::Item item = global::ItemManager.Create(this.rockDefinition, 1, 0UL, true);
					if (!basePlayer.inventory.GiveItem(item, null, global::GiveItemOptions.None))
					{
						item.Remove(0f);
					}
				}
			}
		}
	}

	// Token: 0x0600310B RID: 12555 RVA: 0x001394B4 File Offset: 0x001376B4
	private bool SearchPlayerForItem(global::ItemDefinition targetItem, global::BasePlayer player)
	{
		foreach (global::Item item in player.inventory.containerBelt.itemList)
		{
			if (item.info == targetItem || item.info.isRedirectOf == targetItem)
			{
				return true;
			}
		}
		foreach (global::Item item2 in player.inventory.containerMain.itemList)
		{
			if (item2.info == targetItem || item2.info.isRedirectOf == targetItem)
			{
				return true;
			}
		}
		foreach (global::Item item3 in player.inventory.containerWear.itemList)
		{
			if (item3.info == targetItem || item3.info.isRedirectOf == targetItem)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600310C RID: 12556 RVA: 0x0013960C File Offset: 0x0013780C
	public bool IsPingValid(MapNote note)
	{
		foreach (global::TutorialBuildTarget tutorialBuildTarget in this.buildTargets)
		{
			if (tutorialBuildTarget.gameObject.activeSelf && Vector3.Distance(tutorialBuildTarget.transform.position, note.worldPosition) < 0.1f)
			{
				return true;
			}
		}
		return (note.worldPosition - this.KayakPoint.position).sqrMagnitude < 10f;
	}

	// Token: 0x0600310D RID: 12557 RVA: 0x00139688 File Offset: 0x00137888
	public static global::TutorialIsland GetClosestTutorialIsland(Vector3 position, float maxRange)
	{
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < global::TutorialIsland.ActiveIslandsServer.Count; i++)
		{
			global::TutorialIsland tutorialIsland = global::TutorialIsland.ActiveIslandsServer[i];
			if (tutorialIsland != null)
			{
				float num3 = tutorialIsland.Distance2D(position);
				if (num3 < maxRange && num3 < num2)
				{
					num2 = num3;
					num = i;
				}
			}
		}
		if (num < 0)
		{
			return null;
		}
		return global::TutorialIsland.ActiveIslandsServer[num];
	}

	// Token: 0x0600310E RID: 12558 RVA: 0x001396F0 File Offset: 0x001378F0
	[ServerVar]
	public static void debugIslandPositions(ConsoleSystem.Arg arg)
	{
		if (global::TutorialIsland.islandSpawnLocations == null)
		{
			return;
		}
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			return;
		}
		foreach (Vector3 vector in global::TutorialIsland.islandSpawnLocations)
		{
			UnityEngine.DDraw.Sphere(basePlayer, vector, 5f, Color.yellow, 60f, true, true);
			OBB obb = new OBB(vector, Quaternion.identity, new Bounds(new Vector3(0f, 25f, 0f), new Vector3(400f, 80f, 400f)));
			UnityEngine.DDraw.Bounds(basePlayer, obb.ToBounds(), Color.yellow, 60f, true, true);
		}
	}

	// Token: 0x0600310F RID: 12559 RVA: 0x001397C0 File Offset: 0x001379C0
	public void OnPlayerStartedMission(global::BasePlayer player)
	{
		global::TutorialBuildTarget[] array = this.buildTargets;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].UpdateActive(player);
		}
	}

	// Token: 0x06003110 RID: 12560 RVA: 0x001397EC File Offset: 0x001379EC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.tutorialIsland != null)
		{
			ProtoBuf.TutorialIsland tutorialIsland = info.msg.tutorialIsland;
			this.ForPlayer.uid = tutorialIsland.targetPlayer;
			this.SpawnLocationIndex = tutorialIsland.spawnLocationIndex;
			this.disconnectedDuration = tutorialIsland.disconnectDuration;
			this.tutorialDuration = tutorialIsland.tutorialDuration;
			if (base.isServer && info.fromDisk)
			{
				global::TutorialIsland.AddIslandFromSave(this);
			}
		}
	}

	// Token: 0x06003111 RID: 12561 RVA: 0x00139864 File Offset: 0x00137A64
	public bool CheckPlacement(global::Construction toConstruct, global::Construction.Target target, ref global::Construction.Placement placement)
	{
		global::TutorialBuildTarget[] array = this.buildTargets;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].IsValid(toConstruct, target, ref placement))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003112 RID: 12562 RVA: 0x00139898 File Offset: 0x00137A98
	public bool CheckPlacement(global::BasePlayer forPlayer, global::Deployable deployable, Vector3 worldPosition, Quaternion worldRotation)
	{
		global::TutorialBuildTarget[] array = this.buildTargets;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].IsValid(forPlayer, deployable, worldPosition, worldRotation))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003113 RID: 12563 RVA: 0x001398CC File Offset: 0x00137ACC
	public override void InitShared()
	{
		base.InitShared();
		this.buildTargets = base.GetComponentsInChildren<global::TutorialBuildTarget>();
	}

	// Token: 0x06003114 RID: 12564 RVA: 0x001398E0 File Offset: 0x00137AE0
	public override void DestroyShared()
	{
		base.DestroyShared();
		if (base.isServer && global::TutorialIsland.ActiveIslandsServer.Contains(this))
		{
			global::TutorialIsland.RemoveIslandBounds(global::TutorialIsland.GetTutorialGroupId(this.SpawnLocationIndex), true);
			global::TutorialIsland.ActiveIslandsServer.Remove(this);
		}
	}

	// Token: 0x06003115 RID: 12565 RVA: 0x0013991C File Offset: 0x00137B1C
	private static void AddIslandBounds(OBB worldBounds, uint netId, bool isServer)
	{
		global::TutorialIsland.IslandBounds val = new global::TutorialIsland.IslandBounds
		{
			Id = netId,
			WorldBounds = worldBounds
		};
		if (isServer)
		{
			global::TutorialIsland.BoundsListServer.TryAdd(val);
		}
	}

	// Token: 0x06003116 RID: 12566 RVA: 0x00139954 File Offset: 0x00137B54
	private static void RemoveIslandBounds(uint netId, bool isServer)
	{
		if (isServer)
		{
			for (int i = 0; i < global::TutorialIsland.BoundsListServer.Count; i++)
			{
				if (global::TutorialIsland.BoundsListServer[i].Id == netId)
				{
					global::TutorialIsland.BoundsListServer.RemoveAt(i);
					return;
				}
			}
		}
	}

	// Token: 0x06003117 RID: 12567 RVA: 0x00139998 File Offset: 0x00137B98
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x06003118 RID: 12568 RVA: 0x0013999C File Offset: 0x00137B9C
	public override bool ForceDeployableSetParent()
	{
		return true;
	}

	// Token: 0x04001C5C RID: 7260
	public global::EntityRef<global::BasePlayer> ForPlayer;

	// Token: 0x04001C5D RID: 7261
	public Transform InitialSpawnPoint;

	// Token: 0x04001C5E RID: 7262
	public Transform MidMissionSpawnPoint;

	// Token: 0x04001C5F RID: 7263
	public int SpawnLocationIndex;

	// Token: 0x04001C60 RID: 7264
	public global::TutorialNPC StartTutorialNPC;

	// Token: 0x04001C61 RID: 7265
	public global::TutorialContainer TutorialContainer;

	// Token: 0x04001C62 RID: 7266
	public global::MonumentNavMesh MonumentNavMesh;

	// Token: 0x04001C63 RID: 7267
	public global::MeshTerrainRoot MeshTerrain;

	// Token: 0x04001C64 RID: 7268
	public Transform KayakPoint;

	// Token: 0x04001C65 RID: 7269
	public global::BaseMission FinalMission;

	// Token: 0x04001C66 RID: 7270
	[Range(0f, 24f)]
	public float TimeOfDay = 18f;

	// Token: 0x04001C67 RID: 7271
	public global::ItemDefinition rockDefinition;

	// Token: 0x04001C68 RID: 7272
	public global::WeatherPreset Weather;

	// Token: 0x04001C69 RID: 7273
	[Header("Debugging")]
	public global::TutorialMission TestMission;

	// Token: 0x04001C6A RID: 7274
	private global::TutorialBuildTarget[] buildTargets;

	// Token: 0x04001C6B RID: 7275
	public static Translate.Phrase NoTutorialIslandsAvailablePhrase = new Translate.Phrase("no_tutorial_islands_available", "No Tutorial Islands are currently available, please try again later...");

	// Token: 0x04001C6C RID: 7276
	public static Translate.Phrase TutorialIslandStartCooldown = new Translate.Phrase("tutorial_island_start_cooldown", "Please wait {0} seconds before starting the tutorial again");

	// Token: 0x04001C6D RID: 7277
	public static ListHashSet<global::TutorialIsland.IslandBounds> BoundsListServer = new ListHashSet<global::TutorialIsland.IslandBounds>();

	// Token: 0x04001C6E RID: 7278
	public static float TutorialBoundsSize = 400f;

	// Token: 0x04001C6F RID: 7279
	[ServerVar(Saved = true)]
	public static bool SpawnTutorialIslandForNewPlayer = true;

	// Token: 0x04001C70 RID: 7280
	private static ListHashSet<global::TutorialIsland> ActiveIslandsServer = new ListHashSet<global::TutorialIsland>();

	// Token: 0x04001C71 RID: 7281
	[ServerVar(Saved = true)]
	public static bool EnforceTrespassChecks = true;

	// Token: 0x04001C72 RID: 7282
	[ServerVar(Help = "Will place the tutorial as close as possible to this pos, only for debugging")]
	public static Vector3 OverrideTutorialLocation = Vector3.zero;

	// Token: 0x04001C73 RID: 7283
	private const string TutorialIslandAssetPath = "assets/prefabs/missions/tutorialisland/tutorialisland.prefab";

	// Token: 0x04001C74 RID: 7284
	private static float _tutorialWorldStart = 0f;

	// Token: 0x04001C75 RID: 7285
	public static Bounds WorldBoundsMinusTutorialIslands;

	// Token: 0x04001C76 RID: 7286
	private static List<Vector3> islandSpawnLocations;

	// Token: 0x04001C77 RID: 7287
	private static List<int> freeIslandLocations;

	// Token: 0x04001C78 RID: 7288
	private float tutorialDuration;

	// Token: 0x04001C79 RID: 7289
	private float disconnectedDuration;

	// Token: 0x04001C7A RID: 7290
	private bool readyToStartConversation;

	// Token: 0x04001C7B RID: 7291
	private float tickRate = 1f;

	// Token: 0x04001C7C RID: 7292
	private Vector3 kayakAnchorPoint = Vector3.zero;

	// Token: 0x04001C7D RID: 7293
	private global::Kayak kayakToAnchor;

	// Token: 0x04001C7E RID: 7294
	private TimeSince rockCheck;

	// Token: 0x020002F7 RID: 759
	public struct IslandBounds
	{
		// Token: 0x0600311B RID: 12571 RVA: 0x00139A40 File Offset: 0x00137C40
		public bool Contains(Vector3 pos)
		{
			return this.WorldBounds.Contains(pos);
		}

		// Token: 0x04001C7F RID: 7295
		public OBB WorldBounds;

		// Token: 0x04001C80 RID: 7296
		public uint Id;
	}
}
