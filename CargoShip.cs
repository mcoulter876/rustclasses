using System;
using System.Collections.Generic;
using System.Text;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x02000063 RID: 99
public class CargoShip : global::BaseEntity, global::ILargeVehicleForProjectiles
{
	// Token: 0x17000054 RID: 84
	// (get) Token: 0x060001DE RID: 478 RVA: 0x0000B6B0 File Offset: 0x000098B0
	public bool IsShipDocked
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved1);
		}
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0000B6C0 File Offset: 0x000098C0
	[ServerVar]
	public static void egress(ConsoleSystem.Arg arg)
	{
		foreach (global::CargoShip cargoShip in UnityEngine.Object.FindObjectsByType<global::CargoShip>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
		{
			if (cargoShip.isServer && !cargoShip.egressing)
			{
				cargoShip.StartEgress();
			}
		}
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000B700 File Offset: 0x00009900
	public static int TotalAvailableHarborDockingPaths
	{
		get
		{
			return global::CargoShip.harbors.Count;
		}
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x0000B70C File Offset: 0x0000990C
	public static List<Vector3> GetCargoApproachPath(int index)
	{
		if (index >= global::CargoShip.TotalAvailableHarborDockingPaths)
		{
			return null;
		}
		global::CargoShip.CalculateHarborApproachNodes();
		List<Vector3> list = new List<Vector3>();
		list.Add(global::TerrainMeta.Path.OceanPatrolFar[global::CargoShip.harbors[index].approachNode]);
		foreach (global::BasePathNode basePathNode in global::CargoShip.harbors[index].harborPath.nodes)
		{
			list.Add(basePathNode.Position);
		}
		return list;
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x0000B7B0 File Offset: 0x000099B0
	public override float GetNetworkTime()
	{
		return UnityEngine.Time.fixedTime;
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x0000B7B8 File Offset: 0x000099B8
	[ServerVar]
	public static void debug_info(ConsoleSystem.Arg arg)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Harbor Positions:");
		for (int i = 0; i < global::CargoShip.harbors.Count; i++)
		{
			stringBuilder.AppendLine(string.Format("harbor {0} is at {1}, {2}, {3}, approach index: {4}", new object[]
			{
				i,
				global::CargoShip.harbors[i].harborTransform.position.x,
				global::CargoShip.harbors[i].harborTransform.position.y,
				global::CargoShip.harbors[i].harborTransform.position.z,
				global::CargoShip.harbors[i].approachNode
			}));
		}
		arg.ReplyWith(stringBuilder.ToString());
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000B89C File Offset: 0x00009A9C
	[ServerVar]
	public static void debug_cargo_status(ConsoleSystem.Arg arg)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
		{
			global::CargoShip cargoShip = baseNetworkable as global::CargoShip;
			if (cargoShip != null)
			{
				stringBuilder.AppendLine("Cargoship States:");
				stringBuilder.AppendLine("");
				stringBuilder.AppendLine(string.Format("Cargoship [{0}] dump", num));
				stringBuilder.AppendLine(string.Format("is at [{0}]", cargoShip.transform.position));
				stringBuilder.AppendLine(string.Format("dock count [{0}]", cargoShip.dockCount));
				stringBuilder.AppendLine(string.Format("is docked [{0}]", cargoShip.IsShipDocked));
				stringBuilder.AppendLine(string.Format("current approach node [{0}]", cargoShip.currentHarborApproachNode));
				stringBuilder.AppendLine(string.Format("is doing approach [{0}]", cargoShip.isDoingHarborApproach));
				stringBuilder.AppendLine(string.Format("chosen harbor is [{0}]", cargoShip.harborIndex));
				stringBuilder.AppendLine(string.Format("is egressing: {0}", cargoShip.egressing));
				arg.ReplyWith(stringBuilder.ToString());
				stringBuilder.Clear();
				num++;
			}
		}
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0000BA1C File Offset: 0x00009C1C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.cargoShip != null)
		{
			this.layoutChoice = info.msg.cargoShip.layout;
			if (base.isServer)
			{
				this.isDoingHarborApproach = info.msg.cargoShip.isDoingHarborApproach;
				this.harborIndex = info.msg.cargoShip.harborIndex;
				global::CargoShip.CalculateHarborApproachNodes();
				if (this.isDoingHarborApproach && base.HasFlag(global::BaseEntity.Flags.Reserved1))
				{
					base.Invoke(new Action(this.LeaveHarbor), global::CargoShip.dock_time);
					base.Invoke(new Action(this.PreHarborLeaveHorn), global::CargoShip.dock_time - 60f);
				}
				this.currentHarborApproachNode = info.msg.cargoShip.currentHarborApproachNode;
				this.dockCount = info.msg.cargoShip.dockCount;
				this.shouldLookAhead = info.msg.cargoShip.shouldLookAhead;
				this.lifetime = info.msg.cargoShip.lifetime;
				if (info.msg.cargoShip.isEgressing)
				{
					this.StartEgress();
				}
				if (this.HasFinishedDocking)
				{
					base.Invoke(new Action(this.StartEgress), Mathf.Max(this.EventTimeRemaining, this.GetTimeRemainingFromCrates()));
				}
				if (base.HasFlag(global::BaseEntity.Flags.Reserved1) && !base.IsInvoking(new Action(this.LeaveHarbor)))
				{
					base.Invoke(new Action(this.LeaveHarbor), global::CargoShip.dock_time);
				}
				this.boardedPlayerIds.Clear();
				foreach (ulong item in info.msg.cargoShip.playerIds)
				{
					this.boardedPlayerIds.Add(item);
				}
			}
		}
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000BC10 File Offset: 0x00009E10
	public void RefreshActiveLayout()
	{
		for (int i = 0; i < this.layouts.Length; i++)
		{
			this.layouts[i].SetActive((ulong)this.layoutChoice == (ulong)((long)i));
		}
		if (base.isServer)
		{
			this.containerDestinations = base.GetComponentsInChildren<global::CargoShipContainerDestination>();
		}
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x0000BC5C File Offset: 0x00009E5C
	public static void RegisterHarbor(global::BasePath path, Transform tf)
	{
		global::CargoShip.harbors.Add(new global::CargoShip.HarborInfo
		{
			harborPath = path,
			harborTransform = tf
		});
		if (global::CargoShip.docking_debug)
		{
			Debug.Log("Added " + tf.name + " to harbor list");
		}
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x0000BCB0 File Offset: 0x00009EB0
	public void TriggeredEventSpawn()
	{
		Vector3 vector = global::TerrainMeta.RandomPointOffshore(true, true);
		vector.y = global::WaterLevel.GetWaterSurface(vector, false, false, null);
		base.transform.position = vector;
		if (global::CargoShip.should_dock)
		{
			global::CargoShip.CalculateHarborApproachNodes();
		}
		if (!global::CargoShip.event_enabled || global::CargoShip.event_duration_minutes == 0f)
		{
			base.Invoke(new Action(this.DelayedDestroy), 1f);
		}
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x0000BD18 File Offset: 0x00009F18
	public void TriggeredEventPostSpawn()
	{
		if (ConVar.Global.legacymonumentnotifications)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("Client_DoLegacyMonumentNotification"));
			return;
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_DoMonumentNotification"));
	}

	// Token: 0x060001EA RID: 490 RVA: 0x0000BD44 File Offset: 0x00009F44
	public void TriggeredEventSpawnDockingTest(int index)
	{
		if (global::CargoShip.harbors.Count <= 0 || !global::CargoShip.should_dock)
		{
			this.TriggeredEventSpawn();
			Debug.Log("No harbors registered.");
			return;
		}
		if (global::CargoShip.harbors.Count <= 0 || index > global::CargoShip.harbors.Count - 1)
		{
			Debug.Log("Wrong harbor index or no harbors on map.");
			return;
		}
		global::CargoShip.CalculateHarborApproachNodes();
		if (global::CargoShip.harbors.Count <= 0)
		{
			return;
		}
		if (global::CargoShip.harbors != null)
		{
			int approachNode = global::CargoShip.harbors[index].approachNode;
			Vector3 vector = global::TerrainMeta.Path.OceanPatrolFar[approachNode + 5];
			vector.y = global::WaterLevel.GetWaterSurface(vector, false, false, null);
			base.transform.position = vector;
			base.transform.LookAt(global::CargoShip.harbors[index].harborPath.nodes[0].Position);
		}
		if (!global::CargoShip.event_enabled || global::CargoShip.event_duration_minutes == 0f)
		{
			base.Invoke(new Action(this.DelayedDestroy), 1f);
		}
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0000BE4C File Offset: 0x0000A04C
	private static void CalculateHarborApproachNodes()
	{
		if (global::CargoShip.hasCalculatedApproaches)
		{
			return;
		}
		global::CargoShip.hasCalculatedApproaches = true;
		for (int i = 0; i < global::CargoShip.harbors.Count; i++)
		{
			global::CargoShip.HarborInfo harborInfo = global::CargoShip.harbors[i];
			float num = float.MaxValue;
			int num2 = -1;
			for (int j = 0; j < global::TerrainMeta.Path.OceanPatrolFar.Count; j++)
			{
				Vector3 a = global::TerrainMeta.Path.OceanPatrolFar[j];
				Vector3 position = harborInfo.harborPath.nodes[0].Position;
				float num3 = Vector3.Distance(a, position);
				bool flag = global::CargoShip.docking_debug;
				float num4 = num3;
				Vector3 b = Vector3.up * 3f;
				if (!global::GamePhysics.LineOfSightRadius(a + b, position + b, 1084293377, 3f, null))
				{
					num4 *= 20f;
				}
				if (num4 < num)
				{
					num = num4;
					num2 = j;
				}
			}
			if (num2 == -1)
			{
				Debug.LogWarning("Cargo couldn't find harbor approach node. Are you sure ocean paths have been generated?");
				return;
			}
			harborInfo.approachNode = num2;
			global::CargoShip.harbors[i] = harborInfo;
		}
	}

	// Token: 0x060001EC RID: 492 RVA: 0x0000BF60 File Offset: 0x0000A160
	public void OnArrivedAtHarbor()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		List<Transform> list = Facepunch.Pool.Get<List<Transform>>();
		float num = UnityEngine.Random.Range(global::CargoShip.dock_time * 0.05f, global::CargoShip.dock_time * 0.1f);
		foreach (global::HarborCraneContainerPickup harborCraneContainerPickup in global::HarborCraneContainerPickup.AllCranes)
		{
			if (!(harborCraneContainerPickup == null) && !harborCraneContainerPickup.isClient && harborCraneContainerPickup.Distance2D(this) <= 150f)
			{
				list.Clear();
				foreach (global::CargoShipContainerDestination cargoShipContainerDestination in this.containerDestinations)
				{
					if (harborCraneContainerPickup.IsDestinationValidForCrane(cargoShipContainerDestination))
					{
						list.Add(cargoShipContainerDestination.transform);
					}
				}
				if (list.Count > 0)
				{
					harborCraneContainerPickup.AssignDestination(list, this, num);
					num += global::CargoShip.dock_time * UnityEngine.Random.Range(0.1f, 0.15f);
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<Transform>(ref list);
		base.Invoke(new Action(this.PreHarborLeaveHorn), global::CargoShip.dock_time - 60f);
		if (global::CargoShip.refresh_loot_on_dock)
		{
			this.RespawnLoot();
		}
		if (this.harborIndex == 0)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
		}
		else if (this.harborIndex == 1)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved4, true, false, true);
		}
		base.Invoke(new Action(this.LeaveHarbor), global::CargoShip.dock_time);
		Interface.CallHook("OnCargoShipHarborArrived", this);
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0000C0EC File Offset: 0x0000A2EC
	private void ClearAllHarborEntitiesOnShip()
	{
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		foreach (global::BaseEntity baseEntity in this.children)
		{
			if (baseEntity is global::CargoShipContainer)
			{
				list.Add(baseEntity);
			}
		}
		foreach (global::BaseEntity baseEntity2 in list)
		{
			baseEntity2.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x0000C190 File Offset: 0x0000A390
	public void CreateMapMarker()
	{
		if (this.mapMarkerInstance)
		{
			this.mapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.mapMarkerEntityPrefab.resourcePath, Vector3.zero, Quaternion.identity, true);
		baseEntity.Spawn();
		baseEntity.SetParent(this, false, false);
		this.mapMarkerInstance = baseEntity;
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0000C1F0 File Offset: 0x0000A3F0
	public void DisableCollisionTest()
	{
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x0000C1F4 File Offset: 0x0000A3F4
	public void SpawnCrate(string resourcePath)
	{
		if (this.crateSpawns.Count == 0)
		{
			return;
		}
		int index = UnityEngine.Random.Range(0, this.crateSpawns.Count);
		Vector3 position = this.crateSpawns[index].position;
		Quaternion rotation = this.crateSpawns[index].rotation;
		this.crateSpawns.Remove(this.crateSpawns[index]);
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(resourcePath, position, rotation, true);
		if (baseEntity)
		{
			baseEntity.enableSaving = false;
			baseEntity.SendMessage("SetWasDropped", SendMessageOptions.DontRequireReceiver);
			baseEntity.Spawn();
			baseEntity.SetParent(this, true, false);
			Rigidbody component = baseEntity.GetComponent<Rigidbody>();
			if (component != null)
			{
				component.isKinematic = true;
			}
		}
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x0000C2B0 File Offset: 0x0000A4B0
	public void RespawnLoot()
	{
		if (Interface.CallHook("OnCargoShipSpawnCrate", this) != null)
		{
			return;
		}
		base.InvokeRepeating(new Action(this.PlayHorn), 0f, 8f);
		this.SpawnCrate(this.lockedCratePrefab.resourcePath);
		this.SpawnCrate(this.eliteCratePrefab.resourcePath);
		for (int i = 0; i < 4; i++)
		{
			this.SpawnCrate(this.militaryCratePrefab.resourcePath);
		}
		for (int j = 0; j < 4; j++)
		{
			this.SpawnCrate(this.junkCratePrefab.resourcePath);
		}
		this.lootRoundsPassed++;
		if (this.lootRoundsPassed >= global::CargoShip.loot_rounds)
		{
			base.CancelInvoke(new Action(this.RespawnLoot));
		}
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x0000C374 File Offset: 0x0000A574
	public void SpawnSubEntities()
	{
		if (!Rust.Application.isLoadingSave)
		{
			string strPrefab = global::CargoShip.cargo_escape_boat_rhib ? this.escapeBoatPrefab.resourcePath : this.primitiveEscapeBoatPrefab.resourcePath;
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(strPrefab, this.escapeBoatPoint.position, this.escapeBoatPoint.rotation, true);
			if (baseEntity)
			{
				baseEntity.SetParent(this, true, false);
				baseEntity.Spawn();
				global::RHIB component = baseEntity.GetComponent<global::RHIB>();
				component.SetToKinematic();
				if (component)
				{
					component.AddFuel(50);
				}
			}
		}
		global::MicrophoneStand microphoneStand = global::GameManager.server.CreateEntity(this.microphonePrefab.resourcePath, this.microphonePoint.position, this.microphonePoint.rotation, true) as global::MicrophoneStand;
		if (microphoneStand)
		{
			microphoneStand.enableSaving = false;
			microphoneStand.SetParent(this, true, false);
			microphoneStand.Spawn();
			microphoneStand.SpawnChildEntity();
			global::IOEntity ioentity = microphoneStand.ioEntity.Get(true);
			foreach (Transform transform in this.speakerPoints)
			{
				global::IOEntity ioentity2 = global::GameManager.server.CreateEntity(this.speakerPrefab.resourcePath, transform.position, transform.rotation, true) as global::IOEntity;
				ioentity2.enableSaving = false;
				ioentity2.SetParent(this, true, false);
				ioentity2.Spawn();
				ioentity.outputs[0].connectedTo.Set(ioentity2);
				ioentity2.inputs[0].connectedTo.Set(ioentity);
				ioentity = ioentity2;
			}
			microphoneStand.ioEntity.Get(true).MarkDirtyForceUpdateOutputs();
		}
		this.cameraEntities = Facepunch.Pool.Get<List<global::CCTV_RC>>();
		foreach (global::CargoShip.CargoshipCamera cargoshipCamera in this.cctvCameras)
		{
			global::CCTV_RC cctv_RC = global::GameManager.server.CreateEntity(this.cctvCameraPrefab.resourcePath, cargoshipCamera.cameraPoint.position, cargoshipCamera.cameraPoint.rotation, true) as global::CCTV_RC;
			if (cctv_RC)
			{
				cctv_RC.enableSaving = false;
				cctv_RC.SetParent(this, true, false);
				cctv_RC.Spawn();
				cctv_RC.rcIdentifier = cargoshipCamera.cameraIdentifier;
				cctv_RC.SetLookingAtPoint(cargoshipCamera.cameraLookAtPoint.position);
				this.cameraEntities.Add(cctv_RC);
			}
		}
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x0000C5CC File Offset: 0x0000A7CC
	internal override void DoServerDestroy()
	{
		Facepunch.Pool.FreeUnmanaged<global::CCTV_RC>(ref this.cameraEntities);
		base.DoServerDestroy();
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x0000C5E0 File Offset: 0x0000A7E0
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer)
		{
			if (Rust.Application.isLoadingSave)
			{
				global::RHIB rhib = child as global::RHIB;
				if (rhib != null)
				{
					Vector3 localPosition = rhib.transform.localPosition;
					Vector3 b = base.transform.InverseTransformPoint(this.escapeBoatPoint.transform.position);
					if (Vector3.Distance(localPosition, b) < 1f)
					{
						rhib.SetToKinematic();
					}
				}
			}
			if (!Rust.Application.isLoadingSave)
			{
				List<global::BasePlayer> list = Facepunch.Pool.Get<List<global::BasePlayer>>();
				child.GetComponentsInChildren<global::BasePlayer>(list);
				foreach (global::BasePlayer basePlayer in list)
				{
					if (!basePlayer.IsBot && !basePlayer.IsNpc && basePlayer.IsConnected && this.boardedPlayerIds.Add(basePlayer.userID) && basePlayer.serverClan != null)
					{
						basePlayer.AddClanScore(ClanScoreEventType.ReachedCargoShip, 1, null, null, null, null);
					}
				}
				Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list);
			}
		}
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x0000C6F0 File Offset: 0x0000A8F0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.cargoShip = Facepunch.Pool.Get<ProtoBuf.CargoShip>();
		info.msg.cargoShip.layout = this.layoutChoice;
		info.msg.cargoShip.currentHarborApproachNode = this.currentHarborApproachNode;
		info.msg.cargoShip.isDoingHarborApproach = this.isDoingHarborApproach;
		info.msg.cargoShip.dockCount = this.dockCount;
		info.msg.cargoShip.shouldLookAhead = this.shouldLookAhead;
		info.msg.cargoShip.isEgressing = this.egressing;
		info.msg.cargoShip.harborIndex = this.harborIndex;
		if (info.forDisk)
		{
			info.msg.cargoShip.playerIds = Facepunch.Pool.Get<List<ulong>>();
			foreach (ulong item in this.boardedPlayerIds)
			{
				info.msg.cargoShip.playerIds.Add(item);
			}
			info.msg.cargoShip.lifetime = this.lifetime;
		}
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000C838 File Offset: 0x0000AA38
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.RefreshActiveLayout();
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0000C848 File Offset: 0x0000AA48
	public void PlayHorn()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("DoHornSound"));
		this.hornCount++;
		if (this.hornCount >= 3)
		{
			this.hornCount = 0;
			base.CancelInvoke(new Action(this.PlayHorn));
		}
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x0000C898 File Offset: 0x0000AA98
	public override void Spawn()
	{
		if (!Rust.Application.isLoadingSave)
		{
			this.layoutChoice = (uint)UnityEngine.Random.Range(0, this.layouts.Length);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			this.RefreshActiveLayout();
		}
		base.Spawn();
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000C8C8 File Offset: 0x0000AAC8
	public override void ServerInit()
	{
		base.ServerInit();
		global::CargoShip.CalculateHarborApproachNodes();
		base.Invoke(new Action(this.FindInitialNode), 2f);
		base.InvokeRepeating(new Action(this.BuildingCheck), 1f, 5f);
		base.InvokeRepeating(new Action(this.RespawnLoot), 10f, 60f * global::CargoShip.loot_round_spacing_minutes);
		base.Invoke(new Action(this.DisableCollisionTest), 10f);
		float waterSurface = global::WaterLevel.GetWaterSurface(base.transform.position, false, false, null);
		Vector3 vector = base.transform.InverseTransformPoint(this.waterLine.transform.position);
		base.transform.position = new Vector3(base.transform.position.x, waterSurface - vector.y, base.transform.position.z);
		this.SpawnSubEntities();
		if (this.HasFinishedDocking)
		{
			base.Invoke(new Action(this.StartEgress), Mathf.Max(this.EventTimeRemaining, 120f));
		}
		this.CreateMapMarker();
	}

	// Token: 0x060001FA RID: 506 RVA: 0x0000C9EC File Offset: 0x0000ABEC
	public void UpdateRadiation()
	{
		this.currentRadiation += 1f;
		global::TriggerRadiation[] componentsInChildren = this.radiation.GetComponentsInChildren<global::TriggerRadiation>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].RadiationAmountOverride = this.currentRadiation;
		}
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0000CA34 File Offset: 0x0000AC34
	public void StartEgress()
	{
		if (this.isDoingHarborApproach)
		{
			return;
		}
		if (this.egressing)
		{
			return;
		}
		this.egressing = true;
		if (Interface.CallHook("OnCargoShipEgress", this) != null)
		{
			return;
		}
		base.CancelInvoke(new Action(this.PlayHorn));
		this.radiation.SetActive(true);
		base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
		base.InvokeRepeating(new Action(this.UpdateRadiation), 10f, 1f);
		base.Invoke(new Action(this.DelayedDestroy), 60f * global::CargoShip.egress_duration_minutes);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0000CAD0 File Offset: 0x0000ACD0
	public void DelayedDestroy()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0000CADC File Offset: 0x0000ACDC
	public void FindInitialNode()
	{
		this.targetNodeIndex = this.GetClosestNodeToUs();
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000CAEC File Offset: 0x0000ACEC
	private int GetHackableCrateCount()
	{
		int num = 0;
		using (List<global::BaseEntity>.Enumerator enumerator = this.children.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is global::HackableLockedCrate)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0000CB48 File Offset: 0x0000AD48
	public void BuildingCheck()
	{
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(this.WorldSpaceBounds(), list, 2162689, QueryTriggerInteraction.Collide);
		foreach (global::BaseEntity baseEntity in list)
		{
			global::JunkPileWater junkPileWater = baseEntity as global::JunkPileWater;
			if (junkPileWater == null)
			{
				global::DecayEntity decayEntity = baseEntity as global::DecayEntity;
				if (decayEntity != null)
				{
					if (decayEntity.parentEntity.Get(true) != this && decayEntity.isServer && decayEntity.IsAlive() && !decayEntity.AllowOnCargoShip && !global::PlayerBoat.IsChildOfFinishedPlayerBoat(decayEntity))
					{
						decayEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
					}
				}
			}
			else
			{
				junkPileWater.SinkAndDestroy();
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0000CC10 File Offset: 0x0000AE10
	public void FixedUpdate()
	{
		if (base.isClient)
		{
			return;
		}
		this.UpdateMovement();
		this.lifetime += UnityEngine.Time.fixedDeltaTime;
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0000CC34 File Offset: 0x0000AE34
	public void UpdateMovement()
	{
		if (!this.IsOceanPatrolPathAvailable() || !this.IsValidTargetNode())
		{
			return;
		}
		this.InitializeHarborApproach(false);
		Vector3 zero = Vector3.zero;
		Vector3 vector;
		this.CalculateDesiredNodes(out vector, out zero);
		float desiredThrottle = this.CalculateDesiredThrottle(vector);
		this.UpdateShip(desiredThrottle, vector, zero);
		this.UpdateCameraNetworkGroups();
		float num = this.isDoingHarborApproach ? 8f : 80f;
		if (Vector3.Distance(base.transform.position, vector) < num)
		{
			this.HandleNodeArrival(vector);
		}
		this.UpdateHarborApproachProgress();
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000CCBC File Offset: 0x0000AEBC
	private void UpdateCameraNetworkGroups()
	{
		if (this.cameraEntities == null)
		{
			return;
		}
		foreach (global::CCTV_RC cctv_RC in this.cameraEntities)
		{
			if (cctv_RC != null && !cctv_RC.IsDestroyed)
			{
				cctv_RC.UpdateNetworkGroup();
			}
		}
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0000CD28 File Offset: 0x0000AF28
	[ContextMenu("Break")]
	public void Break()
	{
		Vector3 b;
		Vector3 vector;
		this.CalculateDesiredNodes(out b, out vector);
		Vector3 normalized = (base.transform.position - b).normalized;
		base.transform.forward = normalized;
		this.currentTurnSpeed = 0f;
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0000CD70 File Offset: 0x0000AF70
	private void UpdateShip(float desiredThrottle, Vector3 desiredWaypoint, Vector3 approachRotationNode)
	{
		Vector3 normalized = (desiredWaypoint - base.transform.position).normalized;
		normalized.y = 0f;
		float num = Vector3.Dot(base.transform.right, normalized);
		float num2 = this.isDoingHarborApproach ? 6.5f : 2.5f;
		float num3 = Mathf.InverseLerp(0.05f, 0.5f, Mathf.Abs(num));
		if (num3 == 0f && Vector3.Dot(normalized, -base.transform.forward) >= 0.95f)
		{
			num3 = 1f;
		}
		this.turnScale = Mathf.Lerp(this.turnScale, num3, UnityEngine.Time.deltaTime * 0.2f);
		float num4 = (float)((num < 0f) ? -1 : 1);
		this.currentTurnSpeed = num2 * this.turnScale * num4;
		if (!this.isDoingHarborApproach)
		{
			base.transform.Rotate(Vector3.up, UnityEngine.Time.deltaTime * this.currentTurnSpeed, Space.World);
		}
		this.currentThrottle = Mathf.Lerp(this.currentThrottle, desiredThrottle, UnityEngine.Time.deltaTime * 0.2f);
		this.currentVelocity = base.transform.forward * (8f * this.currentThrottle);
		if (this.isDoingHarborApproach)
		{
			this.currentVelocity = normalized * this.currentThrottle * 5f;
			Vector3 normalized2 = (approachRotationNode - base.transform.position).normalized;
			normalized2.y = 0f;
			if (normalized2 != Vector3.zero)
			{
				base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(normalized2), UnityEngine.Time.deltaTime * 0.1f);
			}
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			this.currentVelocity = Vector3.zero;
		}
		base.transform.position += this.currentVelocity * UnityEngine.Time.deltaTime;
	}

	// Token: 0x06000205 RID: 517 RVA: 0x0000CF74 File Offset: 0x0000B174
	private void UpdateHarborApproachProgress()
	{
		global::HarborProximityManager harborProximityManager;
		if (this.isDoingHarborApproach && this.harborApproachPath != null && this.harborApproachPath.TryGetComponent<global::HarborProximityManager>(out harborProximityManager))
		{
			float pathLength = this.harborApproachPath.GetPathLength();
			float pathProgress = this.harborApproachPath.GetPathProgress(base.transform.position);
			harborProximityManager.UpdateNormalisedState(Mathf.Clamp01(pathProgress / pathLength));
		}
	}

	// Token: 0x06000206 RID: 518 RVA: 0x0000CFD8 File Offset: 0x0000B1D8
	private void InitializeHarborApproach(bool forceInit = false)
	{
		if (forceInit || global::CargoShip.harbors.Count > 0)
		{
			this.harborApproachPath = global::CargoShip.harbors[this.harborIndex].harborPath;
			this.proxManager = this.harborApproachPath.GetComponent<global::HarborProximityManager>();
		}
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0000D018 File Offset: 0x0000B218
	private float CalculateDesiredThrottle(Vector3 desiredMoveNode)
	{
		Vector3 normalized = (desiredMoveNode - base.transform.position).normalized;
		float value = Vector3.Dot(base.transform.forward, normalized);
		float num = Mathf.InverseLerp(0f, 1f, value);
		if (this.isDoingHarborApproach)
		{
			if (this.harborApproachPath.nodes[this.currentHarborApproachNode].maxVelocityOnApproach > 0f)
			{
				this.lastSpeed = this.harborApproachPath.nodes[this.currentHarborApproachNode].maxVelocityOnApproach;
			}
			num = Mathf.Clamp(num, 0.1f, this.lastSpeed);
		}
		return num;
	}

	// Token: 0x06000208 RID: 520 RVA: 0x0000D0C0 File Offset: 0x0000B2C0
	private void CalculateDesiredNodes(out Vector3 desiredMoveNode, out Vector3 approachRotationNode)
	{
		if (this.isDoingHarborApproach)
		{
			int index = this.shouldLookAhead ? Mathf.Min(this.currentHarborApproachNode + 1, this.harborApproachPath.nodes.Count - 1) : this.currentHarborApproachNode;
			approachRotationNode = this.harborApproachPath.nodes[index].Position;
			desiredMoveNode = this.harborApproachPath.nodes[this.currentHarborApproachNode].Position;
			return;
		}
		desiredMoveNode = global::TerrainMeta.Path.OceanPatrolFar[this.targetNodeIndex];
		if (this.egressing)
		{
			Vector3 normalized = base.transform.position.WithY(0f).normalized;
			Vector3 normalized2 = base.transform.forward.WithY(0f).normalized;
			Vector3 origin = base.transform.position + Vector3.up * 5f;
			Ray[] array = new Ray[]
			{
				new Ray(origin, (Quaternion.Euler(0f, -7f, 0f) * normalized2).normalized),
				new Ray(origin, (Quaternion.Euler(0f, 7f, 0f) * normalized2).normalized)
			};
			int num = 0;
			List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
			for (int i = 0; i < array.Length; i++)
			{
				global::GamePhysics.TraceAll(array[i], 10f, list, 600f, 262144, QueryTriggerInteraction.Collide, null);
				bool flag = false;
				foreach (RaycastHit hit in list)
				{
					global::BaseEntity entity = hit.GetEntity();
					if ((!(entity != null) || (!(entity == this) && !entity.EqualNetID(this))) && !(entity is global::CargoShip) && hit.collider.isTrigger && hit.collider.CompareTag("FerryAvoid"))
					{
						num = ((i == 0) ? -1 : 1);
						flag = true;
						break;
					}
				}
				list.Clear();
				if (flag)
				{
					break;
				}
			}
			if (num != 0)
			{
				Vector3 normalized3 = (Quaternion.Euler(0f, -45f, 0f) * normalized2).normalized;
				Vector3 normalized4 = (Quaternion.Euler(0f, 45f, 0f) * normalized2).normalized;
				Vector3 a = (num == -1) ? normalized4 : normalized3;
				desiredMoveNode = base.transform.position + a * 10000f;
			}
			else
			{
				desiredMoveNode = base.transform.position + normalized * 10000f;
			}
			Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
			if (base.transform.position.sqrMagnitude > 100000000f)
			{
				Debug.LogWarning("Immediately deleting cargo as it is a long way out of bounds");
				base.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			if (global::DeepSeaManager.IsInsideDeepSea(base.transform.position))
			{
				Debug.LogWarning("Immediately deleting cargo as it reached the deep sea");
				base.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		approachRotationNode = Vector3.zero;
	}

	// Token: 0x17000056 RID: 86
	// (get) Token: 0x06000209 RID: 521 RVA: 0x0000D420 File Offset: 0x0000B620
	private bool HasFinishedDocking
	{
		get
		{
			return !global::CargoShip.should_dock || this.dockCount == global::CargoShip.harbors.Count;
		}
	}

	// Token: 0x0600020A RID: 522 RVA: 0x0000D440 File Offset: 0x0000B640
	private void HandleNodeArrival(Vector3 waypointPosition)
	{
		if (!this.isDoingHarborApproach)
		{
			this.targetNodeIndex = (this.targetNodeIndex - 1 + global::TerrainMeta.Path.OceanPatrolFar.Count) % global::TerrainMeta.Path.OceanPatrolFar.Count;
			if (!this.HasFinishedDocking)
			{
				for (int i = 0; i < global::CargoShip.harbors.Count; i++)
				{
					global::CargoShip.HarborInfo harborInfo = global::CargoShip.harbors[i];
					if (harborInfo.harborPath != null && harborInfo.approachNode == this.targetNodeIndex)
					{
						global::CargoNotifier component = harborInfo.harborPath.GetComponent<global::CargoNotifier>();
						this.harborApproachPath = harborInfo.harborPath;
						this.harborIndex = i;
						if (component != null)
						{
							this.StartHarborApproach(component);
							return;
						}
					}
				}
			}
			return;
		}
		if (this.currentHarborApproachNode == this.harborApproachPath.nodes.Count - 1)
		{
			this.EndHarborApproach();
			return;
		}
		this.AdvanceHarborApproach();
	}

	// Token: 0x0600020B RID: 523 RVA: 0x0000D520 File Offset: 0x0000B720
	public void StartHarborApproach(global::CargoNotifier cn)
	{
		if (Interface.CallHook("OnCargoShipHarborApproach", this, cn) != null)
		{
			return;
		}
		this.PlayHorn();
		this.isDoingHarborApproach = true;
		this.dockCount++;
		this.shouldLookAhead = false;
		if (this.proxManager != null)
		{
			this.proxManager.StartMovement();
		}
		this.ClearAllHarborEntitiesOnShip();
		foreach (global::HarborCraneContainerPickup harborCraneContainerPickup in global::HarborCraneContainerPickup.AllCranes)
		{
			if (!(harborCraneContainerPickup == null) && !harborCraneContainerPickup.isClient && harborCraneContainerPickup.Distance2D(this.harborApproachPath.nodes[this.harborApproachPath.nodes.Count / 2].Position) <= 150f)
			{
				harborCraneContainerPickup.ReplenishContainers();
			}
		}
	}

	// Token: 0x0600020C RID: 524 RVA: 0x0000D608 File Offset: 0x0000B808
	private float GetTimeRemainingFromCrates()
	{
		float requiredHackSeconds = global::HackableLockedCrate.requiredHackSeconds;
		if (this.GetHackableCrateCount() != 0)
		{
			return requiredHackSeconds + requiredHackSeconds * 0.3f;
		}
		return 120f;
	}

	// Token: 0x0600020D RID: 525 RVA: 0x0000D634 File Offset: 0x0000B834
	private void EndHarborApproach()
	{
		this.PlayHorn();
		this.isDoingHarborApproach = false;
		this.currentHarborApproachNode = 0;
		this.FindInitialNode();
		if (this.proxManager != null)
		{
			this.proxManager.EndMovement();
		}
		if (this.HasFinishedDocking)
		{
			if (global::CargoShip.docking_debug)
			{
				Debug.Log(string.Format("Finished all docking: {0}s left in event", this.EventTimeRemaining));
			}
			base.Invoke(new Action(this.StartEgress), Mathf.Max(this.EventTimeRemaining, this.GetTimeRemainingFromCrates()));
		}
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x0600020E RID: 526 RVA: 0x0000D6C0 File Offset: 0x0000B8C0
	private float EventTimeRemaining
	{
		get
		{
			return global::CargoShip.event_duration_minutes * 60f - this.lifetime;
		}
	}

	// Token: 0x0600020F RID: 527 RVA: 0x0000D6D4 File Offset: 0x0000B8D4
	private void AdvanceHarborApproach()
	{
		if (this.currentHarborApproachNode + 1 < this.harborApproachPath.nodes.Count)
		{
			this.currentHarborApproachNode++;
		}
		if (!this.shouldLookAhead)
		{
			this.shouldLookAhead = true;
		}
		if (this.harborApproachPath.nodes[this.currentHarborApproachNode].maxVelocityOnApproach == 0f)
		{
			this.OnArrivedAtHarbor();
		}
	}

	// Token: 0x06000210 RID: 528 RVA: 0x0000D740 File Offset: 0x0000B940
	private bool IsOceanPatrolPathAvailable()
	{
		return global::TerrainMeta.Path.OceanPatrolFar != null && global::TerrainMeta.Path.OceanPatrolFar.Count > 0;
	}

	// Token: 0x06000211 RID: 529 RVA: 0x0000D764 File Offset: 0x0000B964
	private bool IsValidTargetNode()
	{
		return this.targetNodeIndex != -1;
	}

	// Token: 0x06000212 RID: 530 RVA: 0x0000D774 File Offset: 0x0000B974
	private void PreHarborLeaveHorn()
	{
		this.PlayHorn();
	}

	// Token: 0x06000213 RID: 531 RVA: 0x0000D77C File Offset: 0x0000B97C
	private void LeaveHarbor()
	{
		if (global::CargoShip.docking_debug)
		{
			Debug.Log("Cargo is leaving harbor.");
		}
		this.PlayHorn();
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
		this.currentHarborApproachNode++;
		Interface.CallHook("OnCargoShipHarborLeave", this);
	}

	// Token: 0x06000214 RID: 532 RVA: 0x0000D7D8 File Offset: 0x0000B9D8
	public int GetClosestNodeToUs()
	{
		int num = -1;
		float num2 = float.PositiveInfinity;
		int num3 = -1;
		float num4 = float.PositiveInfinity;
		Vector3 position = base.transform.position;
		for (int i = 0; i < global::TerrainMeta.Path.OceanPatrolFar.Count; i++)
		{
			Vector3 vector = global::TerrainMeta.Path.OceanPatrolFar[i];
			float sqrMagnitude = (vector - position).sqrMagnitude;
			if (sqrMagnitude < num2)
			{
				num2 = sqrMagnitude;
				num = i;
			}
			if (!this.SegmentIntersectsOilRig(position, vector) && sqrMagnitude < num4)
			{
				num4 = sqrMagnitude;
				num3 = i;
			}
		}
		if (num3 != -1)
		{
			return num3;
		}
		if (num == -1)
		{
			return 0;
		}
		return num;
	}

	// Token: 0x06000215 RID: 533 RVA: 0x0000D878 File Offset: 0x0000BA78
	private bool SegmentIntersectsOilRig(Vector3 from, Vector3 to)
	{
		float num = Vector3.Distance(from, to);
		if (num <= 0.1f)
		{
			return false;
		}
		Vector3 normalized = (to - from).normalized;
		Vector3 origin = from + Vector3.up * 5f;
		List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
		global::GamePhysics.TraceAll(new Ray(origin, normalized), 10f, list, num + 5f, 262144, QueryTriggerInteraction.Collide, null);
		bool result = false;
		foreach (RaycastHit hit in list)
		{
			global::BaseEntity entity = hit.GetEntity();
			if ((!(entity != null) || (!(entity == this) && !entity.EqualNetID(this))) && hit.collider.isTrigger && hit.collider.CompareTag("FerryAvoid"))
			{
				result = true;
				break;
			}
		}
		Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
		return result;
	}

	// Token: 0x06000216 RID: 534 RVA: 0x0000D974 File Offset: 0x0000BB74
	public override Vector3 GetLocalVelocityServer()
	{
		return this.currentVelocity;
	}

	// Token: 0x06000217 RID: 535 RVA: 0x0000D97C File Offset: 0x0000BB7C
	public override Quaternion GetAngularVelocityServer()
	{
		return Quaternion.Euler(0f, this.currentTurnSpeed, 0f);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0000D994 File Offset: 0x0000BB94
	public override float InheritedVelocityScale()
	{
		return 1f;
	}

	// Token: 0x06000219 RID: 537 RVA: 0x0000D99C File Offset: 0x0000BB9C
	public override bool BlocksWaterFor(global::BasePlayer player)
	{
		return true;
	}

	// Token: 0x0600021A RID: 538 RVA: 0x0000D9A0 File Offset: 0x0000BBA0
	public override float AntiHackVelocity()
	{
		return 8f;
	}

	// Token: 0x0600021B RID: 539 RVA: 0x0000D9A8 File Offset: 0x0000BBA8
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x0600021C RID: 540 RVA: 0x0000D9AC File Offset: 0x0000BBAC
	public override bool ForceDeployableSetParent()
	{
		return true;
	}

	// Token: 0x0600021D RID: 541 RVA: 0x0000D9B0 File Offset: 0x0000BBB0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CargoShip.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x040001EB RID: 491
	public int targetNodeIndex = -1;

	// Token: 0x040001EC RID: 492
	public GameObject wakeParent;

	// Token: 0x040001ED RID: 493
	public global::GameObjectRef scientistTurretPrefab;

	// Token: 0x040001EE RID: 494
	public Transform[] scientistSpawnPoints;

	// Token: 0x040001EF RID: 495
	public List<Transform> crateSpawns;

	// Token: 0x040001F0 RID: 496
	public global::GameObjectRef lockedCratePrefab;

	// Token: 0x040001F1 RID: 497
	public global::GameObjectRef militaryCratePrefab;

	// Token: 0x040001F2 RID: 498
	public global::GameObjectRef eliteCratePrefab;

	// Token: 0x040001F3 RID: 499
	public global::GameObjectRef junkCratePrefab;

	// Token: 0x040001F4 RID: 500
	public Transform waterLine;

	// Token: 0x040001F5 RID: 501
	public Transform rudder;

	// Token: 0x040001F6 RID: 502
	public Transform propeller;

	// Token: 0x040001F7 RID: 503
	public global::GameObjectRef escapeBoatPrefab;

	// Token: 0x040001F8 RID: 504
	public global::GameObjectRef primitiveEscapeBoatPrefab;

	// Token: 0x040001F9 RID: 505
	public Transform escapeBoatPoint;

	// Token: 0x040001FA RID: 506
	public global::GameObjectRef microphonePrefab;

	// Token: 0x040001FB RID: 507
	public Transform microphonePoint;

	// Token: 0x040001FC RID: 508
	public global::GameObjectRef speakerPrefab;

	// Token: 0x040001FD RID: 509
	public Transform[] speakerPoints;

	// Token: 0x040001FE RID: 510
	public GameObject radiation;

	// Token: 0x040001FF RID: 511
	public global::GameObjectRef mapMarkerEntityPrefab;

	// Token: 0x04000200 RID: 512
	public GameObject hornOrigin;

	// Token: 0x04000201 RID: 513
	public global::SoundDefinition hornDef;

	// Token: 0x04000202 RID: 514
	public global::CargoShipSounds cargoShipSounds;

	// Token: 0x04000203 RID: 515
	public GameObject[] layouts;

	// Token: 0x04000204 RID: 516
	public global::GameObjectRef playerTest;

	// Token: 0x04000205 RID: 517
	public Transform bowPoint;

	// Token: 0x04000206 RID: 518
	public Translate.Phrase monumentNotificationPhrase;

	// Token: 0x04000207 RID: 519
	private uint layoutChoice;

	// Token: 0x04000208 RID: 520
	public const global::BaseEntity.Flags IsDocked = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04000209 RID: 521
	public const global::BaseEntity.Flags HasDocked = global::BaseEntity.Flags.Reserved2;

	// Token: 0x0400020A RID: 522
	public const global::BaseEntity.Flags DockedHarborIndex0 = global::BaseEntity.Flags.Reserved3;

	// Token: 0x0400020B RID: 523
	public const global::BaseEntity.Flags DockedHarborIndex1 = global::BaseEntity.Flags.Reserved4;

	// Token: 0x0400020C RID: 524
	public const global::BaseEntity.Flags Egressing = global::BaseEntity.Flags.Reserved8;

	// Token: 0x0400020D RID: 525
	public global::GameObjectRef cctvCameraPrefab;

	// Token: 0x0400020E RID: 526
	public global::CargoShip.CargoshipCamera[] cctvCameras;

	// Token: 0x0400020F RID: 527
	[ServerVar]
	public static bool docking_debug = false;

	// Token: 0x04000210 RID: 528
	[ServerVar]
	public static bool should_dock = true;

	// Token: 0x04000211 RID: 529
	[ServerVar]
	public static float dock_time = 480f;

	// Token: 0x04000212 RID: 530
	[ServerVar]
	public static bool event_enabled = true;

	// Token: 0x04000213 RID: 531
	[ServerVar]
	public static float event_duration_minutes = 50f;

	// Token: 0x04000214 RID: 532
	[ServerVar]
	public static float egress_duration_minutes = 10f;

	// Token: 0x04000215 RID: 533
	[ServerVar]
	public static int loot_rounds = 3;

	// Token: 0x04000216 RID: 534
	[ServerVar]
	public static float loot_round_spacing_minutes = 10f;

	// Token: 0x04000217 RID: 535
	[ServerVar]
	public static bool refresh_loot_on_dock = true;

	// Token: 0x04000218 RID: 536
	[ServerVar]
	public static bool cargo_escape_boat_rhib = true;

	// Token: 0x04000219 RID: 537
	public static List<global::CargoShip.HarborInfo> harbors = new List<global::CargoShip.HarborInfo>();

	// Token: 0x0400021A RID: 538
	public int currentHarborApproachNode;

	// Token: 0x0400021B RID: 539
	public int harborIndex;

	// Token: 0x0400021C RID: 540
	public bool isDoingHarborApproach;

	// Token: 0x0400021D RID: 541
	private int dockCount;

	// Token: 0x0400021E RID: 542
	private bool shouldLookAhead;

	// Token: 0x0400021F RID: 543
	private float lifetime;

	// Token: 0x04000220 RID: 544
	private global::CargoShipContainerDestination[] containerDestinations;

	// Token: 0x04000221 RID: 545
	private HashSet<ulong> boardedPlayerIds = new HashSet<ulong>();

	// Token: 0x04000222 RID: 546
	public static bool hasCalculatedApproaches = false;

	// Token: 0x04000223 RID: 547
	public global::BaseEntity mapMarkerInstance;

	// Token: 0x04000224 RID: 548
	public Vector3 currentVelocity = Vector3.zero;

	// Token: 0x04000225 RID: 549
	public float currentThrottle;

	// Token: 0x04000226 RID: 550
	public float currentTurnSpeed;

	// Token: 0x04000227 RID: 551
	public float turnScale;

	// Token: 0x04000228 RID: 552
	public int lootRoundsPassed;

	// Token: 0x04000229 RID: 553
	private List<global::CCTV_RC> cameraEntities;

	// Token: 0x0400022A RID: 554
	public int hornCount;

	// Token: 0x0400022B RID: 555
	public float currentRadiation;

	// Token: 0x0400022C RID: 556
	public bool egressing;

	// Token: 0x0400022D RID: 557
	public global::BasePath harborApproachPath;

	// Token: 0x0400022E RID: 558
	public global::HarborProximityManager proxManager;

	// Token: 0x0400022F RID: 559
	private float lastSpeed = 0.3f;

	// Token: 0x02000064 RID: 100
	[Serializable]
	public struct CargoshipCamera
	{
		// Token: 0x04000230 RID: 560
		public Transform cameraPoint;

		// Token: 0x04000231 RID: 561
		public Transform cameraLookAtPoint;

		// Token: 0x04000232 RID: 562
		public string cameraIdentifier;
	}

	// Token: 0x02000065 RID: 101
	public struct HarborInfo
	{
		// Token: 0x04000233 RID: 563
		public global::BasePath harborPath;

		// Token: 0x04000234 RID: 564
		public Transform harborTransform;

		// Token: 0x04000235 RID: 565
		public int approachNode;
	}
}
