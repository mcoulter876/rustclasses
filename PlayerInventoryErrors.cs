using System;

// Token: 0x020008EC RID: 2284
public static class PlayerInventoryErrors
{
	// Token: 0x04003958 RID: 14680
	public static readonly Translate.Phrase InvalidItem = new Translate.Phrase("error_invaliditem", "Invalid item");

	// Token: 0x04003959 RID: 14681
	public static readonly Translate.Phrase InvalidContainer = new Translate.Phrase("error_invalidcontainer", "Invalid container");

	// Token: 0x0400395A RID: 14682
	public static readonly Translate.Phrase CannotMoveItem = new Translate.Phrase("error_cannotmoveitem", "Cannot move item!");

	// Token: 0x0400395B RID: 14683
	public static readonly Translate.Phrase ContainerLocked = new Translate.Phrase("error_containerlocked", "Container locked");

	// Token: 0x0400395C RID: 14684
	public static readonly Translate.Phrase DoesntAcceptPlayerItems = new Translate.Phrase("error_doesntacceptplayeritems", "Container does not accept player items!");

	// Token: 0x0400395D RID: 14685
	public static readonly Translate.Phrase CannotEquipBroken = new Translate.Phrase("error_cannotequipbroken", "Cannot equip a broken item");

	// Token: 0x0400395E RID: 14686
	public static readonly Translate.Phrase ActiveItemBroken = new Translate.Phrase("error_activeitembroken", "Your active item was broken!");

	// Token: 0x0400395F RID: 14687
	public static readonly Translate.Phrase LootableDoesntExist = new Translate.Phrase("error_lootabledoesntexist", "The lootable container no longer exists!");

	// Token: 0x04003960 RID: 14688
	public static readonly Translate.Phrase MoveItemFailedError = new Translate.Phrase("error.moveitemfailed", "Cannot move item: Inventory full!");

	// Token: 0x04003961 RID: 14689
	public static readonly Translate.Phrase GiveItemFailedError = new Translate.Phrase("error.giveitemfailed", "Cannot take item: Inventory full!");

	// Token: 0x04003962 RID: 14690
	public static readonly Translate.Phrase InventoryLockedError = new Translate.Phrase("error.inventorylocked", "Inventory locked!");
}
