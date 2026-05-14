using System;
using UnityEngine;

// Token: 0x02000C17 RID: 3095
public class ItemModActionContainerChange : global::ItemMod
{
	// Token: 0x06005B2D RID: 23341 RVA: 0x002055E4 File Offset: 0x002037E4
	public override void OnParentChanged(global::Item item)
	{
		if (!item.isServer)
		{
			return;
		}
		global::BasePlayer ownerPlayer = item.GetOwnerPlayer();
		foreach (global::ItemMod itemMod in this.actions)
		{
			if (itemMod.CanDoAction(item, ownerPlayer))
			{
				itemMod.DoAction(item, ownerPlayer);
			}
		}
	}

	// Token: 0x06005B2E RID: 23342 RVA: 0x0020562C File Offset: 0x0020382C
	private void OnValidate()
	{
		if (this.actions == null)
		{
			Debug.LogWarning("ItemModMenuOption: actions is null!", base.gameObject);
		}
	}

	// Token: 0x0400494A RID: 18762
	public global::ItemMod[] actions;
}
