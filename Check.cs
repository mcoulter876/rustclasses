using System;
using UnityEngine;

namespace Rust.Safety
{
	// Token: 0x020017FC RID: 6140
	public static class Check
	{
		// Token: 0x06008EA3 RID: 36515 RVA: 0x0032AF78 File Offset: 0x00329178
		public static bool EntityValid(global::BaseEntity entity)
		{
			return entity && entity.IsValid();
		}

		// Token: 0x06008EA4 RID: 36516 RVA: 0x0032AF8C File Offset: 0x0032918C
		public static bool EntityIsServer(global::BaseEntity entity)
		{
			return Check.EntityValid(entity) && entity.isServer;
		}

		// Token: 0x06008EA5 RID: 36517 RVA: 0x0032AFA0 File Offset: 0x003291A0
		public static bool EntityIsClient(global::BaseEntity entity)
		{
			return Check.EntityValid(entity) && entity.isClient;
		}

		// Token: 0x06008EA6 RID: 36518 RVA: 0x0032AFB4 File Offset: 0x003291B4
		public static bool EntitySamePrefabs(global::BaseEntity entity1, global::BaseEntity entity2)
		{
			return entity1.prefabID == entity2.prefabID;
		}

		// Token: 0x06008EA7 RID: 36519 RVA: 0x0032AFC4 File Offset: 0x003291C4
		public static bool FlagChanged(Enum flag, global::BaseEntity.Flags old, global::BaseEntity.Flags next)
		{
			return next.HasFlag(flag) && !old.HasFlag(flag);
		}

		// Token: 0x06008EA8 RID: 36520 RVA: 0x0032AFE8 File Offset: 0x003291E8
		public static bool RefValid<T>(global::ResourceRef<T> gRef) where T : UnityEngine.Object
		{
			return gRef != null && gRef.isValid;
		}

		// Token: 0x06008EA9 RID: 36521 RVA: 0x0032AFF8 File Offset: 0x003291F8
		public static bool InBuildingPrivilegeArea(global::BasePlayer ply, bool useCache = true, float cacheDuration = 1f)
		{
			return ply.GetBuildingPrivilege(useCache, cacheDuration) != null || ply.HasPrivilegeFromOther(useCache);
		}

		// Token: 0x06008EAA RID: 36522 RVA: 0x0032B014 File Offset: 0x00329214
		public static bool HasTCBuildingPrivilege(global::BasePlayer ply, bool useCache = true, float cacheDuration = 1f)
		{
			return ply.IsBuildingAuthed(useCache, cacheDuration);
		}

		// Token: 0x06008EAB RID: 36523 RVA: 0x0032B020 File Offset: 0x00329220
		public static bool HasOtherBuildingPrivilege(global::BasePlayer ply, bool useCache = true)
		{
			return ply.HasPrivilegeFromOther(useCache);
		}

		// Token: 0x06008EAC RID: 36524 RVA: 0x0032B02C File Offset: 0x0032922C
		public static bool HasBuildingPrivilege(global::BasePlayer ply, bool useCache = true, float cacheDuration = 1f)
		{
			return ply.IsBuildingAuthed(useCache, cacheDuration) || ply.HasPrivilegeFromOther(useCache);
		}

		// Token: 0x06008EAD RID: 36525 RVA: 0x0032B044 File Offset: 0x00329244
		public static bool IsAuthorisedToBuild(global::BasePlayer ply, bool useCache = true, float cacheDuration = 1f)
		{
			return Check.InBuildingPrivilegeArea(ply, useCache, 1f) && ply.CanBuild(useCache, cacheDuration);
		}

		// Token: 0x06008EAE RID: 36526 RVA: 0x0032B060 File Offset: 0x00329260
		public static bool IsValidAttackTarget(global::BasePlayer ply)
		{
			return !(ply == null) && ply.IsAlive() && !ply.InSafeZone() && !ply.IsInTutorial && !ply.IsSleeping() && !ply.isInvisible && !ply.IsNpc && !ply.IsBot && !(ply is global::HumanNPC);
		}

		// Token: 0x06008EAF RID: 36527 RVA: 0x0032B0C8 File Offset: 0x003292C8
		public static bool SimplyOnTerrainAt(Vector3 point)
		{
			float height = global::TerrainMeta.HeightMap.GetHeight(point);
			float oceanLevel = global::WaterSystem.OceanLevel;
			return height > oceanLevel;
		}

		// Token: 0x06008EB0 RID: 36528 RVA: 0x0032B0EC File Offset: 0x003292EC
		public static bool IsValidWeapon(global::Item item, bool checkCanUseTurret)
		{
			global::ItemDefinition info = item.info;
			if (item.isBroken)
			{
				return false;
			}
			global::ItemModEntity component = info.GetComponent<global::ItemModEntity>();
			if (component == null)
			{
				return false;
			}
			global::HeldEntity component2 = component.entityPrefab.Get().GetComponent<global::HeldEntity>();
			return !(component2 == null) && (!checkCanUseTurret || component2.IsUsableByTurret);
		}
	}
}
