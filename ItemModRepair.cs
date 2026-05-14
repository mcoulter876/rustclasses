using System;
using Facepunch.Rust;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000C5D RID: 3165
public class ItemModRepair : global::ItemMod
{
	// Token: 0x06005BFB RID: 23547 RVA: 0x00208E40 File Offset: 0x00207040
	public bool HasCraftLevel(global::BasePlayer player = null)
	{
		return player != null && player.isServer && player.currentCraftLevel >= (float)this.workbenchLvlRequired;
	}

	// Token: 0x06005BFC RID: 23548 RVA: 0x00208E68 File Offset: 0x00207068
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (command == "refill")
		{
			if (player.IsSwimming())
			{
				return;
			}
			if (!this.HasCraftLevel(player))
			{
				return;
			}
			if (item.conditionNormalized >= 1f)
			{
				return;
			}
			if (Interface.CallHook("OnItemRefill", item, player) != null)
			{
				return;
			}
			float conditionNormalized = item.conditionNormalized;
			float maxConditionNormalized = item.maxConditionNormalized;
			item.DoRepair(this.conditionLost);
			if (this.successEffect.isValid)
			{
				global::Effect.server.Run(this.successEffect.resourcePath, player.eyes.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			}
			Facepunch.Rust.Analytics.Azure.OnItemRepaired(player, player.GetCachedCraftLevelWorkbench(), item, conditionNormalized, maxConditionNormalized);
		}
	}

	// Token: 0x04004A34 RID: 18996
	public static readonly Translate.Phrase RefillItemTitle = new Translate.Phrase("refill_item", "Refill");

	// Token: 0x04004A35 RID: 18997
	public static readonly Translate.Phrase RefillItemDesc = new Translate.Phrase("refill_item_desc", "Refill the item.");

	// Token: 0x04004A36 RID: 18998
	public float conditionLost = 0.05f;

	// Token: 0x04004A37 RID: 18999
	public global::GameObjectRef successEffect;

	// Token: 0x04004A38 RID: 19000
	public int workbenchLvlRequired;

	// Token: 0x04004A39 RID: 19001
	public bool canUseRepairBench;
}
