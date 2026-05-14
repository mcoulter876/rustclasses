using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Rust;
using UnityEngine;

// Token: 0x02000AB6 RID: 2742
public class GameModeSoftcore : global::GameModeVanilla
{
	// Token: 0x0600552A RID: 21802 RVA: 0x001E5344 File Offset: 0x001E3544
	protected override void OnCreated()
	{
		base.OnCreated();
		SingletonComponent<global::ServerMgr>.Instance.CreateImportantEntity<global::ReclaimManager>(this.reclaimManagerPrefab.resourcePath, default(Vector3));
	}

	// Token: 0x0600552B RID: 21803 RVA: 0x001E5378 File Offset: 0x001E3578
	public void ReturnItemsTo(List<global::Item> source, global::ItemContainer itemContainer)
	{
		foreach (global::Item item in source)
		{
			item.MoveToContainer(itemContainer, -1, true, false, null, true);
		}
	}

	// Token: 0x0600552C RID: 21804 RVA: 0x001E53CC File Offset: 0x001E35CC
	public override void OnPlayerDeath(global::BasePlayer instigator, global::BasePlayer victim, global::HitInfo deathInfo = null)
	{
		if (victim != null)
		{
			if (victim.IsInTutorial)
			{
				return;
			}
			if (victim.net != null && victim.net.group != null && victim.net.group.restricted)
			{
				return;
			}
			if (deathInfo != null && deathInfo.damageTypes.GetMajorityDamageType() == Rust.DamageType.Suicide && !victim.IsWounded() && !global::GameModeSoftcore.reclaim_suicide)
			{
				return;
			}
		}
		if (victim != null && !victim.IsNpc && !victim.IsInTutorial)
		{
			if (!global::GameModeSoftcore.reclaim_building_auth)
			{
				global::BuildingPrivlidge buildingPrivilege = victim.GetBuildingPrivilege();
				if (buildingPrivilege != null && buildingPrivilege.IsAuthed(victim))
				{
					return;
				}
			}
			this.SetInventoryLocked(victim, false);
			if (global::ReclaimManager.instance == null)
			{
				Debug.LogWarning("No reclaim manage for softcore");
				return;
			}
			List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
			List<global::Item> list2 = Facepunch.Pool.Get<List<global::Item>>();
			List<global::Item> list3 = Facepunch.Pool.Get<List<global::Item>>();
			List<global::Item> list4 = Facepunch.Pool.Get<List<global::Item>>();
			List<global::Item> list5 = Facepunch.Pool.Get<List<global::Item>>();
			List<global::Item> list6 = Facepunch.Pool.Get<List<global::Item>>();
			List<global::Item> list7 = Facepunch.Pool.Get<List<global::Item>>();
			List<global::Item> list8 = Facepunch.Pool.Get<List<global::Item>>();
			victim.inventory.containerBelt.RemoveItemsFromContainer(list5, global::GameModeSoftcore.StartingItems);
			victim.inventory.containerMain.RemoveItemsFromContainer(list7, global::GameModeSoftcore.StartingItems);
			victim.inventory.containerWear.RemoveItemsFromContainer(list6, global::GameModeSoftcore.StartingItems);
			victim.inventory.containerBelt.RemoveFractionOfContainer(list, 1f - global::GameModeSoftcore.reclaim_fraction_belt);
			victim.inventory.containerMain.RemoveFractionOfContainer(list3, 1f - global::GameModeSoftcore.reclaim_fraction_main);
			global::Item backpackWithInventory = victim.inventory.GetBackpackWithInventory();
			if (backpackWithInventory != null)
			{
				backpackWithInventory.contents.RemoveItemsFromContainer(list8, global::GameModeSoftcore.StartingItems);
				backpackWithInventory.contents.RemoveFractionOfContainer(list4, 1f - global::GameModeSoftcore.reclaim_fraction_main);
				if (list4.Count > 0)
				{
					backpackWithInventory.contents.MergeAllStacks();
				}
				this.ReturnItemsTo(list8, backpackWithInventory.contents);
			}
			victim.inventory.containerWear.RemoveFractionOfContainer(list2, 1f - global::GameModeSoftcore.reclaim_fraction_wear);
			if (list.Count > 0 || list2.Count > 0 || list3.Count > 0)
			{
				global::ReclaimManager.instance.AddPlayerReclaim(victim.userID, list, list2, list3, list4);
			}
			this.ReturnItemsTo(list5, victim.inventory.containerBelt);
			this.ReturnItemsTo(list7, victim.inventory.containerMain);
			this.ReturnItemsTo(list6, victim.inventory.containerWear);
			if (backpackWithInventory != null && list2.Contains(backpackWithInventory))
			{
				victim.inventory.containerMain.MergeAllStacks();
				backpackWithInventory.contents.MoveAllItems(victim.inventory.containerMain);
				backpackWithInventory.contents.MoveAllItems(victim.inventory.containerBelt);
				if (backpackWithInventory.contents.itemList.Count > 0)
				{
					backpackWithInventory.contents.Drop(global::ReclaimManager.ReclaimCorpsePrefab, victim.GetDropPosition(), victim.transform.rotation, 0f);
				}
			}
			Facepunch.Pool.Free<global::Item>(ref list, false);
			Facepunch.Pool.Free<global::Item>(ref list2, false);
			Facepunch.Pool.Free<global::Item>(ref list3, false);
			Facepunch.Pool.Free<global::Item>(ref list4, false);
			Facepunch.Pool.Free<global::Item>(ref list5, false);
			Facepunch.Pool.Free<global::Item>(ref list6, false);
			Facepunch.Pool.Free<global::Item>(ref list7, false);
			Facepunch.Pool.Free<global::Item>(ref list8, false);
		}
		base.OnPlayerDeath(instigator, victim, deathInfo);
	}

