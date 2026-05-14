using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x020005B3 RID: 1459
public class Construction : global::PrefabAttribute
{
	// Token: 0x06003EF9 RID: 16121 RVA: 0x0017D230 File Offset: 0x0017B430
	public bool TargetIsInteractable(global::Construction.Target target)
	{
		if (target.entity == null)
		{
			return true;
		}
		global::BuildingBlock buildingBlock = target.entity as global::BuildingBlock;
		return buildingBlock == null || buildingBlock.Interactable();
	}

	// Token: 0x06003EFA RID: 16122 RVA: 0x0017D264 File Offset: 0x0017B464
	public global::BaseEntity CreateConstruction(global::Construction.Target target, bool bNeedsValidPlacement = false)
	{
		GameObject gameObject = global::GameManager.server.CreatePrefab(this.fullName, Vector3.zero, Quaternion.identity, false);
		bool flag = this.UpdatePlacement(gameObject.transform, this, ref target);
		global::BaseEntity baseEntity = gameObject.ToBaseEntity(false);
		if (bNeedsValidPlacement && !flag)
		{
			if (baseEntity.IsValid())
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			else
			{
				global::GameManager.Destroy(gameObject, 0f);
			}
			return null;
		}
		global::DecayEntity decayEntity = baseEntity as global::DecayEntity;
		if (decayEntity)
		{
			decayEntity.AttachToBuilding(target.entity as global::DecayEntity);
		}
		return baseEntity;
	}

