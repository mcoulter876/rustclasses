using System;
using UnityEngine;

// Token: 0x02000C1D RID: 3101
public class ItemModBackpack : global::ItemMod
{
	// Token: 0x06005B44 RID: 23364 RVA: 0x00205998 File Offset: 0x00203B98
	public override void OnItemCreated(global::Item item)
	{
		base.OnItemCreated(item);
		if (item.contents != null)
		{
			global::ItemContainer contents = item.contents;
			contents.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(contents.canAcceptItem, new Func<global::Item, int, bool>((global::Item subItem, int slot) => this.CanAcceptItem(item, subItem, slot)));
		}
	}

	// Token: 0x06005B45 RID: 23365 RVA: 0x00205A00 File Offset: 0x00203C00
	public bool CanAcceptItem(global::Item backpack, global::Item item, int slot)
	{
		return backpack.parent == null || backpack.parent.HasFlag(global::ItemContainer.Flag.Clothing);
	}

	// Token: 0x0400495E RID: 18782
	public global::SoundDefinition ZipSound;

	// Token: 0x0400495F RID: 18783
	[Header("Should the 'selected' panel be hidden when the backpack is selected when equipped")]
	public bool hideSelectedPanel;

	// Token: 0x04004960 RID: 18784
	[Header("Backpack's item volume when items are in it")]
	public int containerVolumeWhenFilled = 1;

	// Token: 0x04004961 RID: 18785
	public bool DropWhenDowned;
}
