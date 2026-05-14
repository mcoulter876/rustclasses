using System;
using Rust.Ai.Gen2;
using UnityEngine;

// Token: 0x020005B7 RID: 1463
public static class ConstructionErrors
{
	// Token: 0x06003F0F RID: 16143 RVA: 0x0017E0D0 File Offset: 0x0017C2D0
	public static string GetTranslatedNameFromEntity(global::BaseEntity entity, global::BasePlayer fromPlayer = null)
	{
		if (entity is global::ModularCar || entity is global::BaseVehicleModule)
		{
			return global::ConstructionErrors.ModularCarName.translated;
		}
		if (entity is global::BaseVehicleSeat && entity.parentEntity.Get(false) is global::RidableHorse)
		{
			return global::ConstructionErrors.HorseName.translated;
		}
		Rust.Ai.Gen2.BaseNPC2 baseNPC = entity as Rust.Ai.Gen2.BaseNPC2;
		if (baseNPC != null)
		{
			return baseNPC.displayName;
		}
		if (entity is global::RidableHorse || entity is global::HorseSaddle)
		{
			return global::ConstructionErrors.HorseName.translated;
		}
		global::HumanNPC humanNPC = entity as global::HumanNPC;
		if (humanNPC != null)
		{
			return humanNPC.displayName;
		}
		global::BasePlayer basePlayer = entity as global::BasePlayer;
		if (basePlayer != null)
		{
			string arg = basePlayer.displayName;
			if (fromPlayer != null)
			{
				arg = global::NameHelper.GetPlayerNameStreamSafe(fromPlayer, basePlayer);
			}
			return string.Format(global::ConstructionErrors.PlayerName.translated, arg);
		}
		global::BuildingBlock buildingBlock = entity as global::BuildingBlock;
		if (buildingBlock != null)
		{
			return global::PrefabAttribute.server.Find<global::Construction>(buildingBlock.prefabID).info.name.translated;
		}
		if (entity is global::DebrisEntity)
		{
			return global::ConstructionErrors.DebrisName.translated;
		}
		if (entity is global::TreeEntity)
		{
			return global::ConstructionErrors.TreeName.translated;
		}
		if (entity is global::OreResourceEntity)
		{
			return global::ConstructionErrors.OreName.translated;
		}
		if (entity is global::DroppedItem)
		{
			return global::ConstructionErrors.DroppedItemName.translated;
		}
		global::ItemDefinition itemDefinition;
		global::SprayCan.GetItemDefinitionForEntity(entity, out itemDefinition, true);
		if (itemDefinition != null)
		{
			return itemDefinition.displayName.translated;
		}
		return string.Empty;
	}

	// Token: 0x06003F10 RID: 16144 RVA: 0x0017E230 File Offset: 0x0017C430
	public static string GetBlockedByErrorFromEntity(global::BaseEntity entity, global::BasePlayer fromPlayer = null)
	{
		string translatedNameFromEntity = global::ConstructionErrors.GetTranslatedNameFromEntity(entity, fromPlayer);
		if (!string.IsNullOrEmpty(translatedNameFromEntity))
		{
			return string.Format(global::ConstructionErrors.BlockedBy.translated, translatedNameFromEntity);
		}
		return null;
	}

	// Token: 0x06003F11 RID: 16145 RVA: 0x0017E260 File Offset: 0x0017C460
	public static string GetBlockedByErrorFromCollider(Collider col, global::BasePlayer fromPlayer = null)
	{
		global::PreventBuildingMonumentTag preventBuildingMonumentTag = global::ConstructionErrors.GetPreventBuildingMonumentTag(col);
		if (preventBuildingMonumentTag != null)
		{
			return string.Format(global::ConstructionErrors.TooCloseToMonument.translated, preventBuildingMonumentTag.GetAttachedMonument().displayPhrase.translated);
		}
		global::BaseEntity baseEntity = col.ToBaseEntity(false);
		if (baseEntity != null)
		{
			return global::ConstructionErrors.GetBlockedByErrorFromEntity(baseEntity, fromPlayer);
		}
		if (col is TerrainCollider)
		{
			return global::ConstructionErrors.BlockedByTerrain.translated;
		}
		return null;
	}

