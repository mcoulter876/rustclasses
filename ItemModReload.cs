using System;
using UnityEngine;

// Token: 0x02000C5C RID: 3164
public class ItemModReload : global::ItemMod
{
	// Token: 0x06005BF8 RID: 23544 RVA: 0x00208D44 File Offset: 0x00206F44
	public bool HasCraftLevel(global::BasePlayer player = null)
	{
		return player != null && player.isServer && player.currentCraftLevel >= (float)this.workbenchLvlRequired;
	}

	// Token: 0x06005BF9 RID: 23545 RVA: 0x00208D6C File Offset: 0x00206F6C
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (command == "reload")
		{
			if (player.IsSwimming())
			{
				return;
			}
			if (!this.HasCraftLevel(player))
			{
				return;
			}
			global::BaseEntity heldEntity = item.GetHeldEntity();
			if (heldEntity == null)
			{
				return;
			}
			global::BaseProjectile component = heldEntity.GetComponent<global::BaseProjectile>();
			if (component == null)
			{
				return;
			}
			int num = component.primaryMagazine.capacity - component.primaryMagazine.contents;
			if (num == 0)
			{
				return;
			}
			if (component.TryReloadMagazine(player.inventory, num) && this.successEffect.isValid)
			{
				global::Effect.server.Run(this.successEffect.resourcePath, player.eyes.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			}
		}
	}

	// Token: 0x04004A30 RID: 18992
	public float conditionLost;

	// Token: 0x04004A31 RID: 18993
	public global::GameObjectRef successEffect;

	// Token: 0x04004A32 RID: 18994
	public int workbenchLvlRequired;

	// Token: 0x04004A33 RID: 18995
	public Translate.Phrase reloadPhrase = new Translate.Phrase("reload_item", "Reload Item");
}
