using System;
using System.Collections.Generic;
using Facepunch.Rust;
using Oxide.Core;
using UnityEngine;

// Token: 0x020009D0 RID: 2512
public class EntityFuelSystem : global::IFuelSystem
{
	// Token: 0x060050EB RID: 20715 RVA: 0x001D1820 File Offset: 0x001CFA20
	public EntityFuelSystem(bool isServer, global::GameObjectRef fuelStoragePrefab, List<global::BaseEntity> children, bool editorGiveFreeFuel = true, Action<bool> fuelAddedRemovedCallback = null)
	{
		this.isServer = isServer;
		this.editorGiveFreeFuel = editorGiveFreeFuel;
		this.fuelStorageID = fuelStoragePrefab.GetEntity().prefabID;
		this.fuelAddedRemovedCallback = fuelAddedRemovedCallback;
		if (isServer)
		{
			foreach (global::BaseEntity child in children)
			{
				this.CheckNewChild(child);
			}
		}
	}

	// Token: 0x060050EC RID: 20716 RVA: 0x001D18A0 File Offset: 0x001CFAA0
	public bool HasValidInstance(bool isServer)
	{
		return this.fuelStorageInstance.IsValid(isServer);
	}

	// Token: 0x060050ED RID: 20717 RVA: 0x001D18B0 File Offset: 0x001CFAB0
	public NetworkableId GetInstanceID()
	{
		return this.fuelStorageInstance.uid;
	}

	// Token: 0x060050EE RID: 20718 RVA: 0x001D18C0 File Offset: 0x001CFAC0
	public void SetInstanceID(NetworkableId uid)
	{
		this.fuelStorageInstance.uid = uid;
	}

	// Token: 0x060050EF RID: 20719 RVA: 0x001D18D0 File Offset: 0x001CFAD0
	public bool IsInFuelInteractionRange(global::BasePlayer player)
	{
		global::StorageContainer fuelContainer = this.GetFuelContainer();
		object obj = Interface.CallHook("CanCheckFuel", this, fuelContainer, player);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (fuelContainer != null)
		{
			float num = 0f;
			if (this.isServer)
			{
				num = 3f;
			}
			return fuelContainer.Distance(player.eyes.position) <= num;
		}
		return false;
	}

	// Token: 0x060050F0 RID: 20720 RVA: 0x001D1938 File Offset: 0x001CFB38
	public global::StorageContainer GetFuelContainer()
	{
		return this.fuelStorageInstance.Get(this.isServer);
	}

	// Token: 0x060050F1 RID: 20721 RVA: 0x001D194C File Offset: 0x001CFB4C
	public bool CheckNewChild(global::BaseEntity child)
	{
		if (child.prefabID == this.fuelStorageID)
		{
			global::StorageContainer storageContainer = child as global::StorageContainer;
			if (storageContainer != null)
			{
				this.fuelStorageInstance.Set(storageContainer);
				storageContainer.inventory.onItemAddedRemoved = new Action<global::Item, bool>(this.OnFuelAddedRemoved);
			}
			return true;
		}
		return false;
	}

	// Token: 0x060050F2 RID: 20722 RVA: 0x001D1998 File Offset: 0x001CFB98
	private void OnFuelAddedRemoved(global::Item arg1, bool arg2)
	{
		this.nextFuelCheckTime = 0f;
		Action<bool> action = this.fuelAddedRemovedCallback;
		if (action == null)
		{
			return;
		}
		action(arg2);
	}

	// Token: 0x060050F3 RID: 20723 RVA: 0x001D19B8 File Offset: 0x001CFBB8
	public global::Item GetFuelItem()
	{
		global::StorageContainer fuelContainer = this.GetFuelContainer();
		object obj = Interface.CallHook("OnFuelItemCheck", this, fuelContainer);
		if (obj is global::Item)
		{
			return (global::Item)obj;
		}
		if (fuelContainer == null)
		{
			return null;
		}
		return fuelContainer.inventory.GetSlot(0);
	}

	// Token: 0x060050F4 RID: 20724 RVA: 0x001D1A00 File Offset: 0x001CFC00
	public int GetFuelAmount()
	{
		global::Item fuelItem = this.GetFuelItem();
		object obj = Interface.CallHook("OnFuelAmountCheck", this, fuelItem);
		if (obj is int)
		{
			return (int)obj;
		}
		if (fuelItem == null || fuelItem.amount < 1)
		{
			return 0;
		}
		return fuelItem.amount;
	}

	// Token: 0x060050F5 RID: 20725 RVA: 0x001D1A48 File Offset: 0x001CFC48
	public float GetFuelFraction()
	{
		global::Item fuelItem = this.GetFuelItem();
		if (fuelItem == null || fuelItem.amount < 1)
		{
			return 0f;
		}
		return Mathf.Clamp01((float)fuelItem.amount / (float)fuelItem.MaxStackable());
	}

