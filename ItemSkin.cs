using System;
using Rust.Workshop;
using UnityEngine;

// Token: 0x02000FC4 RID: 4036
[CreateAssetMenu(menuName = "Rust/Skins/ItemSkin")]
public class ItemSkin : global::SteamInventoryItem
{
	// Token: 0x0600697F RID: 27007 RVA: 0x00266884 File Offset: 0x00264A84
	public void ApplySkin(GameObject obj)
	{
		if (this.Skinnable == null)
		{
			return;
		}
		Skin.Apply(obj, this.Skinnable, this.Materials);
	}

	// Token: 0x06006980 RID: 27008 RVA: 0x002668A8 File Offset: 0x00264AA8
	public override bool HasUnlocked(ulong playerId)
	{
		if (this.UnlockedByDefault)
		{
			return true;
		}
		if (this.Redirect != null && this.Redirect.isRedirectOf != null && this.Redirect.isRedirectOf.steamItem != null)
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(playerId);
			if (basePlayer != null && basePlayer.blueprints.CheckSkinOwnership(this.Redirect.isRedirectOf.steamItem.id, basePlayer.userID))
			{
				return true;
			}
		}
		return base.HasUnlocked(playerId);
	}

	// Token: 0x04005985 RID: 22917
	public Skinnable Skinnable;

	// Token: 0x04005986 RID: 22918
	public Material[] Materials;

	// Token: 0x04005987 RID: 22919
	[Tooltip("If set, whenever we make an item with this skin, we'll spawn this item without a skin instead")]
	public global::ItemDefinition Redirect;

	// Token: 0x04005988 RID: 22920
	[Tooltip("(overriden by Redirect) If set, this is the icon that will be used in-game (spray can, crafting menu, repair bench). Allows you to have different icons for the store and in-game (see halloween wallpapers as an example)")]
	public Sprite inGameIcon;

	// Token: 0x04005989 RID: 22921
	public bool UnlockedByDefault;
}
