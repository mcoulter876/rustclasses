using System;
using ConVar;
using Facepunch.Rust;
using Oxide.Core;
using Rust;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000893 RID: 2195
public class LootContainer : global::StorageContainer
{
	// Token: 0x17000598 RID: 1432
	// (get) Token: 0x06004A53 RID: 19027 RVA: 0x001B19C4 File Offset: 0x001AFBC4
	public bool shouldRefreshContents
	{
		get
		{
			return this.minSecondsBetweenRefresh > 0f && this.maxSecondsBetweenRefresh > 0f;
		}
	}

	// Token: 0x06004A54 RID: 19028 RVA: 0x001B19E4 File Offset: 0x001AFBE4
	public override void ResetState()
	{
		this.FirstLooterId = 0UL;
		base.ResetState();
	}

	// Token: 0x06004A55 RID: 19029 RVA: 0x001B19F4 File Offset: 0x001AFBF4
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.initialLootSpawn)
		{
			this.SpawnLoot();
		}
		if (this.BlockPlayerItemInput && !Rust.Application.isLoadingSave && base.inventory != null)
		{
			base.inventory.SetFlag(global::ItemContainer.Flag.NoItemInput, true);
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved6, global::PlayerInventory.IsBirthday(), false, true);
		NavMeshObstacle navMeshObstacle;
		if (ConVar.Debugging.disableLootNavObstaclesInDeepSea && global::DeepSeaManager.IsInsideDeepSea(this) && base.TryGetComponent<NavMeshObstacle>(out navMeshObstacle))
		{
			navMeshObstacle.carving = false;
		}
	}

	// Token: 0x06004A56 RID: 19030 RVA: 0x001B1A70 File Offset: 0x001AFC70
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		if (!added)
		{
			this.HasBeenLooted = true;
		}
	}

	// Token: 0x06004A57 RID: 19031 RVA: 0x001B1A84 File Offset: 0x001AFC84
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this.BlockPlayerItemInput && base.inventory != null)
		{
			base.inventory.SetFlag(global::ItemContainer.Flag.NoItemInput, true);
		}
	}

	// Token: 0x06004A58 RID: 19032 RVA: 0x001B1AB0 File Offset: 0x001AFCB0
	public virtual void SpawnLoot()
	{
		if (base.inventory == null)
		{
			Debug.Log("CONTACT DEVELOPERS! LootContainer::PopulateLoot has null inventory!!!");
			return;
		}
		base.inventory.Clear();
		global::ItemManager.DoRemoves(false);
		if (Interface.CallHook("OnLootSpawn", this) != null)
		{
			return;
		}
		this.PopulateLoot();
		if (this.shouldRefreshContents)
		{
			base.Invoke(new Action(this.SpawnLoot), UnityEngine.Random.Range(this.minSecondsBetweenRefresh, this.maxSecondsBetweenRefresh));
		}
	}

	// Token: 0x06004A59 RID: 19033 RVA: 0x001B1B24 File Offset: 0x001AFD24
	public int ScoreForRarity(Rarity rarity)
	{
		switch (rarity)
		{
		case Rarity.Common:
			return 1;
		case Rarity.Uncommon:
			return 2;
		case Rarity.Rare:
			return 3;
		case Rarity.VeryRare:
			return 4;
		default:
			return 5000;
		}
	}

	// Token: 0x06004A5A RID: 19034 RVA: 0x001B1B50 File Offset: 0x001AFD50
	public virtual void PopulateLoot()
	{
		if (this.LootSpawnSlots.Length != 0)
		{
			foreach (global::LootContainer.LootSpawnSlot lootSpawnSlot in this.LootSpawnSlots)
			{
				if (lootSpawnSlot.eras == null || lootSpawnSlot.eras.Length == 0 || Array.IndexOf<Era>(lootSpawnSlot.eras, ConVar.Server.Era) != -1)
				{
					for (int j = 0; j < lootSpawnSlot.numberToSpawn; j++)
					{
						if (UnityEngine.Random.Range(0f, 1f) <= lootSpawnSlot.probability)
						{
							lootSpawnSlot.definition.SpawnIntoContainer(base.inventory, default(global::ItemOwnershipShare), null);
						}
					}
				}
			}
		}
		else if (this.lootDefinition != null)
		{
			for (int k = 0; k < this.maxDefinitionsToSpawn; k++)
			{
				this.lootDefinition.SpawnIntoContainer(base.inventory, default(global::ItemOwnershipShare), null);
			}
		}
		if (this.SpawnType == global::LootContainer.spawnType.ROADSIDE || this.SpawnType == global::LootContainer.spawnType.TOWN)
		{
			foreach (global::Item item in base.inventory.itemList)
			{
				if (item.hasCondition)
				{
					item.condition = UnityEngine.Random.Range(item.info.condition.foundCondition.fractionMin, item.info.condition.foundCondition.fractionMax) * item.info.condition.max;
				}
			}
		}
		this.GenerateScrap();
		this.HasBeenLooted = false;
	}

	// Token: 0x06004A5B RID: 19035 RVA: 0x001B1CEC File Offset: 0x001AFEEC
	public void GenerateScrap()
	{
		if (this.scrapAmount <= 0)
		{
			return;
		}
		if (global::LootContainer.scrapDef == null)
		{
			global::LootContainer.scrapDef = global::ItemManager.FindItemDefinition("scrap");
		}
		int num = this.scrapAmount;
		if (num > 0)
		{
			global::Item item = global::ItemManager.Create(global::LootContainer.scrapDef, num, 0UL, true);
			if (!item.MoveToContainer(base.inventory, -1, true, false, null, true))
			{
				item.Drop(base.transform.position, this.GetInheritedDropVelocity(), default(Quaternion));
			}
		}
	}

	// Token: 0x06004A5C RID: 19036 RVA: 0x001B1D70 File Offset: 0x001AFF70
	public override void DropBonusItems(global::BaseEntity initiator, global::ItemContainer container)
	{
		base.DropBonusItems(initiator, container);
		if (initiator == null || container == null)
		{
			return;
		}
		global::BasePlayer basePlayer = initiator as global::BasePlayer;
		if (basePlayer == null)
		{
			return;
		}
		if (this.scrapAmount > 0 && global::LootContainer.scrapDef != null)
		{
			float num = (basePlayer.modifiers != null) ? (1f + basePlayer.modifiers.GetValue(global::Modifier.ModifierType.Scrap_Yield, 0f)) : 0f;
			if (num > 1f)
			{
				float num2 = basePlayer.modifiers.GetVariableValue(global::Modifier.ModifierType.Scrap_Yield, 0f);
				float num3 = Mathf.Max((float)this.scrapAmount * num - (float)this.scrapAmount, 0f);
				num2 += num3;
				int num4 = 0;
				if (num2 >= 1f)
				{
					num4 = (int)num2;
					num2 -= (float)num4;
				}
				basePlayer.modifiers.SetVariableValue(global::Modifier.ModifierType.Scrap_Yield, num2);
				if (num4 > 0)
				{
					global::Item item = global::ItemManager.Create(global::LootContainer.scrapDef, num4, 0UL, true);
					if (item != null)
					{
						if (Interface.CallHook("OnBonusItemDrop", item, basePlayer, container) != null)
						{
							return;
						}
						(item.Drop(this.GetDropPosition() + new Vector3(0f, 0.5f, 0f), this.GetInheritedDropVelocity(), default(Quaternion)) as global::DroppedItem).DropReason = global::DroppedItem.DropReasonEnum.Loot;
						Interface.CallHook("OnBonusItemDropped", item, basePlayer, container);
					}
				}
			}
		}
	}

	// Token: 0x06004A5D RID: 19037 RVA: 0x001B1EC8 File Offset: 0x001B00C8
	public override bool OnStartBeingLooted(global::BasePlayer player)
	{
		if (this.FirstLooterId == 0UL && !player.isInvisible)
		{
			this.FirstLooterId = player.userID;
			Facepunch.Rust.Analytics.Azure.OnFirstLooted(this, player);
			if (this.clanScoreEventForFirstLooter != ClanScoreEventType.Invalid)
			{
				player.AddClanScore(this.clanScoreEventForFirstLooter, 1, null, null, null, null);
			}
			if (base.inventory != null && base.inventory.itemList != null)
			{
				foreach (global::Item item in base.inventory.itemList)
				{
					if (item != null)
					{
						item.SetItemOwnership(player, global::ItemOwnershipPhrases.LootedPhrase);
					}
				}
			}
		}
		return base.OnStartBeingLooted(player);
	}

	// Token: 0x06004A5E RID: 19038 RVA: 0x001B1F90 File Offset: 0x001B0190
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		base.PlayerStoppedLooting(player);
		if (this.destroyOnEmpty && (base.inventory == null || base.inventory.itemList == null || base.inventory.itemList.Count == 0))
		{
			base.Kill(global::BaseNetworkable.DestroyMode.Gib);
		}
	}

	// Token: 0x06004A5F RID: 19039 RVA: 0x001B1FD0 File Offset: 0x001B01D0
	public void RemoveMe()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x06004A60 RID: 19040 RVA: 0x001B1FDC File Offset: 0x001B01DC
	public override bool ShouldDropItemsIndividually()
	{
		return true;
	}

	// Token: 0x06004A61 RID: 19041 RVA: 0x001B1FE0 File Offset: 0x001B01E0
	public override void DropItems(global::BaseEntity initiator = null)
	{
		global::BasePlayer basePlayer = initiator as global::BasePlayer;
		if (basePlayer != null)
		{
			foreach (global::Item item in base.inventory.itemList)
			{
				if (item != null)
				{
					item.SetItemOwnership(basePlayer, global::ItemOwnershipPhrases.LootedPhrase);
				}
			}
		}
		base.DropItems(initiator);
	}

	// Token: 0x06004A62 RID: 19042 RVA: 0x001B2054 File Offset: 0x001B0254
	public override void OnDied(global::HitInfo info)
	{
		if (info != null)
		{
			Facepunch.Rust.Analytics.Azure.OnLootContainerDestroyed(this, info.InitiatorPlayer, info.Weapon);
		}
		base.OnDied(info);
		if (info != null && info.InitiatorPlayer != null && !string.IsNullOrEmpty(this.deathStat))
		{
			info.InitiatorPlayer.stats.Add(this.deathStat, 1, global::Stats.Life);
		}
	}

	// Token: 0x06004A63 RID: 19043 RVA: 0x001B20B4 File Offset: 0x001B02B4
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
	}

	// Token: 0x06004A64 RID: 19044 RVA: 0x001B20C0 File Offset: 0x001B02C0
	public override void InitShared()
	{
		base.InitShared();
	}

	// Token: 0x040036CD RID: 14029
	public bool destroyOnEmpty = true;

	// Token: 0x040036CE RID: 14030
	public global::LootSpawn lootDefinition;

	// Token: 0x040036CF RID: 14031
	public int maxDefinitionsToSpawn;

	// Token: 0x040036D0 RID: 14032
	public float minSecondsBetweenRefresh = 3600f;

	// Token: 0x040036D1 RID: 14033
	public float maxSecondsBetweenRefresh = 7200f;

	// Token: 0x040036D2 RID: 14034
	public bool initialLootSpawn = true;

	// Token: 0x040036D3 RID: 14035
	public float xpLootedScale = 1f;

	// Token: 0x040036D4 RID: 14036
	public float xpDestroyedScale = 1f;

	// Token: 0x040036D5 RID: 14037
	public bool BlockPlayerItemInput;

	// Token: 0x040036D6 RID: 14038
	public int scrapAmount;

	// Token: 0x040036D7 RID: 14039
	public string deathStat = "";

	// Token: 0x040036D8 RID: 14040
	public global::LootContainer.LootSpawnSlot[] LootSpawnSlots;

	// Token: 0x040036D9 RID: 14041
	public global::LootContainer.spawnType SpawnType;

	// Token: 0x040036DA RID: 14042
	public ClanScoreEventType clanScoreEventForFirstLooter = ClanScoreEventType.Invalid;

	// Token: 0x040036DB RID: 14043
	[NonSerialized]
	public bool HasBeenLooted;

	// Token: 0x040036DC RID: 14044
	[NonSerialized]
	public ulong FirstLooterId;

	// Token: 0x040036DD RID: 14045
	private static global::ItemDefinition scrapDef;

	// Token: 0x02000894 RID: 2196
	public enum spawnType
	{
		// Token: 0x040036DF RID: 14047
		GENERIC,
		// Token: 0x040036E0 RID: 14048
		PLAYER,
		// Token: 0x040036E1 RID: 14049
		TOWN,
		// Token: 0x040036E2 RID: 14050
		AIRDROP,
		// Token: 0x040036E3 RID: 14051
		CRASHSITE,
		// Token: 0x040036E4 RID: 14052
		ROADSIDE
	}

	// Token: 0x02000895 RID: 2197
	[Serializable]
	public struct LootSpawnSlot
	{
		// Token: 0x040036E5 RID: 14053
		public global::LootSpawn definition;

		// Token: 0x040036E6 RID: 14054
		public int numberToSpawn;

		// Token: 0x040036E7 RID: 14055
		public float probability;

		// Token: 0x040036E8 RID: 14056
		public string onlyWithLoadoutNamed;

		// Token: 0x040036E9 RID: 14057
		public Era[] eras;
	}
}
