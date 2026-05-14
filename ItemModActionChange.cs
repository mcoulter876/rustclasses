using System;
using UnityEngine;

// Token: 0x02000C16 RID: 3094
public class ItemModActionChange : global::ItemMod
{
	// Token: 0x06005B2A RID: 23338 RVA: 0x00205578 File Offset: 0x00203778
	public override void OnChanged(global::Item item)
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

	// Token: 0x06005B2B RID: 23339 RVA: 0x002055C0 File Offset: 0x002037C0
	private void OnValidate()
	{
		if (this.actions == null)
		{
			Debug.LogWarning("ItemModMenuOption: actions is null!", base.gameObject);
		}
	}

	// Token: 0x04004949 RID: 18761
	public global::ItemMod[] actions;
}
