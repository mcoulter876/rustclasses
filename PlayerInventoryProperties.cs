using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000FD1 RID: 4049
[CreateAssetMenu(menuName = "Rust/Player/Player Inventory Properties")]
public class PlayerInventoryProperties : global::BaseScriptableObject
{
	// Token: 0x060069B1 RID: 27057 RVA: 0x00267BB0 File Offset: 0x00265DB0
	public void GiveToPlayer(global::BasePlayer player)
	{
		global::PlayerInventoryProperties.<>c__DisplayClass13_0 CS$<>8__locals1;
		CS$<>8__locals1.player = player;
		if (CS$<>8__locals1.player == null)
		{
			return;
		}
		global::HumanNPC humanNPC = CS$<>8__locals1.player as global::HumanNPC;
		if (humanNPC != null && this.DeathIconPrefab.isValid)
		{
			humanNPC.DeathIconOverride = this.DeathIconPrefab;
		}
		if (this.giveBase != null)
		{
			this.giveBase.GiveToPlayer(CS$<>8__locals1.player);
		}
		if (this.belt != null && this.belt.Count > 0)
		{
			if (this.StripBelt)
			{
				CS$<>8__locals1.player.inventory.containerBelt.Clear();
			}
			foreach (global::PlayerInventoryProperties.ItemAmountSkinned toCreate in this.belt)
			{
				global::PlayerInventoryProperties.<GiveToPlayer>g__CreateItem|13_0(toCreate, CS$<>8__locals1.player.inventory.containerBelt, ref CS$<>8__locals1);
			}
		}
		if (this.main != null && this.main.Count > 0)
		{
			if (this.StripMain)
			{
				CS$<>8__locals1.player.inventory.containerMain.Clear();
			}
			foreach (global::PlayerInventoryProperties.ItemAmountSkinned toCreate2 in this.main)
			{
				global::PlayerInventoryProperties.<GiveToPlayer>g__CreateItem|13_0(toCreate2, CS$<>8__locals1.player.inventory.containerMain, ref CS$<>8__locals1);
			}
		}
		if (this.wear != null && this.wear.Count > 0)
		{
			if (this.StripWear)
			{
				CS$<>8__locals1.player.inventory.containerWear.Clear();
			}
			foreach (global::PlayerInventoryProperties.ItemAmountSkinned toCreate3 in this.wear)
			{
				global::PlayerInventoryProperties.<GiveToPlayer>g__CreateItem|13_0(toCreate3, CS$<>8__locals1.player.inventory.containerWear, ref CS$<>8__locals1);
			}
		}
	}

	// Token: 0x060069B2 RID: 27058 RVA: 0x00267DAC File Offset: 0x00265FAC
	public static global::PlayerInventoryProperties GetInventoryConfig(string name)
	{
		if (global::PlayerInventoryProperties.allInventories == null)
		{
			global::PlayerInventoryProperties.allInventories = FileSystem.LoadAll<global::PlayerInventoryProperties>("assets/content/properties/playerinventory", "");
			Debug.Log(string.Format("Found {0} inventories", global::PlayerInventoryProperties.allInventories.Length));
		}
		if (global::PlayerInventoryProperties.allInventories != null)
		{
			foreach (global::PlayerInventoryProperties playerInventoryProperties in global::PlayerInventoryProperties.allInventories)
			{
				if (playerInventoryProperties.niceName.ToLower() == name.ToLower())
				{
					return playerInventoryProperties;
				}
			}
		}
		return null;
	}

	// Token: 0x060069B4 RID: 27060 RVA: 0x00267E58 File Offset: 0x00266058
	[CompilerGenerated]
	internal static void <GiveToPlayer>g__CreateItem|13_0(global::PlayerInventoryProperties.ItemAmountSkinned toCreate, global::ItemContainer destination, ref global::PlayerInventoryProperties.<>c__DisplayClass13_0 A_2)
	{
		global::Item item;
		if (toCreate.blueprint)
		{
			item = global::ItemManager.Create(global::ItemManager.blueprintBaseDef, 1, 0UL, true);
			item.blueprintTarget = ((toCreate.itemDef.isRedirectOf != null) ? toCreate.itemDef.isRedirectOf.itemid : toCreate.itemDef.itemid);
		}
		else
		{
			item = global::ItemManager.Create(toCreate.itemDef, (int)toCreate.amount, toCreate.skinOverride, true);
		}
		A_2.player.inventory.GiveItem(item, destination, global::GiveItemOptions.None);
	}

	// Token: 0x040059CF RID: 22991
	public string niceName;

	// Token: 0x040059D0 RID: 22992
	public int order = 100;

	// Token: 0x040059D1 RID: 22993
	public global::PlayerInventoryProperties.LoadoutCategory category = global::PlayerInventoryProperties.LoadoutCategory.Other;

	// Token: 0x040059D2 RID: 22994
	public List<global::PlayerInventoryProperties.ItemAmountSkinned> belt;

	// Token: 0x040059D3 RID: 22995
	public List<global::PlayerInventoryProperties.ItemAmountSkinned> main;

	// Token: 0x040059D4 RID: 22996
	public List<global::PlayerInventoryProperties.ItemAmountSkinned> wear;

	// Token: 0x040059D5 RID: 22997
	public global::GameObjectRef DeathIconPrefab;

	// Token: 0x040059D6 RID: 22998
	public bool StripBelt = true;

	// Token: 0x040059D7 RID: 22999
	public global::PlayerInventoryProperties giveBase;

	// Token: 0x040059D8 RID: 23000
	public bool StripMain = true;

	// Token: 0x040059D9 RID: 23001
	public bool StripWear = true;

	// Token: 0x040059DA RID: 23002
	private static global::PlayerInventoryProperties[] allInventories;

	// Token: 0x02000FD2 RID: 4050
	[Serializable]
	public class ItemAmountSkinned : global::ItemAmount
	{
		// Token: 0x060069B5 RID: 27061 RVA: 0x00267EE4 File Offset: 0x002660E4
		public ItemAmountSkinned() : base(null, 0f)
		{
		}

		// Token: 0x040059DB RID: 23003
		public ulong skinOverride;

		// Token: 0x040059DC RID: 23004
		public bool blueprint;
	}

	// Token: 0x02000FD3 RID: 4051
	public enum LoadoutCategory
	{
		// Token: 0x040059DE RID: 23006
		Tiers,
		// Token: 0x040059DF RID: 23007
		NPCs,
		// Token: 0x040059E0 RID: 23008
		Other
	}
}
