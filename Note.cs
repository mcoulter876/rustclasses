using System;
using Facepunch.Extend;
using UnityEngine;

// Token: 0x020003F7 RID: 1015
[ConsoleSystem.Factory("note")]
public class note : ConsoleSystem
{
	// Token: 0x060036BF RID: 14015 RVA: 0x00159A48 File Offset: 0x00157C48
	[ServerUserVar]
	public static void update(ConsoleSystem.Arg arg)
	{
		ItemId itemID = arg.GetItemID(0, default(ItemId));
		string @string = arg.GetString(1, "");
		global::Item item = arg.Player().inventory.FindItemByUID(itemID);
		if (item == null)
		{
			return;
		}
		item.text = @string.Truncate(1024, null);
		item.MarkDirty();
	}
}
