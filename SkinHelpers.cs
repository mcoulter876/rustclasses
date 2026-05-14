using System;
using System.Linq;
using Rust.Workshop;
using UnityEngine;

// Token: 0x020008AF RID: 2223
public static class SkinHelpers
{
	// Token: 0x06004B55 RID: 19285 RVA: 0x001B8214 File Offset: 0x001B6414
	public static void SetSkin(GameObject itemModel, global::ItemDefinition itemDef, ulong skinID)
	{
		if (itemDef == null)
		{
			return;
		}
		global::ItemSkinDirectory.Skin skin = itemDef.skins.FirstOrDefault((global::ItemSkinDirectory.Skin x) => (long)x.id == (long)skinID);
		if ((long)skin.id == (long)skinID)
		{
			global::ItemSkin itemSkin = skin.invItem as global::ItemSkin;
			if (itemSkin != null)
			{
				itemSkin.ApplySkin(itemModel);
				return;
			}
		}
		else if (skinID != 0UL)
		{
			Rust.Workshop.WorkshopSkin.Apply(itemModel, skinID, null, null);
		}
	}
}