	// Token: 0x06003F12 RID: 16146 RVA: 0x0017E2CC File Offset: 0x0017C4CC
	public static global::PreventBuildingMonumentTag GetPreventBuildingMonumentTag(Collider col)
	{
		global::PreventBuildingMonumentTag preventBuildingMonumentTag;
		if (col != null && col.TryGetComponent<global::PreventBuildingMonumentTag>(out preventBuildingMonumentTag) && preventBuildingMonumentTag.GetAttachedMonument() != null && !preventBuildingMonumentTag.gameObject.HasCustomTag(global::GameObjectTag.BlockPlacement))
		{
			return preventBuildingMonumentTag;
		}
		return null;
	}

	// Token: 0x06003F13 RID: 16147 RVA: 0x0017E30C File Offset: 0x0017C50C
	public static void Log(global::BasePlayer player, string message)
	{
		if (player == null || string.IsNullOrEmpty(message))
		{
			return;
		}
		if (player.isServer && player.net.connection.info.GetBool("client.errortoasts_debug", false))
		{
			player.ChatMessage(message);
			return;
		}
	}

	// Token: 0x04002B20 RID: 11040
	public static readonly Translate.Phrase NoPermission = new Translate.Phrase("error_buildpermission", "You don't have permission to build here");

	// Token: 0x04002B21 RID: 11041
	public static readonly Translate.Phrase StackPrivilege = new Translate.Phrase("error_stackprivilege", "Cannot stack building privileges");

	// Token: 0x04002B22 RID: 11042
	public static readonly Translate.Phrase CantBuildWhileMoving = new Translate.Phrase("error_whilemoving", "You can't build this while moving");

	// Token: 0x04002B23 RID: 11043
	public static readonly Translate.Phrase ThroughRock = new Translate.Phrase("error_throughrock", "Placing through rock");

	// Token: 0x04002B24 RID: 11044
	public static readonly Translate.Phrase ThroughWalls = new Translate.Phrase("error_throughwalls", "Placing through walls");

	// Token: 0x04002B25 RID: 11045
	public static readonly Translate.Phrase InsideObjects = new Translate.Phrase("error_insideobjects", "Can't deploy inside objects");

	// Token: 0x04002B26 RID: 11046
	public static readonly Translate.Phrase TooCloseToRoad = new Translate.Phrase("error_tooclosetoroad", "Placing too close to road");

	// Token: 0x04002B27 RID: 11047
	public static readonly Translate.Phrase TooFarAway = new Translate.Phrase("error_toofar", "Too far away");

	// Token: 0x04002B28 RID: 11048
	public static readonly Translate.Phrase BlockedBy = new Translate.Phrase("error_blockedby", "Blocked by {0}");

	// Token: 0x04002B29 RID: 11049
	public static readonly Translate.Phrase BlockedByPlayer = new Translate.Phrase("error_blockedbyplayer", "Blocked by Player {0}");

	// Token: 0x04002B2A RID: 11050
	public static readonly Translate.Phrase BlockedByVehicle = new Translate.Phrase("error_blockedbyvehicle", "Blocked by Vehicle");

	// Token: 0x04002B2B RID: 11051
	public static readonly Translate.Phrase TooCloseTo = new Translate.Phrase("error_toocloseto", "Too close to {0}");

	// Token: 0x04002B2C RID: 11052
	public static readonly Translate.Phrase TooCloseToMonument = new Translate.Phrase("error_tooclosetomonument", "Cannot build this close to {0}");

	// Token: 0x04002B2D RID: 11053
	public static readonly Translate.Phrase BlockedByTree = new Translate.Phrase("error_blockedbytree", "Blocked by tree");

	// Token: 0x04002B2E RID: 11054
	public static readonly Translate.Phrase BlockedByTerrain = new Translate.Phrase("error_blockedbyterrain", "Blocked by terrain");

	// Token: 0x04002B2F RID: 11055
	public static readonly Translate.Phrase SkinNotOwned = new Translate.Phrase("error_skinnotowned", "Skin not owned");

	// Token: 0x04002B30 RID: 11056
	public static readonly Translate.Phrase CannotBuildInThisArea = new Translate.Phrase("error_cannotbuildarea", "Cannot build in this area");

	// Token: 0x04002B31 RID: 11057
	public static readonly Translate.Phrase CannotBuildInTheDeepSea = new Translate.Phrase("error_cannotbuilddeepsea", "Cannot build in the deep sea");

	// Token: 0x04002B32 RID: 11058
	public static readonly Translate.Phrase CannotBuildOnBoat = new Translate.Phrase("error_cannotbuildboat", "Cannot be deployed on boats");

