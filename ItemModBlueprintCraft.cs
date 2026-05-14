using System;
using UnityEngine;

// Token: 0x02000C20 RID: 3104
public class ItemModBlueprintCraft : global::ItemMod
{
	// Token: 0x06005B4D RID: 23373 RVA: 0x00205AA4 File Offset: 0x00203CA4
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (item.GetOwnerPlayer() != player)
		{
			return;
		}
		if (command == "craft")
		{
			if (!item.IsBlueprint())
			{
				return;
			}
			if (!player.inventory.crafting.CanCraft(item.blueprintTargetDef.Blueprint, 1, false))
			{
				return;
			}
			global::Item fromTempBlueprint = item;
			if (item.amount > 1)
			{
				fromTempBlueprint = item.SplitItem(1);
			}
			player.inventory.crafting.CraftItem(item.blueprintTargetDef.Blueprint, player, null, 1, 0, fromTempBlueprint, false);
			if (this.successEffect.isValid)
			{
				global::Effect.server.Run(this.successEffect.resourcePath, player.eyes.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			}
		}
		if (command == "craft_all")
		{
			if (!item.IsBlueprint())
			{
				return;
			}
			if (!player.inventory.crafting.CanCraft(item.blueprintTargetDef.Blueprint, item.amount, false))
			{
				return;
			}
			player.inventory.crafting.CraftItem(item.blueprintTargetDef.Blueprint, player, null, item.amount, 0, item, false);
			if (this.successEffect.isValid)
			{
				global::Effect.server.Run(this.successEffect.resourcePath, player.eyes.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			}
		}
	}

	// Token: 0x04004964 RID: 18788
	public static readonly Translate.Phrase CraftItemTitle = new Translate.Phrase("craft_item", "Craft");

	// Token: 0x04004965 RID: 18789
	public static readonly Translate.Phrase CraftItemDesc = new Translate.Phrase("craft_item_desc", "Create the item the blueprint is referring to");

	// Token: 0x04004966 RID: 18790
	public static readonly Translate.Phrase CraftAllTitle = new Translate.Phrase("craft_all", "Craft All");

	// Token: 0x04004967 RID: 18791
	public static readonly Translate.Phrase CraftAllDesc = new Translate.Phrase("craft_all_desc", "Craft all available blueprints into items");

	// Token: 0x04004968 RID: 18792
	public global::GameObjectRef successEffect;
}
