using System;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200028F RID: 655
public class ResearchTable : global::StorageContainer
{
	// Token: 0x06002AB8 RID: 10936 RVA: 0x0010EBD8 File Offset: 0x0010CDD8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ResearchTable.OnRpcMessage", 0))
		{
			if (rpc == 3177710095U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoResearch ");
				}
				using (TimeWarning.New("DoResearch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3177710095U, "DoResearch", this, player, 3f))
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
							this.DoResearch(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in DoResearch", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002AB9 RID: 10937 RVA: 0x0010ED8C File Offset: 0x0010CF8C
	public override void ResetState()
	{
		base.ResetState();
		this.researchFinishedTime = 0f;
	}

	// Token: 0x06002ABA RID: 10938 RVA: 0x0010EDA0 File Offset: 0x0010CFA0
	public override int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item)
	{
		if (item.info.shortname == "scrap")
		{
			global::Item slot = base.inventory.GetSlot(1);
			if (slot == null)
			{
				return 1;
			}
			if (slot.amount < item.MaxStackable())
			{
				return 1;
			}
		}
		return base.GetIdealSlot(player, container, item);
	}

	// Token: 0x06002ABB RID: 10939 RVA: 0x0010EDF0 File Offset: 0x0010CFF0
	public bool IsResearching()
	{
		return base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x06002ABC RID: 10940 RVA: 0x0010EDFC File Offset: 0x0010CFFC
	public int RarityMultiplier(Rarity rarity)
	{
		if (rarity == Rarity.Common)
		{
			return 20;
		}
		if (rarity == Rarity.Uncommon)
		{
			return 15;
		}
		if (rarity == Rarity.Rare)
		{
			return 10;
		}
		return 5;
	}

	// Token: 0x06002ABD RID: 10941 RVA: 0x0010EE14 File Offset: 0x0010D014
	public int GetBlueprintStacksize(global::Item sourceItem)
	{
		int result = this.RarityMultiplier(sourceItem.info.rarity);
		if (sourceItem.info.category == global::ItemCategory.Ammunition)
		{
			result = Mathf.FloorToInt((float)sourceItem.MaxStackable() / (float)sourceItem.info.Blueprint.amountToCreate) * 2;
		}
		return result;
	}

	// Token: 0x06002ABE RID: 10942 RVA: 0x0010EE64 File Offset: 0x0010D064
	public static int ScrapForResearch(global::Item item)
	{
		object obj = Interface.CallHook("OnResearchCostDetermine", item);
		if (obj is int)
		{
			return (int)obj;
		}
		return global::ResearchTable.ScrapForResearch(item.info);
	}

	// Token: 0x06002ABF RID: 10943 RVA: 0x0010EE98 File Offset: 0x0010D098
	public static int ScrapForResearch(global::ItemDefinition info)
	{
		object obj = Interface.CallHook("OnResearchCostDetermine", info);
		if (obj is int)
		{
			return (int)obj;
		}
		if (info.isRedirectOf != null)
		{
			return global::ResearchTable.ScrapForResearch(info.isRedirectOf);
		}
		int result = 0;
		if (info.rarity == Rarity.Common)
		{
			result = 15;
		}
		if (info.rarity == Rarity.Uncommon)
		{
			result = 30;
		}
		if (info.rarity == Rarity.Rare)
		{
			result = 60;
		}
		if (info.rarity == Rarity.VeryRare || info.rarity == Rarity.None)
		{
			result = 120;
		}
		global::ItemBlueprint itemBlueprint = global::ItemManager.FindBlueprint(info);
		if (itemBlueprint != null && itemBlueprint.defaultBlueprint)
		{
			return ConVar.Server.defaultBlueprintResearchCost;
		}
		return result;
	}

	// Token: 0x06002AC0 RID: 10944 RVA: 0x0010EF34 File Offset: 0x0010D134
	public bool IsItemResearchable(global::Item item)
	{
		global::ItemDefinition itemDefinition = (item.info.isRedirectOf != null) ? item.info.isRedirectOf : item.info;
		if (!itemDefinition.IsAllowed(EraRestriction.Craft))
		{
			return false;
		}
		global::ItemBlueprint itemBlueprint = global::ItemManager.FindBlueprint(itemDefinition);
		return (itemBlueprint != null && itemBlueprint.defaultBlueprint) || (!(itemBlueprint == null) && itemBlueprint.isResearchable);
	}

	// Token: 0x06002AC1 RID: 10945 RVA: 0x0010EFA4 File Offset: 0x0010D1A4
	public override void ServerInit()
	{
		base.ServerInit();
		base.inventory.canAcceptItem = new Func<global::Item, int, bool>(this.ItemFilter);
	}

	// Token: 0x06002AC2 RID: 10946 RVA: 0x0010EFC4 File Offset: 0x0010D1C4
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		return (targetSlot != 1 || !(item.info != this.researchResource)) && base.ItemFilter(item, targetSlot);
	}

	// Token: 0x06002AC3 RID: 10947 RVA: 0x0010EFE8 File Offset: 0x0010D1E8
	public global::Item GetTargetItem()
	{
		return base.inventory.GetSlot(0);
	}

	// Token: 0x06002AC4 RID: 10948 RVA: 0x0010EFF8 File Offset: 0x0010D1F8
	public global::Item GetScrapItem()
	{
		global::Item slot = base.inventory.GetSlot(1);
		if (slot == null || slot.info != this.researchResource)
		{
			return null;
		}
		return slot;
	}

	// Token: 0x06002AC5 RID: 10949 RVA: 0x0010F02C File Offset: 0x0010D22C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (base.HasFlag(global::BaseEntity.Flags.On))
		{
			base.Invoke(new Action(this.ResearchAttemptFinished), this.researchDuration);
		}
		base.inventory.SetLocked(false, false);
	}

	// Token: 0x06002AC6 RID: 10950 RVA: 0x0010F064 File Offset: 0x0010D264
	public override bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		this.user = player;
		return base.PlayerOpenLoot(player, "", true);
	}

	// Token: 0x06002AC7 RID: 10951 RVA: 0x0010F07C File Offset: 0x0010D27C
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		this.user = null;
		base.PlayerStoppedLooting(player);
	}

