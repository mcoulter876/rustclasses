using System;
using UnityEngine;

// Token: 0x02000424 RID: 1060
public class ItemModWrap : global::ItemMod
{
	// Token: 0x0600376B RID: 14187 RVA: 0x0015D084 File Offset: 0x0015B284
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (command == "wrap")
		{
			if (item.amount <= 0)
			{
				return;
			}
			global::Item slot = item.contents.GetSlot(0);
			if (slot == null)
			{
				return;
			}
			int position = item.position;
			global::ItemContainer parent = item.parent;
			item.RemoveFromContainer();
			global::Item item2 = global::ItemManager.Create(this.wrappedDefinition, 1, 0UL, true);
			item2.SetItemOwnership(player, global::ItemOwnershipPhrases.Wrap);
			slot.MoveToContainer(item2.contents, -1, true, false, null, true);
			item2.MoveToContainer(parent, position, true, false, null, true);
			item.Remove(0f);
			if (this.successEffect.isValid)
			{
				global::Effect.server.Run(this.successEffect.resourcePath, player.eyes.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			}
		}
	}

	// Token: 0x04002354 RID: 9044
	public global::GameObjectRef successEffect;

	// Token: 0x04002355 RID: 9045
	public global::ItemDefinition wrappedDefinition;

	// Token: 0x04002356 RID: 9046
	public static Translate.Phrase wrap_gift = new Translate.Phrase("wrap_gift", "Wrap Gift");

	// Token: 0x04002357 RID: 9047
	public static Translate.Phrase wrap_gift_desc = new Translate.Phrase("wrap_gift_desc", "Wrap this item and turn it in to an openable gift");
}
