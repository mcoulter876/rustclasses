using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000425 RID: 1061
public class ChristmasTree : global::StorageContainer
{
	// Token: 0x0600376E RID: 14190 RVA: 0x0015D184 File Offset: 0x0015B384
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		if (item.info.GetComponent<global::ItemModXMasTreeDecoration>() == null)
		{
			return false;
		}
		using (List<global::Item>.Enumerator enumerator = base.inventory.itemList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.info == item.info)
				{
					return false;
				}
			}
		}
		return base.ItemFilter(item, targetSlot);
	}

	// Token: 0x0600376F RID: 14191 RVA: 0x0015D20C File Offset: 0x0015B40C
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		global::ItemModXMasTreeDecoration component = item.info.GetComponent<global::ItemModXMasTreeDecoration>();
		if (component != null)
		{
			base.SetFlag((global::BaseEntity.Flags)component.flagsToChange, added, false, true);
		}
		base.OnItemAddedOrRemoved(item, added);
	}

	// Token: 0x04002358 RID: 9048
	public GameObject[] decorations;
}