	// Token: 0x06002AC8 RID: 10952 RVA: 0x0010F08C File Offset: 0x0010D28C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void DoResearch(global::BaseEntity.RPCMessage msg)
	{
		if (this.IsResearching())
		{
			return;
		}
		global::BasePlayer player = msg.player;
		global::Item targetItem = this.GetTargetItem();
		if (targetItem == null)
		{
			return;
		}
		if (Interface.CallHook("CanResearchItem", player, targetItem) != null)
		{
			return;
		}
		if (targetItem.amount > 1)
		{
			return;
		}
		if (!this.IsItemResearchable(targetItem))
		{
			return;
		}
		Interface.CallHook("OnItemResearch", this, targetItem, player);
		targetItem.CollectedForCrafting(player);
		this.researchFinishedTime = UnityEngine.Time.realtimeSinceStartup + this.researchDuration;
		base.Invoke(new Action(this.ResearchAttemptFinished), this.researchDuration);
		base.inventory.SetLocked(true, false);
		int scrapCost = global::ResearchTable.ScrapForResearch(targetItem);
		Facepunch.Rust.Analytics.Azure.OnResearchStarted(player, this, targetItem, scrapCost);
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		player.inventory.loot.SendImmediate();
		if (this.researchStartEffect.isValid)
		{
			global::Effect.server.Run(this.researchStartEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
		msg.player.GiveAchievement("RESEARCH_ITEM", false);
	}

	// Token: 0x06002AC9 RID: 10953 RVA: 0x0010F194 File Offset: 0x0010D394
	public void ResearchAttemptFinished()
	{
		global::Item targetItem = this.GetTargetItem();
		global::Item scrapItem = this.GetScrapItem();
		if (targetItem != null && scrapItem != null)
		{
			int num = global::ResearchTable.ScrapForResearch(targetItem);
			object obj = Interface.CallHook("OnItemResearched", this, num);
			if (obj is int)
			{
				num = (int)obj;
			}
			if (scrapItem.amount >= num)
			{
				if (scrapItem.amount == num)
				{
					base.inventory.Remove(scrapItem);
					scrapItem.RemoveFromContainer();
					scrapItem.Remove(0f);
				}
				else
				{
					scrapItem.UseItem(num);
				}
				base.inventory.Remove(targetItem);
				targetItem.Remove(0f);
				global::Item item = global::ItemManager.Create(global::ItemManager.blueprintBaseDef, 1, 0UL, true);
				if (base.LastLootedByPlayer != null)
				{
					item.SetItemOwnership(base.LastLootedByPlayer, global::ItemOwnershipPhrases.ResearchTable);
				}
				item.blueprintTarget = ((targetItem.info.isRedirectOf != null) ? targetItem.info.isRedirectOf.itemid : targetItem.info.itemid);
				if (!item.MoveToContainer(base.inventory, 0, true, false, null, true))
				{
					item.Drop(this.GetDropPosition(), this.GetDropVelocity(), default(Quaternion));
				}
				if (this.researchSuccessEffect.isValid)
				{
					global::Effect.server.Run(this.researchSuccessEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
				}
			}
		}
		base.SendNetworkUpdateImmediate();
		if (this.user != null)
		{
			this.user.inventory.loot.SendImmediate();
		}
		this.EndResearch();
	}

	// Token: 0x06002ACA RID: 10954 RVA: 0x0010F330 File Offset: 0x0010D530
	public void CancelResearch()
	{
	}

	// Token: 0x06002ACB RID: 10955 RVA: 0x0010F334 File Offset: 0x0010D534
	public void EndResearch()
	{
		base.inventory.SetLocked(false, false);
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		this.researchFinishedTime = 0f;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		if (this.user != null)
		{
			this.user.inventory.loot.SendImmediate();
		}
	}

	// Token: 0x06002ACC RID: 10956 RVA: 0x0010F390 File Offset: 0x0010D590
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.researchTable = Facepunch.Pool.Get<ProtoBuf.ResearchTable>();
		info.msg.researchTable.researchTimeLeft = this.researchFinishedTime - UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06002ACD RID: 10957 RVA: 0x0010F3C8 File Offset: 0x0010D5C8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.researchTable != null)
		{
			this.researchFinishedTime = UnityEngine.Time.realtimeSinceStartup + info.msg.researchTable.researchTimeLeft;
		}
	}

	// Token: 0x0400174E RID: 5966
	[NonSerialized]
	public float researchFinishedTime;

	// Token: 0x0400174F RID: 5967
	public float researchCostFraction = 1f;

	// Token: 0x04001750 RID: 5968
	public float researchDuration = 10f;

	// Token: 0x04001751 RID: 5969
	public int requiredPaper = 10;

	// Token: 0x04001752 RID: 5970
	public global::GameObjectRef researchStartEffect;

	// Token: 0x04001753 RID: 5971
	public global::GameObjectRef researchFailEffect;

	// Token: 0x04001754 RID: 5972
	public global::GameObjectRef researchSuccessEffect;

	// Token: 0x04001755 RID: 5973
	public global::ItemDefinition researchResource;

	// Token: 0x04001756 RID: 5974
	public global::BasePlayer user;

	// Token: 0x02000290 RID: 656
	public enum ResearchType
	{
		// Token: 0x04001758 RID: 5976
		ResearchTable,
		// Token: 0x04001759 RID: 5977
		TechTree
	}
}