	// Token: 0x060050F6 RID: 20726 RVA: 0x001D1A84 File Offset: 0x001CFC84
	public bool HasFuel(bool forceCheck = false)
	{
		if (Time.time > this.nextFuelCheckTime || forceCheck)
		{
			object obj = Interface.CallHook("OnFuelCheck", this);
			if (obj is bool)
			{
				return (bool)obj;
			}
			this.cachedHasFuel = ((float)this.GetFuelAmount() > 0f);
			this.nextFuelCheckTime = Time.time + UnityEngine.Random.Range(1f, 2f);
		}
		return this.cachedHasFuel;
	}

	// Token: 0x060050F7 RID: 20727 RVA: 0x001D1AF4 File Offset: 0x001CFCF4
	public int TryUseFuel(float seconds, float fuelUsedPerSecond)
	{
		global::StorageContainer fuelContainer = this.GetFuelContainer();
		object obj = Interface.CallHook("CanUseFuel", this, fuelContainer, seconds, fuelUsedPerSecond);
		if (obj is int)
		{
			return (int)obj;
		}
		if (fuelContainer.IsRealNull())
		{
			return 0;
		}
		global::Item slot = fuelContainer.inventory.GetSlot(0);
		if (slot == null || slot.amount < 1)
		{
			return 0;
		}
		this.pendingFuel += seconds * fuelUsedPerSecond;
		if (this.pendingFuel >= 1f)
		{
			int num = Mathf.FloorToInt(this.pendingFuel);
			slot.UseItem(num);
			Facepunch.Rust.Analytics.Azure.AddPendingItems(((fuelContainer != null) ? fuelContainer.GetParentEntity() : null) ?? fuelContainer, slot.info.shortname, num, "fuel_system", true, false);
			this.pendingFuel -= (float)num;
			return num;
		}
		return 0;
	}

	// Token: 0x060050F8 RID: 20728 RVA: 0x001D1BC4 File Offset: 0x001CFDC4
	public void LootFuel(global::BasePlayer player)
	{
		if (this.IsInFuelInteractionRange(player))
		{
			this.GetFuelContainer().PlayerOpenLoot(player, "", true);
		}
	}

	// Token: 0x060050F9 RID: 20729 RVA: 0x001D1BE4 File Offset: 0x001CFDE4
	public void AddFuel(int amount)
	{
		global::StorageContainer fuelContainer = this.GetFuelContainer();
		if (fuelContainer != null)
		{
			fuelContainer.inventory.AddItem(this.GetFuelContainer().allowedItem, Mathf.FloorToInt((float)amount), 0UL, global::ItemContainer.LimitStack.Existing);
		}
	}

	// Token: 0x060050FA RID: 20730 RVA: 0x001D1C24 File Offset: 0x001CFE24
	public void RemoveFuel(int amount)
	{
		global::StorageContainer fuelContainer = this.GetFuelContainer();
		if (fuelContainer != null)
		{
			global::Item slot = fuelContainer.inventory.GetSlot(0);
			slot.UseItem(amount);
			Facepunch.Rust.Analytics.Azure.AddPendingItems(((fuelContainer != null) ? fuelContainer.GetParentEntity() : null) ?? fuelContainer, slot.info.shortname, amount, "fuel_system", true, false);
		}
	}

	// Token: 0x060050FB RID: 20731 RVA: 0x001D1C80 File Offset: 0x001CFE80
	public void FillFuel()
	{
		global::StorageContainer fuelContainer = this.GetFuelContainer();
		if (fuelContainer != null)
		{
			fuelContainer.inventory.AddItem(this.GetFuelContainer().allowedItem, this.GetFuelContainer().allowedItem.stackable, 0UL, global::ItemContainer.LimitStack.Existing);
		}
	}

	// Token: 0x060050FC RID: 20732 RVA: 0x001D1CC8 File Offset: 0x001CFEC8
	public int GetFuelCapacity()
	{
		return this.GetFuelContainer().allowedItem.stackable;
	}

	// Token: 0x04003EEF RID: 16111
	public readonly bool isServer;

	// Token: 0x04003EF0 RID: 16112
	private readonly bool editorGiveFreeFuel;

	// Token: 0x04003EF1 RID: 16113
	private readonly uint fuelStorageID;

	// Token: 0x04003EF2 RID: 16114
	private readonly Action<bool> fuelAddedRemovedCallback;

	// Token: 0x04003EF3 RID: 16115
	public global::EntityRef<global::StorageContainer> fuelStorageInstance;

	// Token: 0x04003EF4 RID: 16116
	public float nextFuelCheckTime;

	// Token: 0x04003EF5 RID: 16117
	public bool cachedHasFuel;

	// Token: 0x04003EF6 RID: 16118
	public float pendingFuel;
}
