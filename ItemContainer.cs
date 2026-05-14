using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000BFE RID: 3070
public sealed class ItemContainer : global::IAmmoContainer, Pool.IPooled
{
	// Token: 0x1700070E RID: 1806
	// (get) Token: 0x06005A90 RID: 23184 RVA: 0x0020269C File Offset: 0x0020089C
	public bool HasAvailableSlotsDefined
	{
		get
		{
			return !this.availableSlots.IsEmpty<global::ItemSlot>();
		}
	}

	// Token: 0x06005A91 RID: 23185 RVA: 0x002026AC File Offset: 0x002008AC
	public void UpdateAvailableSlots(List<global::ItemSlot> newSlots)
	{
		this.availableSlots.Clear();
		if (newSlots != null)
		{
			this.availableSlots.AddRange(newSlots);
		}
	}

	// Token: 0x06005A92 RID: 23186 RVA: 0x002026C8 File Offset: 0x002008C8
	public bool HasFlag(global::ItemContainer.Flag f)
	{
		return (this.flags & f) == f;
	}

	// Token: 0x06005A93 RID: 23187 RVA: 0x002026D8 File Offset: 0x002008D8
	public void SetFlag(global::ItemContainer.Flag f, bool b)
	{
		if (b)
		{
			this.flags |= f;
			return;
		}
		this.flags &= ~f;
	}

	// Token: 0x06005A94 RID: 23188 RVA: 0x002026FC File Offset: 0x002008FC
	public bool IsLocked()
	{
		return this.HasFlag(global::ItemContainer.Flag.IsLocked);
	}

	// Token: 0x06005A95 RID: 23189 RVA: 0x00202708 File Offset: 0x00200908
	public bool PlayerItemInputBlocked()
	{
		return this.HasFlag(global::ItemContainer.Flag.NoItemInput);
	}

	// Token: 0x1700070F RID: 1807
	// (get) Token: 0x06005A96 RID: 23190 RVA: 0x00202718 File Offset: 0x00200918
	public bool HasLimitedAllowedItems
	{
		get
		{
			return this.onlyAllowedItems != null && this.onlyAllowedItems.Length != 0;
		}
	}

	// Token: 0x14000008 RID: 8
	// (add) Token: 0x06005A97 RID: 23191 RVA: 0x00202730 File Offset: 0x00200930
	// (remove) Token: 0x06005A98 RID: 23192 RVA: 0x00202768 File Offset: 0x00200968
	public event Action onDirty;

	// Token: 0x06005A99 RID: 23193 RVA: 0x002027A0 File Offset: 0x002009A0
	void Pool.IPooled.EnterPool()
	{
		this.flags = (global::ItemContainer.Flag)0;
		this.allowedContents = (global::ItemContainer.ContentsType)0;
		this.onlyAllowedItems = null;
		this.blockedItems = null;
		this.availableSlots.Clear();
		this.capacity = 2;
		if (this.uid.IsValid && Net.sv != null)
		{
			Net.sv.ReturnUID(this.uid.Value);
		}
		this.uid = default(ItemContainerId);
		this.temperature = 15f;
		this.parent = null;
		this.playerOwner = null;
		this.entityOwner = null;
		this.isServer = false;
		this.maxStackSize = 0;
		this.containerVolume = 0;
		this.onDirty = null;
		this.canAcceptItem = null;
		this.slotIsReserved = null;
		this.onItemAddedRemoved = null;
		this.onItemContentsChanged = null;
		this.onItemAddedToStack = null;
		this.onItemRemovedFromStack = null;
		this.onPreItemRemove = null;
		this.onItemRadiationChanged = null;
		this.onItemParentChanged = null;
		this.Clear();
		this.dirty = false;
	}

	// Token: 0x06005A9A RID: 23194 RVA: 0x00202898 File Offset: 0x00200A98
	void Pool.IPooled.LeavePool()
	{
	}

	// Token: 0x06005A9B RID: 23195 RVA: 0x0020289C File Offset: 0x00200A9C
	public float GetTemperature(int slot)
	{
		global::BaseOven baseOven = this.entityOwner as global::BaseOven;
		if (baseOven != null)
		{
			return baseOven.GetTemperature(slot);
		}
		return this.temperature;
	}

	// Token: 0x06005A9C RID: 23196 RVA: 0x002028C8 File Offset: 0x00200AC8
	public void ServerInitialize(global::Item parentItem, int iMaxCapacity)
	{
		this.parent = parentItem;
		this.capacity = iMaxCapacity;
		this.uid = default(ItemContainerId);
		this.isServer = true;
		if (this.allowedContents == (global::ItemContainer.ContentsType)0)
		{
			this.allowedContents = global::ItemContainer.ContentsType.Generic;
		}
		this.onItemRadiationChanged = (Action<global::Item, float>)Delegate.Combine(this.onItemRadiationChanged, new Action<global::Item, float>(this.BubbleUpRadiationChanged));
		this.MarkDirty();
	}

	// Token: 0x06005A9D RID: 23197 RVA: 0x00202930 File Offset: 0x00200B30
	public void GiveUID()
	{
		Assert.IsTrue(!this.uid.IsValid, "Calling GiveUID - but already has a uid!");
		this.uid = new ItemContainerId(Net.sv.TakeUID());
	}

