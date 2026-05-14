using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002EA RID: 746
public class TravellingVendor : global::BaseEntity, global::VehicleChassisVisuals<global::TravellingVendor>.IClientWheelUser, global::IPathListener
{
	// Token: 0x0600304B RID: 12363 RVA: 0x00133600 File Offset: 0x00131800
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("TravellingVendor.OnRpcMessage", 0))
		{
			if (rpc == 831304742U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_OpenMenu ");
				}
				using (TimeWarning.New("SV_OpenMenu", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(831304742U, "SV_OpenMenu", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SV_OpenMenu(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SV_OpenMenu", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700036C RID: 876
	// (get) Token: 0x0600304C RID: 12364 RVA: 0x001337B4 File Offset: 0x001319B4
	public Vector3 Velocity
	{
		get
		{
			return this.client_velocity;
		}
	}

	// Token: 0x1700036D RID: 877
	// (get) Token: 0x0600304D RID: 12365 RVA: 0x001337BC File Offset: 0x001319BC
	public float DriveWheelVelocity
	{
		get
		{
			return this.client_velocity.magnitude;
		}
	}

	// Token: 0x1700036E RID: 878
	// (get) Token: 0x0600304E RID: 12366 RVA: 0x001337CC File Offset: 0x001319CC
	public float SteerAngle
	{
		get
		{
			return (this.client_steering_left + this.client_steering_right) / 2f;
		}
	}

	// Token: 0x1700036F RID: 879
	// (get) Token: 0x0600304F RID: 12367 RVA: 0x001337E4 File Offset: 0x001319E4
	public float MaxSteerAngle
	{
		get
		{
			return this.maxSteerAngle;
		}
	}

	// Token: 0x06003050 RID: 12368 RVA: 0x001337EC File Offset: 0x001319EC
	public float GetThrottleInput()
	{
		return 1f;
	}

	// Token: 0x06003051 RID: 12369 RVA: 0x001337F4 File Offset: 0x001319F4
	[ServerVar(Name = "spawn")]
	public static string svspawntravellingvendor(ConsoleSystem.Arg args)
	{
		if (!(global::TravellingVendor.SpawnTravellingVendor(args.Player().transform.position) != null))
		{
			return "Failed to spawn Travelling Vendor. Is there a ring road present?";
		}
		return "Spawned Travelling Vendor.";
	}

	// Token: 0x06003052 RID: 12370 RVA: 0x00133820 File Offset: 0x00131A20
	[ServerVar(Name = "startevent")]
	public static string svspawntravellingvendorevent(ConsoleSystem.Arg args)
	{
		if (!(global::TravellingVendor.SpawnTravellingVendorForEvent() != null))
		{
			return "Failed to spawn Travelling Vendor.";
		}
		return "Spawned Travelling Vendor.";
	}

	// Token: 0x06003053 RID: 12371 RVA: 0x0013383C File Offset: 0x00131A3C
	public static global::TravellingVendor SpawnTravellingVendor(Vector3 position)
	{
		global::RuntimePath runtimePath = new global::RuntimePath();
		global::PathList pathList = null;
		float num = float.PositiveInfinity;
		foreach (global::PathList pathList2 in global::TerrainMeta.Path.MainRoads)
		{
			Vector3 zero = Vector3.zero;
			float num2 = float.PositiveInfinity;
			foreach (Vector3 a in pathList2.Path.Points)
			{
				float num3 = Vector3.Distance(a, position);
				if (num3 < num2)
				{
					num2 = num3;
				}
			}
			if (num2 < num)
			{
				pathList = pathList2;
				num = num2;
			}
		}
		if (pathList == null)
		{
			Debug.Log("Couldn't find road to spawn on.");
			return null;
		}
		Vector3 startPoint = pathList.Path.GetStartPoint();
		pathList.Path.GetEndPoint();
		int num4 = pathList.Path.Points.Length - 1;
		global::RuntimePath runtimePath2 = runtimePath;
		global::IAIPathNode[] nodes = new global::RuntimePathNode[num4];
		runtimePath2.Nodes = nodes;
		global::IAIPathNode iaipathNode = null;
		int num5 = 0;
		int num6 = pathList.Path.MaxIndex - 1;
		for (int j = pathList.Path.MinIndex; j <= num6; j++)
		{
			global::IAIPathNode iaipathNode2 = new global::RuntimePathNode(pathList.Path.Points[j] + Vector3.up * 1f);
			if (iaipathNode != null)
			{
				iaipathNode2.AddLink(iaipathNode);
				iaipathNode.AddLink(iaipathNode2);
			}
			runtimePath.Nodes[num5] = iaipathNode2;
			iaipathNode = iaipathNode2;
			num5++;
		}
		runtimePath.Nodes[0].AddLink(runtimePath.Nodes[runtimePath.Nodes.Length - 1]);
		runtimePath.Nodes[runtimePath.Nodes.Length - 1].AddLink(runtimePath.Nodes[0]);
		int num7 = Mathf.CeilToInt(pathList.Path.Length / 500f);
		num7 = Mathf.Clamp(num7, 1, 3);
		num7++;
		for (int k = 0; k < num7; k++)
		{
			int num8 = UnityEngine.Random.Range(0, pathList.Path.Points.Length);
			global::RuntimeInterestNode interestNode = new global::RuntimeInterestNode(pathList.Path.Points[num8] + Vector3.up * 1f);
			runtimePath.AddInterestNode(interestNode);
		}
		Vector3 normalized = (runtimePath.Nodes[1].Position - startPoint).normalized;
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity("assets/prefabs/npc/travelling vendor/travellingvendor.prefab", startPoint + Vector3.up * 2f, Quaternion.LookRotation(normalized), true);
		global::TravellingVendor travellingVendor = null;
		if (baseEntity)
		{
			travellingVendor = baseEntity.GetComponent<global::TravellingVendor>();
			if (travellingVendor)
			{
				travellingVendor.Spawn();
				travellingVendor.InstallPath(runtimePath, 1);
			}
			else
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		return travellingVendor;
	}

	// Token: 0x06003054 RID: 12372 RVA: 0x00133B0C File Offset: 0x00131D0C
	[return: TupleElementNames(new string[]
	{
		"Valid",
		"Index"
	})]
	private static ValueTuple<bool, int> GetSpawnPoint(Vector3[] points)
	{
		int num = UnityEngine.Random.Range(0, points.Length);
		for (int i = 0; i < 15; i++)
		{
			if (global::TravellingVendor.CheckSpawnPosition(points[num]))
			{
				return new ValueTuple<bool, int>(true, num);
			}
			num = UnityEngine.Random.Range(0, points.Length);
		}
		Debug.Log("Failed to spawn a travelling vendor after " + 15.ToString() + " attempts.");
		return new ValueTuple<bool, int>(false, 0);
	}

	// Token: 0x06003055 RID: 12373 RVA: 0x00133B78 File Offset: 0x00131D78
	public static global::TravellingVendor SpawnTravellingVendorForEvent()
	{
		global::RuntimePath runtimePath = new global::RuntimePath();
		global::PathList pathList = null;
		if (global::TerrainMeta.Path.MainRoads.Count == 0)
		{
			Debug.Log("Can't spawn Travelling Vendor: No roads available to spawn on.");
			return null;
		}
		foreach (global::PathList pathList2 in global::TerrainMeta.Path.MainRoads)
		{
			if (pathList2.Path.GetStartPoint() == pathList2.Path.GetEndPoint())
			{
				pathList = pathList2;
				break;
			}
		}
		if (pathList == null)
		{
			Debug.Log("Can't spawn Travelling Vendor: can't find Ring Road.");
			return null;
		}
		if (pathList.Path.Points.Length == 0)
		{
			Debug.Log("Can't spawn Travelling Vendor: Road has no points.");
			return null;
		}
		int num = pathList.Path.Points.Length - 1;
		global::RuntimePath runtimePath2 = runtimePath;
		global::IAIPathNode[] nodes = new global::RuntimePathNode[num];
		runtimePath2.Nodes = nodes;
		global::IAIPathNode iaipathNode = null;
		int num2 = 0;
		int num3 = pathList.Path.MaxIndex - 1;
		for (int i = pathList.Path.MinIndex; i <= num3; i++)
		{
			global::IAIPathNode iaipathNode2 = new global::RuntimePathNode(pathList.Path.Points[i] + Vector3.up * 1f);
			if (iaipathNode != null)
			{
				iaipathNode2.AddLink(iaipathNode);
				iaipathNode.AddLink(iaipathNode2);
			}
			runtimePath.Nodes[num2] = iaipathNode2;
			iaipathNode = iaipathNode2;
			num2++;
		}
		runtimePath.Nodes[0].AddLink(runtimePath.Nodes[runtimePath.Nodes.Length - 1]);
		runtimePath.Nodes[runtimePath.Nodes.Length - 1].AddLink(runtimePath.Nodes[0]);
		int num4 = Mathf.CeilToInt(pathList.Path.Length / 500f);
		num4 = Mathf.Clamp(num4, 1, 3);
		num4++;
		for (int j = 0; j < num4; j++)
		{
			int num5 = UnityEngine.Random.Range(0, pathList.Path.Points.Length);
			global::RuntimeInterestNode interestNode = new global::RuntimeInterestNode(pathList.Path.Points[num5] + Vector3.up * 1f);
			runtimePath.AddInterestNode(interestNode);
		}
		ValueTuple<bool, int> spawnPoint = global::TravellingVendor.GetSpawnPoint(pathList.Path.Points);
		if (spawnPoint.Item1)
		{
			int item = spawnPoint.Item2;
			Vector3 normalized = (pathList.Path.Points[(item + 1) % pathList.Path.Points.Length] - pathList.Path.Points[item]).normalized;
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity("assets/prefabs/npc/travelling vendor/travellingvendor.prefab", pathList.Path.Points[item] + Vector3.up * 2f, Quaternion.LookRotation(normalized), true);
			global::TravellingVendor travellingVendor = null;
			if (baseEntity)
			{
				travellingVendor = baseEntity.GetComponent<global::TravellingVendor>();
				if (travellingVendor)
				{
					travellingVendor.Spawn();
					travellingVendor.InstallPath(runtimePath, (item + 1) % pathList.Path.Points.Length);
				}
				else
				{
					baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
			return travellingVendor;
		}
		return null;
	}

	// Token: 0x06003056 RID: 12374 RVA: 0x00133E98 File Offset: 0x00132098
	private static bool CheckSpawnPosition(Vector3 testPosition)
	{
		if (global::TerrainMeta.TopologyMap.GetTopology(testPosition, 1024))
		{
			return false;
		}
		UnityEngine.Physics.OverlapSphereNonAlloc(testPosition, 0.3f, global::TravellingVendor.spawncheckColliders, global::TravellingVendor.obstacleMask | 134217728);
		bool flag = false;
		foreach (Collider collider in global::TravellingVendor.spawncheckColliders)
		{
			if (!(collider == null) && !collider.CompareTag("IgnoreCollider"))
			{
				flag = true;
				break;
			}
		}
		return !flag;
	}

	// Token: 0x06003057 RID: 12375 RVA: 0x00133F10 File Offset: 0x00132110
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (child.prefabID == this.vendingMachineRef.GetEntity().prefabID && !Rust.Application.isLoadingSave)
		{
			this.vendingMachine = (child as global::NPCVendingMachine);
			if (base.isServer && this.vendingMachine != null)
			{
				this.vendingMachine.SetFlag(global::BaseEntity.Flags.Reserved4, false, false, true);
				this.vendingMachine.UpdateMapMarker(false);
				this.vendingMachine.ChangeRefillTime(global::TravellingVendor.alive_time_seconds * 0.334f);
			}
		}
	}

	// Token: 0x06003058 RID: 12376 RVA: 0x00133F9C File Offset: 0x0013219C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void SV_OpenMenu(global::BaseEntity.RPCMessage msg)
	{
		if (this.vendingMachine == null)
		{
			this.vendingMachine = base.GetComponentInChildren<global::NPCVendingMachine>();
		}
		if (Interface.CallHook("OnVendingShopOpen", this.vendingMachine, msg.player) != null)
		{
			return;
		}
		this.vendingMachine.OpenShop(msg.player);
		Interface.CallHook("OnVendingShopOpened", this.vendingMachine, msg.player);
	}

	// Token: 0x06003059 RID: 12377 RVA: 0x00134008 File Offset: 0x00132208
	public override float GetNetworkTime()
	{
		return UnityEngine.Time.fixedTime;
	}

	// Token: 0x17000370 RID: 880
	// (get) Token: 0x0600305A RID: 12378 RVA: 0x00134010 File Offset: 0x00132210
	protected override bool PositionTickFixedTime
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600305B RID: 12379 RVA: 0x00134014 File Offset: 0x00132214
	public override bool IsDebugging()
	{
		return false;
	}

	// Token: 0x0600305C RID: 12380 RVA: 0x00134018 File Offset: 0x00132218
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		global::BaseCombatEntity baseCombatEntity = info.Initiator as global::BaseCombatEntity;
		if (baseCombatEntity != null)
		{
			baseCombatEntity.MarkHostileFor(60f);
		}
	}

	// Token: 0x0600305D RID: 12381 RVA: 0x0013404C File Offset: 0x0013224C
	public void CreateMapMarker()
	{
		if (this.mapMarkerInstance != null)
		{
			this.mapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.mapMarkerEntityPrefab.resourcePath, Vector3.zero, Quaternion.identity, true);
		baseEntity.Spawn();
		this.mapMarkerInstance = (baseEntity as global::MapMarker);
	}

	// Token: 0x0600305E RID: 12382 RVA: 0x001340A8 File Offset: 0x001322A8
	public void CreatePreventBuilding()
	{
		if (this.preventBuildingInstance != null)
		{
			this.preventBuildingInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.preventBuildingPrefab.resourcePath, Vector3.zero, Quaternion.identity, true);
		baseEntity.Spawn();
		baseEntity.SetParent(this, false, false);
		this.preventBuildingInstance = baseEntity;
	}

	// Token: 0x0600305F RID: 12383 RVA: 0x00134108 File Offset: 0x00132308
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		this.UpdateWheelFlags();
		info.msg.travellingVendor = Facepunch.Pool.Get<ProtoBuf.TravellingVendor>();
		info.msg.travellingVendor.steeringAngle = this.wheelFL.wheelCollider.steerAngle;
		info.msg.travellingVendor.velocity = (this.IsFollowingSpline() ? (base.transform.forward * this.splineTranslator.Speed) : this.myRigidbody.velocity);
		info.msg.travellingVendor.wheelFlags = (int)this.wheelFlags;
	}

	// Token: 0x06003060 RID: 12384 RVA: 0x001341A8 File Offset: 0x001323A8
	public override void ServerInit()
	{
		base.ServerInit();
		if (base.isClient)
		{
			return;
		}
		this.myRigidbody = base.GetComponent<Rigidbody>();
		this.obstacleHits = Facepunch.Pool.Get<List<RaycastHit>>();
		this.pulloverHits = Facepunch.Pool.Get<List<RaycastHit>>();
		this.currentMaxSpeed = global::TravellingVendor.max_speed;
		this.timeSinceBackfire = 0f;
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
		this.NightCheck();
		this.pusher = base.GetComponentInChildren<global::TriggerVehiclePush>();
		this.forcer = base.GetComponentInChildren<global::TriggerPlayerForce>();
		this.CreateMapMarker();
		this.CreatePreventBuilding();
		base.InvokeRepeating(new Action(this.UpdateObstacles), 0f, this.ObstacleCheckTime);
		base.InvokeRepeating(new Action(this.UpdateMarker), 0f, this.MarkerUpdateTime);
		base.InvokeRepeating(new Action(this.BuildingCheck), 1f, 3f);
		base.InvokeRepeating(new Action(this.NightCheck), 0f, 120f);
	}

	// Token: 0x06003061 RID: 12385 RVA: 0x001342C4 File Offset: 0x001324C4
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (this.preventBuildingInstance != null && this.preventBuildingInstance.IsValid())
		{
			this.preventBuildingInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		if (this.mapMarkerInstance != null && this.mapMarkerInstance.IsValid())
		{
			this.mapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		if (this.localPlayers != null)
		{
			Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref this.localPlayers);
		}
		if (this.obstacleHits != null)
		{
			Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref this.obstacleHits);
		}
		if (this.pulloverHits != null)
		{
			Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref this.pulloverHits);
		}
		if (this.currentPath != null)
		{
			Facepunch.Pool.FreeUnmanaged<Vector3>(ref this.currentPath);
		}
	}

	// Token: 0x06003062 RID: 12386 RVA: 0x00134374 File Offset: 0x00132574
	private void StartBackfire()
	{
		global::Effect.server.Run(this.backfireEffect.resourcePath, this, 0U, this.backfirePosition.localPosition, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06003063 RID: 12387 RVA: 0x001343A8 File Offset: 0x001325A8
	private void StartHorn()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("CL_PlayerDetected"));
	}

	// Token: 0x06003064 RID: 12388 RVA: 0x001343BC File Offset: 0x001325BC
	private void FixedUpdate()
	{
		if (base.isClient)
		{
			return;
		}
		if (!this.DoAI)
		{
			return;
		}
		if (!this.HasPath())
		{
			return;
		}
		this.ProcessLifetime();
		this.ProcessHandbrake();
		if (!this.IsFollowingSpline())
		{
			this.DoSteering();
			this.ApplyDownforce();
		}
		this.ProcessState();
		this.FetchTargets();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003065 RID: 12389 RVA: 0x00134418 File Offset: 0x00132618
	private void ProcessHandbrake()
	{
		if (this.handbrake)
		{
			if (this.aliveTimer <= 5f)
			{
				return;
			}
			if (this.wheelFL.wheelCollider.isGrounded && this.wheelFR.wheelCollider.isGrounded)
			{
				this.handbrake = false;
				this.wheelFL.wheelCollider.brakeTorque = 0f;
				this.wheelFR.wheelCollider.brakeTorque = 0f;
				this.wheelRL.wheelCollider.brakeTorque = 0f;
				this.wheelRR.wheelCollider.brakeTorque = 0f;
			}
		}
	}

	// Token: 0x06003066 RID: 12390 RVA: 0x001344C0 File Offset: 0x001326C0
	private void SetGlobalIndicator()
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved6))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
		}
		if (this.globaIndicatorLeft)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved4, true, false, true);
	}

	// Token: 0x06003067 RID: 12391 RVA: 0x00134510 File Offset: 0x00132710
	private void TurnOffIndicators()
	{
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved2) && !base.HasFlag(global::BaseEntity.Flags.Reserved4))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved4, false, false, true);
	}

	// Token: 0x06003068 RID: 12392 RVA: 0x0013454C File Offset: 0x0013274C
	private void UpdateMarker()
	{
		if (this.mapMarkerInstance == null)
		{
			return;
		}
		this.mapMarkerInstance.transform.SetPositionAndRotation(base.transform.position, base.transform.rotation);
		this.mapMarkerInstance.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003069 RID: 12393 RVA: 0x0013459C File Offset: 0x0013279C
	private void NightCheck()
	{
		bool flag = TOD_Sky.Instance != null && (TOD_Sky.Instance.Cycle.Hour > 19f || TOD_Sky.Instance.Cycle.Hour < 8f);
		if (base.HasFlag(global::BaseEntity.Flags.Reserved5) != flag)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved5, flag, false, true);
		}
	}

	// Token: 0x0600306A RID: 12394 RVA: 0x00134608 File Offset: 0x00132808
	private void ProcessLifetime()
	{
		this.aliveTimer += UnityEngine.Time.deltaTime;
		if (this.aliveTimer >= global::TravellingVendor.alive_time_seconds)
		{
			if (this.localPlayers.Count > 0)
			{
				this.aliveTimer += 120f;
				return;
			}
			if (this.mapMarkerInstance != null)
			{
				this.mapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			if (this.preventBuildingInstance != null)
			{
				this.preventBuildingInstance.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			global::TravellingVendorEvent.currentVendor = null;
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x0600306B RID: 12395 RVA: 0x00134698 File Offset: 0x00132898
	private void ProcessState()
	{
		if (!this.HasPath())
		{
			return;
		}
		if (this.internalState == global::TravellingVendor.TravellingVendorState.Stopped)
		{
			this.targetThrottle = 0f;
			if (this.HasPath())
			{
				this.internalState = global::TravellingVendor.TravellingVendorState.Travelling;
			}
		}
		if (this.internalState == global::TravellingVendor.TravellingVendorState.Travelling)
		{
			this.targetThrottle = 2f;
			if (this.instantLeave)
			{
				this.instantLeave = false;
			}
			if (this.overrideSteering)
			{
				this.overrideSteering = false;
			}
			if (!this.IsFollowingSpline())
			{
				if (!this.pullingOver)
				{
					this.AdvancePath();
					this.pullOverTimer += UnityEngine.Time.deltaTime;
					if (this.pullOverTimer > this.TimeBetweenPullovers && global::TravellingVendor.attempt_pullovers)
					{
						this.pullingOver = true;
					}
				}
				else
				{
					this.HandlePullover();
				}
			}
			if (this.CheckForObstacle())
			{
				this.instantLeave = true;
				this.SetWaiting();
				return;
			}
			if (!this.IsFollowingSpline())
			{
				this.ApplyForceAtWheels();
			}
			else
			{
				this.TravelOnSpline();
			}
			if (this.IsValidPatrons())
			{
				if (this.pulloverPosition != Vector3.zero)
				{
					return;
				}
				this.SetWaiting();
			}
		}
		if (this.internalState == global::TravellingVendor.TravellingVendorState.Aligning)
		{
			this.targetThrottle = 0.2f;
			Vector3 normalized = (this.currentPath[this.GetPathIndexAhead(3)] - this.currentPath[this.GetPathIndexAhead(2)]).normalized;
			float steerAngle = (Vector3.Dot(base.transform.right, normalized) <= 0f) ? (-this.MaxSteerAngle) : this.MaxSteerAngle;
			if (Vector3.Angle(base.transform.forward, this.pulloverTangent) > 5f)
			{
				this.wheelFL.wheelCollider.steerAngle = steerAngle;
				this.wheelFR.wheelCollider.steerAngle = steerAngle;
				this.ApplyForceAtWheels();
			}
			else
			{
				this.overrideSteering = false;
				this.SetPulloverWaiting();
			}
		}
		if (this.internalState == global::TravellingVendor.TravellingVendorState.Waiting)
		{
			this.targetThrottle = 0f;
			if (!this.IsFollowingSpline())
			{
				this.ApplyBrakesAtWheels();
			}
			else
			{
				this.SlowOnSpline();
			}
			if (this.CheckForObstacle())
			{
				return;
			}
			if (!this.IsValidPatrons() || this.instantLeave)
			{
				if (!base.IsInvoking(new Action(this.SetTravelling)))
				{
					float num = 0f;
					if (this.waitTimeAccumulator > 0f)
					{
						num = this.GetWaitAccumulator();
					}
					float num2 = 10f + num;
					base.Invoke(new Action(this.SetTravelling), this.instantLeave ? 0f : num2);
					if (!this.instantLeave)
					{
						base.Invoke(new Action(this.SetGlobalIndicator), num2 - 5f);
						return;
					}
				}
			}
			else if (base.IsInvoking(new Action(this.SetTravelling)))
			{
				base.CancelInvoke(new Action(this.SetTravelling));
			}
		}
	}

	// Token: 0x0600306C RID: 12396 RVA: 0x00134958 File Offset: 0x00132B58
	private void HandlePullover()
	{
		if (this.pulloverPosition == Vector3.zero && !this.FindPullingOverSpot())
		{
			this.ResetPullover();
			this.pulloverPosition = Vector3.zero;
			this.currentMaxSpeed = 1f;
			return;
		}
		if (this.AtDestination())
		{
			if (Vector3.Angle(base.transform.forward, this.pulloverTangent) > 5f && this.pulloverPosition != Vector3.zero)
			{
				Vector3 position = this.pulloverPosition + this.pulloverTangent * 2f;
				if (!this.IsPositionClear(position, 2f))
				{
					this.SetPulloverWaiting();
					return;
				}
				this.overrideSteering = true;
				this.internalState = global::TravellingVendor.TravellingVendorState.Aligning;
				base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
				return;
			}
			else
			{
				this.SetPulloverWaiting();
			}
		}
	}

	// Token: 0x0600306D RID: 12397 RVA: 0x00134A2C File Offset: 0x00132C2C
	private void SetPulloverWaiting()
	{
		this.currentPathIndex = this.GetPathIndexAhead(4);
		this.SetDestination(this.currentPath[this.currentPathIndex], 8f);
		this.SetWaiting();
		this.TurnOffIndicators();
		base.SetFlag(global::BaseEntity.Flags.Reserved6, true, false, true);
		this.waitTimeAccumulator += 60f;
		this.ResetPullover();
	}

	// Token: 0x0600306E RID: 12398 RVA: 0x00134A94 File Offset: 0x00132C94
	private bool FindPullingOverSpot()
	{
		this.pulloverHits.Clear();
		bool flag = UnityEngine.Random.value > 0.5f;
		this.pulloverTangent = (this.currentPath[this.GetPathIndexAhead(3)] - this.currentPath[this.GetPathIndexAhead(2)]).normalized;
		Vector3 vector = Vector3.Cross(base.transform.up, this.pulloverTangent);
		Vector3 vector2 = Vector3.Cross(this.pulloverTangent, base.transform.up);
		Vector3 vector3;
		if (!this.TryFindClearPulloverPoint(flag, out vector3))
		{
			flag = !flag;
			if (!this.TryFindClearPulloverPoint(flag, out vector3))
			{
				return false;
			}
		}
		this.globaIndicatorLeft = !flag;
		if (flag)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
		}
		else
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved4, true, false, true);
		}
		if (this.preventBuildingInstance != null)
		{
			this.preventBuildingInstance.SetParent(null, false, false);
			this.preventBuildingInstance.transform.position = this.pulloverPosition;
		}
		this.pulloverPosition = vector3;
		this.SetDestination(this.pulloverPosition, 2f);
		return true;
	}

	// Token: 0x0600306F RID: 12399 RVA: 0x00134BB8 File Offset: 0x00132DB8
	private Vector3 GetAdjustedPulloverPoint(bool onLeft)
	{
		Vector3 side = onLeft ? Vector3.Cross(this.pulloverTangent, base.transform.up) : Vector3.Cross(base.transform.up, this.pulloverTangent);
		Vector3 pulloverPointFromSide = this.GetPulloverPointFromSide(side, true);
		float height = global::TerrainMeta.HeightMap.GetHeight(pulloverPointFromSide);
		pulloverPointFromSide.y = height + 1f;
		return pulloverPointFromSide;
	}

	// Token: 0x06003070 RID: 12400 RVA: 0x00134C1C File Offset: 0x00132E1C
	private bool TryFindClearPulloverPoint(bool onLeft, out Vector3 testedPosition)
	{
		Vector3 adjustedPulloverPoint = this.GetAdjustedPulloverPoint(onLeft);
		Vector3 normalized = (adjustedPulloverPoint - base.transform.position).normalized;
		testedPosition = adjustedPulloverPoint;
		bool flag = this.IsDirectionClear(normalized, adjustedPulloverPoint);
		bool flag2 = this.IsPositionClear(adjustedPulloverPoint, 4.5f);
		return flag && flag2;
	}

	// Token: 0x06003071 RID: 12401 RVA: 0x00134C6C File Offset: 0x00132E6C
	private Vector3 GetPulloverPointFromSide(Vector3 side, bool inFront = true)
	{
		if (inFront)
		{
			return this.currentPath[this.GetPathIndexAhead(2)] + side * 3.2f + this.pulloverTangent * 3f;
		}
		return this.currentPath[this.GetPathIndexAhead(-2)] + side * 3.2f + this.pulloverTangent * 3f;
	}

	// Token: 0x06003072 RID: 12402 RVA: 0x00134CEC File Offset: 0x00132EEC
	private bool IsPositionClear(Vector3 position, float radiusCheck = 4.5f)
	{
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::Vis.Colliders<Collider>(position, radiusCheck, list, global::TravellingVendor.obstacleMask, QueryTriggerInteraction.Collide);
		bool result = true;
		if (list == null)
		{
			return false;
		}
		if (list.Count > 0)
		{
			foreach (Collider collider in list)
			{
				if (!(collider == null) && !(collider.gameObject == null) && !(collider.transform == null) && !collider.transform.IsChildOf(base.transform) && !(collider.transform == base.transform) && !collider.CompareTag("IgnoreCollider"))
				{
					result = false;
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x06003073 RID: 12403 RVA: 0x00134DBC File Offset: 0x00132FBC
	private bool IsDirectionClear(Vector3 direction, Vector3 point)
	{
		this.UpdateObstacleList(this.pulloverHits, direction, 3.5f);
		foreach (RaycastHit raycastHit in this.pulloverHits)
		{
			if (!raycastHit.collider.CompareTag("IgnoreCollider") && !raycastHit.collider.CompareTag("Main Terrain") && !raycastHit.collider.transform.IsChildOf(base.transform) && !(raycastHit.collider.transform == base.transform))
			{
				return false;
			}
		}
		float height = global::TerrainMeta.HeightMap.GetHeight(point);
		Vector3 testPos = point;
		testPos.y = height + 1f;
		return base.transform.up.DotDegrees(this.GetTerrainNormal(testPos)) < this.maxPulloverAngleDifference;
	}

	// Token: 0x06003074 RID: 12404 RVA: 0x00134EB8 File Offset: 0x001330B8
	private Vector3 GetTerrainNormal(Vector3 testPos)
	{
		if (global::TransformUtil.GetGroundInfo(testPos, out this.hit, 100f, 8388608, null))
		{
			return this.hit.normal;
		}
		return Vector3.zero;
	}

	// Token: 0x06003075 RID: 12405 RVA: 0x00134EEC File Offset: 0x001330EC
	private void SetWaiting()
	{
		this.internalState = global::TravellingVendor.TravellingVendorState.Waiting;
		this.forcer.enabled = false;
		this.pusher.enabled = false;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		this.targetThrottle = 0f;
		this.brakes = 1f;
	}

	// Token: 0x06003076 RID: 12406 RVA: 0x00134F3C File Offset: 0x0013313C
	private void SetTravelling()
	{
		if (this.preventBuildingInstance != null && this.preventBuildingInstance.parentEntity.uid != this.net.ID)
		{
			this.preventBuildingInstance.SetParent(this, false, false);
			this.preventBuildingInstance.transform.localPosition = Vector3.zero;
		}
		this.forcer.enabled = true;
		this.pusher.enabled = true;
		if (this.timeSinceBackfire > 30f && UnityEngine.Random.value < 0.6f)
		{
			this.timeSinceBackfire = 0f;
			base.Invoke(new Action(this.StartBackfire), UnityEngine.Random.Range(1f, 4f));
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved6))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
		}
		if (!base.IsInvoking(new Action(this.TurnOffIndicators)))
		{
			base.Invoke(new Action(this.TurnOffIndicators), 3f, 0f);
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		this.internalState = global::TravellingVendor.TravellingVendorState.Travelling;
		this.brakes = 0f;
	}

	// Token: 0x06003077 RID: 12407 RVA: 0x00135070 File Offset: 0x00133270
	private void AdvancePath()
	{
		bool flag = false;
		if (this.currentPath == null)
		{
			return;
		}
		if (this.PathComplete())
		{
			this.currentPathIndex = 0;
			flag = true;
		}
		else if (this.AtDestination())
		{
			this.currentPathIndex = this.GetPathIndexAhead(2);
			flag = true;
		}
		if (flag)
		{
			this.SetDestination(this.currentPath[this.currentPathIndex], 8f);
		}
	}

	// Token: 0x06003078 RID: 12408 RVA: 0x001350D4 File Offset: 0x001332D4
	private int GetPathIndexAhead(int ahead)
	{
		if (this.currentPath == null)
		{
			return 0;
		}
		return (this.currentPathIndex + ahead) % this.currentPath.Count;
	}

	// Token: 0x06003079 RID: 12409 RVA: 0x001350F4 File Offset: 0x001332F4
	private void ResetPullover()
	{
		this.pullingOver = false;
		this.pullOverTimer = 0f;
		this.pulloverPosition = Vector3.zero;
		this.pulloverTangent = Vector3.zero;
	}

	// Token: 0x0600307A RID: 12410 RVA: 0x00135120 File Offset: 0x00133320
	private float GetWaitAccumulator()
	{
		float result = this.waitTimeAccumulator;
		this.waitTimeAccumulator = 0f;
		return result;
	}

	// Token: 0x0600307B RID: 12411 RVA: 0x00135134 File Offset: 0x00133334
	public void ScaleSidewaysFriction(float scale)
	{
		float stiffness = 0.75f + 0.75f * scale;
		WheelFrictionCurve sidewaysFriction = this.wheelFL.wheelCollider.sidewaysFriction;
		sidewaysFriction.stiffness = stiffness;
		this.wheelFL.wheelCollider.sidewaysFriction = sidewaysFriction;
		this.wheelFR.wheelCollider.sidewaysFriction = sidewaysFriction;
		this.wheelRL.wheelCollider.sidewaysFriction = sidewaysFriction;
		this.wheelRR.wheelCollider.sidewaysFriction = sidewaysFriction;
	}

	// Token: 0x0600307C RID: 12412 RVA: 0x001351AC File Offset: 0x001333AC
	private void ApplyDownforce()
	{
		this.myRigidbody.AddForce(-base.transform.up * this.downforceCoefficient);
	}

	// Token: 0x0600307D RID: 12413 RVA: 0x001351D4 File Offset: 0x001333D4
	private void UpdateWheelFlags()
	{
		if (this.wheelFL.wheelCollider.isGrounded)
		{
			this.wheelFlags |= global::TravellingVendor.WheelIsGroundedFlags.FrontLeft;
		}
		else
		{
			this.wheelFlags &= ~global::TravellingVendor.WheelIsGroundedFlags.FrontLeft;
		}
		if (this.wheelFR.wheelCollider.isGrounded)
		{
			this.wheelFlags |= global::TravellingVendor.WheelIsGroundedFlags.FrontRight;
		}
		else
		{
			this.wheelFlags &= ~global::TravellingVendor.WheelIsGroundedFlags.FrontRight;
		}
		if (this.wheelRL.wheelCollider.isGrounded)
		{
			this.wheelFlags |= global::TravellingVendor.WheelIsGroundedFlags.RearLeft;
		}
		else
		{
			this.wheelFlags &= ~global::TravellingVendor.WheelIsGroundedFlags.RearLeft;
		}
		if (this.wheelRR.wheelCollider.isGrounded)
		{
			this.wheelFlags |= global::TravellingVendor.WheelIsGroundedFlags.RearRight;
			return;
		}
		this.wheelFlags &= ~global::TravellingVendor.WheelIsGroundedFlags.RearRight;
	}

	// Token: 0x0600307E RID: 12414 RVA: 0x001352A4 File Offset: 0x001334A4
	private void BuildingCheck()
	{
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(this.WorldSpaceBounds(), list, 1075937536, QueryTriggerInteraction.Collide);
		foreach (global::BaseEntity baseEntity in list)
		{
			global::Barricade barricade = baseEntity as global::Barricade;
			if (barricade == null)
			{
				global::LootContainer lootContainer = baseEntity as global::LootContainer;
				if (lootContainer == null)
				{
					global::ConstructableEntity constructableEntity = baseEntity as global::ConstructableEntity;
					if (constructableEntity == null)
					{
						global::TreeEntity treeEntity = baseEntity as global::TreeEntity;
						if (treeEntity == null)
						{
							global::DecayEntity decayEntity = baseEntity as global::DecayEntity;
							if (decayEntity == null)
							{
								global::TrainCar trainCar = baseEntity as global::TrainCar;
								if (trainCar != null)
								{
									if (trainCar.isServer && trainCar.IsAlive())
									{
										trainCar.Kill(global::BaseNetworkable.DestroyMode.Gib);
									}
								}
							}
							else if (global::TravellingVendor.should_destroy_buildings && decayEntity.parentEntity.Get(true) != this && decayEntity.isServer && decayEntity.IsAlive())
							{
								decayEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
							}
						}
						else if (treeEntity.isServer)
						{
							treeEntity.Kill(global::BaseNetworkable.DestroyMode.None);
						}
					}
					else if (constructableEntity.isServer && constructableEntity.IsAlive())
					{
						constructableEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
					}
				}
				else if (lootContainer.isServer && lootContainer.IsAlive())
				{
					lootContainer.Kill(global::BaseNetworkable.DestroyMode.Gib);
				}
			}
			else if (barricade.isServer && barricade.IsAlive())
			{
				barricade.Kill(global::BaseNetworkable.DestroyMode.Gib);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
	}

	// Token: 0x0600307F RID: 12415 RVA: 0x00135438 File Offset: 0x00133638
	private bool CheckForObstacle()
	{
		if (this.obstacleHits == null)
		{
			return false;
		}
		if (this.obstacleHits.Count <= 0)
		{
			return false;
		}
		foreach (RaycastHit raycastHit in this.obstacleHits)
		{
			if (!(raycastHit.collider == null))
			{
				if (raycastHit.collider.ToBaseEntity(false) is global::BradleyAPC)
				{
					this.obstacleHits.Clear();
					return true;
				}
				global::BasePlayer basePlayer = raycastHit.collider.ToBaseEntity(false) as global::BasePlayer;
				if (basePlayer != null && !this.IsPlayerIgnored(basePlayer) && !basePlayer.IsFlying && !this.IsInvalidPlayer(basePlayer))
				{
					if (this.timeSincePlayerDetected > 10f)
					{
						base.Invoke(new Action(this.StartHorn), (float)UnityEngine.Random.Range(1, 4));
						this.timeSincePlayerDetected = 0f;
					}
					if (this.playerRecords.ContainsKey(basePlayer))
					{
						global::TravellingVendor.VendorTargetInfo vendorTargetInfo = this.playerRecords[basePlayer];
						if (vendorTargetInfo.lastBlockingTime > UnityEngine.Time.time + 60f)
						{
							vendorTargetInfo.blockingAccumulator = 0f;
							vendorTargetInfo.lastBlockingTime = UnityEngine.Time.time;
							this.playerRecords[basePlayer] = vendorTargetInfo;
							continue;
						}
						vendorTargetInfo.lastBlockingTime = UnityEngine.Time.time;
						vendorTargetInfo.blockingAccumulator += UnityEngine.Time.deltaTime;
						if (vendorTargetInfo.blockingAccumulator > this.allowedVendorBlockTime)
						{
							this.IgnorePlayer(basePlayer);
						}
						else
						{
							this.playerRecords[basePlayer] = vendorTargetInfo;
						}
					}
					else
					{
						this.playerRecords.Add(basePlayer, new global::TravellingVendor.VendorTargetInfo
						{
							blockingAccumulator = UnityEngine.Time.deltaTime,
							ignoredUntil = 0f,
							lastBlockingTime = UnityEngine.Time.time,
							lastSeenTime = UnityEngine.Time.time
						});
					}
					this.obstacleHits.Clear();
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06003080 RID: 12416 RVA: 0x00135658 File Offset: 0x00133858
	private void UpdateObstacles()
	{
		this.UpdateObstacleList(this.obstacleHits, base.transform.forward, 2.5f);
	}

	// Token: 0x06003081 RID: 12417 RVA: 0x00135678 File Offset: 0x00133878
	private void UpdateObstacleList(List<RaycastHit> hits, Vector3 forward, float checkRadius = 2.5f)
	{
		hits.Clear();
		global::GamePhysics.TraceAll(new Ray(base.transform.position + base.transform.forward * (this.bounds.extents.z / 0.6f - 1f), forward), checkRadius, hits, 15f, global::TravellingVendor.obstacleMask | 1 | 32768, QueryTriggerInteraction.Ignore, this);
	}

	// Token: 0x06003082 RID: 12418 RVA: 0x001356E8 File Offset: 0x001338E8
	private void DoSteering()
	{
		float num = Mathf.InverseLerp(5f, 1.5f, this.myRigidbody.velocity.magnitude * Mathf.Abs(Vector3.Dot(this.myRigidbody.velocity.normalized, base.transform.forward)));
		this.ScaleSidewaysFriction(1f - num);
		if (this.overrideSteering)
		{
			return;
		}
		Vector3 vector = base.transform.InverseTransformPoint(this.destination);
		this.steeringAngle = Mathf.Atan2(vector.x, vector.z);
		this.steeringAngle *= 57.29578f;
		float t = this.steeringSmoothing * UnityEngine.Time.deltaTime;
		this.smoothedSteering = Mathf.Lerp(this.smoothedSteering, this.steeringAngle, t);
		this.wheelFL.wheelCollider.steerAngle = this.smoothedSteering;
		this.wheelFR.wheelCollider.steerAngle = this.smoothedSteering;
	}

	// Token: 0x06003083 RID: 12419 RVA: 0x001357E4 File Offset: 0x001339E4
	private void ApplyForceAtWheels()
	{
		if (this.handbrake)
		{
			this.wheelFL.wheelCollider.brakeTorque = 1000f;
			this.wheelFR.wheelCollider.brakeTorque = 1000f;
			this.wheelRL.wheelCollider.brakeTorque = 1000f;
			this.wheelRR.wheelCollider.brakeTorque = 1000f;
			return;
		}
		this.throttle = Mathf.MoveTowards(this.throttle, this.targetThrottle, this.acceleration * UnityEngine.Time.deltaTime);
		float num = this.throttle * this.motorForceConstant * 5f;
		bool flag = this.myRigidbody.velocity.magnitude >= global::TravellingVendor.max_speed;
		this.wheelFL.wheelCollider.brakeTorque = (flag ? this.brakeForceConstant : 0f);
		this.wheelFR.wheelCollider.brakeTorque = (flag ? this.brakeForceConstant : 0f);
		this.wheelRL.wheelCollider.brakeTorque = (flag ? this.brakeForceConstant : 0f);
		this.wheelRR.wheelCollider.brakeTorque = (flag ? this.brakeForceConstant : 0f);
		if (this.wheelFL.wheelCollider.isGrounded)
		{
			this.wheelFL.wheelCollider.motorTorque = num / 4f;
		}
		if (this.wheelFR.wheelCollider.isGrounded)
		{
			this.wheelFR.wheelCollider.motorTorque = num / 4f;
		}
		if (this.wheelRL.wheelCollider.isGrounded)
		{
			this.wheelRL.wheelCollider.motorTorque = num / 4f;
		}
		if (this.wheelRR.wheelCollider.isGrounded)
		{
			this.wheelRR.wheelCollider.motorTorque = num / 4f;
		}
	}

	// Token: 0x06003084 RID: 12420 RVA: 0x001359C8 File Offset: 0x00133BC8
	private void ApplyBrakesAtWheels()
	{
		this.brakes = Mathf.Clamp(this.brakes, 0f, 1f);
		this.wheelFL.wheelCollider.brakeTorque = this.brakes * this.brakeForceConstant;
		this.wheelFR.wheelCollider.brakeTorque = this.brakes * this.brakeForceConstant;
		this.wheelRL.wheelCollider.brakeTorque = this.brakes * this.brakeForceConstant;
		this.wheelRR.wheelCollider.brakeTorque = this.brakes * this.brakeForceConstant;
		this.wheelFR.wheelCollider.motorTorque = 0f;
		this.wheelFL.wheelCollider.motorTorque = 0f;
		this.wheelRL.wheelCollider.motorTorque = 0f;
		this.wheelRR.wheelCollider.motorTorque = 0f;
	}

	// Token: 0x06003085 RID: 12421 RVA: 0x00135AB8 File Offset: 0x00133CB8
	private float CalculateSteeringAngle(float radius)
	{
		return Mathf.Atan(this.wheelbase / radius);
	}

	// Token: 0x06003086 RID: 12422 RVA: 0x00135AC8 File Offset: 0x00133CC8
	private void HandleSplineMovement()
	{
		this.splineTranslator.SetOffset(this.splineOffset);
		this.splineTranslator.Update(UnityEngine.Time.deltaTime);
		Vector3 b;
		Vector3 vector;
		this.splineTranslator.GetCurrentPositionAndTangent(out b, out vector, false);
		base.transform.position = Vector3.Lerp(base.transform.position, b, UnityEngine.Time.deltaTime * this.splineMovementSpeed * 10f);
		Vector3 vector2 = this.splineTranslator.PeekNextPositionFollowingDirection(0.1f, false);
		vector = vector2 - b;
		Vector3 normalized = vector.normalized;
		base.transform.forward = normalized;
		Vector3 vector3 = base.transform.InverseTransformPoint(vector2);
		this.steeringAngle = Mathf.Atan2(vector3.x, vector3.z);
		this.steeringAngle *= 57.29578f;
		this.wheelFL.wheelCollider.steerAngle = this.steeringAngle;
		this.wheelFR.wheelCollider.steerAngle = this.steeringAngle;
	}

	// Token: 0x06003087 RID: 12423 RVA: 0x00135BC8 File Offset: 0x00133DC8
	private void TravelOnSpline()
	{
		this.splineTranslator.SetSpeed(this.splineMovementSpeed);
		this.slowdownStartSpeed = this.splineMovementSpeed;
		this.HandleSplineMovement();
	}

	// Token: 0x06003088 RID: 12424 RVA: 0x00135BF0 File Offset: 0x00133DF0
	private void SlowOnSpline()
	{
		this.splineTranslator.SetSpeed(this.slowdownStartSpeed);
		this.HandleSplineMovement();
		this.slowdownStartSpeed = Mathf.MoveTowards(this.slowdownStartSpeed, 0f, UnityEngine.Time.deltaTime * 2f);
	}

	// Token: 0x06003089 RID: 12425 RVA: 0x00135C2C File Offset: 0x00133E2C
	private void StopSplineMovement()
	{
		this.overrideSteering = false;
		this.myRigidbody.isKinematic = false;
		int num = this.FindClosestNode() + 2 % this.currentPath.Count;
		this.currentPathIndex = num;
		this.SetDestination(this.currentPath[this.currentPathIndex], 8f);
	}

	// Token: 0x0600308A RID: 12426 RVA: 0x00135C84 File Offset: 0x00133E84
	public void OnSplinePathTrigger(int pathId, global::WorldSpline spline, int direction)
	{
		if (this.splineId == -1 && this.spline != spline)
		{
			if (this.splineTranslator == null)
			{
				this.splineTranslator = new global::SimpleSplineTranslator();
			}
			this.myRigidbody.isKinematic = true;
			this.splineTranslator.SetSpline(spline).SetSpeed(this.splineMovementSpeed).SetDirection(direction).CalculateStartingDistance();
			this.splineId = pathId;
			this.spline = spline;
			if (!base.IsInvoking(new Action(this.CheckForSplineStart)))
			{
				base.InvokeRepeating(new Action(this.CheckForSplineStart), 0f, 1f);
				return;
			}
		}
		else if (this.splineId != pathId)
		{
			this.StopSplineMovement();
			this.splineId = -1;
			this.followingSpine = false;
		}
	}

	// Token: 0x0600308B RID: 12427 RVA: 0x00135D4C File Offset: 0x00133F4C
	public void OnBasePathTrigger(int pathId, global::BasePath path)
	{
	}

	// Token: 0x0600308C RID: 12428 RVA: 0x00135D50 File Offset: 0x00133F50
	private void CheckForSplineStart()
	{
		float start = this.splineTranslator.GetStart();
		Vector3 vector2;
		Vector3 vector = this.splineTranslator.GetPositionAtDistance(start, out vector2);
		vector += this.splineOffset;
		Vector3 b = this.spline.transform.TransformPoint(vector);
		if (Vector3Ex.Distance2D(base.transform.position, b) < 1.5f)
		{
			this.overrideSteering = true;
			this.followingSpine = true;
			base.CancelInvoke(new Action(this.CheckForSplineStart));
		}
	}

	// Token: 0x0600308D RID: 12429 RVA: 0x00135DD0 File Offset: 0x00133FD0
	public void InstallPath(global::RuntimePath path, int initialDestination)
	{
		if (this.currentPath == null)
		{
			this.currentPath = Facepunch.Pool.Get<List<Vector3>>();
		}
		this.currentPath.Clear();
		foreach (global::IAIPathNode iaipathNode in path.Nodes)
		{
			this.currentPath.Add(iaipathNode.Position);
		}
		this.currentPathIndex = initialDestination;
		this.SetDestination(this.currentPath[this.currentPathIndex], 8f);
	}

	// Token: 0x0600308E RID: 12430 RVA: 0x00135E48 File Offset: 0x00134048
	private bool HasPath()
	{
		return this.currentPath != null && this.currentPath.Count > 0;
	}

	// Token: 0x0600308F RID: 12431 RVA: 0x00135E64 File Offset: 0x00134064
	private bool IsFollowingSpline()
	{
		return this.followingSpine;
	}

	// Token: 0x06003090 RID: 12432 RVA: 0x00135E6C File Offset: 0x0013406C
	private void ClearPath()
	{
		this.currentPath.Clear();
		this.currentPathIndex = -1;
	}

	// Token: 0x06003091 RID: 12433 RVA: 0x00135E80 File Offset: 0x00134080
	private bool IndexValid(int index)
	{
		return this.HasPath() && index >= 0 && index < this.currentPath.Count;
	}

	// Token: 0x06003092 RID: 12434 RVA: 0x00135EA0 File Offset: 0x001340A0
	private Vector3 GetCurrentPathDestination()
	{
		if (!this.HasPath())
		{
			return base.transform.position;
		}
		return this.currentPath[this.currentPathIndex];
	}

	// Token: 0x06003093 RID: 12435 RVA: 0x00135EC8 File Offset: 0x001340C8
	private bool PathComplete()
	{
		return !this.HasPath() || (this.currentPathIndex == this.currentPath.Count - 1 && this.AtDestination());
	}

	// Token: 0x06003094 RID: 12436 RVA: 0x00135EF4 File Offset: 0x001340F4
	public void SetDestination(Vector3 dest, float destinationDistance = 8f)
	{
		this.atDestinationDistance = destinationDistance;
		this.destination = dest;
	}

	// Token: 0x06003095 RID: 12437 RVA: 0x00135F04 File Offset: 0x00134104
	public bool AtDestination()
	{
		return Vector3Ex.Distance2D(base.transform.position, this.destination) <= this.atDestinationDistance;
	}

	// Token: 0x06003096 RID: 12438 RVA: 0x00135F28 File Offset: 0x00134128
	private int FindClosestNode()
	{
		float num = float.MaxValue;
		int result = 0;
		for (int i = 0; i < this.currentPath.Count; i++)
		{
			Vector3 b = this.currentPath[i];
			float num2 = Vector3Ex.Distance2D(base.transform.position, b);
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	// Token: 0x06003097 RID: 12439 RVA: 0x00135F80 File Offset: 0x00134180
	private void FetchTargets()
	{
		if (this.playerRecords == null)
		{
			this.playerRecords = new ListDictionary<global::BasePlayer, global::TravellingVendor.VendorTargetInfo>();
		}
		if (this.localPlayers == null)
		{
			this.localPlayers = Facepunch.Pool.Get<List<global::BasePlayer>>();
		}
		List<global::BaseEntity> foundEntities = Facepunch.Pool.Get<List<global::BaseEntity>>();
		this.FetchCycle(foundEntities);
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref foundEntities);
	}

	// Token: 0x06003098 RID: 12440 RVA: 0x00135FC8 File Offset: 0x001341C8
	private void FetchCycle(List<global::BaseEntity> foundEntities)
	{
		using (TimeWarning.New("NetGroup", 0))
		{
			if (this.net == null || this.net.group == null)
			{
				return;
			}
			if (this.net.group.subscribers == null)
			{
				return;
			}
			foreach (Connection connection in this.net.group.subscribers)
			{
				if (connection != null)
				{
					MonoBehaviour player = connection.player;
					if (!(player == null))
					{
						global::BasePlayer basePlayer = player as global::BasePlayer;
						if (basePlayer != null && basePlayer.Distance(this) <= (float)this.searchRange)
						{
							foundEntities.Add(basePlayer);
						}
					}
				}
			}
		}
		this.localPlayers.Clear();
		foreach (global::BaseEntity baseEntity in foundEntities)
		{
			global::BasePlayer basePlayer2 = baseEntity as global::BasePlayer;
			if (basePlayer2 != null && !(basePlayer2 is global::HumanNPC) && !(basePlayer2 is global::NPCPlayer) && !this.IsInvalidPlayer(basePlayer2))
			{
				if (this.playerRecords.ContainsKey(basePlayer2))
				{
					global::TravellingVendor.VendorTargetInfo value = this.playerRecords[basePlayer2];
					value.lastSeenTime = UnityEngine.Time.time;
					this.playerRecords[basePlayer2] = value;
					if (!this.IsPlayerIgnored(basePlayer2))
					{
						this.localPlayers.Add(basePlayer2);
					}
				}
				else
				{
					this.playerRecords.Add(basePlayer2, new global::TravellingVendor.VendorTargetInfo
					{
						blockingAccumulator = 0f,
						ignoredUntil = 0f,
						lastBlockingTime = 0f,
						lastSeenTime = UnityEngine.Time.time
					});
					this.localPlayers.Add(basePlayer2);
				}
			}
		}
	}

	// Token: 0x06003099 RID: 12441 RVA: 0x001361CC File Offset: 0x001343CC
	private bool IsInvalidPlayer(global::BasePlayer player)
	{
		bool result = false | player.IsDead() | player.IsSleeping() | player.IsHostile() | player.isClient;
		if (player.IsHostile())
		{
			this.IgnorePlayer(player);
		}
		return result;
	}

	// Token: 0x0600309A RID: 12442 RVA: 0x001361FC File Offset: 0x001343FC
	private void IgnorePlayer(global::BasePlayer player)
	{
		if (this.localPlayers.Contains(player))
		{
			this.localPlayers.Remove(player);
		}
		float num = 90f;
		if (this.playerRecords.ContainsKey(player))
		{
			global::TravellingVendor.VendorTargetInfo value = this.playerRecords[player];
			value.ignoredUntil = UnityEngine.Time.time + num;
			this.playerRecords[player] = value;
			return;
		}
		this.playerRecords.Add(player, new global::TravellingVendor.VendorTargetInfo
		{
			blockingAccumulator = 0f,
			ignoredUntil = num,
			lastBlockingTime = 0f,
			lastSeenTime = UnityEngine.Time.time
		});
	}

	// Token: 0x0600309B RID: 12443 RVA: 0x001362A4 File Offset: 0x001344A4
	private bool IsValidPatrons()
	{
		List<global::BasePlayer> list = this.localPlayers;
		return (list == null || list.Count != 0) && this.localPlayers != null && this.localPlayers.Count > 0;
	}

	// Token: 0x0600309C RID: 12444 RVA: 0x001362D8 File Offset: 0x001344D8
	private bool IsPlayerIgnored(global::BasePlayer player)
	{
		return this.playerRecords.ContainsKey(player) && this.playerRecords[player].IsIgnored;
	}

	// Token: 0x04001BA1 RID: 7073
	[Header("Visuals")]
	public global::TravellingVendorVisuals visuals;

	// Token: 0x04001BA2 RID: 7074
	[Header("Sounds")]
	public global::TravellingVendorSounds sounds;

	// Token: 0x04001BA3 RID: 7075
	public global::SoundPlayer BuySound;

	// Token: 0x04001BA4 RID: 7076
	[SerializeField]
	[Header("References")]
	private global::VisualCarWheel wheelFL;

	// Token: 0x04001BA5 RID: 7077
	[SerializeField]
	private global::VisualCarWheel wheelFR;

	// Token: 0x04001BA6 RID: 7078
	[SerializeField]
	private global::VisualCarWheel wheelRL;

	// Token: 0x04001BA7 RID: 7079
	[SerializeField]
	private global::VisualCarWheel wheelRR;

	// Token: 0x04001BA8 RID: 7080
	public float client_steering_left;

	// Token: 0x04001BA9 RID: 7081
	public float client_steering_right;

	// Token: 0x04001BAA RID: 7082
	public Vector3 client_velocity = Vector3.zero;

	// Token: 0x04001BAB RID: 7083
	private global::TravellingVendor.WheelIsGroundedFlags client_wheel_flags;

	// Token: 0x04001BAC RID: 7084
	public TimeSince timeSinceLastUpdate;

	// Token: 0x04001BAD RID: 7085
	public global::VehicleLight headlight;

	// Token: 0x04001BAE RID: 7086
	public global::VehicleLight rearLights;

	// Token: 0x04001BAF RID: 7087
	public global::VehicleLight rearLeftIndicator;

	// Token: 0x04001BB0 RID: 7088
	public global::VehicleLight rearRightIndicator;

	// Token: 0x04001BB1 RID: 7089
	private static Collider[] spawncheckColliders = new Collider[2];

	// Token: 0x04001BB2 RID: 7090
	public const string PREFAB_PATH = "assets/prefabs/npc/travelling vendor/travellingvendor.prefab";

	// Token: 0x04001BB3 RID: 7091
	[Header("General")]
	public bool DoAI = true;

	// Token: 0x04001BB4 RID: 7092
	public float ObstacleCheckTime = 0.33f;

	// Token: 0x04001BB5 RID: 7093
	public float MarkerUpdateTime = 0.05f;

	// Token: 0x04001BB6 RID: 7094
	public float TimeBetweenPullovers = 120f;

	// Token: 0x04001BB7 RID: 7095
	[Header("Engine Config")]
	public float motorForceConstant = 300f;

	// Token: 0x04001BB8 RID: 7096
	public float brakeForceConstant = 500f;

	// Token: 0x04001BB9 RID: 7097
	public float acceleration = 2f;

	// Token: 0x04001BBA RID: 7098
	[Header("Steer Config")]
	public float wheelbase = 3.3f;

	// Token: 0x04001BBB RID: 7099
	public float rearTrack = 1.6f;

	// Token: 0x04001BBC RID: 7100
	public float steeringSmoothing = 0.1f;

	// Token: 0x04001BBD RID: 7101
	public float downforceCoefficient = 10f;

	// Token: 0x04001BBE RID: 7102
	public float maxSteerAngle = 80f;

	// Token: 0x04001BBF RID: 7103
	[Header("Trade")]
	public global::GameObjectRef vendingMachineRef;

	// Token: 0x04001BC0 RID: 7104
	public global::GameObjectRef vendingMachineFrontRef;

	// Token: 0x04001BC1 RID: 7105
	[Header("Pullover")]
	public float maxPulloverAngleDifference = 15f;

	// Token: 0x04001BC2 RID: 7106
	[Header("Other")]
	public static int obstacleMask = 196608;

	// Token: 0x04001BC3 RID: 7107
	[Header("References")]
	public global::GameObjectRef mapMarkerEntityPrefab;

	// Token: 0x04001BC4 RID: 7108
	public global::GameObjectRef preventBuildingPrefab;

	// Token: 0x04001BC5 RID: 7109
	public global::GameObjectRef backfireEffect;

	// Token: 0x04001BC6 RID: 7110
	public Transform backfirePosition;

	// Token: 0x04001BC7 RID: 7111
	private global::TriggerVehiclePush pusher;

	// Token: 0x04001BC8 RID: 7112
	private global::TriggerPlayerForce forcer;

	// Token: 0x04001BC9 RID: 7113
	public global::NPCVendingMachine vendingMachine;

	// Token: 0x04001BCA RID: 7114
	[Header("Spline")]
	public float splineMovementSpeed = 2f;

	// Token: 0x04001BCB RID: 7115
	public Vector3 splineOffset;

	// Token: 0x04001BCC RID: 7116
	[ServerVar]
	public static bool should_spawn = true;

	// Token: 0x04001BCD RID: 7117
	[ServerVar]
	public static bool attempt_pullovers = true;

	// Token: 0x04001BCE RID: 7118
	[ServerVar]
	public static float alive_time_seconds = 1800f;

	// Token: 0x04001BCF RID: 7119
	[ServerVar]
	public static bool should_destroy_buildings = false;

	// Token: 0x04001BD0 RID: 7120
	[ReplicatedVar(Saved = true)]
	public static float max_speed = 5f;

	// Token: 0x04001BD1 RID: 7121
	private float smoothedSteering;

	// Token: 0x04001BD2 RID: 7122
	private float brakes;

	// Token: 0x04001BD3 RID: 7123
	private float throttle;

	// Token: 0x04001BD4 RID: 7124
	private float targetThrottle = 3f;

	// Token: 0x04001BD5 RID: 7125
	private bool handbrake = true;

	// Token: 0x04001BD6 RID: 7126
	private float steeringAngle;

	// Token: 0x04001BD7 RID: 7127
	private float currentMaxSpeed;

	// Token: 0x04001BD8 RID: 7128
	private Rigidbody myRigidbody;

	// Token: 0x04001BD9 RID: 7129
	private List<RaycastHit> obstacleHits;

	// Token: 0x04001BDA RID: 7130
	private List<RaycastHit> pulloverHits;

	// Token: 0x04001BDB RID: 7131
	private Vector3 destination;

	// Token: 0x04001BDC RID: 7132
	private bool instantLeave;

	// Token: 0x04001BDD RID: 7133
	private float waitTimeAccumulator;

	// Token: 0x04001BDE RID: 7134
	private float aliveTimer;

	// Token: 0x04001BDF RID: 7135
	private TimeSince timeSinceBackfire;

	// Token: 0x04001BE0 RID: 7136
	private bool pullingOver;

	// Token: 0x04001BE1 RID: 7137
	private Vector3 pulloverPosition = Vector3.zero;

	// Token: 0x04001BE2 RID: 7138
	private float pullOverTimer;

	// Token: 0x04001BE3 RID: 7139
	private Vector3 pulloverTangent = Vector3.zero;

	// Token: 0x04001BE4 RID: 7140
	private bool overrideSteering;

	// Token: 0x04001BE5 RID: 7141
	private global::BaseEntity preventBuildingInstance;

	// Token: 0x04001BE6 RID: 7142
	private RaycastHit hit;

	// Token: 0x04001BE7 RID: 7143
	private global::TravellingVendor.TravellingVendorState internalState;

	// Token: 0x04001BE8 RID: 7144
	private global::TravellingVendor.WheelIsGroundedFlags wheelFlags;

	// Token: 0x04001BE9 RID: 7145
	private global::SimpleSplineTranslator splineTranslator;

	// Token: 0x04001BEA RID: 7146
	private global::MapMarker mapMarkerInstance;

	// Token: 0x04001BEB RID: 7147
	private bool globaIndicatorLeft;

	// Token: 0x04001BEC RID: 7148
	private TimeSince timeSincePlayerDetected;

	// Token: 0x04001BED RID: 7149
	private float slowdownStartSpeed;

	// Token: 0x04001BEE RID: 7150
	private List<Vector3> currentPath;

	// Token: 0x04001BEF RID: 7151
	private int currentPathIndex;

	// Token: 0x04001BF0 RID: 7152
	private float atDestinationDistance = 8f;

	// Token: 0x04001BF1 RID: 7153
	private bool followingSpine;

	// Token: 0x04001BF2 RID: 7154
	private int splineId = -1;

	// Token: 0x04001BF3 RID: 7155
	private global::WorldSpline spline;

	// Token: 0x04001BF4 RID: 7156
	private ListDictionary<global::BasePlayer, global::TravellingVendor.VendorTargetInfo> playerRecords;

	// Token: 0x04001BF5 RID: 7157
	private List<global::BasePlayer> localPlayers;

	// Token: 0x04001BF6 RID: 7158
	private int searchRange = 10;

	// Token: 0x04001BF7 RID: 7159
	private float allowedVendorBlockTime = 1f;

	// Token: 0x020002EB RID: 747
	private enum TravellingVendorState
	{
		// Token: 0x04001BF9 RID: 7161
		Stopped,
		// Token: 0x04001BFA RID: 7162
		Travelling,
		// Token: 0x04001BFB RID: 7163
		Waiting,
		// Token: 0x04001BFC RID: 7164
		Aligning
	}

	// Token: 0x020002EC RID: 748
	public static class TravellingVendorFlags
	{
		// Token: 0x04001BFD RID: 7165
		public const global::BaseEntity.Flags Braking = global::BaseEntity.Flags.Reserved1;

		// Token: 0x04001BFE RID: 7166
		public const global::BaseEntity.Flags IndicateLeft = global::BaseEntity.Flags.Reserved2;

		// Token: 0x04001BFF RID: 7167
		public const global::BaseEntity.Flags IndicateRight = global::BaseEntity.Flags.Reserved4;

		// Token: 0x04001C00 RID: 7168
		public const global::BaseEntity.Flags Lights = global::BaseEntity.Flags.Reserved5;

		// Token: 0x04001C01 RID: 7169
		public const global::BaseEntity.Flags Hazards = global::BaseEntity.Flags.Reserved6;
	}

	// Token: 0x020002ED RID: 749
	[Flags]
	private enum WheelIsGroundedFlags
	{
		// Token: 0x04001C03 RID: 7171
		RearLeft = 1,
		// Token: 0x04001C04 RID: 7172
		RearRight = 2,
		// Token: 0x04001C05 RID: 7173
		FrontLeft = 4,
		// Token: 0x04001C06 RID: 7174
		FrontRight = 8
	}

	// Token: 0x020002EE RID: 750
	[Serializable]
	private struct VendorTargetInfo
	{
		// Token: 0x17000371 RID: 881
		// (get) Token: 0x0600309F RID: 12447 RVA: 0x00136450 File Offset: 0x00134650
		public bool IsIgnored
		{
			get
			{
				return this.ignoredUntil > UnityEngine.Time.time;
			}
		}

		// Token: 0x04001C07 RID: 7175
		public float lastSeenTime;

		// Token: 0x04001C08 RID: 7176
		public float lastBlockingTime;

		// Token: 0x04001C09 RID: 7177
		public float blockingAccumulator;

		// Token: 0x04001C0A RID: 7178
		public float ignoredUntil;
	}
}
