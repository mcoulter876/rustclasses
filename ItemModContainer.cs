using System;
using System.Collections.Generic;
using Facepunch;
using Rust;
using UnityEngine;

// Token: 0x02000C32 RID: 3122
public class ItemModContainer : global::ItemMod
{
	// Token: 0x06005B74 RID: 23412 RVA: 0x0020649C File Offset: 0x0020469C
	public override void OnItemCreated(global::Item item)
	{
		this.CreateContents(item);
	}

	// Token: 0x06005B75 RID: 23413 RVA: 0x002064A8 File Offset: 0x002046A8
	protected void CreateContents(global::Item item)
	{
		if (!item.isServer)
		{
			return;
		}
		if (this.capacity <= 0)
		{
			return;
		}
		if (item.contents != null)
		{
			if (this.validItemWhitelist != null && this.validItemWhitelist.Length != 0)
			{
				item.contents.canAcceptItem = new Func<global::Item, int, bool>(this.CanAcceptItem);
			}
			return;
		}
		Debug.Assert(item.contents == null, "Double init of contents!");
		item.contents = Pool.Get<global::ItemContainer>();
		item.contents.flags = this.containerFlags;
		item.contents.allowedContents = ((this.onlyAllowedContents == (global::ItemContainer.ContentsType)0) ? global::ItemContainer.ContentsType.Generic : this.onlyAllowedContents);
		this.SetAllowedItems(item.contents);
		item.contents.UpdateAvailableSlots(this.availableSlots);
		global::ItemContainer contents = item.contents;
		contents.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Combine(contents.onItemAddedRemoved, new Action<global::Item, bool>(this.OnItemAddedOrRemoved));
		if ((this.validItemWhitelist != null && this.validItemWhitelist.Length != 0) || this.ForceAcceptItemCheck)
		{
			item.contents.canAcceptItem = new Func<global::Item, int, bool>(this.CanAcceptItem);
		}
		item.contents.ServerInitialize(item, this.capacity);
		item.contents.containerVolume = this.containerVolume;
		item.contents.maxStackSize = this.maxStackSize;
		item.contents.GiveUID();
	}

	// Token: 0x06005B76 RID: 23414 RVA: 0x002065FC File Offset: 0x002047FC
	protected virtual void SetAllowedItems(global::ItemContainer container)
	{
		container.SetOnlyAllowedItem(this.onlyAllowedItemType);
	}

	// Token: 0x17000726 RID: 1830
	// (get) Token: 0x06005B77 RID: 23415 RVA: 0x0020660C File Offset: 0x0020480C
	protected virtual bool ForceAcceptItemCheck
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06005B78 RID: 23416 RVA: 0x00206610 File Offset: 0x00204810
	protected virtual bool CanAcceptItem(global::Item item, int count)
	{
		global::ItemDefinition[] array = this.validItemWhitelist;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].itemid == item.info.itemid)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005B79 RID: 23417 RVA: 0x0020664C File Offset: 0x0020484C
	private void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		if (Rust.Application.isLoadingSave)
		{
			return;
		}
		global::Item parentItem = item.parentItem;
		global::DroppedItem droppedItem = ((parentItem != null) ? parentItem.GetWorldEntity() : null) as global::DroppedItem;
		if (droppedItem == null)
		{
			return;
		}
		droppedItem.UpdateItemMass();
	}

	// Token: 0x06005B7A RID: 23418 RVA: 0x0020668C File Offset: 0x0020488C
	public override void OnVirginItem(global::Item item, global::BasePlayer creatingPlayer)
	{
		base.OnVirginItem(item, creatingPlayer);
		foreach (global::ItemAmount itemAmount in this.defaultContents)
		{
			global::Item item2 = global::ItemManager.Create(itemAmount.itemDef, (int)itemAmount.amount, 0UL, true);
			if (item2 != null)
			{
				item2.MoveToContainer(item.contents, -1, true, false, null, true);
			}
		}
	}

	// Token: 0x06005B7B RID: 23419 RVA: 0x0020670C File Offset: 0x0020490C
	public override void CollectedForCrafting(global::Item item, global::BasePlayer crafter)
	{
		if (item.contents == null)
		{
			return;
		}
		for (int i = item.contents.itemList.Count - 1; i >= 0; i--)
		{
			global::Item item2 = item.contents.itemList[i];
			if (!item2.MoveToContainer(crafter.inventory.containerMain, -1, true, false, null, true))
			{
				item2.Drop(crafter.GetDropPosition(), crafter.GetDropVelocity(), default(Quaternion));
			}
		}
	}

	// Token: 0x04004995 RID: 18837
	public int capacity = 6;

	// Token: 0x04004996 RID: 18838
	public int maxStackSize;

	// Token: 0x04004997 RID: 18839
	public int containerVolume;

	// Token: 0x04004998 RID: 18840
	public bool canLootInWorld;

	// Token: 0x04004999 RID: 18841
	public float pickupInWorldDelay;

	// Token: 0x0400499A RID: 18842
	public float maxWeight = -1f;

	// Token: 0x0400499B RID: 18843
	public float worldWeightScale = 1f;

	// Token: 0x0400499C RID: 18844
	[global::InspectorFlags]
	public global::ItemContainer.Flag containerFlags;

	// Token: 0x0400499D RID: 18845
	public global::ItemContainer.ContentsType onlyAllowedContents = global::ItemContainer.ContentsType.Generic;

	// Token: 0x0400499E RID: 18846
	public global::ItemDefinition onlyAllowedItemType;

	// Token: 0x0400499F RID: 18847
	public List<global::ItemSlot> availableSlots = new List<global::ItemSlot>();

	// Token: 0x040049A0 RID: 18848
	public global::ItemDefinition[] validItemWhitelist = new global::ItemDefinition[0];

	// Token: 0x040049A1 RID: 18849
	public bool openInDeployed = true;

	// Token: 0x040049A2 RID: 18850
	public bool openInInventory = true;

	// Token: 0x040049A3 RID: 18851
	public List<global::ItemAmount> defaultContents = new List<global::ItemAmount>();

	// Token: 0x040049A4 RID: 18852
	[Tooltip("If true items in this container won't be usable as ammo for reloads")]
	public bool blockAmmoSource;

	// Token: 0x040049A5 RID: 18853
	[Header("Sounds")]
	public global::SoundDefinition openSound;

	// Token: 0x040049A6 RID: 18854
	public global::SoundDefinition closeSound;
}
