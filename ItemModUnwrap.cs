using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000416 RID: 1046
public class ItemModUnwrap : global::ItemMod
{
	// Token: 0x0600373D RID: 14141 RVA: 0x0015C1B8 File Offset: 0x0015A3B8
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (command == "unwrap")
		{
			if (item.amount <= 0)
			{
				return;
			}
			if (Interface.CallHook("OnItemUnwrap", item, player, this) != null)
			{
				return;
			}
			item.UseItem(1);
			int num = UnityEngine.Random.Range(this.minTries, this.maxTries + 1);
			global::ItemOwnershipShare ownership = default(global::ItemOwnershipShare);
			if (this.OwnershipPhrase != null && !string.IsNullOrEmpty(this.OwnershipPhrase.token))
			{
				ownership = new global::ItemOwnershipShare
				{
					username = player.displayName,
					reason = this.OwnershipPhrase.token
				};
			}
			for (int i = 0; i < num; i++)
			{
				this.revealList.SpawnIntoContainer(player.inventory.containerMain, ownership, player.inventory.containerBelt);
			}
			if (this.successEffect.isValid)
			{
				global::Effect.server.Run(this.successEffect.resourcePath, player.eyes.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			}
		}
	}

	// Token: 0x0400230F RID: 8975
	public static readonly Translate.Phrase UnwrapGiftTitle = new Translate.Phrase("unwrap_gift", "Unwrap");

	// Token: 0x04002310 RID: 8976
	public static readonly Translate.Phrase UnwrapGiftDesc = new Translate.Phrase("unwrap_gift_desc", "Unwrap the gift");

	// Token: 0x04002311 RID: 8977
	public Translate.Phrase OwnershipPhrase;

	// Token: 0x04002312 RID: 8978
	public global::LootSpawn revealList;

	// Token: 0x04002313 RID: 8979
	public global::GameObjectRef successEffect;

	// Token: 0x04002314 RID: 8980
	public int minTries = 1;

	// Token: 0x04002315 RID: 8981
	public int maxTries = 1;
}
