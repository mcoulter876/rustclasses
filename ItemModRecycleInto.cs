using System;
using UnityEngine;

// Token: 0x02000C5B RID: 3163
public class ItemModRecycleInto : global::ItemMod
{
	// Token: 0x06005BF5 RID: 23541 RVA: 0x00208C38 File Offset: 0x00206E38
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (command == "recycle_item")
		{
			int num = UnityEngine.Random.Range(this.numRecycledItemMin, this.numRecycledItemMax + 1);
			item.UseItem(1);
			if (num > 0)
			{
				global::Item item2 = global::ItemManager.Create(this.recycleIntoItem, num, 0UL, true);
				item2.SetItemOwnership(player, global::ItemOwnershipPhrases.Recycler);
				if (!item2.MoveToContainer(player.inventory.containerMain, -1, true, false, null, true))
				{
					item2.Drop(player.GetDropPosition(), player.GetDropVelocity(), default(Quaternion));
				}
				if (this.successEffect.isValid)
				{
					global::Effect.server.Run(this.successEffect.resourcePath, player.eyes.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
				}
			}
		}
	}

	// Token: 0x04004A2A RID: 18986
	public static readonly Translate.Phrase RecycleIntoTitle = new Translate.Phrase("recycle_into", "MISSING RECYCLE INTO PHRASE");

	// Token: 0x04004A2B RID: 18987
	public static readonly Translate.Phrase RecycleIntoDesc = new Translate.Phrase("recycle_into_desc", "MISSING RECYCLE INTO DESC PHRASE");

	// Token: 0x04004A2C RID: 18988
	public global::ItemDefinition recycleIntoItem;

	// Token: 0x04004A2D RID: 18989
	public int numRecycledItemMin = 1;

	// Token: 0x04004A2E RID: 18990
	public int numRecycledItemMax = 1;

	// Token: 0x04004A2F RID: 18991
	public global::GameObjectRef successEffect;
}
