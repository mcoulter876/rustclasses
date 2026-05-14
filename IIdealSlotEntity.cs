using System;

// Token: 0x0200085A RID: 2138
public interface IIdealSlotEntity
{
	// Token: 0x0600499F RID: 18847
	int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item);

	// Token: 0x060049A0 RID: 18848
	ItemContainerId GetIdealContainer(global::BasePlayer player, global::Item item, ItemMoveModifier modifiers);
}
