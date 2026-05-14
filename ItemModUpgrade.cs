using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000C66 RID: 3174
public class ItemModUpgrade : global::ItemMod
{
	// Token: 0x06005C14 RID: 23572 RVA: 0x00209864 File Offset: 0x00207A64
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (command == "upgrade_item")
		{
			if (item.amount < this.numForUpgrade)
			{
				return;
			}
			if (UnityEngine.Random.Range(0f, 1f) <= this.upgradeSuccessChance)
			{
				item.UseItem(this.numForUpgrade);
				global::Item item2 = global::ItemManager.Create(this.upgradedItem, this.numUpgradedItem, 0UL, true);
				Interface.CallHook("OnItemUpgrade", item, item2, player);
				item2.SetItemOwnership(player, global::ItemOwnershipPhrases.UpgradeItem);
				if (!item2.MoveToContainer(player.inventory.containerMain, -1, true, false, null, true))
				{
					item2.Drop(player.GetDropPosition(), player.GetDropVelocity(), default(Quaternion));
				}
				if (this.successEffect.isValid)
				{
					global::Effect.server.Run(this.successEffect.resourcePath, player.eyes.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
					return;
				}
			}
			else
			{
				item.UseItem(this.numToLoseOnFail);
				if (this.failEffect.isValid)
				{
					global::Effect.server.Run(this.failEffect.resourcePath, player.eyes.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
				}
			}
		}
	}

	// Token: 0x04004A54 RID: 19028
	public static readonly Translate.Phrase UpgradeItemTitle = new Translate.Phrase("upgrade_item", "Upgrade");

	// Token: 0x04004A55 RID: 19029
	public static readonly Translate.Phrase UpgradeItemDesc = new Translate.Phrase("upgrade_item_desc", "Upgrade item");

	// Token: 0x04004A56 RID: 19030
	public int numForUpgrade = 10;

	// Token: 0x04004A57 RID: 19031
	public float upgradeSuccessChance = 1f;

	// Token: 0x04004A58 RID: 19032
	public int numToLoseOnFail = 2;

	// Token: 0x04004A59 RID: 19033
	public global::ItemDefinition upgradedItem;

	// Token: 0x04004A5A RID: 19034
	public int numUpgradedItem = 1;

	// Token: 0x04004A5B RID: 19035
	public global::GameObjectRef successEffect;

	// Token: 0x04004A5C RID: 19036
	public global::GameObjectRef failEffect;
}
