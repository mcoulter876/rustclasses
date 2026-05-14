using System;
using Facepunch.Rust;
using Oxide.Core;
using UnityEngine;

// Token: 0x020008E8 RID: 2280
public class PlayerBelt
{
	// Token: 0x170005B9 RID: 1465
	// (get) Token: 0x06004C66 RID: 19558 RVA: 0x001BCE20 File Offset: 0x001BB020
	public static int MaxBeltSlots
	{
		get
		{
			return 6;
		}
	}

	// Token: 0x06004C67 RID: 19559 RVA: 0x001BCE24 File Offset: 0x001BB024
	public PlayerBelt(global::BasePlayer player)
	{
		this.player = player;
	}

	// Token: 0x06004C68 RID: 19560 RVA: 0x001BCE34 File Offset: 0x001BB034
	public void DropActive(Vector3 position, Vector3 velocity)
	{
		global::Shield shield;
		if (this.player.GetActiveShield(out shield))
		{
			if (Interface.CallHook("OnPlayerActiveShieldDrop", this.player, shield) != null)
			{
				return;
			}
			global::DroppedItem droppedItem = shield.GetItem().Drop(position, velocity, default(Quaternion)) as global::DroppedItem;
			if (droppedItem != null)
			{
				droppedItem.DropReason = global::DroppedItem.DropReasonEnum.Death;
				droppedItem.DroppedBy = this.player.userID;
				droppedItem.DroppedTime = DateTime.UtcNow;
				Facepunch.Rust.Analytics.Azure.OnItemDropped(this.player, droppedItem, global::DroppedItem.DropReasonEnum.Death);
			}
		}
		global::Item activeItem = this.player.GetActiveItem();
		if (activeItem == null)
		{
			return;
		}
		if (Interface.CallHook("OnPlayerDropActiveItem", this.player, activeItem) != null)
		{
			return;
		}
		using (TimeWarning.New("PlayerBelt.DropActive", 0))
		{
			global::DroppedItem droppedItem2 = activeItem.Drop(position, velocity, default(Quaternion)) as global::DroppedItem;
			if (droppedItem2 != null)
			{
				droppedItem2.DropReason = global::DroppedItem.DropReasonEnum.Death;
				droppedItem2.DroppedBy = this.player.userID;
				droppedItem2.DroppedTime = DateTime.UtcNow;
				Facepunch.Rust.Analytics.Azure.OnItemDropped(this.player, droppedItem2, global::DroppedItem.DropReasonEnum.Death);
			}
			this.player.svActiveItemID = default(ItemId);
			this.player.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06004C69 RID: 19561 RVA: 0x001BCF88 File Offset: 0x001BB188
	public global::Item GetItemInSlot(int slot)
	{
		if (this.player == null)
		{
			return null;
		}
		if (this.player.inventory == null)
		{
			return null;
		}
		if (this.player.inventory.containerBelt == null)
		{
			return null;
		}
		return this.player.inventory.containerBelt.GetSlot(slot);
	}

	// Token: 0x06004C6A RID: 19562 RVA: 0x001BCFE4 File Offset: 0x001BB1E4
	public global::Handcuffs GetRestraintItem()
	{
		if (this.player == null)
		{
			return null;
		}
		if (this.player.inventory == null)
		{
			return null;
		}
		if (this.player.inventory.containerBelt == null)
		{
			return null;
		}
		foreach (global::Item item in this.player.inventory.containerBelt.itemList)
		{
			if (item != null)
			{
				global::Handcuffs handcuffs = item.GetHeldEntity() as global::Handcuffs;
				if (!(handcuffs == null) && handcuffs.Locked)
				{
					return handcuffs;
				}
			}
		}
		return null;
	}

	// Token: 0x06004C6B RID: 19563 RVA: 0x001BD0A0 File Offset: 0x001BB2A0
	public bool CanHoldItem()
	{
		return !(this.player == null) && !this.player.IsWounded() && !this.player.IsSleeping() && (!this.player.isMounted || this.player.GetMounted().CanHoldItems());
	}

	// Token: 0x04003949 RID: 14665
	public static int ClientAutoSelectSlot = -1;

	// Token: 0x0400394A RID: 14666
	public static uint ClientAutoSeletItemUID = 0U;

	// Token: 0x0400394B RID: 14667
	public static global::EncryptedValue<int> SelectedSlot = -1;

	// Token: 0x0400394C RID: 14668
	protected global::BasePlayer player;
}
