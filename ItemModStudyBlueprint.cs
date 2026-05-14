using System;
using System.Collections.Generic;
using Facepunch.Rust;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000C62 RID: 3170
public class ItemModStudyBlueprint : global::ItemMod
{
	// Token: 0x06005C05 RID: 23557 RVA: 0x00209118 File Offset: 0x00207318
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (command != "study")
		{
			return;
		}
		if (!item.IsBlueprint())
		{
			return;
		}
		if (item.GetOwnerPlayer() != player)
		{
			global::Item backpackWithInventory = player.inventory.GetBackpackWithInventory();
			if (((backpackWithInventory != null) ? backpackWithInventory.contents : null) != item.parent)
			{
				bool flag = false;
				foreach (global::ItemContainer itemContainer in player.inventory.loot.containers)
				{
					if (item.GetRootContainer() == itemContainer)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return;
				}
			}
		}
		global::ItemDefinition itemDefinition;
		global::ItemBlueprint itemBlueprint;
		if (global::ItemModStudyBlueprint.IsBlueprintUnlocked(item, player, out itemDefinition, out itemBlueprint))
		{
			return;
		}
		if (Interface.CallHook("OnPlayerStudyBlueprint", player, item) != null)
		{
			return;
		}
		global::Item item2 = item;
		if (item.amount > 1)
		{
			item2 = item.SplitItem(1);
		}
		item2.UseItem(1);
		player.blueprints.Unlock(itemDefinition);
		Facepunch.Rust.Analytics.Azure.OnBlueprintLearned(player, itemDefinition, "blueprint", global::ResearchTable.ScrapForResearch(itemDefinition), player);
		if (itemBlueprint != null && itemBlueprint.additionalUnlocks != null && itemBlueprint.additionalUnlocks.Count > 0)
		{
			foreach (global::ItemDefinition itemDefinition2 in itemBlueprint.additionalUnlocks)
			{
				player.blueprints.Unlock(itemDefinition2);
				Facepunch.Rust.Analytics.Azure.OnBlueprintLearned(player, itemDefinition2, "blueprint", 0, player);
			}
		}
		if (this.studyEffect.isValid)
		{
			global::Effect.server.Run(this.studyEffect.resourcePath, player, global::StringPool.Get("head"), Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x06005C06 RID: 23558 RVA: 0x002092D0 File Offset: 0x002074D0
	private static bool IsBlueprintUnlocked(global::Item item, global::BasePlayer player, out global::ItemDefinition blueprintTargetDef, out global::ItemBlueprint blueprint)
	{
		blueprintTargetDef = item.blueprintTargetDef;
		blueprint = blueprintTargetDef.Blueprint;
		bool flag = global::ItemModStudyBlueprint.IsBlueprintUnlocked(blueprintTargetDef, player);
		if (flag && blueprint != null && blueprint.additionalUnlocks != null && blueprint.additionalUnlocks.Count > 0)
		{
			using (List<global::ItemDefinition>.Enumerator enumerator = blueprint.additionalUnlocks.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!global::ItemModStudyBlueprint.IsBlueprintUnlocked(enumerator.Current, player))
					{
						flag = false;
					}
				}
			}
		}
		if (blueprint != null && blueprint.defaultBlueprint)
		{
			flag = true;
		}
		return flag;
	}

	// Token: 0x06005C07 RID: 23559 RVA: 0x00209380 File Offset: 0x00207580
	public static bool IsBlueprintUnlocked(global::ItemDefinition def, global::BasePlayer player)
	{
		return player.blueprints.IsUnlocked(def);
	}

	// Token: 0x04004A45 RID: 19013
	public global::GameObjectRef studyEffect;
}
