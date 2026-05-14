using System;
using UnityEngine;

// Token: 0x02000423 RID: 1059
public class ItemModOpenWrapped : global::ItemMod
{
	// Token: 0x06003768 RID: 14184 RVA: 0x0015CFAC File Offset: 0x0015B1AC
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (command == "open")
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
			global::ItemContainer rootContainer = item.GetRootContainer();
			item.RemoveFromContainer();
			if (!slot.MoveToContainer(rootContainer, position, true, false, null, true))
			{
				player.GiveItem(slot, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
			}
			item.Remove(0f);
			if (this.successEffect.isValid)
			{
				global::Effect.server.Run(this.successEffect.resourcePath, player.eyes.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			}
		}
	}

	// Token: 0x04002351 RID: 9041
	public global::GameObjectRef successEffect;

	// Token: 0x04002352 RID: 9042
	public static Translate.Phrase open_wrapped_gift = new Translate.Phrase("open_wrapped_gift", "Unwrap");

	// Token: 0x04002353 RID: 9043
	public static Translate.Phrase open_wrapped_gift_desc = new Translate.Phrase("open_wrapped_gift_desc", "Unwrap the gift and reveal its contents");
}
