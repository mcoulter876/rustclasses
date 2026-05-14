using System;
using UnityEngine;

// Token: 0x02000858 RID: 2136
public interface IItemContainerEntity : global::IIdealSlotEntity, global::ILootableEntity, global::IInventoryProvider
{
	// Token: 0x17000589 RID: 1417
	// (get) Token: 0x06004994 RID: 18836
	global::ItemContainer inventory { get; }

	// Token: 0x1700058A RID: 1418
	// (get) Token: 0x06004995 RID: 18837
	Transform Transform { get; }

	// Token: 0x1700058B RID: 1419
	// (get) Token: 0x06004996 RID: 18838
	bool DropsLoot { get; }

	// Token: 0x1700058C RID: 1420
	// (get) Token: 0x06004997 RID: 18839
	float DestroyLootPercent { get; }

	// Token: 0x1700058D RID: 1421
	// (get) Token: 0x06004998 RID: 18840
	bool DropFloats { get; }

	// Token: 0x06004999 RID: 18841
	void DropItems(global::BaseEntity initiator = null);

	// Token: 0x0600499A RID: 18842
	bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true);

	// Token: 0x0600499B RID: 18843
	bool ShouldDropItemsIndividually();

	// Token: 0x0600499C RID: 18844
	void DropBonusItems(global::BaseEntity initiator, global::ItemContainer container);

	// Token: 0x0600499D RID: 18845
	Vector3 GetDropPosition();
}
