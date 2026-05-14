using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020006E0 RID: 1760
public class DevDressPlayer : MonoBehaviour
{
	// Token: 0x0600430E RID: 17166 RVA: 0x001935D4 File Offset: 0x001917D4
	private void ServerInitComponent()
	{
		global::BasePlayer component = base.GetComponent<global::BasePlayer>();
		if (this.DressRandomly)
		{
			this.DoRandomClothes(component);
		}
		foreach (global::ItemAmount itemAmount in this.clothesToWear)
		{
			if (!(itemAmount.itemDef == null))
			{
				global::ItemManager.Create(itemAmount.itemDef, 1, 0UL, true).MoveToContainer(component.inventory.containerWear, -1, true, false, null, true);
			}
		}
	}

	// Token: 0x0600430F RID: 17167 RVA: 0x0019366C File Offset: 0x0019186C
	private void DoRandomClothes(global::BasePlayer player)
	{
		string text = "";
		foreach (global::ItemDefinition itemDefinition in (from x in global::ItemManager.GetItemDefinitions()
		where x.GetComponent<global::ItemModWearable>()
		orderby Guid.NewGuid()
		select x).Take(UnityEngine.Random.Range(0, 4)))
		{
			global::ItemManager.Create(itemDefinition, 1, 0UL, true).MoveToContainer(player.inventory.containerWear, -1, true, false, null, true);
			text = text + itemDefinition.shortname + " ";
		}
		text = text.Trim();
		if (text == "")
		{
			text = "naked";
		}
		player.displayName = text;
	}

	// Token: 0x0400300B RID: 12299
	public bool DressRandomly;

	// Token: 0x0400300C RID: 12300
	public List<global::ItemAmount> clothesToWear;
}