	// Token: 0x04002B33 RID: 11059
	public static readonly Translate.Phrase BoatBuildingEntityLimit = new Translate.Phrase("error_boatbuilding_entity_limit", "Cannot deploy any more of this item.");

	// Token: 0x04002B34 RID: 11060
	public static readonly Translate.Phrase NotEnoughSpace = new Translate.Phrase("error_notenoughspace", "Not enough space");

	// Token: 0x04002B35 RID: 11061
	public static readonly Translate.Phrase NotStableEnough = new Translate.Phrase("error_notstableenough", "Not stable enough");

	// Token: 0x04002B36 RID: 11062
	public static readonly Translate.Phrase MustPlaceOnConstruction = new Translate.Phrase("error_wantsconstruction", "Must be placed on a construction");

	// Token: 0x04002B37 RID: 11063
	public static readonly Translate.Phrase MustPlaceOnBoat = new Translate.Phrase("error_wantsboat", "Must be placed on a player boat in edit mode");

	// Token: 0x04002B38 RID: 11064
	public static readonly Translate.Phrase CannotPlaceOnBoat = new Translate.Phrase("error_no_boat", "Cannot be placed on boats");

	// Token: 0x04002B39 RID: 11065
	public static readonly Translate.Phrase RequiresHull = new Translate.Phrase("error_requiresHull", "Must be placed on the boat hull");

	// Token: 0x04002B3A RID: 11066
	public static readonly Translate.Phrase CantPlaceOnNetting = new Translate.Phrase("error_placement_no_netting", "Can't be placed on boat building netting");

	// Token: 0x04002B3B RID: 11067
	public static readonly Translate.Phrase MustPlaceOnNetting = new Translate.Phrase("error_placement_needs_netting", "Must be placed on boat building netting");

	// Token: 0x04002B3C RID: 11068
	public static readonly Translate.Phrase CantPlaceOnConstruction = new Translate.Phrase("error_doesnotwantconstruction", "Cannot be placed on constructions");

	// Token: 0x04002B3D RID: 11069
	public static readonly Translate.Phrase CantPlaceOnMonument = new Translate.Phrase("error_cantplaceonmonument", "Cannot be placed on monument");

	// Token: 0x04002B3E RID: 11070
	public static readonly Translate.Phrase NotInTerrain = new Translate.Phrase("error_notinterrain", "Not in terrain");

	// Token: 0x04002B3F RID: 11071
	public static readonly Translate.Phrase MustPlaceOnRoad = new Translate.Phrase("error_placement_needs_road", "Must be placed on road");

	// Token: 0x04002B40 RID: 11072
	public static readonly Translate.Phrase CantPlaceOnRoad = new Translate.Phrase("error_placement_no_road", "Cannot be placed on road");

	// Token: 0x04002B41 RID: 11073
	public static readonly Translate.Phrase InvalidAreaVehicleLarge = new Translate.Phrase("error_invalidarea_vehiclelarge", "Cannot deploy near a large vehicle");

	// Token: 0x04002B42 RID: 11074
	public static readonly Translate.Phrase InvalidAngle = new Translate.Phrase("error_invalidangle", "Invalid angle");

	// Token: 0x04002B43 RID: 11075
	public static readonly Translate.Phrase InvalidEntity = new Translate.Phrase("error_invalidentitycheck", "Invalid entity");

	// Token: 0x04002B44 RID: 11076
	public static readonly Translate.Phrase InvalidEntityType = new Translate.Phrase("error_invalidentitytype", "Invalid entity type");

	// Token: 0x04002B45 RID: 11077
	public static readonly Translate.Phrase WantsWater = new Translate.Phrase("error_inwater_wants", "Must be placed in water");

	// Token: 0x04002B46 RID: 11078
	public static readonly Translate.Phrase WantsWaterBody = new Translate.Phrase("error_inwater_wants_body", "Must be placed in a body of water");

	// Token: 0x04002B47 RID: 11079
	public static readonly Translate.Phrase InWater = new Translate.Phrase("error_inwater", "Can't be placed in water");

	// Token: 0x04002B48 RID: 11080
	public static readonly Translate.Phrase TooDeep = new Translate.Phrase("error_toodeep", "Water is too deep");

	// Token: 0x04002B49 RID: 11081
	public static readonly Translate.Phrase TooShallow = new Translate.Phrase("error_shallow", "Water is too shallow");

	// Token: 0x04002B4A RID: 11082
	public static readonly Translate.Phrase CouldntFindConstruction = new Translate.Phrase("error_counlndfindconstruction", "Couldn't find construction");

