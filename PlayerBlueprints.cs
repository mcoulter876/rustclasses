using System;
using System.Collections.Generic;
using Facepunch;
using Oxide.Core;
using ProtoBuf;

// Token: 0x020008E9 RID: 2281
public class PlayerBlueprints : global::EntityComponent<global::BasePlayer>
{
	// Token: 0x06004C6D RID: 19565 RVA: 0x001BD11C File Offset: 0x001BB31C
	public void Reset()
	{
		PersistantPlayer persistantPlayerInfo = base.baseEntity.PersistantPlayerInfo;
		if (persistantPlayerInfo.unlockedItems != null)
		{
			persistantPlayerInfo.unlockedItems.Clear();
		}
		else
		{
			persistantPlayerInfo.unlockedItems = Pool.Get<List<int>>();
		}
		base.baseEntity.PersistantPlayerInfo = persistantPlayerInfo;
		base.baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06004C6E RID: 19566 RVA: 0x001BD170 File Offset: 0x001BB370
	public void UnlockAll()
	{
		PersistantPlayer persistantPlayerInfo = base.baseEntity.PersistantPlayerInfo;
		foreach (global::ItemBlueprint itemBlueprint in global::ItemManager.bpList)
		{
			if (itemBlueprint.userCraftable && !itemBlueprint.defaultBlueprint && !persistantPlayerInfo.unlockedItems.Contains(itemBlueprint.targetItem.itemid))
			{
				persistantPlayerInfo.unlockedItems.Add(itemBlueprint.targetItem.itemid);
			}
		}
		base.baseEntity.PersistantPlayerInfo = persistantPlayerInfo;
		base.baseEntity.SendNetworkUpdateImmediate();
		base.baseEntity.ClientRPC(global::RpcTarget.Player("UnlockedBlueprint", base.baseEntity), 0);
	}

	// Token: 0x06004C6F RID: 19567 RVA: 0x001BD238 File Offset: 0x001BB438
	public bool IsUnlocked(global::ItemDefinition itemDef)
	{
		PersistantPlayer persistantPlayerInfo = base.baseEntity.PersistantPlayerInfo;
		return persistantPlayerInfo.unlockedItems != null && persistantPlayerInfo.unlockedItems.Contains(itemDef.itemid);
	}

	// Token: 0x06004C70 RID: 19568 RVA: 0x001BD26C File Offset: 0x001BB46C
	public void Unlock(global::ItemDefinition itemDef)
	{
		PersistantPlayer persistantPlayerInfo = base.baseEntity.PersistantPlayerInfo;
		if (!persistantPlayerInfo.unlockedItems.Contains(itemDef.itemid))
		{
			persistantPlayerInfo.unlockedItems.Add(itemDef.itemid);
			base.baseEntity.PersistantPlayerInfo = persistantPlayerInfo;
			base.baseEntity.SendNetworkUpdateImmediate();
			base.baseEntity.ClientRPC(global::RpcTarget.Player("UnlockedBlueprint", base.baseEntity), itemDef.itemid);
			base.baseEntity.stats.Add("blueprint_studied", 1, (global::Stats)5);
		}
	}

	// Token: 0x06004C71 RID: 19569 RVA: 0x001BD2F8 File Offset: 0x001BB4F8
	public bool HasUnlocked(global::ItemDefinition targetItem)
	{
		bool flag;
		if (base.baseEntity.IsCraftingTutorialBlocked(targetItem, out flag))
		{
			return false;
		}
		if (flag)
		{
			return true;
		}
		if (targetItem.Blueprint)
		{
			if (targetItem.Blueprint.RequireUnlockedItem != null && !this.HasUnlocked(targetItem.Blueprint.RequireUnlockedItem))
			{
				return false;
			}
			if (targetItem.Blueprint.NeedsSteamItem)
			{
				if (targetItem.steamItem != null)
				{
					if (targetItem.steamItem.UnlockedViaSteamItem != null)
					{
						if (!this.steamInventory.HasItem(targetItem.steamItem.UnlockedViaSteamItem.id))
						{
							return false;
						}
					}
					else if (!this.steamInventory.HasItem(targetItem.steamItem.id))
					{
						return false;
					}
				}
				if (!base.baseEntity.DefaultSkinAccess)
				{
					return base.baseEntity.AllSkinsUnlocked;
				}
				if (targetItem.steamItem == null)
				{
					bool flag2 = false;
					foreach (global::ItemSkinDirectory.Skin skin in targetItem.skins)
					{
						if (this.steamInventory.HasItem(skin.id))
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2 && targetItem.skins2 != null)
					{
						foreach (IPlayerItemDefinition playerItemDefinition in targetItem.skins2)
						{
							if (this.steamInventory.HasItem(playerItemDefinition.DefinitionId))
							{
								flag2 = true;
								break;
							}
						}
					}
					if (!flag2)
					{
						return false;
					}
				}
				return true;
			}
			else if (targetItem.Blueprint.NeedsSteamDLC)
			{
				return this.ItemPassesDlcChecks(targetItem);
			}
		}
		int[] defaultBlueprints = global::ItemManager.defaultBlueprints;
		for (int i = 0; i < defaultBlueprints.Length; i++)
		{
			if (defaultBlueprints[i] == targetItem.itemid)
			{
				return true;
			}
		}
		return base.baseEntity.isServer && this.IsUnlocked(targetItem);
	}

	// Token: 0x06004C72 RID: 19570 RVA: 0x001BD4B4 File Offset: 0x001BB6B4
	public bool ItemPassesDlcChecks(global::ItemDefinition targetItem)
	{
		if (!targetItem.Blueprint.NeedsSteamDLC)
		{
			return true;
		}
		if (!base.baseEntity.DefaultSkinAccess)
		{
			return base.baseEntity.AllSkinsUnlocked;
		}
		return targetItem.steamDlc != null && targetItem.steamDlc.HasLicense(base.baseEntity.userID);
	}

	// Token: 0x06004C73 RID: 19571 RVA: 0x001BD518 File Offset: 0x001BB718
	public bool CanCraft(int itemid, int skinItemId, ulong playerId)
	{
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(itemid);
		if (itemDefinition == null)
		{
			return false;
		}
		object obj = Interface.CallHook("CanCraft", this, itemDefinition, skinItemId);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return (skinItemId == 0 || (!base.baseEntity.AllSkinsLocked && (!base.baseEntity.DefaultSkinAccess || this.CheckSkinOwnership(skinItemId, playerId)))) && base.baseEntity.currentCraftLevel >= (float)itemDefinition.Blueprint.GetWorkbenchLevel() && this.HasUnlocked(itemDefinition);
	}

	// Token: 0x06004C74 RID: 19572 RVA: 0x001BD5AC File Offset: 0x001BB7AC
	public bool CheckSkinOwnership(int skinItemId, ulong playerId)
	{
		global::ItemSkinDirectory.Skin skin = global::ItemSkinDirectory.FindByInventoryDefinitionId(skinItemId);
		return (skin.invItem != null && skin.invItem.HasUnlocked(playerId)) || this.steamInventory.HasItem(skinItemId);
	}

	// Token: 0x0400394D RID: 14669
	public global::SteamInventory steamInventory;
}
