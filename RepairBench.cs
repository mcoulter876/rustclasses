using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200028D RID: 653
public class RepairBench : global::StorageContainer
{
	// Token: 0x06002AA5 RID: 10917 RVA: 0x0010DB7C File Offset: 0x0010BD7C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("RepairBench.OnRpcMessage", 0))
		{
			if (rpc == 1942825351U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ChangeSkin ");
				}
				using (TimeWarning.New("ChangeSkin", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1942825351U, "ChangeSkin", this, player, 3f))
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
							this.ChangeSkin(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ChangeSkin", true);
					}
				}
				return true;
			}
			if (rpc == 1178348163U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RepairItem ");
				}
				using (TimeWarning.New("RepairItem", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1178348163U, "RepairItem", this, player, 3f))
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
							this.RepairItem(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RepairItem", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002AA6 RID: 10918 RVA: 0x0010DE98 File Offset: 0x0010C098
	public static float GetRepairFraction(global::Item itemToRepair)
	{
		return global::RepairBench.GetRepairFraction(itemToRepair.condition, itemToRepair.maxCondition);
	}

	// Token: 0x06002AA7 RID: 10919 RVA: 0x0010DEAC File Offset: 0x0010C0AC
	public static float GetRepairFraction(float condition, float maxCondition)
	{
		return 1f - condition / maxCondition;
	}

	// Token: 0x06002AA8 RID: 10920 RVA: 0x0010DEB8 File Offset: 0x0010C0B8
	public static float RepairCostFraction(global::Item itemToRepair)
	{
		return global::RepairBench.GetRepairFraction(itemToRepair) * 0.2f;
	}

	// Token: 0x06002AA9 RID: 10921 RVA: 0x0010DEC8 File Offset: 0x0010C0C8
	public static float RepairCostFraction(float condition, float maxCondition)
	{
		return global::RepairBench.GetRepairFraction(condition, maxCondition) * 0.2f;
	}

	// Token: 0x06002AAA RID: 10922 RVA: 0x0010DED8 File Offset: 0x0010C0D8
	public static void GetRepairCostList(global::ItemBlueprint bp, List<global::ItemAmount> allIngredients)
	{
		global::ItemDefinition targetItem = bp.targetItem;
		global::ItemModRepair itemModRepair = (targetItem != null) ? targetItem.GetComponent<global::ItemModRepair>() : null;
		if (itemModRepair != null && itemModRepair.canUseRepairBench)
		{
			return;
		}
		foreach (global::ItemAmount itemAmount in bp.GetIngredients())
		{
			allIngredients.Add(new global::ItemAmount(itemAmount.itemDef, itemAmount.amount));
		}
		global::RepairBench.StripComponentRepairCost(allIngredients, 1f);
	}

	// Token: 0x06002AAB RID: 10923 RVA: 0x0010DF6C File Offset: 0x0010C16C
	public static void StripComponentRepairCost(List<global::ItemAmount> allIngredients, float repairCostMultiplier = 1f)
	{
		if (allIngredients == null)
		{
			return;
		}
		for (int i = 0; i < allIngredients.Count; i++)
		{
			global::ItemAmount itemAmount = allIngredients[i];
			if (itemAmount.itemDef.category == global::ItemCategory.Component || itemAmount.itemDef.treatAsComponentForRepairs)
			{
				if (itemAmount.itemDef.Blueprint != null)
				{
					bool flag = false;
					global::ItemAmount itemAmount2 = itemAmount.itemDef.Blueprint.GetIngredients()[0];
					foreach (global::ItemAmount itemAmount3 in allIngredients)
					{
						if (itemAmount3.itemDef == itemAmount2.itemDef)
						{
							itemAmount3.amount += Mathf.Max(itemAmount2.amount * itemAmount.amount * repairCostMultiplier, 1f);
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						allIngredients.Add(new global::ItemAmount(itemAmount2.itemDef, Mathf.Max(itemAmount2.amount * itemAmount.amount * repairCostMultiplier, 1f)));
					}
				}
				allIngredients.RemoveAt(i);
				i--;
			}
		}
	}

	// Token: 0x06002AAC RID: 10924 RVA: 0x0010E0A0 File Offset: 0x0010C2A0
	public void debugprint(string toPrint)
	{
		if (ConVar.Global.developer > 0)
		{
			Debug.LogWarning(toPrint);
		}
	}

	// Token: 0x06002AAD RID: 10925 RVA: 0x0010E0B0 File Offset: 0x0010C2B0
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void ChangeSkin(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		int inventoryId = msg.read.Int32();
		ItemId right = (msg.read.Unread > 0) ? new ItemId(msg.read.UInt64()) : default(ItemId);
		bool isValid = right.IsValid;
		bool flag = !isValid || UnityEngine.Time.realtimeSinceStartup > this.nextSkinChangeAudioTime;
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null)
		{
			return;
		}
		if (Interface.CallHook("OnItemSkinChange", inventoryId, slot, this, player) != null)
		{
			return;
		}
		if (isValid && slot.uid != right)
		{
			return;
		}
		bool allSkinsUnlocked = player.AllSkinsUnlocked;
		bool allSkinsLocked = player.AllSkinsLocked;
		if (inventoryId != 0 && !allSkinsUnlocked && (allSkinsLocked || !player.blueprints.CheckSkinOwnership(inventoryId, player.userID)))
		{
			this.debugprint("RepairBench.ChangeSkin player does not have item :" + inventoryId.ToString() + ":");
			return;
		}
		ulong Skin = global::ItemDefinition.FindSkin(slot.info.itemid, inventoryId);
		if (Skin == slot.skin && slot.info.isRedirectOf == null)
		{
			this.debugprint("RepairBench.ChangeSkin cannot apply same skin twice : " + Skin.ToString() + ": " + slot.skin.ToString());
			return;
		}
		global::ItemSkinDirectory.Skin skin = slot.info.skins.FirstOrDefault((global::ItemSkinDirectory.Skin x) => (long)x.id == (long)Skin);
		global::ItemDefinition itemDefinition = slot.info;
		int num = 0;
		if (slot.info.isRedirectOf != null)
		{
			Skin = global::ItemDefinition.FindSkin(slot.info.isRedirectOf.itemid, inventoryId);
			skin = slot.info.isRedirectOf.skins.FirstOrDefault((global::ItemSkinDirectory.Skin x) => (long)x.id == (long)Skin);
			if (skin.invItem == null)
			{
				if (slot.info.isRedirectOf.skins2.FirstOrDefault((IPlayerItemDefinition x) => x.DefinitionId == inventoryId) != null)
				{
					itemDefinition = slot.info.isRedirectOf;
					num = inventoryId;
				}
				else
				{
					itemDefinition = slot.info.isRedirectOf;
					num = 0;
				}
			}
			else
			{
				num = skin.invItem.id;
				global::ItemSkin itemSkin = skin.invItem as global::ItemSkin;
				if (itemSkin != null)
				{
					if (itemSkin.Redirect != null)
					{
						itemDefinition = itemSkin.Redirect;
						num = 0;
					}
					else if (itemSkin.Redirect == null && slot.info.isRedirectOf != null)
					{
						itemDefinition = slot.info.isRedirectOf;
					}
				}
			}
		}
		else
		{
			global::ItemSkin itemSkin2 = slot.info.skins.FirstOrDefault((global::ItemSkinDirectory.Skin x) => (long)x.id == (long)Skin).invItem as global::ItemSkin;
			if (itemSkin2 != null && itemSkin2.Redirect != null)
			{
				itemDefinition = itemSkin2.Redirect;
			}
		}
		if (itemDefinition == slot.info && itemDefinition.isRedirectOf != null && num == 0)
		{
			return;
		}
		if (flag)
		{
			this.nextSkinChangeAudioTime = UnityEngine.Time.realtimeSinceStartup + 0.75f;
		}
		if (itemDefinition != slot.info)
		{
			bool flag2 = false;
			flag2 = (num != 0);
			float condition = slot.condition;
			float maxCondition = slot.maxCondition;
			int amount = slot.amount;
			int num2 = 0;
			int num3 = 0;
			global::ItemModContainerArmorSlot component = slot.info.GetComponent<global::ItemModContainerArmorSlot>();
			if (component != null && slot.contents != null)
			{
				num3 = slot.contents.capacity;
			}
			global::ItemDefinition ammoType = null;
			if (slot.GetHeldEntity() != null)
			{
				global::BaseProjectile baseProjectile = slot.GetHeldEntity() as global::BaseProjectile;
				if (baseProjectile != null && baseProjectile.primaryMagazine != null)
				{
					num2 = baseProjectile.primaryMagazine.contents;
					ammoType = baseProjectile.primaryMagazine.ammoType;
				}
			}
			if (slot.GetHeldEntity() != null)
			{
				global::Chainsaw chainsaw = slot.GetHeldEntity() as global::Chainsaw;
				if (chainsaw != null)
				{
					num2 = chainsaw.ammo;
				}
			}
			List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
			if (slot.contents != null && slot.contents.itemList != null && slot.contents.itemList.Count > 0)
			{
				if (slot.contents.itemList.Count > list.Capacity)
				{
					list.Capacity = slot.contents.itemList.Count;
				}
				foreach (global::Item item in slot.contents.itemList)
				{
					list.Add(item);
				}
				foreach (global::Item item2 in list)
				{
					item2.RemoveFromContainer();
				}
			}
			global::Item item3 = global::ItemManager.Create(itemDefinition, 1, 0UL, true);
			item3.ownershipShares = slot.ownershipShares;
			slot.ownershipShares = null;
			slot.Remove(0f);
			global::ItemManager.DoRemoves(false);
			item3.MoveToContainer(base.inventory, 0, false, false, null, true);
			item3.maxCondition = maxCondition;
			item3.condition = condition;
			item3.amount = amount;
			if (item3.GetHeldEntity() != null)
			{
				global::BaseProjectile baseProjectile2 = item3.GetHeldEntity() as global::BaseProjectile;
				if (baseProjectile2 != null)
				{
					if (baseProjectile2.primaryMagazine != null)
					{
						baseProjectile2.SetAmmoCount(num2);
						baseProjectile2.primaryMagazine.ammoType = ammoType;
					}
					baseProjectile2.ForceModsChanged();
				}
			}
			if (item3.GetHeldEntity() != null)
			{
				global::Chainsaw chainsaw2 = item3.GetHeldEntity() as global::Chainsaw;
				if (chainsaw2 != null)
				{
					chainsaw2.ammo = num2;
				}
			}
			if (num3 > 0)
			{
				component = item3.info.GetComponent<global::ItemModContainerArmorSlot>();
				component.CreateAtCapacity(num3, item3);
			}
			if (list.Count > 0 && item3.contents != null)
			{
				if (component != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						global::Item item4 = list[i];
						if (item4 != null)
						{
							item4.MoveToContainer(item3.contents, i, false, false, null, true);
						}
					}
				}
				else
				{
					foreach (global::Item item5 in list)
					{
						item5.MoveToContainer(item3.contents, -1, true, false, null, true);
					}
				}
			}
			Facepunch.Pool.Free<global::Item>(ref list, false);
			if (flag2)
			{
				this.ApplySkinToItem(item3, Skin);
			}
			Facepunch.Rust.Analytics.Azure.OnSkinChanged(player, this, item3, Skin);
		}
		else
		{
			this.ApplySkinToItem(slot, Skin);
			Facepunch.Rust.Analytics.Azure.OnSkinChanged(player, this, slot, Skin);
		}
		if (flag && this.skinchangeEffect.isValid)
		{
			global::Effect.server.Run(this.skinchangeEffect.resourcePath, this, 0U, new Vector3(0f, 1.5f, 0f), Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x06002AAE RID: 10926 RVA: 0x0010E810 File Offset: 0x0010CA10
	private void ApplySkinToItem(global::Item item, ulong Skin)
	{
		item.skin = Skin;
		item.MarkDirty();
		global::BaseEntity heldEntity = item.GetHeldEntity();
		if (heldEntity != null)
		{
			heldEntity.skinID = Skin;
			heldEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002AAF RID: 10927 RVA: 0x0010E848 File Offset: 0x0010CA48
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RepairItem(global::BaseEntity.RPCMessage msg)
	{
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		float conditionLost = this.maxConditionLostOnRepair;
		global::ItemModRepair component = slot.info.GetComponent<global::ItemModRepair>();
		if (component != null)
		{
			conditionLost = component.conditionLost;
		}
		global::RepairBench.RepairAnItem(slot, player, this, conditionLost, true);
	}

	// Token: 0x06002AB0 RID: 10928 RVA: 0x0010E89C File Offset: 0x0010CA9C
	public override int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item)
	{
		return 0;
	}

	// Token: 0x06002AB1 RID: 10929 RVA: 0x0010E8A0 File Offset: 0x0010CAA0
	public static void RepairAnItem(global::Item itemToRepair, global::BasePlayer player, global::BaseEntity repairBenchEntity, float maxConditionLostOnRepair, bool mustKnowBlueprint)
	{
		if (itemToRepair == null)
		{
			return;
		}
		global::ItemDefinition info = itemToRepair.info;
		global::ItemBlueprint blueprint = info.Blueprint;
		if (!blueprint)
		{
			return;
		}
		global::ItemModRepair component = itemToRepair.info.GetComponent<global::ItemModRepair>();
		if (!info.condition.repairable)
		{
			return;
		}
		if (itemToRepair.condition == itemToRepair.maxCondition)
		{
			return;
		}
		if (mustKnowBlueprint)
		{
			global::ItemDefinition itemDefinition = (info.isRedirectOf != null) ? info.isRedirectOf : info;
			bool flag = player.blueprints.HasUnlocked(itemDefinition) || (itemDefinition.Blueprint != null && !itemDefinition.Blueprint.isResearchable);
			if (!flag && global::BaseGameMode.svActiveGameMode != null && global::BaseGameMode.svActiveGameMode.canRepairIfCraftingBanned && !itemDefinition.IsAllowed(EraRestriction.Craft))
			{
				flag = true;
			}
			if (!flag)
			{
				return;
			}
		}
		if (Interface.CallHook("OnItemRepair", player, itemToRepair) != null)
		{
			return;
		}
		float num = global::RepairBench.RepairCostFraction(itemToRepair);
		bool flag2 = false;
		List<global::ItemAmount> list = Facepunch.Pool.Get<List<global::ItemAmount>>();
		global::RepairBench.GetRepairCostList(blueprint, list);
		foreach (global::ItemAmount itemAmount in list)
		{
			if (itemAmount.itemDef.category != global::ItemCategory.Component)
			{
				int amount = player.inventory.GetAmount(itemAmount.itemDef.itemid, false);
				if (Mathf.CeilToInt(itemAmount.amount * num) > amount)
				{
					flag2 = true;
					break;
				}
			}
		}
		if (flag2)
		{
			Facepunch.Pool.FreeUnmanaged<global::ItemAmount>(ref list);
			return;
		}
		foreach (global::ItemAmount itemAmount2 in list)
		{
			if (itemAmount2.itemDef.category != global::ItemCategory.Component)
			{
				int amount2 = Mathf.CeilToInt(itemAmount2.amount * num);
				player.inventory.Take(null, itemAmount2.itemid, amount2);
				Facepunch.Rust.Analytics.Azure.LogResource(Facepunch.Rust.Analytics.Azure.ResourceMode.Consumed, "repair", itemAmount2.itemDef.shortname, amount2, repairBenchEntity, null, false, null, 0UL, null, itemToRepair, null, 0UL);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::ItemAmount>(ref list);
		float conditionNormalized = itemToRepair.conditionNormalized;
		float maxConditionNormalized = itemToRepair.maxConditionNormalized;
		itemToRepair.DoRepair(maxConditionLostOnRepair);
		Facepunch.Rust.Analytics.Azure.OnItemRepaired(player, repairBenchEntity, itemToRepair, conditionNormalized, maxConditionNormalized);
		if (ConVar.Global.developer > 0)
		{
			Debug.Log("Item repaired! condition : " + itemToRepair.condition.ToString() + "/" + itemToRepair.maxCondition.ToString());
		}
		string strName = "assets/bundled/prefabs/fx/repairbench/itemrepair.prefab";
		if (component != null)
		{
			global::GameObjectRef successEffect = component.successEffect;
			if (((successEffect != null) ? successEffect.Get() : null) != null)
			{
				strName = component.successEffect.resourcePath;
			}
		}
		global::Effect.server.Run(strName, repairBenchEntity, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x04001748 RID: 5960
	public float maxConditionLostOnRepair = 0.2f;

	// Token: 0x04001749 RID: 5961
	public global::GameObjectRef skinchangeEffect;

	// Token: 0x0400174A RID: 5962
	public const float REPAIR_COST_FRACTION = 0.2f;

	// Token: 0x0400174B RID: 5963
	private float nextSkinChangeAudioTime;
}