	// Token: 0x06005A9E RID: 23198 RVA: 0x00202960 File Offset: 0x00200B60
	public void MarkDirty()
	{
		this.dirty = true;
		global::Item item = this.parent;
		if (item != null)
		{
			item.MarkDirty();
		}
		Action action = this.onDirty;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06005A9F RID: 23199 RVA: 0x0020298C File Offset: 0x00200B8C
	public global::DroppedItemContainer Drop(string prefab, Vector3 pos, Quaternion rot, float destroyPercent)
	{
		if (this.itemList == null || this.itemList.Count == 0)
		{
			return null;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(prefab, pos, rot, true);
		if (baseEntity == null)
		{
			return null;
		}
		global::DroppedItemContainer droppedItemContainer = baseEntity as global::DroppedItemContainer;
		if (droppedItemContainer != null)
		{
			droppedItemContainer.TakeFrom(new global::ItemContainer[]
			{
				this
			}, destroyPercent);
		}
		droppedItemContainer.Spawn();
		return droppedItemContainer;
	}

	// Token: 0x06005AA0 RID: 23200 RVA: 0x002029F8 File Offset: 0x00200BF8
	public static global::DroppedItemContainer Drop(string prefab, Vector3 pos, Quaternion rot, params global::ItemContainer[] containers)
	{
		int num = 0;
		foreach (global::ItemContainer itemContainer in containers)
		{
			num += ((itemContainer.itemList != null) ? itemContainer.itemList.Count : 0);
		}
		if (num == 0)
		{
			return null;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(prefab, pos, rot, true);
		if (baseEntity == null)
		{
			return null;
		}
		global::DroppedItemContainer droppedItemContainer = baseEntity as global::DroppedItemContainer;
		if (droppedItemContainer != null)
		{
			droppedItemContainer.TakeFrom(containers, 0f);
		}
		droppedItemContainer.Spawn();
		return droppedItemContainer;
	}

	// Token: 0x06005AA1 RID: 23201 RVA: 0x00202A78 File Offset: 0x00200C78
	public global::BaseEntity GetEntityOwner(bool returnHeldEntity = false)
	{
		global::ItemContainer itemContainer = this;
		for (int i = 0; i < 10; i++)
		{
			if (itemContainer.entityOwner != null)
			{
				return itemContainer.entityOwner;
			}
			if (itemContainer.playerOwner != null)
			{
				return itemContainer.playerOwner;
			}
			if (returnHeldEntity)
			{
				global::Item item = itemContainer.parent;
				global::BaseEntity baseEntity = (item != null) ? item.GetHeldEntity() : null;
				if (baseEntity != null)
				{
					return baseEntity;
				}
			}
			global::Item item2 = itemContainer.parent;
			global::ItemContainer itemContainer2 = (item2 != null) ? item2.parent : null;
			if (itemContainer2 == null || itemContainer2 == itemContainer)
			{
				return null;
			}
			itemContainer = itemContainer2;
		}
		return null;
	}

	// Token: 0x06005AA2 RID: 23202 RVA: 0x00202B00 File Offset: 0x00200D00
	public void OnChanged()
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			this.itemList[i].OnChanged();
		}
	}

	// Token: 0x06005AA3 RID: 23203 RVA: 0x00202B34 File Offset: 0x00200D34
	public global::Item FindItemByUID(ItemId iUID)
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			global::Item item = this.itemList[i];
			if (item.IsValid())
			{
				global::Item item2 = item.FindItem(iUID);
				if (item2 != null)
				{
					return item2;
				}
			}
		}
		return null;
	}

	// Token: 0x06005AA4 RID: 23204 RVA: 0x00202B7C File Offset: 0x00200D7C
	public bool IsFull(bool checkForPartialStacks = false)
	{
		if (!checkForPartialStacks)
		{
			return this.itemList.Count >= this.capacity;
		}
		if (this.itemList.Count < this.capacity)
		{
			return false;
		}
		foreach (global::Item item in this.itemList)
		{
			if (item.IsValid() && item.amount < item.MaxStackable())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005AA5 RID: 23205 RVA: 0x00202C14 File Offset: 0x00200E14
	public bool HasSpaceFor(global::Item item)
	{
		return !this.IsFull(false) || this.HasPartialStack(item);
	}

	// Token: 0x06005AA6 RID: 23206 RVA: 0x00202C28 File Offset: 0x00200E28
	public bool IsEmpty()
	{
		return this.itemList.Count == 0;
	}

	// Token: 0x06005AA7 RID: 23207 RVA: 0x00202C38 File Offset: 0x00200E38
	public bool HasPartialStack(global::Item toStack, out int slot)
	{
		slot = -1;
		foreach (global::Item item in this.itemList)
		{
			if (item.info.itemid == toStack.info.itemid && item.amount < item.MaxStackable() && toStack.CanStack(item))
			{
				slot = item.position;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005AA8 RID: 23208 RVA: 0x00202CC8 File Offset: 0x00200EC8
	public float GetRadioactiveMaterialInContainer()
	{
		float num = 0f;
		foreach (global::Item item in this.itemList)
		{
			num += item.radioactivity;
		}
		return num;
	}

	// Token: 0x06005AA9 RID: 23209 RVA: 0x00202D24 File Offset: 0x00200F24
	public bool HasPartialStack(global::Item toStack)
	{
		int num;
		return this.HasPartialStack(toStack, out num);
	}

	// Token: 0x06005AAA RID: 23210 RVA: 0x00202D3C File Offset: 0x00200F3C
	public bool CanAccept(global::Item item)
	{
		return !this.IsFull(false);
	}

	// Token: 0x06005AAB RID: 23211 RVA: 0x00202D4C File Offset: 0x00200F4C
	public int GetMaxTransferAmount(global::ItemDefinition def)
	{
		int num = this.ContainerMaxStackSize();
		foreach (global::Item item in this.itemList)
		{
			if (item.info == def)
			{
				num -= item.amount;
				if (num <= 0)
				{
					return 0;
				}
			}
		}
		return num;
	}

	// Token: 0x06005AAC RID: 23212 RVA: 0x00202DC4 File Offset: 0x00200FC4
	public void SetOnlyAllowedItem(global::ItemDefinition def)
	{
		this.SetOnlyAllowedItems(new global::ItemDefinition[]
		{
			def
		});
	}

	// Token: 0x06005AAD RID: 23213 RVA: 0x00202DD8 File Offset: 0x00200FD8
	public void SetOnlyAllowedItems(global::ItemDefinition[] baseItems, params global::ItemDefinition[] additionalItems)
	{
		this.onlyAllowedItems = (from item in baseItems.Concat(additionalItems)
		where item != null
		select item).ToArray<global::ItemDefinition>();
	}

	// Token: 0x06005AAE RID: 23214 RVA: 0x00202E10 File Offset: 0x00201010
	public void SetOnlyAllowedItems(params global::ItemDefinition[] defs)
	{
		int num = 0;
		for (int i = 0; i < defs.Length; i++)
		{
			if (defs[i] != null)
			{
				num++;
			}
		}
		this.onlyAllowedItems = new global::ItemDefinition[num];
		int num2 = 0;
		foreach (global::ItemDefinition itemDefinition in defs)
		{
			if (itemDefinition != null)
			{
				this.onlyAllowedItems[num2] = itemDefinition;
				num2++;
			}
		}
	}

	// Token: 0x06005AAF RID: 23215 RVA: 0x00202E7C File Offset: 0x0020107C
	public void SetBlacklist(global::ItemDefinition[] defs)
	{
		if (defs == null || defs.Length == 0)
		{
			return;
		}
		this.blockedItems = new HashSet<global::ItemDefinition>(defs);
	}

	// Token: 0x06005AB0 RID: 23216 RVA: 0x00202E94 File Offset: 0x00201094
	public bool Insert(global::Item item)
	{
		if (this.itemList.Contains(item))
		{
			return false;
		}
		if (this.IsFull(false))
		{
			return false;
		}
		this.itemList.Add(item);
		item.parent = this;
		if (!this.FindPosition(item))
		{
			return false;
		}
		this.MarkDirty();
		if (this.onItemAddedRemoved != null)
		{
			this.onItemAddedRemoved(item, true);
		}
		if (item.HasOnCycle)
		{
			if (this.itemsWithOnCycle == null)
			{
				this.itemsWithOnCycle = Pool.Get<ListHashSet<global::Item>>();
			}
			this.itemsWithOnCycle.Add(item);
		}
		global::Item item2 = this.parent;
		global::ItemContainer itemContainer = (item2 != null) ? item2.parent : null;
		if (itemContainer != null && itemContainer.onItemContentsChanged != null)
		{
			itemContainer.onItemContentsChanged(item, true);
		}
		Interface.CallHook("OnItemAddedToContainer", this, item);
		return true;
	}

	// Token: 0x06005AB1 RID: 23217 RVA: 0x00202F58 File Offset: 0x00201158
	public bool SlotTaken(global::Item item, int i)
	{
		return (this.slotIsReserved != null && this.slotIsReserved(item, i)) || this.GetSlot(i) != null;
	}

	// Token: 0x06005AB2 RID: 23218 RVA: 0x00202F80 File Offset: 0x00201180
	public global::Item GetSlot(int slot)
	{
		if (slot == -1)
		{
			return null;
		}
		int count = this.itemList.Count;
		foreach (global::Item item in this.itemList)
		{
			if (item.position == slot)
			{
				return item;
			}
		}
		return null;
	}

	// Token: 0x06005AB3 RID: 23219 RVA: 0x00202FF0 File Offset: 0x002011F0
	public bool QuickIndustrialPreCheck(global::Item toTransfer, Vector2i range, int fakeSlots, out int foundSlot)
	{
		int num = range.y - range.x + 1;
		int count = this.itemList.Count;
		int num2 = 0;
		foundSlot = -1;
		for (int i = 0; i < count; i++)
		{
			global::Item item = this.itemList[i];
			int position = item.position;
			if (position >= range.x && position <= range.y)
			{
				num2++;
				if (item.amount < item.info.stackable && !item.IsRemoved())
				{
					if (toTransfer.IsBlueprint())
					{
						if (item.blueprintTarget != toTransfer.blueprintTarget)
						{
							goto IL_BD;
						}
					}
					else if (item.info != toTransfer.info)
					{
						goto IL_BD;
					}
					if (item.instanceData == null || item.CanStack(toTransfer))
					{
						foundSlot = position;
						return true;
					}
				}
			}
			IL_BD:;
		}
		return num2 + fakeSlots < num;
	}

	// Token: 0x06005AB4 RID: 23220 RVA: 0x002030CC File Offset: 0x002012CC
	public bool FindPosition(global::Item item)
	{
		int position = item.position;
		item.position = -1;
		if (position >= 0 && !this.SlotTaken(item, position))
		{
			item.position = position;
			return true;
		}
		for (int i = 0; i < this.capacity; i++)
		{
			if (!this.SlotTaken(item, i))
			{
				item.position = i;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005AB5 RID: 23221 RVA: 0x00203124 File Offset: 0x00201324
	public bool HasItem(global::ItemDefinition searchFor)
	{
		if (searchFor == null)
		{
			return false;
		}
		foreach (global::Item item in this.itemList)
		{
			if (item != null && item.info == searchFor)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005AB6 RID: 23222 RVA: 0x00203194 File Offset: 0x00201394
	public void SetLocked(bool isLocked, bool lockSubItems = false)
	{
		this.SetFlag(global::ItemContainer.Flag.IsLocked, isLocked);
		if (lockSubItems)
		{
			this.SetSubItemsLocked(isLocked);
		}
		this.MarkDirty();
	}

	// Token: 0x06005AB7 RID: 23223 RVA: 0x002031B0 File Offset: 0x002013B0
	private void SetSubItemsLocked(bool isLocked)
	{
		if (this.itemList == null)
		{
			return;
		}
		foreach (global::Item item in this.itemList)
		{
			if (item != null && item.contents != null)
			{
				item.contents.SetLocked(isLocked, false);
			}
		}
	}

	// Token: 0x06005AB8 RID: 23224 RVA: 0x00203220 File Offset: 0x00201420
	public bool Remove(global::Item item)
	{
		if (!this.itemList.Contains(item))
		{
			return false;
		}
		Action<global::Item> action = this.onPreItemRemove;
		if (action != null)
		{
			action(item);
		}
		this.itemList.Remove(item);
		item.parent = null;
		Action<global::Item, global::Item> action2 = this.onItemParentChanged;
		if (action2 != null)
		{
			action2(this.parent, item);
		}
		Action<global::Item, bool> action3 = this.onItemAddedRemoved;
		if (action3 != null)
		{
			action3(item, false);
		}
		if (item.HasOnCycle)
		{
			this.itemsWithOnCycle.Remove(item);
			if (this.itemsWithOnCycle.IsEmpty<global::Item>())
			{
				Pool.FreeUnmanaged<global::Item>(ref this.itemsWithOnCycle);
			}
		}
		global::Item item2 = this.parent;
		global::ItemContainer itemContainer = (item2 != null) ? item2.parent : null;
		if (itemContainer != null && itemContainer.onItemContentsChanged != null)
		{
			itemContainer.onItemContentsChanged(item, false);
		}
		this.MarkDirty();
		Interface.CallHook("OnItemRemovedFromContainer", this, item);
		return true;
	}

	// Token: 0x06005AB9 RID: 23225 RVA: 0x002032FC File Offset: 0x002014FC
	public void Clear()
	{
		if (this.itemList.Count == 0)
		{
			return;
		}
		foreach (global::Item item in this.itemList)
		{
			Action<global::Item> action = this.onPreItemRemove;
			if (action != null)
			{
				action(item);
			}
			item.parent = null;
			item.Remove(0f);
			Action<global::Item, bool> action2 = this.onItemAddedRemoved;
			if (action2 != null)
			{
				action2(item, false);
			}
			global::Item item2 = this.parent;
			global::ItemContainer itemContainer = (item2 != null) ? item2.parent : null;
			if (itemContainer != null && itemContainer.onItemContentsChanged != null)
			{
				itemContainer.onItemContentsChanged(item, false);
			}
		}
		this.itemList.Clear();
		if (this.itemsWithOnCycle != null)
		{
			this.itemsWithOnCycle.Clear();
			Pool.FreeUnmanaged<global::Item>(ref this.itemsWithOnCycle);
		}
		this.MarkDirty();
	}

	// Token: 0x06005ABA RID: 23226 RVA: 0x002033E8 File Offset: 0x002015E8
	public void Kill()
	{
		this.parent = null;
		this.onDirty = null;
		this.canAcceptItem = null;
		this.slotIsReserved = null;
		this.onItemAddedRemoved = null;
		this.onItemContentsChanged = null;
		this.onPreItemRemove = null;
		if (this.uid.IsValid && Net.sv != null)
		{
			Net.sv.ReturnUID(this.uid.Value);
			this.uid = default(ItemContainerId);
		}
		this.Clear();
	}

	// Token: 0x06005ABB RID: 23227 RVA: 0x00203464 File Offset: 0x00201664
	public int GetAmount(int itemid, bool onlyUsableAmounts)
	{
		int num = 0;
		foreach (global::Item item in this.itemList)
		{
			if (item.info.itemid == itemid && (!onlyUsableAmounts || !item.IsBusy()))
			{
				num += item.amount;
			}
		}
		return num;
	}

	// Token: 0x06005ABC RID: 23228 RVA: 0x002034D8 File Offset: 0x002016D8
	public int GetAmount(int blueprintBaseId, int itemId, bool onlyUsableAmounts)
	{
		int num = 0;
		foreach (global::Item item in this.itemList)
		{
			if (item.info.itemid == blueprintBaseId && item.blueprintTarget == itemId && (!onlyUsableAmounts || !item.IsBusy()))
			{
				num += item.amount;
			}
		}
		return num;
	}

	// Token: 0x06005ABD RID: 23229 RVA: 0x00203554 File Offset: 0x00201754
	public int GetOkConditionAmount(int itemid, bool onlyUsableAmounts)
	{
		int num = 0;
		foreach (global::Item item in this.itemList)
		{
			if (item.info.itemid == itemid && (!onlyUsableAmounts || !item.IsBusy()) && item.condition > 0f)
			{
				num += item.amount;
			}
		}
		return num;
	}

	// Token: 0x06005ABE RID: 23230 RVA: 0x002035D4 File Offset: 0x002017D4
	public global::Item FindItemByItemID(int itemid)
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			global::Item item = this.itemList[i];
			if (item.info.itemid == itemid)
			{
				return item;
			}
		}
		return null;
	}

	// Token: 0x06005ABF RID: 23231 RVA: 0x00203618 File Offset: 0x00201818
	public global::Item FindItemByItemName(string name)
	{
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(name);
		if (itemDefinition == null)
		{
			return null;
		}
		for (int i = 0; i < this.itemList.Count; i++)
		{
			if (this.itemList[i].info == itemDefinition)
			{
				return this.itemList[i];
			}
		}
		return null;
	}

	// Token: 0x06005AC0 RID: 23232 RVA: 0x00203674 File Offset: 0x00201874
	public global::Item FindBySubEntityID(NetworkableId subEntityID)
	{
		if (!subEntityID.IsValid)
		{
			return null;
		}
		foreach (global::Item item in this.itemList)
		{
			if (item.instanceData != null && item.instanceData.subEntity == subEntityID)
			{
				return item;
			}
		}
		return null;
	}

	// Token: 0x06005AC1 RID: 23233 RVA: 0x002036F0 File Offset: 0x002018F0
	public void FindItemsByItemID(List<global::Item> list, int itemid)
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			global::Item item = this.itemList[i];
			if (item.info.itemid == itemid)
			{
				list.Add(item);
			}
		}
	}

	// Token: 0x06005AC2 RID: 23234 RVA: 0x00203738 File Offset: 0x00201938
	public void FindItemsByItemID(int itemId, BufferList<global::Item> found)
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			global::Item item = this.itemList[i];
			if (item.info.itemid == itemId)
			{
				found.Add(item);
			}
		}
	}

	// Token: 0x06005AC3 RID: 23235 RVA: 0x00203780 File Offset: 0x00201980
	public ProtoBuf.ItemContainer Save(bool bIncludeContainer = true)
	{
		ProtoBuf.ItemContainer itemContainer = Pool.Get<ProtoBuf.ItemContainer>();
		itemContainer.contents = Pool.Get<List<ProtoBuf.Item>>();
		itemContainer.UID = this.uid;
		itemContainer.slots = this.capacity;
		itemContainer.temperature = this.temperature;
		itemContainer.allowedContents = (int)this.allowedContents;
		if (this.HasLimitedAllowedItems)
		{
			itemContainer.allowedItems = Pool.Get<List<int>>();
			for (int i = 0; i < this.onlyAllowedItems.Length; i++)
			{
				if (this.onlyAllowedItems[i] != null)
				{
					itemContainer.allowedItems.Add(this.onlyAllowedItems[i].itemid);
				}
			}
		}
		itemContainer.flags = (int)this.flags;
		itemContainer.maxStackSize = this.maxStackSize;
		itemContainer.volume = this.containerVolume;
		if (this.availableSlots != null && this.availableSlots.Count > 0)
		{
			itemContainer.availableSlots = Pool.Get<List<int>>();
			for (int j = 0; j < this.availableSlots.Count; j++)
			{
				itemContainer.availableSlots.Add((int)this.availableSlots[j]);
			}
		}
		for (int k = 0; k < this.itemList.Count; k++)
		{
			global::Item item = this.itemList[k];
			if (item.IsValid())
			{
				itemContainer.contents.Add(item.Save(bIncludeContainer, true));
			}
		}
		return itemContainer;
	}

	// Token: 0x06005AC4 RID: 23236 RVA: 0x002038D0 File Offset: 0x00201AD0
	public void Load(ProtoBuf.ItemContainer container)
	{
		using (TimeWarning.New("ItemContainer.Load", 0))
		{
			this.uid = container.UID;
			this.capacity = container.slots;
			this.temperature = container.temperature;
			this.flags = (global::ItemContainer.Flag)container.flags;
			this.allowedContents = (global::ItemContainer.ContentsType)((container.allowedContents == 0) ? 1 : container.allowedContents);
			if (container.allowedItems != null && container.allowedItems.Count > 0)
			{
				this.onlyAllowedItems = new global::ItemDefinition[container.allowedItems.Count];
				for (int i = 0; i < container.allowedItems.Count; i++)
				{
					this.onlyAllowedItems[i] = global::ItemManager.FindItemDefinition(container.allowedItems[i]);
				}
			}
			else
			{
				this.onlyAllowedItems = null;
			}
			this.maxStackSize = container.maxStackSize;
			this.containerVolume = container.volume;
			this.availableSlots.Clear();
			if (container.availableSlots != null)
			{
				for (int j = 0; j < container.availableSlots.Count; j++)
				{
					this.availableSlots.Add((global::ItemSlot)container.availableSlots[j]);
				}
			}
			List<global::Item> list = this.itemList;
			this.itemList = Pool.Get<List<global::Item>>();
			ListHashSet<global::Item> listHashSet = this.itemsWithOnCycle;
			if (listHashSet != null)
			{
				listHashSet.Clear();
			}
			using (TimeWarning.New("container.contents", 0))
			{
				foreach (ProtoBuf.Item item in container.contents)
				{
					global::Item item2 = null;
					foreach (global::Item item3 in list)
					{
						if (item3.uid == item.UID)
						{
							item2 = item3;
							break;
						}
					}
					item2 = global::ItemManager.Load(item, item2, this.isServer);
					if (item2 != null)
					{
						item2.parent = this;
						item2.position = item.slot;
						this.Insert(item2);
					}
				}
			}
			using (TimeWarning.New("Delete old items", 0))
			{
				foreach (global::Item item4 in list)
				{
					if (!this.itemList.Contains(item4))
					{
						item4.Remove(0f);
					}
				}
			}
			Pool.Free<global::Item>(ref list, false);
			if (this.itemsWithOnCycle != null && this.itemsWithOnCycle.IsEmpty<global::Item>())
			{
				Pool.Free<global::Item>(ref this.itemsWithOnCycle, false);
			}
			this.dirty = true;
		}
	}

	// Token: 0x06005AC5 RID: 23237 RVA: 0x00203C10 File Offset: 0x00201E10
	public global::BasePlayer GetOwnerPlayer()
	{
		return this.playerOwner;
	}

	// Token: 0x06005AC6 RID: 23238 RVA: 0x00203C18 File Offset: 0x00201E18
	public int ContainerMaxStackSize()
	{
		if (this.maxStackSize <= 0)
		{
			return int.MaxValue;
		}
		return this.maxStackSize;
	}

	// Token: 0x06005AC7 RID: 23239 RVA: 0x00203C30 File Offset: 0x00201E30
	public int Take(List<global::Item> collect, int itemid, int iAmount, bool takeBroken = true)
	{
		int num = 0;
		if (iAmount == 0)
		{
			return num;
		}
		List<global::Item> list = Pool.Get<List<global::Item>>();
		foreach (global::Item item in this.itemList)
		{
			if (item.info.itemid == itemid && (takeBroken || !item.info.condition.enabled || item.condition > 0f))
			{
				int num2 = iAmount - num;
				if (num2 > 0)
				{
					if (item.amount > num2)
					{
						num += num2;
						global::Item item2 = item.SplitItem(num2);
						if (item2 == null)
						{
							break;
						}
						item2.CollectedForCrafting(this.playerOwner);
						if (collect != null)
						{
							collect.Add(item2);
							break;
						}
						break;
					}
					else
					{
						if (item.amount <= num2)
						{
							num += item.amount;
							list.Add(item);
							if (collect != null)
							{
								collect.Add(item);
							}
						}
						if (num == iAmount)
						{
							break;
						}
					}
				}
			}
		}
		foreach (global::Item item3 in list)
		{
			item3.RemoveFromContainer();
		}
		Pool.Free<global::Item>(ref list, false);
		return num;
	}

	// Token: 0x06005AC8 RID: 23240 RVA: 0x00203D74 File Offset: 0x00201F74
	public bool TryTakeOne(int itemid, out global::Item item)
	{
		item = null;
		foreach (global::Item item2 in this.itemList)
		{
			if (item2.info.itemid == itemid)
			{
				if (item2.amount > 1)
				{
					item2.MarkDirty();
					item2.amount--;
					global::Item item3 = global::ItemManager.CreateByItemID(itemid, 1, 0UL);
					item3.amount = 1;
					item3.CollectedForCrafting(this.playerOwner);
					item = item3;
					break;
				}
				item = item2;
				break;
			}
		}
		if (item != null)
		{
			item.RemoveFromContainer();
			return true;
		}
		return false;
	}

	// Token: 0x06005AC9 RID: 23241 RVA: 0x00203E24 File Offset: 0x00202024
	public bool GiveItem(global::Item item, global::ItemContainer container = null, global::GiveItemOptions options = global::GiveItemOptions.None)
	{
		return item != null && ((container != null && item.MoveToContainer(container, -1, true, false, null, true)) || item.MoveToContainer(this, -1, true, false, null, true));
	}

	// Token: 0x17000710 RID: 1808
	// (get) Token: 0x06005ACA RID: 23242 RVA: 0x00203E4C File Offset: 0x0020204C
	public Vector3 dropPosition
	{
		get
		{
			if (this.playerOwner)
			{
				return this.playerOwner.GetDropPosition();
			}
			if (this.entityOwner)
			{
				return this.entityOwner.GetDropPosition();
			}
			if (this.parent != null)
			{
				global::BaseEntity worldEntity = this.parent.GetWorldEntity();
				if (worldEntity != null)
				{
					return worldEntity.GetDropPosition();
				}
			}
			Debug.LogWarning("ItemContainer.dropPosition dropped through");
			return Vector3.zero;
		}
	}

	// Token: 0x17000711 RID: 1809
	// (get) Token: 0x06005ACB RID: 23243 RVA: 0x00203EC0 File Offset: 0x002020C0
	public Vector3 dropVelocity
	{
		get
		{
			if (this.playerOwner)
			{
				return this.playerOwner.GetDropVelocity();
			}
			if (this.entityOwner)
			{
				return this.entityOwner.GetDropVelocity();
			}
			if (this.parent != null)
			{
				global::BaseEntity worldEntity = this.parent.GetWorldEntity();
				if (worldEntity != null)
				{
					return worldEntity.GetDropVelocity();
				}
			}
			Debug.LogWarning("ItemContainer.dropVelocity dropped through");
			return Vector3.zero;
		}
	}

	// Token: 0x17000712 RID: 1810
	// (get) Token: 0x06005ACC RID: 23244 RVA: 0x00203F34 File Offset: 0x00202134
	public int OnCycleCount
	{
		get
		{
			ListHashSet<global::Item> listHashSet = this.itemsWithOnCycle;
			if (listHashSet == null)
			{
				return 0;
			}
			return listHashSet.Count;
		}
	}

	// Token: 0x06005ACD RID: 23245 RVA: 0x00203F48 File Offset: 0x00202148
	public void OnCycle(float delta)
	{
		if (this.itemsWithOnCycle == null)
		{
			return;
		}
		using (TimeWarning.New("ItemContainer.OnCycle", 0))
		{
			foreach (global::Item item in this.itemsWithOnCycle)
			{
				if (item.IsValid())
				{
					item.OnCycle(delta);
				}
			}
		}
	}

	// Token: 0x06005ACE RID: 23246 RVA: 0x00203FD0 File Offset: 0x002021D0
	public global::Item FindAmmo(AmmoTypes ammoType)
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			global::Item item = this.itemList[i].FindAmmo(ammoType);
			if (item != null)
			{
				return item;
			}
		}
		return null;
	}

	// Token: 0x06005ACF RID: 23247 RVA: 0x0020400C File Offset: 0x0020220C
	public void FindAmmo(List<global::Item> list, AmmoTypes ammoType)
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			this.itemList[i].FindAmmo(list, ammoType);
		}
	}

	// Token: 0x06005AD0 RID: 23248 RVA: 0x00204044 File Offset: 0x00202244
	public bool HasAmmo(AmmoTypes ammoType)
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			if (this.itemList[i].HasAmmo(ammoType))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005AD1 RID: 23249 RVA: 0x00204080 File Offset: 0x00202280
	public int GetAmmoAmount(global::ItemDefinition specificAmmo)
	{
		int num = 0;
		for (int i = 0; i < this.itemList.Count; i++)
		{
			num += ((this.itemList[i].info == specificAmmo) ? this.itemList[i].amount : 0);
		}
		return num;
	}

	// Token: 0x06005AD2 RID: 23250 RVA: 0x002040D8 File Offset: 0x002022D8
	public int GetAmmoAmount(AmmoTypes ammoType)
	{
		int num = 0;
		for (int i = 0; i < this.itemList.Count; i++)
		{
			num += this.itemList[i].GetAmmoAmount(ammoType);
		}
		return num;
	}

	// Token: 0x06005AD3 RID: 23251 RVA: 0x00204114 File Offset: 0x00202314
	public int TotalItemAmount()
	{
		int num = 0;
		for (int i = 0; i < this.itemList.Count; i++)
		{
			num += this.itemList[i].amount;
		}
		return num;
	}

	// Token: 0x06005AD4 RID: 23252 RVA: 0x00204150 File Offset: 0x00202350
	public bool HasAny(global::ItemDefinition itemDef)
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			global::Item item = this.itemList[i];
			if (item.info == itemDef && item.amount > 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005AD5 RID: 23253 RVA: 0x0020419C File Offset: 0x0020239C
	public bool HasAnyWithSpace(global::ItemDefinition itemDef)
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			global::Item item = this.itemList[i];
			if (item.info == itemDef && item.amount > 0 && item.amount < item.info.stackable)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005AD6 RID: 23254 RVA: 0x002041FC File Offset: 0x002023FC
	public int GetTotalItemAmount(global::Item item, int slotStartInclusive, int slotEndInclusive)
	{
		int num = 0;
		foreach (global::Item item2 in this.itemList)
		{
			if (item2.position >= slotStartInclusive && item2.position <= slotEndInclusive)
			{
				if (item.IsBlueprint())
				{
					if (item2.IsBlueprint() && item2.blueprintTarget == item.blueprintTarget)
					{
						num += item2.amount;
					}
				}
				else if (item2.info == item.info || item2.info.isRedirectOf == item.info || item.info.isRedirectOf == item2.info)
				{
					num += item2.amount;
				}
				else if (item2.info.isRedirectOf != null && item2.info.isRedirectOf == item.info.isRedirectOf)
				{
					num += item2.amount;
				}
			}
		}
		return num;
	}

	// Token: 0x06005AD7 RID: 23255 RVA: 0x00204324 File Offset: 0x00202524
	public int TotalItemAmount(global::ItemDefinition itemDef)
	{
		int num = 0;
		for (int i = 0; i < this.itemList.Count; i++)
		{
			global::Item item = this.itemList[i];
			if (item.info == itemDef)
			{
				num += item.amount;
			}
		}
		return num;
	}

	// Token: 0x06005AD8 RID: 23256 RVA: 0x00204370 File Offset: 0x00202570
	public int GetTotalCategoryAmount(global::ItemCategory category, int slotStartInclusive, int slotEndInclusive)
	{
		int num = 0;
		for (int i = slotStartInclusive; i <= slotEndInclusive; i++)
		{
			global::Item slot = this.GetSlot(i);
			if (slot != null && slot.info.category == category)
			{
				num += slot.amount;
			}
		}
		return num;
	}

	// Token: 0x06005AD9 RID: 23257 RVA: 0x002043B0 File Offset: 0x002025B0
	public void AddItem(global::ItemDefinition itemToCreate, int amount, ulong skin = 0UL, global::ItemContainer.LimitStack limitStack = global::ItemContainer.LimitStack.Existing)
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			if (amount == 0)
			{
				return;
			}
			if (!(this.itemList[i].info != itemToCreate))
			{
				int num = this.itemList[i].MaxStackable();
				if (num > this.itemList[i].amount || limitStack == global::ItemContainer.LimitStack.None)
				{
					this.MarkDirty();
					this.itemList[i].amount += amount;
					amount -= amount;
					if (this.itemList[i].amount > num && limitStack != global::ItemContainer.LimitStack.None)
					{
						amount = this.itemList[i].amount - num;
						if (amount > 0)
						{
							this.itemList[i].amount -= amount;
						}
					}
				}
			}
		}
		if (amount == 0)
		{
			return;
		}
		int num2 = (limitStack == global::ItemContainer.LimitStack.All) ? Mathf.Min(itemToCreate.stackable, this.ContainerMaxStackSize()) : int.MaxValue;
		if (num2 > 0)
		{
			while (amount > 0)
			{
				int num3 = Mathf.Min(amount, num2);
				global::Item item = global::ItemManager.Create(itemToCreate, num3, skin, true);
				amount -= num3;
				if (!item.MoveToContainer(this, -1, true, false, null, true))
				{
					item.Remove(0f);
				}
			}
		}
	}

	// Token: 0x06005ADA RID: 23258 RVA: 0x002044F0 File Offset: 0x002026F0
	public bool TryMoveAllItems(global::ItemContainer target)
	{
		for (int i = this.itemList.Count - 1; i >= 0; i--)
		{
			if (!this.itemList[i].MoveToContainer(target, -1, true, false, null, true))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005ADB RID: 23259 RVA: 0x00204534 File Offset: 0x00202734
	public void MoveAllItems(global::ItemContainer target)
	{
		for (int i = this.itemList.Count - 1; i >= 0; i--)
		{
			this.itemList[i].MoveToContainer(target, -1, true, false, null, true);
		}
	}

	// Token: 0x06005ADC RID: 23260 RVA: 0x00204574 File Offset: 0x00202774
	public void RemoveFractionOfContainer(List<global::Item> removedItems, float removeFraction)
	{
		removeFraction = Mathf.Clamp01(removeFraction);
		if (this.itemList.Count == 0)
		{
			return;
		}
		if (removeFraction == 0f)
		{
			return;
		}
		List<global::Item> list = Pool.Get<List<global::Item>>();
		Dictionary<global::ItemDefinition, float> dictionary = Pool.Get<Dictionary<global::ItemDefinition, float>>();
		for (int i = this.itemList.Count - 1; i >= 0; i--)
		{
			global::Item item = this.itemList[i];
			if (item.amount == 1)
			{
				list.Add(item);
			}
			else
			{
				float num = (float)item.amount * removeFraction;
				int num2 = Mathf.FloorToInt(num);
				float num3 = num - (float)num2;
				if (num3 > 0f)
				{
					float num4;
					if (!dictionary.TryGetValue(item.info, out num4))
					{
						float num5 = num3;
						if (UnityEngine.Random.Range(0f, 1f) < num5)
						{
							num3 = -1f + num5;
							num2++;
						}
						else
						{
							num3 += removeFraction;
						}
						dictionary.Add(item.info, num3);
					}
					else
					{
						num3 += num4;
						if (num3 > 1f)
						{
							num2++;
							num3 -= 1f;
						}
						dictionary[item.info] = num3;
					}
				}
				if (num2 > 0)
				{
					if (num2 == item.amount)
					{
						removedItems.Add(item);
						item.RemoveFromContainer();
					}
					else
					{
						removedItems.Add(item.SplitItem(num2));
					}
				}
			}
		}
		int num6 = Mathf.RoundToInt((float)list.Count * removeFraction);
		list.Shuffle((uint)UnityEngine.Random.Range(0, 1000000000));
		for (int j = 0; j < num6; j++)
		{
			global::Item item2 = list[j];
			removedItems.Add(item2);
			item2.RemoveFromContainer();
		}
		Pool.FreeUnmanaged<global::Item>(ref list);
		Pool.FreeUnmanaged<global::ItemDefinition, float>(ref dictionary);
	}

	// Token: 0x06005ADD RID: 23261 RVA: 0x0020471C File Offset: 0x0020291C
	public void RemoveItemsFromContainer(List<global::Item> removedItems, string[] targetItems)
	{
		for (int i = this.itemList.Count - 1; i >= 0; i--)
		{
			global::Item item = this.itemList[i];
			foreach (string b in targetItems)
			{
				if (item.info.shortname == b)
				{
					item.RemoveFromContainer();
					removedItems.Add(item);
					break;
				}
			}
		}
	}

	// Token: 0x06005ADE RID: 23262 RVA: 0x00204788 File Offset: 0x00202988
	public void MergeAllStacks()
	{
		List<global::Item> list = Pool.Get<List<global::Item>>();
		list.AddRange(this.itemList);
		foreach (global::Item item in list)
		{
			item.RemoveFromContainer();
		}
		foreach (global::Item item2 in list)
		{
			item2.MoveToContainer(this, -1, true, false, null, true);
		}
		Pool.Free<global::Item>(ref list, false);
	}

	// Token: 0x06005ADF RID: 23263 RVA: 0x00204830 File Offset: 0x00202A30
	public void OnMovedToWorld()
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			this.itemList[i].OnMovedToWorld();
		}
	}

	// Token: 0x06005AE0 RID: 23264 RVA: 0x00204864 File Offset: 0x00202A64
	public void OnRemovedFromWorld()
	{
		for (int i = 0; i < this.itemList.Count; i++)
		{
			this.itemList[i].OnRemovedFromWorld();
		}
	}

	// Token: 0x06005AE1 RID: 23265 RVA: 0x00204898 File Offset: 0x00202A98
	public uint ContentsDeepHash(bool ignoreBackContents = false)
	{
		uint num = 0U;
		for (int i = 0; i < this.capacity; i++)
		{
			global::Item slot = this.GetSlot(i);
			if (slot != null)
			{
				num = CRC.Compute32(num, slot.info.itemid);
				num = CRC.Compute32(num, slot.skin);
				num = CRC.Compute32(num, slot.uid.Value);
				if ((!slot.IsBackpack() || !ignoreBackContents) && slot.contents != null)
				{
					for (int j = 0; j < slot.contents.capacity; j++)
					{
						if (slot.contents.GetSlot(j) != null)
						{
							num = CRC.Compute32(num, slot.info.itemid);
						}
					}
				}
			}
		}
		return num;
	}

	// Token: 0x06005AE2 RID: 23266 RVA: 0x00204944 File Offset: 0x00202B44
	public global::ItemContainer FindContainer(ItemContainerId id)
	{
		if (id == this.uid)
		{
			return this;
		}
		for (int i = 0; i < this.itemList.Count; i++)
		{
			global::Item item = this.itemList[i];
			if (item.contents != null)
			{
				global::ItemContainer itemContainer = item.contents.FindContainer(id);
				if (itemContainer != null)
				{
					return itemContainer;
				}
			}
		}
		return null;
	}

	// Token: 0x06005AE3 RID: 23267 RVA: 0x002049A0 File Offset: 0x00202BA0
	public global::ItemContainer.CanAcceptResult CanAcceptItem(global::Item item, int targetPos)
	{
		if (this.canAcceptItem != null && !this.canAcceptItem(item, targetPos))
		{
			return global::ItemContainer.CanAcceptResult.CannotAccept;
		}
		if (this.isServer && this.availableSlots != null && this.availableSlots.Count > 0)
		{
			if (item.info.occupySlots == (global::ItemSlot)0 || item.info.occupySlots == global::ItemSlot.None)
			{
				return global::ItemContainer.CanAcceptResult.CannotAccept;
			}
			if (item.isBroken)
			{
				return global::ItemContainer.CanAcceptResult.CannotAccept;
			}
			int num = 0;
			foreach (global::ItemSlot itemSlot in this.availableSlots)
			{
				num |= (int)itemSlot;
			}
			if ((num & (int)item.info.occupySlots) != (int)item.info.occupySlots)
			{
				return global::ItemContainer.CanAcceptResult.CannotAcceptRightNow;
			}
		}
		if ((this.allowedContents & item.info.itemType) != item.info.itemType)
		{
			return global::ItemContainer.CanAcceptResult.CannotAccept;
		}
		if (this.HasLimitedAllowedItems)
		{
			bool flag = false;
			for (int i = 0; i < this.onlyAllowedItems.Length; i++)
			{
				if (this.onlyAllowedItems[i] == item.info)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return global::ItemContainer.CanAcceptResult.CannotAccept;
			}
		}
		object obj = Interface.CallHook("CanAcceptItem", this, item, targetPos);
		if (obj is global::ItemContainer.CanAcceptResult)
		{
			return (global::ItemContainer.CanAcceptResult)obj;
		}
		if (this.blockedItems != null && this.blockedItems.Contains(item.info))
		{
			return global::ItemContainer.CanAcceptResult.CannotAccept;
		}
		if (item.GetItemVolume() > this.containerVolume)
		{
			return global::ItemContainer.CanAcceptResult.CannotAccept;
		}
		return global::ItemContainer.CanAcceptResult.CanAccept;
	}

	// Token: 0x06005AE4 RID: 23268 RVA: 0x00204B28 File Offset: 0x00202D28
	public bool HasBackpackItem()
	{
		foreach (global::Item item in this.itemList)
		{
			if (!item.isBroken && item.IsBackpack())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005AE5 RID: 23269 RVA: 0x00204B8C File Offset: 0x00202D8C
	public void BubbleUpRadiationChanged(global::Item item, float amount)
	{
		if (this.parent != null && this.parent.parent != null)
		{
			global::Item item2 = this.parent;
			if (item2 == null)
			{
				return;
			}
			global::ItemContainer itemContainer = item2.parent;
			if (itemContainer == null)
			{
				return;
			}
			Action<global::Item, float> action = itemContainer.onItemRadiationChanged;
			if (action == null)
			{
				return;
			}
			action(this.parent, 0f);
		}
	}

	// Token: 0x04004869 RID: 18537
	public const int BackpackSlotIndex = 7;

	// Token: 0x0400486A RID: 18538
	public global::ItemContainer.Flag flags;

	// Token: 0x0400486B RID: 18539
	public global::ItemContainer.ContentsType allowedContents;

	// Token: 0x0400486C RID: 18540
	public global::ItemDefinition[] onlyAllowedItems;

	// Token: 0x0400486D RID: 18541
	public HashSet<global::ItemDefinition> blockedItems;

	// Token: 0x0400486E RID: 18542
	public List<global::ItemSlot> availableSlots = new List<global::ItemSlot>();

	// Token: 0x0400486F RID: 18543
	public int capacity = 2;

	// Token: 0x04004870 RID: 18544
	public ItemContainerId uid;

	// Token: 0x04004871 RID: 18545
	public bool dirty;

	// Token: 0x04004872 RID: 18546
	public List<global::Item> itemList = new List<global::Item>();

	// Token: 0x04004873 RID: 18547
	public float temperature = 15f;

	// Token: 0x04004874 RID: 18548
	public global::Item parent;

	// Token: 0x04004875 RID: 18549
	public global::BasePlayer playerOwner;

	// Token: 0x04004876 RID: 18550
	public global::BaseEntity entityOwner;

	// Token: 0x04004877 RID: 18551
	public bool isServer;

	// Token: 0x04004878 RID: 18552
	public int maxStackSize;

	// Token: 0x04004879 RID: 18553
	public int containerVolume;

	// Token: 0x0400487B RID: 18555
	public Func<global::Item, int, bool> canAcceptItem;

	// Token: 0x0400487C RID: 18556
	public Func<global::Item, int, bool> slotIsReserved;

	// Token: 0x0400487D RID: 18557
	public Action<global::Item, bool> onItemAddedRemoved;

	// Token: 0x0400487E RID: 18558
	public Action<global::Item, int, int> onItemPositionChanged;

	// Token: 0x0400487F RID: 18559
	public Action<global::Item, bool> onItemContentsChanged;

	// Token: 0x04004880 RID: 18560
	public Action<global::Item, int> onItemAddedToStack;

	// Token: 0x04004881 RID: 18561
	public Action<global::Item, int> onItemRemovedFromStack;

	// Token: 0x04004882 RID: 18562
	public Action<global::Item> onPreItemRemove;

	// Token: 0x04004883 RID: 18563
	public Action<global::Item, float> onItemRadiationChanged;

	// Token: 0x04004884 RID: 18564
	public Action<global::Item, global::Item> onItemParentChanged;

	// Token: 0x04004885 RID: 18565
	private ListHashSet<global::Item> itemsWithOnCycle;

	// Token: 0x02000BFF RID: 3071
	[Flags]
	public enum Flag
	{
		// Token: 0x04004887 RID: 18567
		IsPlayer = 1,
		// Token: 0x04004888 RID: 18568
		Clothing = 2,
		// Token: 0x04004889 RID: 18569
		Belt = 4,
		// Token: 0x0400488A RID: 18570
		SingleType = 8,
		// Token: 0x0400488B RID: 18571
		IsLocked = 16,
		// Token: 0x0400488C RID: 18572
		ShowSlotsOnIcon = 32,
		// Token: 0x0400488D RID: 18573
		NoBrokenItems = 64,
		// Token: 0x0400488E RID: 18574
		NoItemInput = 128,
		// Token: 0x0400488F RID: 18575
		ContentsHidden = 256,
		// Token: 0x04004890 RID: 18576
		IsArmor = 512
	}

	// Token: 0x02000C00 RID: 3072
	[Flags]
	public enum ContentsType
	{
		// Token: 0x04004892 RID: 18578
		Generic = 1,
		// Token: 0x04004893 RID: 18579
		Liquid = 2
	}

	// Token: 0x02000C01 RID: 3073
	public enum LimitStack
	{
		// Token: 0x04004895 RID: 18581
		None,
		// Token: 0x04004896 RID: 18582
		Existing,
		// Token: 0x04004897 RID: 18583
		All
	}

	// Token: 0x02000C02 RID: 3074
	public enum CanAcceptResult
	{
		// Token: 0x04004899 RID: 18585
		CanAccept,
		// Token: 0x0400489A RID: 18586
		CannotAccept,
		// Token: 0x0400489B RID: 18587
		CannotAcceptRightNow
	}
}
