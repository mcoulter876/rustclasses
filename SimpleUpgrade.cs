using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using UnityEngine;

// Token: 0x020007EF RID: 2031
internal static class SimpleUpgrade
{
	// Token: 0x060047D0 RID: 18384 RVA: 0x001A7D44 File Offset: 0x001A5F44
	public static bool CanUpgrade(global::BaseEntity entity, global::ItemDefinition upgradeItem, global::BasePlayer player)
	{
		return !(player == null) && !(entity == null) && !(upgradeItem == null) && player.CanInteract() && !player.IsBuildingBlocked(entity.transform.position, entity.transform.rotation, entity.bounds) && !(upgradeItem.GetComponent<global::ItemModDeployable>() == null) && !SimpleUpgrade.IsUpgradeBlocked(entity, upgradeItem, player) && SimpleUpgrade.CanAffordUpgrade(entity, upgradeItem, player);
	}

	// Token: 0x060047D1 RID: 18385 RVA: 0x001A7DCC File Offset: 0x001A5FCC
	public static bool CanAffordUpgrade(global::BaseEntity entity, global::ItemDefinition upgradeItem, global::BasePlayer player)
	{
		if (player == null)
		{
			return false;
		}
		global::ISimpleUpgradable simpleUpgradable = entity as global::ISimpleUpgradable;
		if (entity == null)
		{
			return false;
		}
		if (player.IsInCreativeMode && ConVar.Creative.freeBuild)
		{
			return true;
		}
		if (simpleUpgradable.CostIsItem())
		{
			return player.inventory.GetAmount(upgradeItem) > 0;
		}
		if (upgradeItem.Blueprint == null)
		{
			return false;
		}
		if (!global::ItemModStudyBlueprint.IsBlueprintUnlocked(upgradeItem, player))
		{
			return false;
		}
		foreach (global::ItemAmount itemAmount in upgradeItem.Blueprint.GetIngredients())
		{
			if ((float)player.inventory.GetAmount(itemAmount.itemid, false) < itemAmount.amount)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060047D2 RID: 18386 RVA: 0x001A7EA0 File Offset: 0x001A60A0
	public static void PayForUpgrade(global::BaseEntity entity, global::ItemDefinition upgradeItem, global::BasePlayer player)
	{
		if (player == null)
		{
			return;
		}
		if (player.IsInCreativeMode && ConVar.Creative.freeBuild)
		{
			return;
		}
		global::ISimpleUpgradable simpleUpgradable = entity as global::ISimpleUpgradable;
		if (simpleUpgradable == null)
		{
			return;
		}
		List<global::Item> list = new List<global::Item>();
		if (simpleUpgradable.CostIsItem())
		{
			player.inventory.Take(list, upgradeItem.itemid, 1);
			player.Command("note.inv " + upgradeItem.itemid.ToString() + " " + -1.ToString(), Array.Empty<object>());
		}
		else
		{
			foreach (global::ItemAmount itemAmount in upgradeItem.Blueprint.GetIngredients())
			{
				player.inventory.Take(list, itemAmount.itemid, (int)itemAmount.amount);
				player.Command("note.inv " + itemAmount.itemid.ToString() + " " + (itemAmount.amount * -1f).ToString(), Array.Empty<object>());
			}
		}
		foreach (global::Item item in list)
		{
			item.Remove(0f);
		}
	}

	// Token: 0x060047D3 RID: 18387 RVA: 0x001A8008 File Offset: 0x001A6208
	public static void DoUpgrade(global::BaseEntity entity, global::BasePlayer player, global::ItemDefinition upgradeItem)
	{
		global::ISimpleUpgradable simpleUpgradable = entity as global::ISimpleUpgradable;
		if (simpleUpgradable == null)
		{
			return;
		}
		if (!simpleUpgradable.CanUpgrade(player, upgradeItem))
		{
			return;
		}
		SimpleUpgrade.PayForUpgrade(entity, upgradeItem, player);
		global::EntityRef[] slots = entity.GetSlots();
		global::BaseEntity parentEntity = entity.GetParentEntity();
		global::DecayEntity decayEntity = entity as global::DecayEntity;
		bool flag = decayEntity != null && decayEntity.HasFlag(global::BaseEntity.Flags.Reserved2);
		global::ItemModDeployable component = upgradeItem.GetComponent<global::ItemModDeployable>();
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(component.entityPrefab.resourcePath, entity.transform.position, entity.transform.rotation, true);
		baseEntity.SetParent(parentEntity, false, false);
		baseEntity.OwnerID = player.userID;
		global::Deployable component2 = component.entityPrefab.Get().GetComponent<global::Deployable>();
		if (component2 != null && component2.placeEffect.isValid)
		{
			global::Effect.server.Run(component2.placeEffect.resourcePath, entity.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		global::DecayEntity decayEntity2 = baseEntity as global::DecayEntity;
		if (decayEntity2 != null)
		{
			decayEntity2.timePlaced = entity.GetNetworkTime();
		}
		List<global::SprayCan.ChildPreserveInfo> list = Facepunch.Pool.Get<List<global::SprayCan.ChildPreserveInfo>>();
		foreach (global::BaseEntity baseEntity2 in entity.children)
		{
			list.Add(new global::SprayCan.ChildPreserveInfo
			{
				TargetEntity = baseEntity2,
				TargetBone = baseEntity2.parentBone,
				LocalPosition = baseEntity2.transform.localPosition,
				LocalRotation = baseEntity2.transform.localRotation
			});
		}
		foreach (global::SprayCan.ChildPreserveInfo childPreserveInfo in list)
		{
			childPreserveInfo.TargetEntity.SetParent(null, true, false);
		}
		entity.Kill(global::BaseNetworkable.DestroyMode.None);
		global::DecayEntity decayEntity3 = baseEntity as global::DecayEntity;
		if (decayEntity3 != null)
		{
			decayEntity3.AttachToBuilding(null);
		}
		baseEntity.Spawn();
		foreach (global::SprayCan.ChildPreserveInfo childPreserveInfo2 in list)
		{
			childPreserveInfo2.TargetEntity.SetParent(baseEntity, childPreserveInfo2.TargetBone, true, false);
			childPreserveInfo2.TargetEntity.transform.localPosition = childPreserveInfo2.LocalPosition;
			childPreserveInfo2.TargetEntity.transform.localRotation = childPreserveInfo2.LocalRotation;
			childPreserveInfo2.TargetEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		baseEntity.SetSlots(slots);
		if (!flag)
		{
			global::DecayEntity decayEntity4 = baseEntity as global::DecayEntity;
			if (decayEntity4 != null)
			{
				decayEntity4.StopBeingDemolishable();
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::SprayCan.ChildPreserveInfo>(ref list);
	}

	// Token: 0x060047D4 RID: 18388 RVA: 0x001A82D4 File Offset: 0x001A64D4
	public static bool IsUpgradeBlocked(global::BaseEntity entity, global::ItemDefinition upgradeItem, global::BasePlayer player)
	{
		if (upgradeItem == null)
		{
			return true;
		}
		if (entity == null)
		{
			return true;
		}
		if (entity is global::DecorDeployable)
		{
			return false;
		}
		if (entity is global::BaseLock)
		{
			return false;
		}
		global::ItemModDeployable component = upgradeItem.GetComponent<global::ItemModDeployable>();
		if (component == null)
		{
			return false;
		}
		global::DeployVolume[] volumes = global::PrefabAttribute.server.FindAll<global::DeployVolume>(component.entityPrefab.resourceID);
		if (global::DeployVolume.Check(entity.transform.position, entity.transform.rotation, volumes, ~(1 << entity.gameObject.layer | 536870912)))
		{
			if (global::DeployVolume.LastDeployHit != null)
			{
				string blockedByErrorFromCollider = global::ConstructionErrors.GetBlockedByErrorFromCollider(global::DeployVolume.LastDeployHit, null);
				if (!string.IsNullOrEmpty(blockedByErrorFromCollider))
				{
					global::Construction.lastPlacementError = blockedByErrorFromCollider;
					global::Construction.lastPlacementErrorIsDetailed = true;
				}
			}
			return true;
		}
		global::Socket_Base[] array = global::PrefabAttribute.server.FindAll<global::Socket_Base>(component.entityPrefab.resourceID);
		global::Construction.Target target = new global::Construction.Target
		{
			position = entity.transform.position,
			rotation = entity.transform.eulerAngles,
			normal = entity.transform.up,
			ray = player.eyes.HeadRay()
		};
		global::Construction.Placement placement = new global::Construction.Placement(target);
		placement.position = target.position;
		placement.rotation = entity.transform.rotation;
		foreach (global::Socket_Base socket_Base in array)
		{
			if (socket_Base.male && !socket_Base.CheckSocketMods(ref placement))
			{
				return true;
			}
		}
		return false;
	}
}
