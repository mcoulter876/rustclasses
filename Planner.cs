using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000265 RID: 613
public class Planner : global::HeldEntity
{
	// Token: 0x06002835 RID: 10293 RVA: 0x000FD764 File Offset: 0x000FB964
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Planner.OnRpcMessage", 0))
		{
			if (rpc == 1872774636U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoPlace ");
				}
				using (TimeWarning.New("DoPlace", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(1872774636U, "DoPlace", this, player))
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
							this.DoPlace(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in DoPlace", true);
					}
				}
				return true;
			}
			if (rpc == 3892284151U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - StartDurationPlace ");
				}
				using (TimeWarning.New("StartDurationPlace", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3892284151U, "StartDurationPlace", this, player, 10UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3892284151U, "StartDurationPlace", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.StartDurationPlace(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in StartDurationPlace", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002836 RID: 10294 RVA: 0x000FDA90 File Offset: 0x000FBC90
	public global::ItemModDeployable GetModDeployable()
	{
		global::ItemDefinition ownerItemDefinition = base.GetOwnerItemDefinition();
		if (ownerItemDefinition == null)
		{
			return null;
		}
		return ownerItemDefinition.GetComponent<global::ItemModDeployable>();
	}

	// Token: 0x06002837 RID: 10295 RVA: 0x000FDAB8 File Offset: 0x000FBCB8
	public virtual global::Deployable GetDeployable()
	{
		global::ItemModDeployable modDeployable = this.GetModDeployable();
		if (modDeployable == null)
		{
			return null;
		}
		return modDeployable.GetDeployable(this);
	}

	// Token: 0x06002838 RID: 10296 RVA: 0x000FDAE0 File Offset: 0x000FBCE0
	public virtual global::Deployable GetDeployable(NetworkableId entityId)
	{
		return this.GetDeployable();
	}

	// Token: 0x170002BD RID: 701
	// (get) Token: 0x06002839 RID: 10297 RVA: 0x000FDAE8 File Offset: 0x000FBCE8
	public virtual bool isTypeDeployable
	{
		get
		{
			return this.GetModDeployable() != null;
		}
	}

	// Token: 0x0600283A RID: 10298 RVA: 0x000FDAF8 File Offset: 0x000FBCF8
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	private void DoPlace(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		using (CreateBuilding createBuilding = msg.read.Proto<CreateBuilding>(null))
		{
			this.DoBuild(createBuilding);
		}
	}

	// Token: 0x170002BE RID: 702
	// (get) Token: 0x0600283B RID: 10299 RVA: 0x000FDB44 File Offset: 0x000FBD44
	// (set) Token: 0x0600283C RID: 10300 RVA: 0x000FDB4C File Offset: 0x000FBD4C
	public Vector3 serverStartDurationPlacementPosition { get; private set; }

	// Token: 0x170002BF RID: 703
	// (get) Token: 0x0600283D RID: 10301 RVA: 0x000FDB58 File Offset: 0x000FBD58
	// (set) Token: 0x0600283E RID: 10302 RVA: 0x000FDB60 File Offset: 0x000FBD60
	public TimeSince serverStartDurationPlacementTime { get; private set; }

	// Token: 0x0600283F RID: 10303 RVA: 0x000FDB6C File Offset: 0x000FBD6C
	[global::BaseEntity.RPC_Server.CallsPerSecond(10UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void StartDurationPlace(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return;
		}
		this.serverStartDurationPlacementPosition = ownerPlayer.transform.position;
		this.serverStartDurationPlacementTime = 0f;
	}

	// Token: 0x06002840 RID: 10304 RVA: 0x000FDBAC File Offset: 0x000FBDAC
	public global::Socket_Base FindSocket(string name, uint prefabIDToFind)
	{
		return global::PrefabAttribute.server.FindAll<global::Socket_Base>(prefabIDToFind).FirstOrDefault((global::Socket_Base s) => s.socketName == name);
	}

	// Token: 0x06002841 RID: 10305 RVA: 0x000FDBE4 File Offset: 0x000FBDE4
	public virtual void DoBuild(CreateBuilding msg)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return;
		}
		if (ConVar.AntiHack.objectplacement && ownerPlayer.TriggeredMovementAntiHack(1f))
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.AntihackWithReason, false, new string[]
			{
				ownerPlayer.lastViolationType.ToString()
			});
			return;
		}
		global::Construction construction = global::PrefabAttribute.server.Find<global::Construction>(msg.blockID);
		if (construction == null)
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.CouldntFindConstruction, false, Array.Empty<string>());
			global::ConstructionErrors.Log(ownerPlayer, msg.blockID.ToString());
			return;
		}
		if (!this.CanAffordToPlace(construction))
		{
			using (ItemAmountList itemAmountList = Facepunch.Pool.Get<ItemAmountList>())
			{
				itemAmountList.amount = Facepunch.Pool.Get<List<float>>();
				itemAmountList.itemID = Facepunch.Pool.Get<List<int>>();
				this.GetConstructionCost(itemAmountList, construction);
				ownerPlayer.ClientRPC(global::RpcTarget.Player("Client_OnRepairFailedResources", ownerPlayer), itemAmountList);
			}
			return;
		}
		if (!ownerPlayer.CanBuild() && !construction.canBypassBuildingPermission)
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.NoPermission, false, Array.Empty<string>());
			return;
		}
		global::Deployable deployable = this.GetDeployable(msg.entity);
		if (construction.deployable != deployable)
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.DeployableMismatch, false, Array.Empty<string>());
			return;
		}
		global::Construction.Target target = default(global::Construction.Target);
		if (msg.entity.IsValid)
		{
			target.entity = (global::BaseNetworkable.serverEntities.Find(msg.entity) as global::BaseEntity);
			if (target.entity == null)
			{
				ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.CouldntFindEntity, false, Array.Empty<string>());
				global::ConstructionErrors.Log(ownerPlayer, msg.entity.ToString());
				return;
			}
			msg.ray = new Ray(target.entity.transform.TransformPoint(msg.ray.origin), target.entity.transform.TransformDirection(msg.ray.direction));
			msg.position = target.entity.transform.TransformPoint(msg.position);
			msg.normal = target.entity.transform.TransformDirection(msg.normal);
			msg.rotation = target.entity.transform.rotation * msg.rotation;
			if (msg.socket > 0U)
			{
				string text = global::StringPool.Get(msg.socket);
				if (text != "")
				{
					target.socket = this.FindSocket(text, target.entity.prefabID);
				}
				if (target.socket == null)
				{
					ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.CouldntFindSocket, false, Array.Empty<string>());
					global::ConstructionErrors.Log(ownerPlayer, msg.socket.ToString());
					return;
				}
			}
			else if (target.entity is global::Door)
			{
				ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.CantDeployOnDoor, false, Array.Empty<string>());
				return;
			}
		}
		target.ray = msg.ray;
		target.onTerrain = msg.onterrain;
		target.position = msg.position;
		target.normal = msg.normal;
		target.rotation = msg.rotation;
		target.player = ownerPlayer;
		target.isHoldingShift = msg.isHoldingShift;
		target.valid = true;
		if (Interface.CallHook("CanBuild", this, construction, target) != null)
		{
			return;
		}
		if (this.ShouldParent(target.entity, deployable))
		{
			global::PlayerBoat parentPlayerBoat = global::PlayerBoat.GetParentPlayerBoat(target.entity, true);
			if (parentPlayerBoat != null)
			{
				if (!parentPlayerBoat.CanAcceptDeployable())
				{
					ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::BoatBuildingStation.invalidTooManyDeployablesPhrase, false, Array.Empty<string>());
					return;
				}
				if (!construction.canBypassBuildingPermission && !parentPlayerBoat.IsAuthedForBuilding(ownerPlayer))
				{
					return;
				}
			}
			Vector3 position = (target.socket != null) ? target.GetWorldPosition() : target.position;
			float num = target.entity.Distance(position);
			if (num > 1f)
			{
				ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.ParentTooFar, false, Array.Empty<string>());
				global::ConstructionErrors.Log(ownerPlayer, num.ToString());
				return;
			}
		}
		global::BaseEntity baseEntity = this.DoBuild(target, construction);
		if (baseEntity != null)
		{
			global::BuildingBlock buildingBlock = baseEntity as global::BuildingBlock;
			if (buildingBlock != null && (ownerPlayer.IsInCreativeMode && ConVar.Creative.freeBuild))
			{
				global::ConstructionGrade constructionGrade = construction.grades[msg.setToGrade];
				if (buildingBlock.currentGrade != constructionGrade)
				{
					buildingBlock.ChangeGradeAndSkin(constructionGrade.gradeBase.type, constructionGrade.gradeBase.skin, false, true);
				}
			}
		}
		if (baseEntity != null)
		{
			global::DecayEntity decayEntity = baseEntity as global::DecayEntity;
			if (decayEntity != null)
			{
				decayEntity.timePlaced = this.GetNetworkTime();
			}
		}
	}

	// Token: 0x06002842 RID: 10306 RVA: 0x000FE080 File Offset: 0x000FC280
	public virtual global::BaseEntity DoBuild(global::Construction.Target target, global::Construction component)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return null;
		}
		if (target.ray.IsNaNOrInfinity())
		{
			return null;
		}
		if (target.position.IsNaNOrInfinity())
		{
			return null;
		}
		if (target.normal.IsNaNOrInfinity())
		{
			return null;
		}
		global::Construction.lastPlacementError = "";
		global::Construction.lastPlacementErrorDebug = "";
		global::Construction.lastBuildingBlockError = null;
		global::Construction.lastPlacementErrorIsDetailed = false;
		if (target.socket != null)
		{
			if (!target.socket.female)
			{
				ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.SocketNotFemale, false, Array.Empty<string>());
				global::Construction.lastPlacementErrorDebug = target.socket.socketName;
				return null;
			}
			if (target.entity != null && target.entity.IsOccupied(target.socket))
			{
				ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.SocketOccupied, false, Array.Empty<string>());
				global::Construction.lastPlacementErrorDebug = target.socket.socketName;
				return null;
			}
			if (target.onTerrain)
			{
				global::Construction.lastPlacementErrorDebug = "Target on terrain is not allowed when attaching to socket (" + target.socket.socketName + ")";
				return null;
			}
		}
		Vector3 deployPos = (target.entity != null && target.socket != null) ? target.GetWorldPosition() : target.position;
		if (global::AntiHack.TestIsBuildingInsideSomething(target, deployPos))
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.InsideObjects, false, Array.Empty<string>());
			return null;
		}
		if (ConVar.AntiHack.eye_protection >= 2 && !component.HasAlternativeLOSChecks() && !this.HasLineOfSight(ownerPlayer, deployPos, target, component))
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.LineOfSightBlocked, false, Array.Empty<string>());
			return null;
		}
		if (ConVar.Server.max_sleeping_bags > 0)
		{
			global::Planner.CanBuildResult? result = global::SleepingBag.CanBuildBed(ownerPlayer, component);
			if (this.HandleCanBuild(result, ownerPlayer))
			{
				return null;
			}
		}
		GameObject gameObject = this.DoPlacement(target, component);
		if (gameObject == null)
		{
			if (!string.IsNullOrEmpty(global::Construction.lastPlacementError.translated))
			{
				ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::Construction.lastPlacementError, false, Array.Empty<string>());
			}
			global::ConstructionErrors.Log(ownerPlayer, global::Construction.lastPlacementErrorDebug);
		}
		if (gameObject != null)
		{
			Interface.CallHook("OnEntityBuilt", this, gameObject);
			global::Deployable deployable = this.GetDeployable();
			global::BaseEntity baseEntity = gameObject.ToBaseEntity(false);
			if (baseEntity != null && deployable != null)
			{
				if (this.ShouldParent(target.entity, deployable))
				{
					global::Socket_Specific_Female socket_Specific_Female = target.socket as global::Socket_Specific_Female;
					if (socket_Specific_Female != null)
					{
						if (socket_Specific_Female.parentToBone)
						{
							baseEntity.SetParent(target.entity, socket_Specific_Female.boneName, true, false);
						}
						else
						{
							baseEntity.SetParent(target.entity, true, false);
						}
					}
					else
					{
						baseEntity.SetParent(target.entity, true, false);
					}
				}
				if (deployable.wantsInstanceData && base.GetOwnerItem().instanceData != null)
				{
					(baseEntity as global::IInstanceDataReceiver).ReceiveInstanceData(base.GetOwnerItem().instanceData);
				}
				if (deployable.copyInventoryFromItem)
				{
					global::StorageContainer component2 = baseEntity.GetComponent<global::StorageContainer>();
					if (component2)
					{
						component2.ReceiveInventoryFromItem(base.GetOwnerItem());
					}
					if (component2 == null)
					{
						global::ContainerIOEntity component3 = baseEntity.GetComponent<global::ContainerIOEntity>();
						if (component3)
						{
							component3.ReceiveInventoryFromItem(base.GetOwnerItem());
						}
					}
				}
				global::ItemModDeployable modDeployable = this.GetModDeployable();
				if (modDeployable != null)
				{
					modDeployable.OnDeployed(baseEntity, ownerPlayer);
				}
				baseEntity.OnDeployed(baseEntity.GetParentEntity(), ownerPlayer, base.GetOwnerItem());
				if (deployable.placeEffect.isValid)
				{
					if (target.entity && target.socket != null)
					{
						global::Effect.server.Run(deployable.placeEffect.resourcePath, target.entity.transform.TransformPoint(target.socket.worldPosition), target.entity.transform.up, null, false, null, 0, global::Effect.Type.Generic);
					}
					else
					{
						global::Effect.server.Run(deployable.placeEffect.resourcePath, target.position, target.normal, null, false, null, 0, global::Effect.Type.Generic);
					}
				}
			}
			if (baseEntity != null)
			{
				Facepunch.Rust.Analytics.Azure.OnEntityBuilt(baseEntity, ownerPlayer);
				if (base.GetOwnerItemDefinition() != null)
				{
					ownerPlayer.ProcessMissionEvent(global::BaseMission.MissionEventType.DEPLOY, new global::BaseMission.MissionEventPayload
					{
						WorldPosition = baseEntity.transform.position,
						UintIdentifier = baseEntity.prefabID,
						IntIdentifier = base.GetOwnerItemDefinition().itemid
					}, 1f);
				}
			}
			this.PayForPlacement(ownerPlayer, component);
			return baseEntity;
		}
		return null;
	}

	// Token: 0x06002843 RID: 10307 RVA: 0x000FE4D4 File Offset: 0x000FC6D4
	public GameObject DoPlacement(global::Construction.Target placement, global::Construction component)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return null;
		}
		global::BaseEntity baseEntity = component.CreateConstruction(placement, true);
		if (!baseEntity)
		{
			return null;
		}
		float num = 1f;
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem != null)
		{
			baseEntity.skinID = ownerItem.skin;
			if (ownerItem.hasCondition)
			{
				num = ownerItem.conditionNormalized;
			}
		}
		baseEntity.gameObject.AwakeFromInstantiate();
		global::BuildingBlock buildingBlock = baseEntity as global::BuildingBlock;
		if (buildingBlock)
		{
			buildingBlock.blockDefinition = global::PrefabAttribute.server.Find<global::Construction>(buildingBlock.prefabID);
			if (!buildingBlock.blockDefinition)
			{
				Debug.LogError("Placing a building block that has no block definition!");
				return null;
			}
			buildingBlock.SetGrade(buildingBlock.blockDefinition.defaultGrade.gradeBase.type);
		}
		global::BaseCombatEntity baseCombatEntity = baseEntity as global::BaseCombatEntity;
		if (baseCombatEntity)
		{
			float num2 = (buildingBlock != null) ? buildingBlock.currentGrade.maxHealth : baseCombatEntity.startHealth;
			baseCombatEntity.ResetLifeStateOnSpawn = false;
			baseCombatEntity.InitializeHealth(num2 * num, baseCombatEntity.StartMaxHealth());
		}
		if (Interface.CallHook("OnConstructionPlace", baseEntity, component, placement, ownerPlayer) != null)
		{
			if (baseEntity.IsValid())
			{
				baseEntity.KillMessage();
			}
			else
			{
				global::DecayEntity decayEntity = baseEntity as global::DecayEntity;
				if (decayEntity)
				{
					decayEntity.DoServerDestroy();
				}
				baseEntity.TerminateOnServer();
				baseEntity.EntityDestroy();
			}
			return null;
		}
		baseEntity.OnPlaced(ownerPlayer);
		baseEntity.OwnerID = ownerPlayer.userID;
		baseEntity.Spawn();
		if (buildingBlock)
		{
			global::Effect.server.Run(buildingBlock.blockDefinition.placeEffect.isValid ? buildingBlock.blockDefinition.placeEffect.resourcePath : "assets/bundled/prefabs/fx/build/frame_place.prefab", baseEntity, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
		global::StabilityEntity stabilityEntity = baseEntity as global::StabilityEntity;
		if (stabilityEntity)
		{
			stabilityEntity.UpdateSurroundingEntities();
		}
		return baseEntity.gameObject;
	}

	// Token: 0x06002844 RID: 10308 RVA: 0x000FE6D0 File Offset: 0x000FC8D0
	public virtual void PayForPlacement(global::BasePlayer player, global::Construction component)
	{
		if (Interface.CallHook("OnPayForPlacement", player, this, component) != null)
		{
			return;
		}
		if (player.IsInCreativeMode && ConVar.Creative.freeBuild)
		{
			return;
		}
		if (player.IsInTutorial)
		{
			global::TutorialIsland currentTutorialIsland = player.GetCurrentTutorialIsland();
			if (currentTutorialIsland != null)
			{
				currentTutorialIsland.OnPlayerBuiltConstruction(player);
			}
		}
		if (this.isTypeDeployable)
		{
			this.GetItem().UseItem(1);
			return;
		}
		List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
		foreach (global::ItemAmount itemAmount in component.defaultGrade.CostToBuild(global::BuildingGrade.Enum.None))
		{
			player.inventory.Take(list, itemAmount.itemDef.itemid, (int)itemAmount.amount);
			player.Command("note.inv", new object[]
			{
				itemAmount.itemDef.itemid,
				itemAmount.amount * -1f
			});
			Facepunch.Rust.Analytics.Azure.LogResource(Facepunch.Rust.Analytics.Azure.ResourceMode.Consumed, "build_block", itemAmount.itemDef.shortname, (int)itemAmount.amount, null, null, false, null, player.userID, null, null, null, 0UL);
		}
		foreach (global::Item item in list)
		{
			item.Remove(0f);
		}
		Facepunch.Pool.Free<global::Item>(ref list, false);
	}

	// Token: 0x06002845 RID: 10309 RVA: 0x000FE854 File Offset: 0x000FCA54
	public virtual bool CanAffordToPlace(global::Construction component)
	{
		if (this.isTypeDeployable)
		{
			return true;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return false;
		}
		object obj = Interface.CallHook("CanAffordToPlace", ownerPlayer, this, component);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (ownerPlayer.IsInCreativeMode && ConVar.Creative.freeBuild)
		{
			return true;
		}
		foreach (global::ItemAmount itemAmount in component.defaultGrade.CostToBuild(global::BuildingGrade.Enum.None))
		{
			if ((float)ownerPlayer.inventory.GetAmount(itemAmount.itemDef.itemid, false) < itemAmount.amount)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002846 RID: 10310 RVA: 0x000FE91C File Offset: 0x000FCB1C
	protected virtual void GetConstructionCost(ItemAmountList list, global::Construction component)
	{
		list.amount.Clear();
		list.itemID.Clear();
		foreach (global::ItemAmount itemAmount in component.defaultGrade.CostToBuild(global::BuildingGrade.Enum.None))
		{
			list.itemID.Add(itemAmount.itemDef.itemid);
			list.amount.Add((float)((int)itemAmount.amount));
		}
	}

	// Token: 0x06002847 RID: 10311 RVA: 0x000FE9B0 File Offset: 0x000FCBB0
	private bool ShouldParent(global::BaseEntity targetEntity, global::Deployable deployable)
	{
		return targetEntity != null && targetEntity.SupportsChildDeployables() && (targetEntity.ForceDeployableSetParent() || (deployable != null && deployable.setSocketParent));
	}

	// Token: 0x06002848 RID: 10312 RVA: 0x000FE9E0 File Offset: 0x000FCBE0
	private bool HandleCanBuild(global::Planner.CanBuildResult? result, global::BasePlayer player)
	{
		if (result != null)
		{
			if (result.Value.Phrase != null && !player.IsInTutorial)
			{
				player.ShowToast(result.Value.Result ? global::GameTip.Styles.Blue_Long : global::GameTip.Styles.Red_Normal, result.Value.Phrase, false, result.Value.Arguments);
			}
			if (!result.Value.Result)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002849 RID: 10313 RVA: 0x000FEA50 File Offset: 0x000FCC50
	protected virtual bool HasLineOfSight(global::BasePlayer player, Vector3 deployPos, global::Construction.Target target, global::Construction component)
	{
		Vector3 center = player.eyes.center;
		Vector3 position = player.eyes.position;
		Vector3 origin = target.ray.origin;
		Vector3 vector = deployPos;
		int num = 2097152;
		int num2 = 2162688;
		if (ConVar.AntiHack.build_terraincheck)
		{
			num2 |= 8388608;
		}
		if (ConVar.AntiHack.build_vehiclecheck)
		{
			num2 |= 134217728;
		}
		float num3 = ConVar.AntiHack.build_losradius;
		float padding = ConVar.AntiHack.build_losradius + 0.01f;
		int layerMask = num2;
		if (target.socket != null)
		{
			num3 = 0f;
			padding = 0.5f;
			layerMask = num;
		}
		if (component.isSleepingBag)
		{
			num3 = ConVar.AntiHack.build_losradius_sleepingbag;
			padding = ConVar.AntiHack.build_losradius_sleepingbag + 0.01f;
			layerMask = num2;
		}
		if (num3 > 0f)
		{
			vector += target.normal.normalized * num3;
		}
		if (target.entity != null)
		{
			global::DeployShell deployShell = global::PrefabAttribute.server.Find<global::DeployShell>(target.entity.prefabID);
			if (deployShell != null)
			{
				vector += target.normal.normalized * deployShell.LineOfSightPadding();
			}
		}
		return global::GamePhysics.LineOfSightRadius(center, position, layerMask, num3, null) && global::GamePhysics.LineOfSightRadius(position, origin, layerMask, num3, null) && global::GamePhysics.LineOfSightRadius(origin, vector, layerMask, num3, 0f, padding, null);
	}

	// Token: 0x0600284A RID: 10314 RVA: 0x000FEBAC File Offset: 0x000FCDAC
	public static bool HasLineOfSight(ref global::Construction.Placement placement, global::Construction construction, global::Construction.Target target)
	{
		global::BasePlayer player = target.player;
		Vector3 center = player.eyes.center;
		Vector3 position = player.eyes.position;
		Vector3 origin = target.ray.origin;
		Vector3 vector = (target.entity != null && target.socket != null) ? target.GetWorldPosition() : target.position;
		int num = 2097152;
		int num2 = 2162688;
		if (ConVar.AntiHack.build_terraincheck)
		{
			num2 |= 8388608;
		}
		if (ConVar.AntiHack.build_vehiclecheck)
		{
			num2 |= 134217728;
		}
		float num3 = ConVar.AntiHack.build_losradius;
		float padding = ConVar.AntiHack.build_losradius + 0.01f;
		int layerMask = num2;
		if (target.socket != null)
		{
			num3 = 0f;
			padding = 0.5f;
			layerMask = num;
		}
		if (construction.isSleepingBag)
		{
			num3 = ConVar.AntiHack.build_losradius_sleepingbag;
			padding = ConVar.AntiHack.build_losradius_sleepingbag + 0.01f;
			layerMask = num2;
		}
		if (num3 > 0f)
		{
			vector += target.normal.normalized * num3;
		}
		if (target.entity != null)
		{
			global::DeployShell deployShell = global::PrefabAttribute.server.Find<global::DeployShell>(target.entity.prefabID);
			if (deployShell != null)
			{
				vector += target.normal.normalized * deployShell.LineOfSightPadding();
			}
		}
		if (!global::GamePhysics.LineOfSightRadius(center, position, layerMask, num3, null) || !global::GamePhysics.LineOfSightRadius(position, origin, layerMask, num3, null))
		{
			return false;
		}
		bool flag = global::GamePhysics.LineOfSightRadius(origin, vector, layerMask, num3, 0f, padding, null);
		if (!flag && target.socket != null && construction.HasAlternativeLOSChecks())
		{
			foreach (Vector3 point in construction.alternativeLOSPositions)
			{
				Vector3 direction = placement.position + placement.rotation * point - origin;
				if (!UnityEngine.Physics.Raycast(origin, direction, direction.magnitude, layerMask))
				{
					return true;
				}
			}
		}
		return flag;
	}

	// Token: 0x04001604 RID: 5636
	public global::BaseEntity[] buildableList;

	// Token: 0x02000266 RID: 614
	public struct CanBuildResult
	{
		// Token: 0x04001607 RID: 5639
		public bool Result;

		// Token: 0x04001608 RID: 5640
		public Translate.Phrase Phrase;

		// Token: 0x04001609 RID: 5641
		public string[] Arguments;
	}
}