	// Token: 0x0600552D RID: 21805 RVA: 0x001E570C File Offset: 0x001E390C
	public override void OnPlayerRespawn(global::BasePlayer player)
	{
		base.OnPlayerRespawn(player);
		if (global::ReclaimManager.instance == null)
		{
			return;
		}
		global::ReclaimManager.PlayerReclaimEntry reclaim = global::ReclaimManager.instance.GetReclaim(player.userID);
		if (reclaim == null)
		{
			return;
		}
		reclaim.GiveToPlayer(player);
	}

	// Token: 0x0600552E RID: 21806 RVA: 0x001E5744 File Offset: 0x001E3944
	public override PooledList<global::SleepingBag> FindSleepingBagsForPlayer(ulong playerID, bool ignoreTimers)
	{
		return global::SleepingBag.FindForPlayer(playerID, ignoreTimers);
	}

	// Token: 0x0600552F RID: 21807 RVA: 0x001E5750 File Offset: 0x001E3950
	public override float CorpseRemovalTime(global::BaseCorpse corpse)
	{
		foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
		{
			if (monumentInfo != null && monumentInfo.IsSafeZone && monumentInfo.Bounds.Contains(corpse.transform.position))
			{
				return 30f;
			}
		}
		return ConVar.Server.corpsedespawn;
	}

	// Token: 0x06005530 RID: 21808 RVA: 0x001E57D8 File Offset: 0x001E39D8
	public void SetInventoryLocked(global::BasePlayer player, bool wantsLocked)
	{
		player.inventory.containerMain.SetLocked(wantsLocked, false);
		player.inventory.containerBelt.SetLocked(wantsLocked, false);
		player.inventory.containerWear.SetLocked(wantsLocked, false);
	}

	// Token: 0x06005531 RID: 21809 RVA: 0x001E5810 File Offset: 0x001E3A10
	public override void OnPlayerWounded(global::BasePlayer instigator, global::BasePlayer victim, global::HitInfo info)
	{
		base.OnPlayerWounded(instigator, victim, info);
		this.SetInventoryLocked(victim, true);
	}

	// Token: 0x06005532 RID: 21810 RVA: 0x001E5824 File Offset: 0x001E3A24
	public override void OnPlayerRevived(global::BasePlayer instigator, global::BasePlayer victim)
	{
		if (!victim.IsRestrained)
		{
			this.SetInventoryLocked(victim, false);
		}
		base.OnPlayerRevived(instigator, victim);
	}

	// Token: 0x06005533 RID: 21811 RVA: 0x001E5840 File Offset: 0x001E3A40
	public override global::PlayerInventory.CanMoveFromResponse CanMoveItemsFrom(global::PlayerInventory inv, global::BaseEntity source, global::Item item)
	{
		if (item.parent != null && item.parent.HasFlag(global::ItemContainer.Flag.IsPlayer))
		{
			return new global::PlayerInventory.CanMoveFromResponse(!item.parent.IsLocked(), global::PlayerInventoryErrors.InventoryLockedError);
		}
		return base.CanMoveItemsFrom(inv, source, item);
	}

	// Token: 0x040042F7 RID: 17143
	public global::GameObjectRef reclaimManagerPrefab;

	// Token: 0x040042F8 RID: 17144
	[ServerVar]
	public static float reclaim_fraction_belt = 0.5f;

	// Token: 0x040042F9 RID: 17145
	[ServerVar]
	public static float reclaim_fraction_wear = 1f;

	// Token: 0x040042FA RID: 17146
	[ServerVar]
	public static float reclaim_fraction_main = 0.5f;

	// Token: 0x040042FB RID: 17147
	[ServerVar]
	public static bool reclaim_suicide = false;

	// Token: 0x040042FC RID: 17148
	[ServerVar]
	public static bool reclaim_building_auth = false;

	// Token: 0x040042FD RID: 17149
	private static string[] StartingItems = new string[]
	{
		"rock",
		"torch",
		"cakefiveyear",
		"partyhat",
		"snowball"
	};
}
