using System;
using System.Linq;
using ConVar;
using Rust;
using UnityEngine;

// Token: 0x02000FC7 RID: 4039
[CreateAssetMenu(menuName = "Rust/Loot Spawn")]
public class LootSpawn : ScriptableObject
{
	// Token: 0x06006988 RID: 27016 RVA: 0x00266B20 File Offset: 0x00264D20
	public bool HasAnySpawns()
	{
		this.EnsureFilterUpdated();
		return this.allowedSubSpawn.Length != 0 || this.allowedItems.Length != 0;
	}

	// Token: 0x06006989 RID: 27017 RVA: 0x00266B40 File Offset: 0x00264D40
	public void ClearCache()
	{
		this.allowedItems = null;
		this.allowedSubSpawn = null;
		if (this.subSpawn != null)
		{
			global::LootSpawn.Entry[] array = this.subSpawn;
			for (int i = 0; i < array.Length; i++)
			{
				global::LootSpawn category = array[i].category;
				if (category != null)
				{
					category.ClearCache();
				}
			}
		}
	}

	// Token: 0x0600698A RID: 27018 RVA: 0x00266B90 File Offset: 0x00264D90
	private void EnsureFilterUpdated()
	{
		bool flag = this.era != ConVar.Server.Era;
		bool flag2 = this.lastGameModeFilterApplied != global::BaseGameMode.GetActiveGameModeId(true);
		if (!flag && !flag2 && this.allowedSubSpawn != null)
		{
			return;
		}
		this.era = ConVar.Server.Era;
		this.lastGameModeFilterApplied = global::BaseGameMode.GetActiveGameModeId(true);
		global::LootSpawn.Entry[] array = this.subSpawn;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].category.EnsureFilterUpdated();
		}
		if (this.subSpawn == null || this.subSpawn.Length == 0)
		{
			this.allowedSubSpawn = Array.Empty<global::LootSpawn.Entry>();
		}
		else
		{
			this.allowedSubSpawn = (from x in this.subSpawn
			where x.category.HasAnySpawns() && (x.restrictedEras == null || x.restrictedEras.Length == 0 || Array.IndexOf<Era>(x.restrictedEras, ConVar.Server.Era) != -1)
			select x).ToArray<global::LootSpawn.Entry>();
		}
		if (this.items == null || this.items.Length == 0)
		{
			this.allowedItems = Array.Empty<global::ItemAmountRanged>();
			return;
		}
		this.allowedItems = (from x in this.items
		where x.itemDef.IsAllowed(EraRestriction.Loot)
		select x).ToArray<global::ItemAmountRanged>();
	}

	// Token: 0x0600698B RID: 27019 RVA: 0x00266CB0 File Offset: 0x00264EB0
	public global::ItemDefinition GetBlueprintBaseDef()
	{
		return global::ItemManager.FindItemDefinition("blueprintbase");
	}

	// Token: 0x0600698C RID: 27020 RVA: 0x00266CBC File Offset: 0x00264EBC
	public void SpawnIntoContainer(global::ItemContainer container, global::ItemOwnershipShare ownership = default(global::ItemOwnershipShare), global::ItemContainer fallbackContainer = null)
	{
		this.EnsureFilterUpdated();
		if (this.allowedSubSpawn != null && this.allowedSubSpawn.Length != 0)
		{
			this.SubCategoryIntoContainer(container, ownership, fallbackContainer);
			return;
		}
		if (this.allowedItems != null)
		{
			foreach (global::ItemAmountRanged itemAmountRanged in this.allowedItems)
			{
				if (itemAmountRanged != null)
				{
					global::Item item2;
					if (itemAmountRanged.itemDef.spawnAsBlueprint)
					{
						global::ItemDefinition blueprintBaseDef = this.GetBlueprintBaseDef();
						if (blueprintBaseDef == null)
						{
							goto IL_125;
						}
						global::Item item = global::ItemManager.Create(blueprintBaseDef, 1, 0UL, true);
						item.blueprintTarget = itemAmountRanged.itemDef.itemid;
						item2 = item;
					}
					else
					{
						item2 = global::ItemManager.CreateByItemID(itemAmountRanged.itemid, (int)itemAmountRanged.GetAmount(), 0UL);
					}
					if (item2 != null)
					{
						item2.OnVirginSpawn(null);
						if (ownership.IsValid())
						{
							item2.SetItemOwnership(ownership.username, ownership.reason);
						}
						if (!item2.MoveToContainer(container, -1, true, false, null, true) && (fallbackContainer == null || !item2.MoveToContainer(fallbackContainer, -1, true, false, null, true)))
						{
							if (container.playerOwner)
							{
								item2.Drop(container.playerOwner.GetDropPosition(), container.playerOwner.GetDropVelocity(), default(Quaternion));
							}
							else
							{
								item2.Remove(0f);
							}
						}
					}
				}
				IL_125:;
			}
		}
	}

	// Token: 0x0600698D RID: 27021 RVA: 0x00266DFC File Offset: 0x00264FFC
	private void SubCategoryIntoContainer(global::ItemContainer container, global::ItemOwnershipShare ownership = default(global::ItemOwnershipShare), global::ItemContainer fallbackContainer = null)
	{
		int num = this.allowedSubSpawn.Sum((global::LootSpawn.Entry x) => x.weight + x.RuntimeWeightBonus());
		int num2 = UnityEngine.Random.Range(0, num);
		for (int i = 0; i < this.allowedSubSpawn.Length; i++)
		{
			if (!(this.allowedSubSpawn[i].category == null))
			{
				num -= this.allowedSubSpawn[i].weight + this.allowedSubSpawn[i].RuntimeWeightBonus();
				if (num2 >= num)
				{
					for (int j = 0; j < 1 + this.allowedSubSpawn[i].extraSpawns; j++)
					{
						this.allowedSubSpawn[i].category.SpawnIntoContainer(container, ownership, fallbackContainer);
					}
					return;
				}
			}
		}
		string text = (container.entityOwner != null) ? container.entityOwner.name : "Unknown";
		Debug.LogWarning(string.Format("SubCategoryIntoContainer for loot '{0}' for entity '{1}' ended with randomWeight ({2}) < totalWeight ({3}). This should never happen! ", new object[]
		{
			base.name,
			text,
			num2,
			num
		}), this);
	}

	// Token: 0x04005991 RID: 22929
	public global::ItemAmountRanged[] items;

	// Token: 0x04005992 RID: 22930
	public global::LootSpawn.Entry[] subSpawn;

	// Token: 0x04005993 RID: 22931
	[NonSerialized]
	private global::LootSpawn.Entry[] allowedSubSpawn;

	// Token: 0x04005994 RID: 22932
	[NonSerialized]
	private global::ItemAmountRanged[] allowedItems;

	// Token: 0x04005995 RID: 22933
	private Era era;

	// Token: 0x04005996 RID: 22934
	private uint lastGameModeFilterApplied;

	// Token: 0x02000FC8 RID: 4040
	[Serializable]
	public struct Entry
	{
		// Token: 0x0600698F RID: 27023 RVA: 0x00266F34 File Offset: 0x00265134
		public int RuntimeWeightBonus()
		{
			global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
			return ((activeGameMode != null) ? new int?(activeGameMode.GetLootWeightModifier(this.GetWeightBonusItem())) : null).GetValueOrDefault();
		}

		// Token: 0x06006990 RID: 27024 RVA: 0x00266F70 File Offset: 0x00265170
		public global::ItemDefinition GetWeightBonusItem()
		{
			if (this.category.allowedItems.Length == 1)
			{
				return this.category.allowedItems[0].itemDef;
			}
			return null;
		}

		// Token: 0x04005997 RID: 22935
		[Tooltip("If this category is chosen, we will spawn 1+ this amount")]
		public int extraSpawns;

		// Token: 0x04005998 RID: 22936
		[Tooltip("If a subcategory exists we'll choose from there instead of any items specified")]
		public global::LootSpawn category;

		// Token: 0x04005999 RID: 22937
		[Tooltip("The higher this number, the more likely this will be chosen")]
		public int weight;

		// Token: 0x0400599A RID: 22938
		[Tooltip("Adding eras to this list will restrict the loot table to only work in these eras")]
		public Era[] restrictedEras;
	}
}
