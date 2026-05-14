using System;
using System.Collections.Generic;
using Rust;

// Token: 0x02000BF9 RID: 3065
public interface IAmmoContainer
{
	// Token: 0x06005A10 RID: 23056
	global::Item FindAmmo(AmmoTypes ammoType);

	// Token: 0x06005A11 RID: 23057
	void FindAmmo(List<global::Item> list, AmmoTypes ammoType);

	// Token: 0x06005A12 RID: 23058
	global::Item FindItemByItemID(int id);

	// Token: 0x06005A13 RID: 23059
	void FindItemsByItemID(List<global::Item> list, int id);

	// Token: 0x06005A14 RID: 23060
	global::Item FindItemByItemName(string name);

	// Token: 0x06005A15 RID: 23061
	bool HasAmmo(AmmoTypes ammoType);

	// Token: 0x06005A16 RID: 23062
	global::Item FindItemByUID(ItemId iUID);

	// Token: 0x06005A17 RID: 23063
	bool GiveItem(global::Item item, global::ItemContainer container = null, global::GiveItemOptions options = global::GiveItemOptions.None);
}