	// Token: 0x04002B4B RID: 11083
	public static readonly Translate.Phrase CouldntFindEntity = new Translate.Phrase("error_counlndfindentity", "Couldn't find entity");

	// Token: 0x04002B4C RID: 11084
	public static readonly Translate.Phrase CouldntFindSocket = new Translate.Phrase("error_counlndfindsocket", "Couldn't find socket");

	// Token: 0x04002B4D RID: 11085
	public static readonly Translate.Phrase Antihack = new Translate.Phrase("error_antihack", "Anti hack!");

	// Token: 0x04002B4E RID: 11086
	public static readonly Translate.Phrase AntihackWithReason = new Translate.Phrase("error_antihack_reason", "Anti hack! ({0})");

	// Token: 0x04002B4F RID: 11087
	public static readonly Translate.Phrase CantDeployOnDoor = new Translate.Phrase("error_cantdeployondoor", "Can't deploy on door");

	// Token: 0x04002B50 RID: 11088
	public static readonly Translate.Phrase DeployableMismatch = new Translate.Phrase("error_deployablemismatch", "Deployable mismatch!");

	// Token: 0x04002B51 RID: 11089
	public static readonly Translate.Phrase LineOfSightBlocked = new Translate.Phrase("error_lineofsightblocked", "Line of sight blocked");

	// Token: 0x04002B52 RID: 11090
	public static readonly Translate.Phrase ParentTooFar = new Translate.Phrase("error_parenttoofar", "Parent too far away");

	// Token: 0x04002B53 RID: 11091
	public static readonly Translate.Phrase SocketOccupied = new Translate.Phrase("error_sockectoccupied", "Target socket is occupied");

	// Token: 0x04002B54 RID: 11092
	public static readonly Translate.Phrase SocketNotFemale = new Translate.Phrase("error_socketnotfemale", "Target socket is not female");

	// Token: 0x04002B55 RID: 11093
	public static readonly Translate.Phrase WantsInside = new Translate.Phrase("error_wantsinside", "Must be placed inside your base");

	// Token: 0x04002B56 RID: 11094
	public static readonly Translate.Phrase WantsOutside = new Translate.Phrase("error_wantsoutside", "Can't be placed inside a base");

	// Token: 0x04002B57 RID: 11095
	public static readonly Translate.Phrase PlayerName = new Translate.Phrase("error_name_player", "Player {0}");

	// Token: 0x04002B58 RID: 11096
	public static readonly Translate.Phrase HorseName = new Translate.Phrase("error_name_horse", "Horse");

	// Token: 0x04002B59 RID: 11097
	public static readonly Translate.Phrase ModularCarName = new Translate.Phrase("error_name_modularcar", "Modular Car");

	// Token: 0x04002B5A RID: 11098
	public static readonly Translate.Phrase TreeName = new Translate.Phrase("error_name_tree", "Tree");

	// Token: 0x04002B5B RID: 11099
	public static readonly Translate.Phrase DebrisName = new Translate.Phrase("error_name_debris", "Debris");

	// Token: 0x04002B5C RID: 11100
	public static readonly Translate.Phrase OreName = new Translate.Phrase("error_name_ore", "Ore");

	// Token: 0x04002B5D RID: 11101
	public static readonly Translate.Phrase DroppedItemName = new Translate.Phrase("error_dropped_item", "Dropped item");

	// Token: 0x04002B5E RID: 11102
	public static readonly Translate.Phrase CannotAttachToUnauthorized = new Translate.Phrase("error_cannotattachtounauth", "Cannot attach to unauthorized building");

	// Token: 0x04002B5F RID: 11103
	public static readonly Translate.Phrase CannotConnectTwoBuildings = new Translate.Phrase("error_connecttwobuildings", "Cannot connect two buildings with cupboards");

	// Token: 0x04002B60 RID: 11104
	public static readonly Translate.Phrase CantUpgradeRecentlyDamaged = new Translate.Phrase("error_upgraderecentlydamaged", "Recently damaged, upgradable in {0} seconds");

	// Token: 0x04002B61 RID: 11105
	public static readonly Translate.Phrase CantRotateAnymore = new Translate.Phrase("grade_rotationblocked", "Can't rotate this block anymore");

	// Token: 0x04002B62 RID: 11106
	public static readonly Translate.Phrase CantDemolishAnymore = new Translate.Phrase("grade_demolishblocked", "Can't demolish this block anymore");
}
