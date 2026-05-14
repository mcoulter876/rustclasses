using System;
using System.Collections.Generic;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000A0F RID: 2575
public class StorageMonitor : global::AppIOEntity
{
	// Token: 0x17000661 RID: 1633
	// (get) Token: 0x06005227 RID: 21031 RVA: 0x001D7EC0 File Offset: 0x001D60C0
	public override AppEntityType Type
	{
		get
		{
			return AppEntityType.StorageMonitor;
		}
	}

	// Token: 0x17000662 RID: 1634
	// (get) Token: 0x06005228 RID: 21032 RVA: 0x001D7EC4 File Offset: 0x001D60C4
	// (set) Token: 0x06005229 RID: 21033 RVA: 0x001D7ECC File Offset: 0x001D60CC
	public override bool Value
	{
		get
		{
			return base.IsOn();
		}
		set
		{
		}
	}

	// Token: 0x0600522A RID: 21034 RVA: 0x001D7ED0 File Offset: 0x001D60D0
	public StorageMonitor()
	{
		this._onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedRemoved);
		this._onItemAddedToStack = new Action<global::Item, int>(this.OnItemAddedToStack);
		this._onItemRemovedFromStack = new Action<global::Item, int>(this.OnItemRemovedFromStack);
		this._resetSwitchHandler = new Action(this.ResetSwitch);
	}

	// Token: 0x0600522B RID: 21035 RVA: 0x001D7F2C File Offset: 0x001D612C
	internal override void FillEntityPayload(AppEntityPayload payload)
	{
		base.FillEntityPayload(payload);
		global::StorageContainer storageContainer = this.GetStorageContainer();
		global::ContainerIOEntity containerIOEntity = this.GetContainerIOEntity();
		if ((storageContainer == null && containerIOEntity == null) || !base.HasFlag(global::BaseEntity.Flags.Reserved8))
		{
			return;
		}
		payload.items = Pool.Get<List<AppEntityPayload.Item>>();
		global::ItemContainer inventory = this.GetInventory();
		if (inventory == null)
		{
			return;
		}
		foreach (global::Item item in inventory.itemList)
		{
			AppEntityPayload.Item item2 = Pool.Get<AppEntityPayload.Item>();
			item2.itemId = (item.IsBlueprint() ? item.blueprintTargetDef.itemid : item.info.itemid);
			item2.quantity = item.amount;
			item2.itemIsBlueprint = item.IsBlueprint();
			payload.items.Add(item2);
		}
		payload.capacity = inventory.capacity;
		if (storageContainer != null)
		{
			global::BuildingPrivlidge buildingPrivlidge = storageContainer as global::BuildingPrivlidge;
			if (buildingPrivlidge != null)
			{
				payload.hasProtection = true;
				float protectedMinutes = buildingPrivlidge.GetProtectedMinutes(false);
				if (protectedMinutes > 0f)
				{
					payload.protectionExpiry = (uint)DateTimeOffset.UtcNow.AddMinutes((double)protectedMinutes).ToUnixTimeSeconds();
				}
			}
		}
	}

	// Token: 0x0600522C RID: 21036 RVA: 0x001D8078 File Offset: 0x001D6278
	public override void Init()
	{
		base.Init();
		global::ItemContainer inventory = this.GetInventory();
		if (inventory != null)
		{
			global::ItemContainer itemContainer = inventory;
			itemContainer.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Combine(itemContainer.onItemAddedRemoved, this._onItemAddedRemoved);
			global::ItemContainer itemContainer2 = inventory;
			itemContainer2.onItemAddedToStack = (Action<global::Item, int>)Delegate.Combine(itemContainer2.onItemAddedToStack, this._onItemAddedToStack);
			global::ItemContainer itemContainer3 = inventory;
			itemContainer3.onItemRemovedFromStack = (Action<global::Item, int>)Delegate.Combine(itemContainer3.onItemRemovedFromStack, this._onItemRemovedFromStack);
		}
	}

	// Token: 0x0600522D RID: 21037 RVA: 0x001D80EC File Offset: 0x001D62EC
	public override void DestroyShared()
	{
		base.DestroyShared();
		global::ItemContainer inventory = this.GetInventory();
		if (inventory != null)
		{
			global::ItemContainer itemContainer = inventory;
			itemContainer.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Remove(itemContainer.onItemAddedRemoved, this._onItemAddedRemoved);
			global::ItemContainer itemContainer2 = inventory;
			itemContainer2.onItemAddedToStack = (Action<global::Item, int>)Delegate.Remove(itemContainer2.onItemAddedToStack, this._onItemAddedToStack);
			global::ItemContainer itemContainer3 = inventory;
			itemContainer3.onItemRemovedFromStack = (Action<global::Item, int>)Delegate.Remove(itemContainer3.onItemRemovedFromStack, this._onItemRemovedFromStack);
		}
	}

	// Token: 0x0600522E RID: 21038 RVA: 0x001D8160 File Offset: 0x001D6360
	private global::StorageContainer GetStorageContainer()
	{
		return base.GetParentEntity() as global::StorageContainer;
	}

	// Token: 0x0600522F RID: 21039 RVA: 0x001D8170 File Offset: 0x001D6370
	private global::ContainerIOEntity GetContainerIOEntity()
	{
		return base.GetParentEntity() as global::ContainerIOEntity;
	}

	// Token: 0x06005230 RID: 21040 RVA: 0x001D8180 File Offset: 0x001D6380
	private global::ItemContainer GetInventory()
	{
		global::StorageContainer storageContainer = this.GetStorageContainer();
		global::ContainerIOEntity containerIOEntity = this.GetContainerIOEntity();
		if (storageContainer == null && containerIOEntity != null && containerIOEntity.inventory != null)
		{
			return containerIOEntity.inventory;
		}
		if (storageContainer != null && storageContainer.inventory != null && containerIOEntity == null)
		{
			return storageContainer.inventory;
		}
		return null;
	}

	// Token: 0x06005231 RID: 21041 RVA: 0x001D81E0 File Offset: 0x001D63E0
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (outputSlot == 0)
		{
			if (!base.IsOn())
			{
				return 0;
			}
			return Mathf.Min(1, this.GetCurrentEnergy());
		}
		else
		{
			if (outputSlot != 1)
			{
				return 0;
			}
			int currentEnergy = this.GetCurrentEnergy();
			if (!base.IsOn())
			{
				return currentEnergy;
			}
			return currentEnergy - 1;
		}
	}

	// Token: 0x06005232 RID: 21042 RVA: 0x001D8224 File Offset: 0x001D6424
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		bool flag = base.HasFlag(global::BaseEntity.Flags.Reserved8);
		base.UpdateHasPower(inputAmount, inputSlot);
		if (inputSlot == 0)
		{
			bool flag2 = inputAmount >= this.ConsumptionAmount();
			double realtimeSinceStartup = TimeEx.realtimeSinceStartup;
			if (flag2 && !flag && this._lastPowerOnUpdate < realtimeSinceStartup - 1.0)
			{
				this._lastPowerOnUpdate = realtimeSinceStartup;
				base.BroadcastValueChange();
			}
		}
	}

	// Token: 0x06005233 RID: 21043 RVA: 0x001D8280 File Offset: 0x001D6480
	private void OnItemAddedRemoved(global::Item item, bool added)
	{
		this.OnContainerChanged();
	}

	// Token: 0x06005234 RID: 21044 RVA: 0x001D8288 File Offset: 0x001D6488
	private void OnItemAddedToStack(global::Item item, int amount)
	{
		this.OnContainerChanged();
	}

	// Token: 0x06005235 RID: 21045 RVA: 0x001D8290 File Offset: 0x001D6490
	private void OnItemRemovedFromStack(global::Item item, int amount)
	{
		this.OnContainerChanged();
	}

	// Token: 0x06005236 RID: 21046 RVA: 0x001D8298 File Offset: 0x001D6498
	public void OnContainerChanged()
	{
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved8))
		{
			return;
		}
		base.Invoke(this._resetSwitchHandler, 0.5f);
		if (base.IsOn())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, true, false, false);
		base.SendNetworkUpdate_Flags();
		this.MarkDirty();
		base.BroadcastValueChange();
	}

	// Token: 0x06005237 RID: 21047 RVA: 0x001D82EC File Offset: 0x001D64EC
	private void ResetSwitch()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, false);
		base.SendNetworkUpdate_Flags();
		this.MarkDirty();
		base.BroadcastValueChange();
	}

	// Token: 0x0400405E RID: 16478
	public readonly Action<global::Item, bool> _onItemAddedRemoved;

	// Token: 0x0400405F RID: 16479
	private readonly Action<global::Item, int> _onItemAddedToStack;

	// Token: 0x04004060 RID: 16480
	private readonly Action<global::Item, int> _onItemRemovedFromStack;

	// Token: 0x04004061 RID: 16481
	private readonly Action _resetSwitchHandler;

	// Token: 0x04004062 RID: 16482
	private double _lastPowerOnUpdate;
}