	// Token: 0x06003EFB RID: 16123 RVA: 0x0017D2EC File Offset: 0x0017B4EC
	public bool HasMaleSockets(global::Construction.Target target)
	{
		foreach (global::Socket_Base socket_Base in this.allSockets)
		{
			if (socket_Base.male && !socket_Base.maleDummy && socket_Base.TestTarget(target))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003EFC RID: 16124 RVA: 0x0017D330 File Offset: 0x0017B530
	public void FindMaleSockets(global::Construction.Target target, List<global::Socket_Base> sockets)
	{
		foreach (global::Socket_Base socket_Base in this.allSockets)
		{
			if (socket_Base.male && !socket_Base.maleDummy && socket_Base.TestTarget(target))
			{
				sockets.Add(socket_Base);
			}
		}
	}

	// Token: 0x06003EFD RID: 16125 RVA: 0x0017D378 File Offset: 0x0017B578
	public global::ConstructionGrade GetGrade(global::BuildingGrade.Enum iGrade, ulong iSkin)
	{
		foreach (global::ConstructionGrade constructionGrade in this.grades)
		{
			if (constructionGrade.gradeBase.type == iGrade && constructionGrade.gradeBase.skin == iSkin)
			{
				return constructionGrade;
			}
		}
		return this.defaultGrade;
	}

	// Token: 0x06003EFE RID: 16126 RVA: 0x0017D3C4 File Offset: 0x0017B5C4
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.AttributeSetup(rootObj, name, serverside, clientside, bundling);
		this.isBuildingPrivilege = rootObj.GetComponent<global::BuildingPrivlidge>();
		this.isSleepingBag = rootObj.GetComponent<global::SleepingBag>();
		this.bounds = rootObj.GetComponent<global::BaseEntity>().bounds;
		this.deployable = base.GetComponent<global::Deployable>();
		this.placeholder = base.GetComponentInChildren<global::ConstructionPlaceholder>();
		this.allSockets = base.GetComponentsInChildren<global::Socket_Base>(true);
		this.allProximities = base.GetComponentsInChildren<global::BuildingProximity>(true);
		this.socketHandle = base.GetComponentsInChildren<global::SocketHandle>(true).FirstOrDefault<global::SocketHandle>();
		this.grades = rootObj.GetComponents<global::ConstructionGrade>();
		foreach (global::ConstructionGrade constructionGrade in this.grades)
		{
			if (!(constructionGrade == null))
			{
				constructionGrade.construction = this;
				if (!(this.defaultGrade != null))
				{
					this.defaultGrade = constructionGrade;
				}
			}
		}
	}

	// Token: 0x06003EFF RID: 16127 RVA: 0x0017D4A0 File Offset: 0x0017B6A0
	protected override Type GetIndexedType()
	{
		return typeof(global::Construction);
	}

	// Token: 0x06003F00 RID: 16128 RVA: 0x0017D4AC File Offset: 0x0017B6AC
	public bool HasAlternativeLOSChecks()
	{
		return global::Construction.alternativeLOSChecks_enabled && this.alternativeLOSChecks && this.alternativeLOSPositions != null && this.alternativeLOSPositions.Length != 0;
	}

	// Token: 0x06003F01 RID: 16129 RVA: 0x0017D4D4 File Offset: 0x0017B6D4
	private bool CanDeployOnTugboat(global::Socket_Base baseSocket)
	{
		foreach (global::SocketMod socketMod in baseSocket.socketMods)
		{
			global::SocketMod_AreaCheck socketMod_AreaCheck = socketMod as global::SocketMod_AreaCheck;
			if (socketMod_AreaCheck != null)
			{
				if (socketMod_AreaCheck.wantsInside && (socketMod_AreaCheck.layerMask & 134217728) > 0)
				{
					return true;
				}
			}
			else
			{
				global::SocketMod_SphereCheck socketMod_SphereCheck = socketMod as global::SocketMod_SphereCheck;
				if (socketMod_SphereCheck != null && socketMod_SphereCheck.wantsCollide && (socketMod_SphereCheck.layerMask & 134217728) > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06003F02 RID: 16130 RVA: 0x0017D550 File Offset: 0x0017B750
	public bool UpdatePlacement(Transform transform, global::Construction common, ref global::Construction.Target target)
	{
		if (common.deployable == null && !this.TargetIsInteractable(target))
		{
			return false;
		}
		if (common.forceY)
		{
			transform.position = transform.position.WithY(this.forceYValue);
		}
		if (!target.valid)
		{
			if (common.placeOnWater)
			{
				global::Construction.lastPlacementError = global::ConstructionErrors.WantsWater;
			}
			return false;
		}
		if (!common.canBypassBuildingPermission && !target.player.CanBuild())
		{
			global::Construction.lastPlacementError = global::ConstructionErrors.NoPermission;
			return false;
		}
		if (!this.canBeDeployedInDeepSeaWater && ConVar.DeepSea.block_building && global::DeepSeaManager.IsInsideDeepSea(transform.position))
		{
			if (target.entity == null)
			{
				global::Construction.lastPlacementError = global::ConstructionErrors.CannotBuildInTheDeepSea;
				return false;
			}
			global::VehiclePrivilege vehiclePrivilege = target.player.GetVehicleBuildingPrivilege(true, 1f) as global::VehiclePrivilege;
			if (vehiclePrivilege == null)
			{
				global::Construction.lastPlacementError = global::ConstructionErrors.CannotBuildInTheDeepSea;
				return false;
			}
			if (!common.canBypassBuildingPermission)
			{
				if (!vehiclePrivilege.IsAuthed(target.player))
				{
					global::Construction.lastPlacementError = global::ConstructionErrors.CannotBuildInTheDeepSea;
					return false;
				}
				global::BaseVehicle parentVehicle = vehiclePrivilege.ParentVehicle;
				if (parentVehicle == null)
				{
					global::Construction.lastPlacementError = global::ConstructionErrors.CannotBuildInTheDeepSea;
					return false;
				}
				if (target.entity.GetComponentInParent<global::BaseVehicle>() != parentVehicle || !target.player.IsStandingOnEntity(parentVehicle, 134217728))
				{
					global::Construction.lastPlacementError = global::ConstructionErrors.CannotBuildInTheDeepSea;
					return false;
				}
			}
		}
		List<global::Socket_Base> list = Facepunch.Pool.Get<List<global::Socket_Base>>();
		common.FindMaleSockets(target, list);
		foreach (global::Socket_Base socket_Base in list)
		{
			global::Construction.Placement placement = default(global::Construction.Placement);
			if (!(target.entity != null) || !(target.socket != null) || !target.entity.IsOccupied(target.socket))
			{
				if (!placement.isPopulated)
				{
					placement = socket_Base.DoPlacement(target);
				}
				if (target.player != null && target.player.IsInTutorial)
				{
					global::TutorialIsland currentTutorialIsland = target.player.GetCurrentTutorialIsland();
					if (currentTutorialIsland != null && !currentTutorialIsland.CheckPlacement(common, target, ref placement))
					{
						placement = default(global::Construction.Placement);
					}
				}
				if (placement.isPopulated)
				{
					if (target.player.IsInCreativeMode && ConVar.Creative.freePlacement)
					{
						transform.SetPositionAndRotation(placement.position, placement.rotation);
						return true;
					}
					if (!socket_Base.CheckSocketMods(ref placement))
					{
						transform.position = placement.position;
						transform.rotation = placement.rotation;
					}
					else if (!this.TestPlacingThroughRock(ref placement, target))
					{
						transform.position = placement.position;
						transform.rotation = placement.rotation;
						global::Construction.lastPlacementError = global::ConstructionErrors.ThroughRock;
					}
					else
					{
						if (common.HasAlternativeLOSChecks())
						{
							if (target.socket == null && !global::Construction.TestPlacingThroughWall(ref placement, transform, common, target))
							{
								transform.position = placement.position;
								transform.rotation = placement.rotation;
								global::Construction.lastPlacementError = global::ConstructionErrors.ThroughWalls;
								global::Construction.lastPlacementErrorDebug = "Placing through walls";
								continue;
							}
							if (!global::Planner.HasLineOfSight(ref placement, common, target))
							{
								transform.position = placement.position;
								transform.rotation = placement.rotation;
								global::Construction.lastPlacementError = global::ConstructionErrors.LineOfSightBlocked;
								continue;
							}
						}
						else if (!global::Construction.TestPlacingThroughWall(ref placement, transform, common, target))
						{
							transform.position = placement.position;
							transform.rotation = placement.rotation;
							global::Construction.lastPlacementError = global::ConstructionErrors.ThroughWalls;
							global::Construction.lastPlacementErrorDebug = "Placing through walls";
							continue;
						}
						if (!this.TestPlacingCloseToRoad(ref placement, target, common))
						{
							transform.position = placement.position;
							transform.rotation = placement.rotation;
							global::Construction.lastPlacementError = global::ConstructionErrors.TooCloseToRoad;
						}
						else if (target.entity is global::Door && target.socket == null)
						{
							transform.position = placement.position;
							transform.rotation = placement.rotation;
							global::Construction.lastPlacementError = global::ConstructionErrors.CantDeployOnDoor;
						}
						else if (Vector3.Distance(placement.position, target.player.eyes.position) > common.maxplaceDistance + 1f)
						{
							transform.position = placement.position;
							transform.rotation = placement.rotation;
							global::Construction.lastPlacementError = global::ConstructionErrors.TooFarAway;
						}
						else
						{
							global::DeployVolume[] volumes = global::PrefabAttribute.server.FindAll<global::DeployVolume>(this.prefabID);
							if (global::DeployVolume.Check(placement.position, placement.rotation, volumes, -1))
							{
								transform.position = placement.position;
								transform.rotation = placement.rotation;
								if (global::DeployVolume.LastDeployHit != null)
								{
									global::Construction.lastPlacementErrorDebug = global::DeployVolume.LastDeployHit.name;
									string blockedByErrorFromCollider = global::ConstructionErrors.GetBlockedByErrorFromCollider(global::DeployVolume.LastDeployHit, target.player);
									if (!string.IsNullOrEmpty(blockedByErrorFromCollider))
									{
										global::Construction.lastPlacementError = blockedByErrorFromCollider;
										global::Construction.lastPlacementErrorIsDetailed = true;
										continue;
									}
								}
								global::Construction.lastPlacementError = global::ConstructionErrors.NotEnoughSpace;
							}
							else if (global::BuildingProximity.Check(target.player, this, placement.position, placement.rotation))
							{
								transform.position = placement.position;
								transform.rotation = placement.rotation;
							}
							else if (common.isBuildingPrivilege && !target.player.CanPlaceBuildingPrivilege(placement.position, placement.rotation, common.bounds, null))
							{
								transform.position = placement.position;
								transform.rotation = placement.rotation;
								global::Construction.lastPlacementError = global::ConstructionErrors.StackPrivilege;
							}
							else
							{
								bool flag = target.player.IsBuildingBlocked(placement.position, placement.rotation, common.bounds, false);
								if (common.canBypassBuildingPermission || !flag)
								{
									target.buildingBlocked = flag;
									transform.SetPositionAndRotation(placement.position, placement.rotation);
									if ((!(target.player != null) || !target.player.IsInCreativeMode || !ConVar.Creative.bypassHoldToPlaceDuration) && common.holdToPlaceDuration > 0f && target.player != null && this.isServer)
									{
										global::Planner planner = target.player.GetHeldEntity() as global::Planner;
										if (planner != null)
										{
											if (Vector3.Distance(target.player.transform.position, planner.serverStartDurationPlacementPosition) > 1f)
											{
												break;
											}
											if (Mathf.Abs(planner.serverStartDurationPlacementTime - common.holdToPlaceDuration) > 0.5f)
											{
												break;
											}
										}
									}
									Facepunch.Pool.FreeUnmanaged<global::Socket_Base>(ref list);
									return true;
								}
								transform.position = placement.position;
								transform.rotation = placement.rotation;
								global::Construction.lastPlacementError = global::ConstructionErrors.NoPermission;
							}
						}
					}
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::Socket_Base>(ref list);
		return false;
	}

	// Token: 0x06003F03 RID: 16131 RVA: 0x0017DC58 File Offset: 0x0017BE58
	private bool TestPlacingThroughRock(ref global::Construction.Placement placement, global::Construction.Target target)
	{
		OBB obb = new OBB(placement.position, Vector3.one, placement.rotation, this.bounds);
		Vector3 center = target.player.GetCenter(true);
		Vector3 origin = target.ray.origin;
		if (UnityEngine.Physics.Linecast(center, origin, 65536, QueryTriggerInteraction.Ignore))
		{
			return false;
		}
		RaycastHit raycastHit;
		Vector3 end = obb.Trace(target.ray, out raycastHit, float.PositiveInfinity) ? raycastHit.point : obb.ClosestPoint(origin);
		return !UnityEngine.Physics.Linecast(origin, end, 65536, QueryTriggerInteraction.Ignore);
	}

	// Token: 0x06003F04 RID: 16132 RVA: 0x0017DCE8 File Offset: 0x0017BEE8
	private static bool TestPlacingThroughWall(ref global::Construction.Placement placement, Transform transform, global::Construction common, global::Construction.Target target)
	{
		Vector3 a = placement.position;
		if (common.deployOffset != null)
		{
			a += placement.rotation * common.deployOffset.localPosition;
		}
		Vector3 vector = a - target.ray.origin;
		RaycastHit hit;
		if (!UnityEngine.Physics.Raycast(target.ray.origin, vector.normalized, out hit, vector.magnitude, 2097152))
		{
			return true;
		}
		global::StabilityEntity stabilityEntity = hit.GetEntity() as global::StabilityEntity;
		if (!common.enforceLineOfSightCheckAgainstParentEntity && stabilityEntity != null && target.entity == stabilityEntity)
		{
			return true;
		}
		if (vector.magnitude - hit.distance < 0.2f)
		{
			return true;
		}
		transform.SetPositionAndRotation(hit.point, placement.rotation);
		return false;
	}

	// Token: 0x06003F05 RID: 16133 RVA: 0x0017DDC0 File Offset: 0x0017BFC0
	private bool TestPlacingCloseToRoad(ref global::Construction.Placement placement, global::Construction.Target target, global::Construction construction)
	{
		if (construction.canPlaceOnRoads)
		{
			return true;
		}
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		global::TerrainTopologyMap topologyMap = global::TerrainMeta.TopologyMap;
		if (heightMap == null)
		{
			return true;
		}
		if (topologyMap == null)
		{
			return true;
		}
		OBB obb = new OBB(placement.position, Vector3.one, placement.rotation, this.bounds);
		float num = Mathf.Abs(heightMap.GetHeight(obb.position) - obb.position.y);
		if (num > 9f)
		{
			return true;
		}
		float radius = Mathf.Lerp(3f, 0f, num / 9f);
		Vector3 position = obb.position;
		Vector3 point = obb.GetPoint(-1f, 0f, -1f);
		Vector3 point2 = obb.GetPoint(-1f, 0f, 1f);
		Vector3 point3 = obb.GetPoint(1f, 0f, -1f);
		Vector3 point4 = obb.GetPoint(1f, 0f, 1f);
		int topology = topologyMap.GetTopology(position, radius);
		int topology2 = topologyMap.GetTopology(point, radius);
		int topology3 = topologyMap.GetTopology(point2, radius);
		int topology4 = topologyMap.GetTopology(point3, radius);
		int topology5 = topologyMap.GetTopology(point4, radius);
		return ((topology | topology2 | topology3 | topology4 | topology5) & 526336) == 0;
	}

	// Token: 0x06003F06 RID: 16134 RVA: 0x0017DF14 File Offset: 0x0017C114
	public virtual bool ShowAsNeutral(global::Construction.Target target)
	{
		return target.buildingBlocked;
	}

	// Token: 0x04002ADD RID: 10973
	public global::BaseEntity.Menu.Option info;

	// Token: 0x04002ADE RID: 10974
	public bool canBypassBuildingPermission;

	// Token: 0x04002ADF RID: 10975
	public bool showBuildingBlockedPreview = true;

	// Token: 0x04002AE0 RID: 10976
	[global::InspectorName("Can Bypass Road Checks")]
	public bool canPlaceOnRoads;

	// Token: 0x04002AE1 RID: 10977
	[FormerlySerializedAs("canRotate")]
	public bool canRotateBeforePlacement;

	// Token: 0x04002AE2 RID: 10978
	[FormerlySerializedAs("canRotate")]
	public bool canRotateAfterPlacement;

	// Token: 0x04002AE3 RID: 10979
	public bool canBeDeployedInDeepSeaWater;

	// Token: 0x04002AE4 RID: 10980
	public bool checkVolumeOnRotate;

	// Token: 0x04002AE5 RID: 10981
	public bool checkVolumeOnUpgrade;

	// Token: 0x04002AE6 RID: 10982
	public bool canPlaceAtMaxDistance;

	// Token: 0x04002AE7 RID: 10983
	public bool placeOnWater;

	// Token: 0x04002AE8 RID: 10984
	public bool overridePlacementLayer;

	// Token: 0x04002AE9 RID: 10985
	public LayerMask overridedPlacementLayer;

	// Token: 0x04002AEA RID: 10986
	public LayerMask additionalPlacementLayer;

	// Token: 0x04002AEB RID: 10987
	public Vector3 rotationAmount = new Vector3(0f, 90f, 0f);

	// Token: 0x04002AEC RID: 10988
	public Vector3 applyStartingRotation = Vector3.zero;

	// Token: 0x04002AED RID: 10989
	public Transform deployOffset;

	// Token: 0x04002AEE RID: 10990
	public bool enforceLineOfSightCheckAgainstParentEntity;

	// Token: 0x04002AEF RID: 10991
	[Tooltip("Axis Snapping for IO Entities.")]
	public bool canSnap;

	// Token: 0x04002AF0 RID: 10992
	public bool forceY;

	// Token: 0x04002AF1 RID: 10993
	public float forceYValue;

	// Token: 0x04002AF2 RID: 10994
	public float holdToPlaceDuration;

	// Token: 0x04002AF3 RID: 10995
	public bool canFloodFillSockets;

	// Token: 0x04002AF4 RID: 10996
	[Space]
	public bool alternativeLOSChecks;

	// Token: 0x04002AF5 RID: 10997
	public Vector3[] alternativeLOSPositions;

	// Token: 0x04002AF6 RID: 10998
	public bool canUseLastValidPosition = true;

	// Token: 0x04002AF7 RID: 10999
	[Range(0f, 10f)]
	public float healthMultiplier = 1f;

	// Token: 0x04002AF8 RID: 11000
	[Range(0f, 10f)]
	public float costMultiplier = 1f;

	// Token: 0x04002AF9 RID: 11001
	[Range(1f, 50f)]
	public float maxplaceDistance = 4f;

	// Token: 0x04002AFA RID: 11002
	[Range(0f, 10f)]
	public float minPlaceDistance = 1f;

	// Token: 0x04002AFB RID: 11003
	public UnityEngine.Mesh guideMesh;

	// Token: 0x04002AFC RID: 11004
	public Material[] guideMeshMaterial;

	// Token: 0x04002AFD RID: 11005
	public global::GameObjectRef placeEffect;

	// Token: 0x04002AFE RID: 11006
	[NonSerialized]
	public global::Socket_Base[] allSockets;

	// Token: 0x04002AFF RID: 11007
	[NonSerialized]
	public global::BuildingProximity[] allProximities;

	// Token: 0x04002B00 RID: 11008
	[NonSerialized]
	public global::ConstructionGrade defaultGrade;

	// Token: 0x04002B01 RID: 11009
	[NonSerialized]
	public global::SocketHandle socketHandle;

	// Token: 0x04002B02 RID: 11010
	[NonSerialized]
	public Bounds bounds;

	// Token: 0x04002B03 RID: 11011
	[NonSerialized]
	public bool isBuildingPrivilege;

	// Token: 0x04002B04 RID: 11012
	[NonSerialized]
	public bool isSleepingBag;

	// Token: 0x04002B05 RID: 11013
	[NonSerialized]
	public global::ConstructionGrade[] grades;

	// Token: 0x04002B06 RID: 11014
	[NonSerialized]
	public global::Deployable deployable;

	// Token: 0x04002B07 RID: 11015
	[NonSerialized]
	public global::ConstructionPlaceholder placeholder;

	// Token: 0x04002B08 RID: 11016
	[ReplicatedVar]
	public static bool alternativeLOSChecks_enabled = true;

	// Token: 0x04002B09 RID: 11017
	public static Translate.Phrase lastPlacementError = string.Empty;

	// Token: 0x04002B0A RID: 11018
	public static bool lastPlacementErrorIsDetailed;

	// Token: 0x04002B0B RID: 11019
	public static string lastPlacementErrorDebug;

	// Token: 0x04002B0C RID: 11020
	public static global::BuildingBlock lastBuildingBlockError;

	// Token: 0x020005B4 RID: 1460
	public class Grade
	{
		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06003F09 RID: 16137 RVA: 0x0017DFA8 File Offset: 0x0017C1A8
		public PhysicMaterial physicMaterial
		{
			get
			{
				return this.grade.physicMaterial;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06003F0A RID: 16138 RVA: 0x0017DFB8 File Offset: 0x0017C1B8
		public global::ProtectionProperties damageProtecton
		{
			get
			{
				return this.grade.damageProtecton;
			}
		}

		// Token: 0x04002B0D RID: 11021
		public global::BuildingGrade grade;

		// Token: 0x04002B0E RID: 11022
		public float maxHealth;

		// Token: 0x04002B0F RID: 11023
		public List<global::ItemAmount> costToBuild;
	}

	// Token: 0x020005B5 RID: 1461
	public struct Target
	{
		// Token: 0x06003F0C RID: 16140 RVA: 0x0017DFD0 File Offset: 0x0017C1D0
		public Quaternion GetWorldRotation(bool female)
		{
			Quaternion rhs = this.socket.rotation;
			if (this.socket.male && this.socket.female && female)
			{
				rhs = this.socket.rotation * Quaternion.Euler(180f, 0f, 180f);
			}
			return this.entity.transform.rotation * rhs;
		}

		// Token: 0x06003F0D RID: 16141 RVA: 0x0017E044 File Offset: 0x0017C244
		public Vector3 GetWorldPosition()
		{
			return this.entity.transform.localToWorldMatrix.MultiplyPoint3x4(this.socket.position);
		}

		// Token: 0x04002B10 RID: 11024
		public bool valid;

		// Token: 0x04002B11 RID: 11025
		public Ray ray;

		// Token: 0x04002B12 RID: 11026
		public global::BaseEntity entity;

		// Token: 0x04002B13 RID: 11027
		public global::Socket_Base socket;

		// Token: 0x04002B14 RID: 11028
		public bool onTerrain;

		// Token: 0x04002B15 RID: 11029
		public Vector3 position;

		// Token: 0x04002B16 RID: 11030
		public Vector3 normal;

		// Token: 0x04002B17 RID: 11031
		public Vector3 rotation;

		// Token: 0x04002B18 RID: 11032
		public global::BasePlayer player;

		// Token: 0x04002B19 RID: 11033
		public bool buildingBlocked;

		// Token: 0x04002B1A RID: 11034
		public bool isHoldingShift;
	}

	// Token: 0x020005B6 RID: 1462
	public struct Placement
	{
		// Token: 0x06003F0E RID: 16142 RVA: 0x0017E074 File Offset: 0x0017C274
		public Placement(global::Construction.Target target)
		{
			this.isHoldingShift = target.isHoldingShift;
			this.position = Vector3.zero;
			this.rotation = Quaternion.identity;
			this.isPopulated = true;
			this.transform = null;
			if (target.entity != null)
			{
				this.transform = target.entity.transform;
			}
		}

		// Token: 0x04002B1B RID: 11035
		public Vector3 position;

		// Token: 0x04002B1C RID: 11036
		public Quaternion rotation;

		// Token: 0x04002B1D RID: 11037
		public bool isPopulated;

		// Token: 0x04002B1E RID: 11038
		public readonly bool isHoldingShift;

		// Token: 0x04002B1F RID: 11039
		public Transform transform;
	}
}
