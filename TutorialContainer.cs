using System;

// Token: 0x020008BF RID: 2239
public class TutorialContainer : global::StorageContainer
{
	// Token: 0x06004B9E RID: 19358 RVA: 0x001B9478 File Offset: 0x001B7678
	public void LoadStorage(global::ItemAmount[] toLoad)
	{
		base.inventory.Clear();
		this.acceptingItems = true;
		foreach (global::ItemAmount itemAmount in toLoad)
		{
			base.inventory.GiveItem(global::ItemManager.Create(itemAmount.itemDef, (int)itemAmount.amount, 0UL, true), null, global::GiveItemOptions.None);
		}
		this.acceptingItems = false;
	}

	// Token: 0x06004B9F RID: 19359 RVA: 0x001B94D8 File Offset: 0x001B76D8
	public override void ServerInit()
	{
		base.ServerInit();
		global::ItemContainer inventory = base.inventory;
		inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.CanAcceptItem));
	}

	// Token: 0x06004BA0 RID: 19360 RVA: 0x001B9508 File Offset: 0x001B7708
	private bool CanAcceptItem(global::Item item, int targetSlot)
	{
		return this.acceptingItems;
	}

	// Token: 0x04003849 RID: 14409
	private bool acceptingItems;
}
