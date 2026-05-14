using System;
using UnityEngine;

// Token: 0x02000C5F RID: 3167
public class ItemModReveal : global::ItemMod
{
	// Token: 0x06005C00 RID: 23552 RVA: 0x00208F60 File Offset: 0x00207160
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (command == "reveal")
		{
			if (item.amount < this.numForReveal)
			{
				return;
			}
			int position = item.position;
			item.UseItem(this.numForReveal);
			global::Item item2 = null;
			if (this.revealedItemOverride)
			{
				item2 = global::ItemManager.Create(this.revealedItemOverride, this.revealedItemAmount, 0UL, true);
			}
			if (item2 != null && !item2.MoveToContainer(player.inventory.containerMain, (item.amount == 0) ? position : -1, true, false, null, true))
			{
				item2.Drop(player.GetDropPosition(), player.GetDropVelocity(), default(Quaternion));
			}
			if (this.successEffect.isValid)
			{
				global::Effect.server.Run(this.successEffect.resourcePath, player.eyes.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			}
		}
	}

	// Token: 0x04004A3A RID: 19002
	public static readonly Translate.Phrase RevealItemTitle = new Translate.Phrase("reveal_item", "Reveal BP");

	// Token: 0x04004A3B RID: 19003
	public static readonly Translate.Phrase RevealItemDesc = new Translate.Phrase("reveal_item_desc", "Reveal blueprint");

	// Token: 0x04004A3C RID: 19004
	public int numForReveal = 10;

	// Token: 0x04004A3D RID: 19005
	public global::ItemDefinition revealedItemOverride;

	// Token: 0x04004A3E RID: 19006
	public int revealedItemAmount = 1;

	// Token: 0x04004A3F RID: 19007
	public global::LootSpawn revealList;

	// Token: 0x04004A40 RID: 19008
	public global::GameObjectRef successEffect;
}
