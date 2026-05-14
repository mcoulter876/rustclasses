using System;
using System.Collections.Generic;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200031B RID: 795
public class Workbench : global::StorageContainer
{
	// Token: 0x060032E4 RID: 13028 RVA: 0x00147C10 File Offset: 0x00145E10
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Workbench.OnRpcMessage", 0))
		{
			if (rpc == 2308794761U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_BeginExperiment ");
				}
				using (TimeWarning.New("RPC_BeginExperiment", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2308794761U, "RPC_BeginExperiment", this, player, 3f))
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
							this.RPC_BeginExperiment(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_BeginExperiment", true);
					}
				}
				return true;
			}
			if (rpc == 4127240744U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_TechTreeUnlock ");
				}
				using (TimeWarning.New("RPC_TechTreeUnlock", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4127240744U, "RPC_TechTreeUnlock", this, player, 3f))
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
							this.RPC_TechTreeUnlock(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_TechTreeUnlock", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060032E5 RID: 13029 RVA: 0x00147F2C File Offset: 0x0014612C
	public IEnumerable<global::TechTreeData> GetTechTrees()
	{
		foreach (global::TechTreeData techTreeData in this.techTrees)
		{
			if (techTreeData.IsAllowedInEra(ConVar.Server.Era) && techTreeData.IsAllowedInGameMode(base.isServer))
			{
				yield return techTreeData;
			}
		}
		global::TechTreeData[] array = null;
		yield break;
	}

	// Token: 0x060032E6 RID: 13030 RVA: 0x00147F3C File Offset: 0x0014613C
	public global::TechTreeData GetTechTreeForLevel(int level)
	{
		foreach (global::TechTreeData techTreeData in this.GetTechTrees())
		{
			if (techTreeData.techTreeLevel == level)
			{
				return techTreeData;
			}
		}
		return null;
	}

	// Token: 0x060032E7 RID: 13031 RVA: 0x00147F94 File Offset: 0x00146194
	public int GetScrapForExperiment()
	{
		if (this.Workbenchlevel == 1)
		{
			return 75;
		}
		if (this.Workbenchlevel == 2)
		{
			return 300;
		}
		if (this.Workbenchlevel == 3)
		{
			return 1000;
		}
		Debug.LogWarning("GetScrapForExperiment fucked up big time.");
		return 0;
	}

	// Token: 0x060032E8 RID: 13032 RVA: 0x00147FCC File Offset: 0x001461CC
	public bool IsWorking()
	{
		return base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x060032E9 RID: 13033 RVA: 0x00147FD8 File Offset: 0x001461D8
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (this.children.Count != 0)
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemHasAttachment, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x060032EA RID: 13034 RVA: 0x00148010 File Offset: 0x00146210
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_TechTreeUnlock(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		int id = msg.read.Int32();
		int level = msg.read.Int32();
		global::TechTreeData techTreeForLevel = this.GetTechTreeForLevel(level);
		if (techTreeForLevel == null)
		{
			return;
		}
		if (player.currentCraftLevel <= (float)techTreeForLevel.techTreeLevel)
		{
			return;
		}
		global::TechTreeData.NodeInstance byID = techTreeForLevel.GetByID(id);
		if (byID == null)
		{
			Debug.Log("Node for unlock not found :" + id.ToString());
			return;
		}
		if (techTreeForLevel.PlayerCanUnlock(player, byID))
		{
			if (byID.IsGroup())
			{
				foreach (int id2 in byID.outputs)
				{
					global::TechTreeData.NodeInstance byID2 = techTreeForLevel.GetByID(id2);
					if (byID2 != null && byID2.itemDef != null)
					{
						player.blueprints.Unlock(byID2.itemDef);
						Facepunch.Rust.Analytics.Azure.OnBlueprintLearned(player, byID2.itemDef, "techtree", 0, this);
					}
				}
				Debug.Log("Player unlocked group :" + byID.groupName);
				return;
			}
			if (byID.itemDef != null)
			{
				if (Interface.CallHook("OnTechTreeNodeUnlock", this, byID, player) != null)
				{
					return;
				}
				int num2;
				int num = global::Workbench.ScrapForResearch(byID.itemDef, techTreeForLevel.techTreeLevel, out num2);
				int itemid = global::ItemManager.FindItemDefinition("scrap").itemid;
				if (player.inventory.GetAmount(itemid, false) >= num + num2)
				{
					player.inventory.Take(null, itemid, num + num2);
					player.blueprints.Unlock(byID.itemDef);
					Interface.CallHook("OnTechTreeNodeUnlocked", this, byID, player);
					Facepunch.Rust.Analytics.Azure.OnBlueprintLearned(player, byID.itemDef, "techtree", num + num2, this);
				}
			}
		}
	}

	// Token: 0x060032EB RID: 13035 RVA: 0x001481E8 File Offset: 0x001463E8
	public static global::ItemDefinition GetBlueprintTemplate()
	{
		if (global::Workbench.blueprintBaseDef == null)
		{
			global::Workbench.blueprintBaseDef = global::ItemManager.FindItemDefinition("blueprintbase");
		}
		return global::Workbench.blueprintBaseDef;
	}

	// Token: 0x060032EC RID: 13036 RVA: 0x0014820C File Offset: 0x0014640C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_BeginExperiment(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (this.IsWorking())
		{
			return;
		}
		PersistantPlayer persistantPlayerInfo = player.PersistantPlayerInfo;
		int num = UnityEngine.Random.Range(0, this.experimentalItems.subSpawn.Length);
		for (int i = 0; i < this.experimentalItems.subSpawn.Length; i++)
		{
			int num2 = i + num;
			if (num2 >= this.experimentalItems.subSpawn.Length)
			{
				num2 -= this.experimentalItems.subSpawn.Length;
			}
			global::ItemDefinition itemDef = this.experimentalItems.subSpawn[num2].category.items[0].itemDef;
			if (itemDef.Blueprint && !itemDef.Blueprint.defaultBlueprint && itemDef.Blueprint.userCraftable && itemDef.Blueprint.isResearchable && !itemDef.Blueprint.NeedsSteamItem && !itemDef.Blueprint.NeedsSteamDLC && !persistantPlayerInfo.unlockedItems.Contains(itemDef.itemid))
			{
				this.pendingBlueprint = itemDef;
				break;
			}
		}
		if (this.pendingBlueprint == null)
		{
			player.ChatMessage("You have already unlocked everything for this workbench tier.");
			return;
		}
		if (Interface.CallHook("OnExperimentStart", this, player) != null)
		{
			return;
		}
		global::Item slot = base.inventory.GetSlot(0);
		if (slot != null)
		{
			if (!slot.MoveToContainer(player.inventory.containerMain, -1, true, false, null, true))
			{
				slot.Drop(this.GetDropPosition(), this.GetDropVelocity(), default(Quaternion));
			}
			player.inventory.loot.SendImmediate();
		}
		if (this.experimentStartEffect.isValid)
		{
			global::Effect.server.Run(this.experimentStartEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.inventory.SetLocked(true, false);
		base.CancelInvoke(new Action(this.ExperimentComplete));
		base.Invoke(new Action(this.ExperimentComplete), 5f);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		Interface.CallHook("OnExperimentStarted", this, player);
	}

	// Token: 0x060032ED RID: 13037 RVA: 0x00148434 File Offset: 0x00146634
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
	}

	// Token: 0x060032EE RID: 13038 RVA: 0x00148440 File Offset: 0x00146640
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		base.CancelInvoke(new Action(this.ExperimentComplete));
	}

	// Token: 0x060032EF RID: 13039 RVA: 0x0014845C File Offset: 0x0014665C
	public int GetAvailableExperimentResources()
	{
		global::Item experimentResourceItem = this.GetExperimentResourceItem();
		if (experimentResourceItem == null || experimentResourceItem.info != this.experimentResource)
		{
			return 0;
		}
		return experimentResourceItem.amount;
	}

	// Token: 0x060032F0 RID: 13040 RVA: 0x00148490 File Offset: 0x00146690
	public global::Item GetExperimentResourceItem()
	{
		return base.inventory.GetSlot(1);
	}

	// Token: 0x060032F1 RID: 13041 RVA: 0x001484A0 File Offset: 0x001466A0
	public void ExperimentComplete()
	{
		global::Item experimentResourceItem = this.GetExperimentResourceItem();
		int scrapForExperiment = this.GetScrapForExperiment();
		if (this.pendingBlueprint == null)
		{
			Debug.LogWarning("Pending blueprint was null!");
		}
		if (Interface.CallHook("OnExperimentEnd", this) != null)
		{
			return;
		}
		if (experimentResourceItem != null && experimentResourceItem.amount >= scrapForExperiment && this.pendingBlueprint != null)
		{
			experimentResourceItem.UseItem(scrapForExperiment);
			global::Item item = global::ItemManager.Create(global::Workbench.GetBlueprintTemplate(), 1, 0UL, true);
			item.blueprintTarget = this.pendingBlueprint.itemid;
			this.creatingBlueprint = true;
			if (!item.MoveToContainer(base.inventory, 0, true, false, null, true))
			{
				item.Drop(this.GetDropPosition(), this.GetDropVelocity(), default(Quaternion));
			}
			this.creatingBlueprint = false;
			if (this.experimentSuccessEffect.isValid)
			{
				global::Effect.server.Run(this.experimentSuccessEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
			}
		}
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		this.pendingBlueprint = null;
		base.inventory.SetLocked(false, false);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		Interface.CallHook("OnExperimentEnded", this);
	}

	// Token: 0x060032F2 RID: 13042 RVA: 0x001485C8 File Offset: 0x001467C8
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		if (base.inventory != null)
		{
			base.inventory.SetLocked(false, false);
		}
	}

	// Token: 0x060032F3 RID: 13043 RVA: 0x001485F0 File Offset: 0x001467F0
	public override void ServerInit()
	{
		base.ServerInit();
		base.inventory.canAcceptItem = new Func<global::Item, int, bool>(this.ItemFilter);
	}

	// Token: 0x060032F4 RID: 13044 RVA: 0x00148610 File Offset: 0x00146810
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		return (targetSlot == 1 && item.info == this.experimentResource) || (targetSlot == 0 && this.creatingBlueprint);
	}

	// Token: 0x060032F5 RID: 13045 RVA: 0x00148638 File Offset: 0x00146838
	public static int ScrapForResearch(global::ItemDefinition info, int workbenchLevel, out int tax)
	{
		int num = 0;
		if (info.rarity == Rarity.Common)
		{
			num = 15;
		}
		if (info.rarity == Rarity.Uncommon)
		{
			num = 30;
		}
		if (info.rarity == Rarity.Rare)
		{
			num = 60;
		}
		if (info.rarity == Rarity.VeryRare || info.rarity == Rarity.None)
		{
			num = 120;
		}
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode != null)
		{
			global::BaseGameMode.ResearchCostResult scrapCostForResearch = activeGameMode.GetScrapCostForResearch(info, global::ResearchTable.ResearchType.TechTree);
			if (scrapCostForResearch.Scale != null)
			{
				num = Mathf.RoundToInt((float)num * scrapCostForResearch.Scale.Value);
			}
			else if (scrapCostForResearch.Amount != null)
			{
				num = scrapCostForResearch.Amount.Value;
			}
		}
		float taxRateForWorkbenchUnlock = ConVar.Server.GetTaxRateForWorkbenchUnlock(workbenchLevel);
		tax = 0;
		if (taxRateForWorkbenchUnlock > 0f)
		{
			tax = Mathf.CeilToInt((float)num * (taxRateForWorkbenchUnlock / 100f));
		}
		return num;
	}

	// Token: 0x060032F6 RID: 13046 RVA: 0x001486FC File Offset: 0x001468FC
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x04001DFC RID: 7676
	public const int blueprintSlot = 0;

	// Token: 0x04001DFD RID: 7677
	public const int experimentSlot = 1;

	// Token: 0x04001DFE RID: 7678
	public bool Static;

	// Token: 0x04001DFF RID: 7679
	public int Workbenchlevel;

	// Token: 0x04001E00 RID: 7680
	public global::LootSpawn experimentalItems;

	// Token: 0x04001E01 RID: 7681
	public global::GameObjectRef experimentStartEffect;

	// Token: 0x04001E02 RID: 7682
	public global::GameObjectRef experimentSuccessEffect;

	// Token: 0x04001E03 RID: 7683
	public global::ItemDefinition experimentResource;

	// Token: 0x04001E04 RID: 7684
	public global::TechTreeData[] techTrees;

	// Token: 0x04001E05 RID: 7685
	public static global::ItemDefinition blueprintBaseDef;

	// Token: 0x04001E06 RID: 7686
	private global::ItemDefinition pendingBlueprint;

	// Token: 0x04001E07 RID: 7687
	private bool creatingBlueprint;
}
