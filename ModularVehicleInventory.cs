using System;
using Facepunch;
using UnityEngine;

namespace Rust.Modular
{
	// Token: 0x0200181C RID: 6172
	public class ModularVehicleInventory : IDisposable
	{
		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06008F27 RID: 36647 RVA: 0x0032D6A0 File Offset: 0x0032B8A0
		public global::ItemContainer ModuleContainer
		{
			get
			{
				return this.moduleContainer;
			}
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06008F28 RID: 36648 RVA: 0x0032D6A8 File Offset: 0x0032B8A8
		public global::ItemContainer ChassisContainer
		{
			get
			{
				return this.chassisContainer;
			}
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06008F29 RID: 36649 RVA: 0x0032D6B0 File Offset: 0x0032B8B0
		public ItemContainerId UID
		{
			get
			{
				return this.moduleContainer.uid;
			}
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06008F2A RID: 36650 RVA: 0x0032D6C0 File Offset: 0x0032B8C0
		private int TotalSockets
		{
			get
			{
				return this.vehicle.TotalSockets;
			}
		}

		// Token: 0x06008F2B RID: 36651 RVA: 0x0032D6D0 File Offset: 0x0032B8D0
		public ModularVehicleInventory(global::BaseModularVehicle vehicle, global::ItemDefinition chassisItemDef, bool giveUID)
		{
			this.vehicle = vehicle;
			this.moduleContainer = this.CreateModuleInventory(vehicle, giveUID);
			this.chassisContainer = this.CreateChassisInventory(vehicle, giveUID);
			vehicle.AssociatedItemInstance = global::ItemManager.Create(chassisItemDef, 1, 0UL, true);
			if (!Rust.Application.isLoadingSave)
			{
				vehicle.AssociatedItemInstance.MoveToContainer(this.chassisContainer, 0, false, false, null, true);
			}
		}

		// Token: 0x06008F2C RID: 36652 RVA: 0x0032D734 File Offset: 0x0032B934
		public void Dispose()
		{
			foreach (global::Item item in this.moduleContainer.itemList)
			{
				item.OnDirty -= this.OnModuleItemChanged;
			}
			Pool.Free<global::ItemContainer>(ref this.moduleContainer);
			Pool.Free<global::ItemContainer>(ref this.chassisContainer);
		}

		// Token: 0x06008F2D RID: 36653 RVA: 0x0032D7AC File Offset: 0x0032B9AC
		public void GiveUIDs()
		{
			this.moduleContainer.GiveUID();
			this.chassisContainer.GiveUID();
		}

		// Token: 0x06008F2E RID: 36654 RVA: 0x0032D7C4 File Offset: 0x0032B9C4
		public bool SocketIsFree(int socketIndex, global::Item moduleItem = null)
		{
			global::Item item = null;
			int num = socketIndex;
			while (item == null && num >= 0)
			{
				item = this.moduleContainer.GetSlot(num);
				if (item != null)
				{
					if (item == moduleItem)
					{
						return true;
					}
					ItemModVehicleModule component = item.info.GetComponent<ItemModVehicleModule>();
					return num + component.socketsTaken - 1 < socketIndex;
				}
				else
				{
					num--;
				}
			}
			return true;
		}

		// Token: 0x06008F2F RID: 36655 RVA: 0x0032D814 File Offset: 0x0032BA14
		public bool SocketIsTaken(int socketIndex)
		{
			return !this.SocketIsFree(socketIndex, null);
		}

		// Token: 0x06008F30 RID: 36656 RVA: 0x0032D824 File Offset: 0x0032BA24
		public bool TryAddModuleItem(global::Item moduleItem, int socketIndex)
		{
			if (moduleItem == null)
			{
				Debug.LogError(base.GetType().Name + ": Can't add null item.");
				return false;
			}
			return moduleItem.MoveToContainer(this.moduleContainer, socketIndex, false, false, null, true);
		}

		// Token: 0x06008F31 RID: 36657 RVA: 0x0032D858 File Offset: 0x0032BA58
		public bool RemoveAndDestroy(global::Item itemToRemove)
		{
			bool result = this.moduleContainer.Remove(itemToRemove);
			itemToRemove.Remove(0f);
			return result;
		}

		// Token: 0x06008F32 RID: 36658 RVA: 0x0032D874 File Offset: 0x0032BA74
		public int TryGetFreeSocket(int socketsTaken)
		{
			return this.TryGetFreeSocket(null, socketsTaken);
		}

		// Token: 0x06008F33 RID: 36659 RVA: 0x0032D880 File Offset: 0x0032BA80
		public int TryGetFreeSocket(global::Item moduleItem, int socketsTaken)
		{
			for (int i = 0; i <= this.TotalSockets - socketsTaken; i++)
			{
				if (this.SocketsAreFree(i, socketsTaken, moduleItem))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06008F34 RID: 36660 RVA: 0x0032D8B0 File Offset: 0x0032BAB0
		public bool SocketsAreFree(int firstIndex, int socketsTaken, global::Item moduleItem = null)
		{
			if (firstIndex < 0 || firstIndex + socketsTaken > this.TotalSockets)
			{
				return false;
			}
			for (int i = firstIndex; i < firstIndex + socketsTaken; i++)
			{
				if (!this.SocketIsFree(i, moduleItem))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06008F35 RID: 36661 RVA: 0x0032D8EC File Offset: 0x0032BAEC
		public bool TrySyncModuleInventory(global::BaseVehicleModule moduleEntity, int firstSocketIndex)
		{
			if (firstSocketIndex < 0)
			{
				Debug.LogError(string.Format("{0}: Invalid socket index ({1}) for new module entity.", base.GetType().Name, firstSocketIndex), this.vehicle.gameObject);
				return false;
			}
			global::Item slot = this.moduleContainer.GetSlot(firstSocketIndex);
			int numSocketsTaken = moduleEntity.GetNumSocketsTaken();
			if (!this.SocketsAreFree(firstSocketIndex, numSocketsTaken, null) && (slot == null || moduleEntity.AssociatedItemInstance != slot))
			{
				Debug.LogError(string.Format("{0}: Sockets are not free for new module entity. First: {1} Taken: {2}", base.GetType().Name, firstSocketIndex, numSocketsTaken), this.vehicle.gameObject);
				return false;
			}
			if (slot != null)
			{
				return true;
			}
			global::Item item = global::ItemManager.Create(moduleEntity.AssociatedItemDef, 1, 0UL, true);
			item.condition = moduleEntity.health;
			moduleEntity.AssociatedItemInstance = item;
			bool flag = this.TryAddModuleItem(item, firstSocketIndex);
			if (flag)
			{
				this.vehicle.SetUpModule(moduleEntity, item);
				return flag;
			}
			item.Remove(0f);
			return flag;
		}

		// Token: 0x06008F36 RID: 36662 RVA: 0x0032D9D4 File Offset: 0x0032BBD4
		private bool SocketIsUsed(global::Item item, int slotIndex)
		{
			return !this.SocketIsFree(slotIndex, item);
		}

		// Token: 0x06008F37 RID: 36663 RVA: 0x0032D9E4 File Offset: 0x0032BBE4
		private global::ItemContainer CreateModuleInventory(global::BaseModularVehicle vehicle, bool giveUID)
		{
			global::ItemContainer itemContainer = Pool.Get<global::ItemContainer>();
			itemContainer.entityOwner = vehicle;
			itemContainer.allowedContents = global::ItemContainer.ContentsType.Generic;
			itemContainer.maxStackSize = 1;
			itemContainer.ServerInitialize(null, this.TotalSockets);
			if (giveUID)
			{
				itemContainer.GiveUID();
			}
			itemContainer.onItemAddedRemoved = new Action<global::Item, bool>(this.OnSocketInventoryAddRemove);
			itemContainer.canAcceptItem = new Func<global::Item, int, bool>(this.ItemFilter);
			itemContainer.slotIsReserved = new Func<global::Item, int, bool>(this.SocketIsUsed);
			return itemContainer;
		}

		// Token: 0x06008F38 RID: 36664 RVA: 0x0032DA5C File Offset: 0x0032BC5C
		private global::ItemContainer CreateChassisInventory(global::BaseModularVehicle vehicle, bool giveUID)
		{
			global::ItemContainer itemContainer = Pool.Get<global::ItemContainer>();
			itemContainer.entityOwner = vehicle;
			itemContainer.allowedContents = global::ItemContainer.ContentsType.Generic;
			itemContainer.maxStackSize = 1;
			itemContainer.ServerInitialize(null, 1);
			if (giveUID)
			{
				itemContainer.GiveUID();
			}
			return itemContainer;
		}

		// Token: 0x06008F39 RID: 36665 RVA: 0x0032DA98 File Offset: 0x0032BC98
		private void OnSocketInventoryAddRemove(global::Item moduleItem, bool added)
		{
			if (added)
			{
				this.ModuleItemAdded(moduleItem, moduleItem.position);
				return;
			}
			this.ModuleItemRemoved(moduleItem);
		}

		// Token: 0x06008F3A RID: 36666 RVA: 0x0032DAB4 File Offset: 0x0032BCB4
		private void ModuleItemAdded(global::Item moduleItem, int socketIndex)
		{
			ItemModVehicleModule component = moduleItem.info.GetComponent<ItemModVehicleModule>();
			if (!Rust.Application.isLoadingSave && this.vehicle.GetModuleForItem(moduleItem) == null)
			{
				this.vehicle.CreatePhysicalModuleEntity(moduleItem, component, socketIndex);
			}
			moduleItem.OnDirty += this.OnModuleItemChanged;
		}

		// Token: 0x06008F3B RID: 36667 RVA: 0x0032DB0C File Offset: 0x0032BD0C
		private void ModuleItemRemoved(global::Item moduleItem)
		{
			if (moduleItem == null)
			{
				Debug.LogError("Null module item removed.", this.vehicle.gameObject);
				return;
			}
			moduleItem.OnDirty -= this.OnModuleItemChanged;
			global::BaseVehicleModule moduleForItem = this.vehicle.GetModuleForItem(moduleItem);
			if (moduleForItem != null)
			{
				if (!moduleForItem.IsFullySpawned())
				{
					Debug.LogError("Module entity being removed before it's fully spawned. This could cause errors.", this.vehicle.gameObject);
				}
				moduleForItem.Kill(global::BaseNetworkable.DestroyMode.None);
				return;
			}
			Debug.Log("Couldn't find entity for this item.");
		}

		// Token: 0x06008F3C RID: 36668 RVA: 0x0032DB8C File Offset: 0x0032BD8C
		private void OnModuleItemChanged(global::Item moduleItem)
		{
			global::BaseVehicleModule moduleForItem = this.vehicle.GetModuleForItem(moduleItem);
			if (moduleForItem != null)
			{
				moduleForItem.SetHealth(moduleItem.condition);
				if (moduleForItem.FirstSocketIndex != moduleItem.position)
				{
					this.ModuleItemRemoved(moduleItem);
					this.ModuleItemAdded(moduleItem, moduleItem.position);
				}
			}
		}

		// Token: 0x06008F3D RID: 36669 RVA: 0x0032DBE0 File Offset: 0x0032BDE0
		private bool ItemFilter(global::Item item, int targetSlot)
		{
			string text;
			return this.vehicle.ModuleCanBeAdded(item, targetSlot, out text);
		}

		// Token: 0x04008919 RID: 35097
		private global::ItemContainer moduleContainer;

		// Token: 0x0400891A RID: 35098
		private global::ItemContainer chassisContainer;

		// Token: 0x0400891B RID: 35099
		private readonly global::BaseModularVehicle vehicle;
	}
}
