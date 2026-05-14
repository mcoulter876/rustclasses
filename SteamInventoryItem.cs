using System;
using UnityEngine;

// Token: 0x02000FE5 RID: 4069
[CreateAssetMenu(menuName = "Rust/Skins/Inventory Item")]
public class SteamInventoryItem : ScriptableObject
{
	// Token: 0x1700084A RID: 2122
	// (get) Token: 0x060069DE RID: 27102 RVA: 0x002688B0 File Offset: 0x00266AB0
	public global::ItemDefinition itemDefinition
	{
		get
		{
			return global::ItemManager.FindItemDefinition(this.itemname);
		}
	}

	// Token: 0x060069DF RID: 27103 RVA: 0x002688C0 File Offset: 0x00266AC0
	public virtual bool HasUnlocked(ulong playerId)
	{
		if (this.DlcItem != null && this.DlcItem.HasLicense(playerId))
		{
			return true;
		}
		if (this.UnlockedViaSteamItem != null)
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(playerId);
			if (basePlayer != null && basePlayer.blueprints.CheckSkinOwnership(this.UnlockedViaSteamItem.id, basePlayer.userID))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04005A63 RID: 23139
	public int id;

	// Token: 0x04005A64 RID: 23140
	public Sprite icon;

	// Token: 0x04005A65 RID: 23141
	public Translate.Phrase displayName;

	// Token: 0x04005A66 RID: 23142
	public Translate.Phrase displayDescription;

	// Token: 0x04005A67 RID: 23143
	[Tooltip("Images to show on the Steam store page for this item. Should all be square and hosted on https://files.facepunch.com/")]
	public string[] storeImages = Array.Empty<string>();

	// Token: 0x04005A68 RID: 23144
	[Header("Steam Inventory")]
	public global::SteamInventoryItem.Category category;

	// Token: 0x04005A69 RID: 23145
	public global::SteamInventoryItem.SubCategory subcategory;

	// Token: 0x04005A6A RID: 23146
	public global::SteamInventoryCategory steamCategory;

	// Token: 0x04005A6B RID: 23147
	[Tooltip("If true then this item will be placed under the Limited tab, otherwise it goes under General.")]
	public bool isLimitedTimeOffer = true;

	// Token: 0x04005A6C RID: 23148
	[Tooltip("Stop this item being broken down into cloth etc")]
	public bool PreventBreakingDown;

	// Token: 0x04005A6D RID: 23149
	[Tooltip("Set to true to allow players to delete the item from their inventory")]
	public bool IsTwitchDrop;

	// Token: 0x04005A6E RID: 23150
	[Header("Meta")]
	public string itemname;

	// Token: 0x04005A6F RID: 23151
	public ulong workshopID;

	// Token: 0x04005A70 RID: 23152
	public global::SteamDLCItem DlcItem;

	// Token: 0x04005A71 RID: 23153
	[Tooltip("Does nothing currently")]
	public bool forceCraftableItemDesc;

	// Token: 0x04005A72 RID: 23154
	[Tooltip("If enabled the item store will not show this as a 3d model")]
	public bool forceDisableTurntableInItemStore;

	// Token: 0x04005A73 RID: 23155
	[Tooltip("If the player owns this steam item, we will consider ourselves unlocked")]
	public global::SteamInventoryItem UnlockedViaSteamItem;

	// Token: 0x02000FE6 RID: 4070
	public enum Category
	{
		// Token: 0x04005A75 RID: 23157
		None,
		// Token: 0x04005A76 RID: 23158
		Clothing,
		// Token: 0x04005A77 RID: 23159
		Weapon,
		// Token: 0x04005A78 RID: 23160
		Decoration,
		// Token: 0x04005A79 RID: 23161
		Crate,
		// Token: 0x04005A7A RID: 23162
		Resource
	}

	// Token: 0x02000FE7 RID: 4071
	public enum SubCategory
	{
		// Token: 0x04005A7C RID: 23164
		None,
		// Token: 0x04005A7D RID: 23165
		Shirt,
		// Token: 0x04005A7E RID: 23166
		Pants,
		// Token: 0x04005A7F RID: 23167
		Jacket,
		// Token: 0x04005A80 RID: 23168
		Hat,
		// Token: 0x04005A81 RID: 23169
		Mask,
		// Token: 0x04005A82 RID: 23170
		Footwear,
		// Token: 0x04005A83 RID: 23171
		Weapon,
		// Token: 0x04005A84 RID: 23172
		Misc,
		// Token: 0x04005A85 RID: 23173
		Crate,
		// Token: 0x04005A86 RID: 23174
		Resource,
		// Token: 0x04005A87 RID: 23175
		CrateUncraftable
	}
}
