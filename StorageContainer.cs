using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002D3 RID: 723
public class StorageContainer : global::DecayEntity, global::IItemContainerEntity, global::IIdealSlotEntity, global::ILootableEntity, global::IInventoryProvider, global::LootPanel.IHasLootPanel, global::IContainerSounds, global::IIndustrialStorageCallbackReceiver, global::PlayerInventory.ICanMoveFrom
{
	// Token: 0x06002EBE RID: 11966 RVA: 0x0012A084 File Offset: 0x00128284
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("StorageContainer.OnRpcMessage", 0))
		{
			if (rpc == 331989034U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenLoot ");
				}
				using (TimeWarning.New("RPC_OpenLoot", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(331989034U, "RPC_OpenLoot", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_OpenLoot(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_OpenLoot", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000346 RID: 838
	// (get) Token: 0x06002EBF RID: 11967 RVA: 0x0012A238 File Offset: 0x00128438
	public Translate.Phrase LootPanelTitle
	{
		get
		{
			return this.panelTitle;
		}
	}

	// Token: 0x06002EC0 RID: 11968 RVA: 0x0012A240 File Offset: 0x00128440
	public virtual void OnDrawGizmos()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.yellow;
		Gizmos.DrawCube(this.dropPosition, Vector3.one * 0.1f);
		Gizmos.color = Color.white;
		Gizmos.DrawRay(this.dropPosition, this.dropVelocity);
	}

	// Token: 0x06002EC1 RID: 11969 RVA: 0x0012A29C File Offset: 0x0012849C
	public override bool HasSlot(global::BaseEntity.Slot slot)
	{
		return (this.isLockable && slot == global::BaseEntity.Slot.Lock) || (this.isMonitorable && slot == global::BaseEntity.Slot.StorageMonitor) || base.HasSlot(slot);
	}

	// Token: 0x17000347 RID: 839
	// (get) Token: 0x06002EC2 RID: 11970 RVA: 0x0012A2C0 File Offset: 0x001284C0
	public global::ItemContainer inventory
	{
		get
		{
			return this._inventory;
		}
	}

	// Token: 0x17000348 RID: 840
	// (get) Token: 0x06002EC3 RID: 11971 RVA: 0x0012A2C8 File Offset: 0x001284C8
	public Transform Transform
	{
		get
		{
			return base.transform;
		}
	}

	// Token: 0x17000349 RID: 841
	// (get) Token: 0x06002EC4 RID: 11972 RVA: 0x0012A2D0 File Offset: 0x001284D0
	public bool DropsLoot
	{
		get
		{
			return this.dropsLoot;
		}
	}

	// Token: 0x1700034A RID: 842
	// (get) Token: 0x06002EC5 RID: 11973 RVA: 0x0012A2D8 File Offset: 0x001284D8
	public bool DropFloats
	{
		get
		{
			return this.dropFloats;
		}
	}

	// Token: 0x1700034B RID: 843
	// (get) Token: 0x06002EC6 RID: 11974 RVA: 0x0012A2E0 File Offset: 0x001284E0
	public float DestroyLootPercent
	{
		get
		{
			if (!this.ShouldDropDeployableCorpse(this.lastAttacker, this.lastDamage))
			{
				return this.dropLootDestroyPercent;
			}
			return 0f;
		}
	}

	// Token: 0x1700034C RID: 844
	// (get) Token: 0x06002EC7 RID: 11975 RVA: 0x0012A304 File Offset: 0x00128504
	// (set) Token: 0x06002EC8 RID: 11976 RVA: 0x0012A30C File Offset: 0x0012850C
	public ulong LastLootedBy { get; set; }

	// Token: 0x1700034D RID: 845
	// (get) Token: 0x06002EC9 RID: 11977 RVA: 0x0012A318 File Offset: 0x00128518
	// (set) Token: 0x06002ECA RID: 11978 RVA: 0x0012A320 File Offset: 0x00128520
	public global::BasePlayer LastLootedByPlayer { get; set; }

	// Token: 0x06002ECB RID: 11979 RVA: 0x0012A32C File Offset: 0x0012852C
	public bool MoveAllInventoryItems(global::ItemContainer from)
	{
		return global::StorageContainer.MoveAllInventoryItems(from, this._inventory);
	}

	// Token: 0x06002ECC RID: 11980 RVA: 0x0012A33C File Offset: 0x0012853C
	public static bool MoveAllInventoryItems(global::ItemContainer source, global::ItemContainer dest)
	{
		bool flag = true;
		for (int i = 0; i < Mathf.Min(source.capacity, dest.capacity); i++)
		{
			global::Item slot = source.GetSlot(i);
			if (slot != null)
			{
				bool flag2 = slot.MoveToContainer(dest, -1, true, false, null, true);
				if (flag && !flag2)
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	// Token: 0x06002ECD RID: 11981 RVA: 0x0012A388 File Offset: 0x00128588
	public virtual void ReceiveInventoryFromItem(global::Item item)
	{
		if (item.contents != null)
		{
			global::StorageContainer.MoveAllInventoryItems(item.contents, this._inventory);
		}
	}

	// Token: 0x06002ECE RID: 11982 RVA: 0x0012A3A4 File Offset: 0x001285A4
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		bool flag = base.GetSlot(global::BaseEntity.Slot.Lock) != null;
		this.pickupErrorToFormat.Item2 = this.pickup.itemTarget.displayName;
		if (flag)
		{
			this.pickupErrorToFormat.Item1 = global::BaseCombatEntity.PickupErrors.ItemHasLock;
			return false;
		}
		if (this.pickup.requireEmptyInv && this._inventory != null && !this.inventory.IsEmpty())
		{
			this.pickupErrorToFormat.Item1 = global::BaseCombatEntity.PickupErrors.ItemInventoryMustBeEmpty;
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x06002ECF RID: 11983 RVA: 0x0012A428 File Offset: 0x00128628
	public override void OnPickedUp(global::Item createdItem, global::BasePlayer player)
	{
		base.OnPickedUp(createdItem, player);
		if (createdItem != null && createdItem.contents != null)
		{
			global::StorageContainer.MoveAllInventoryItems(this._inventory, createdItem.contents);
			return;
		}
		for (int i = 0; i < this._inventory.capacity; i++)
		{
			global::Item slot = this._inventory.GetSlot(i);
			if (slot != null)
			{
				slot.RemoveFromContainer();
				player.GiveItem(slot, global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
			}
		}
	}

	// Token: 0x06002ED0 RID: 11984 RVA: 0x0012A490 File Offset: 0x00128690
	public override void ServerInit()
	{
		if (this._inventory == null)
		{
			this.CreateInventory(true);
			this.OnInventoryFirstCreated(this._inventory);
		}
		else
		{
			this._inventory.SetBlacklist(this.blockedItems);
		}
		base.ServerInit();
	}

	// Token: 0x06002ED1 RID: 11985 RVA: 0x0012A4C8 File Offset: 0x001286C8
	public virtual void OnInventoryFirstCreated(global::ItemContainer container)
	{
	}

	// Token: 0x06002ED2 RID: 11986 RVA: 0x0012A4CC File Offset: 0x001286CC
	public virtual void OnItemAddedOrRemoved(global::Item item, bool added)
	{
	}

	// Token: 0x06002ED3 RID: 11987 RVA: 0x0012A4D0 File Offset: 0x001286D0
	public virtual void OnItemAddedToStack(global::Item item, int amount)
	{
	}

	// Token: 0x06002ED4 RID: 11988 RVA: 0x0012A4D4 File Offset: 0x001286D4
	public virtual void OnItemRemovedFromStack(global::Item item, int amount)
	{
	}

	// Token: 0x06002ED5 RID: 11989 RVA: 0x0012A4D8 File Offset: 0x001286D8
	public virtual void OnItemPositionChanged(global::Item item, int from, int to)
	{
	}

	// Token: 0x06002ED6 RID: 11990 RVA: 0x0012A4DC File Offset: 0x001286DC
	public virtual bool ItemFilter(global::Item item, int targetSlot)
	{
		object obj = Interface.CallHook("OnItemFilter", item, this, targetSlot);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.onlyAcceptCategory == global::ItemCategory.All || item.info.category == this.onlyAcceptCategory;
	}

	// Token: 0x06002ED7 RID: 11991 RVA: 0x0012A52C File Offset: 0x0012872C
	public void CreateInventory(bool giveUID)
	{
		Debug.Assert(this._inventory == null, "Double init of inventory!");
		this._inventory = Facepunch.Pool.Get<global::ItemContainer>();
		this._inventory.entityOwner = this;
		this._inventory.allowedContents = ((this.allowedContents == (global::ItemContainer.ContentsType)0) ? global::ItemContainer.ContentsType.Generic : this.allowedContents);
		this._inventory.SetOnlyAllowedItems(this.allowedItems, new global::ItemDefinition[]
		{
			this.allowedItem,
			this.allowedItem2
		});
		this._inventory.SetBlacklist(this.blockedItems);
		this._inventory.maxStackSize = this.maxStackSize;
		this._inventory.ServerInitialize(null, this.inventorySlots);
		if (giveUID)
		{
			this._inventory.GiveUID();
		}
		this._inventory.onDirty += this.OnInventoryDirty;
		this._inventory.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
		this._inventory.onItemAddedToStack = new Action<global::Item, int>(this.OnItemAddedToStack);
		this._inventory.onItemRemovedFromStack = new Action<global::Item, int>(this.OnItemRemovedFromStack);
		this._inventory.onItemPositionChanged = new Action<global::Item, int, int>(this.OnItemPositionChanged);
		this._inventory.canAcceptItem = new Func<global::Item, int, bool>(this.ItemFilter);
	}

	// Token: 0x06002ED8 RID: 11992 RVA: 0x0012A67C File Offset: 0x0012887C
	public override void PreServerLoad()
	{
		base.PreServerLoad();
		this.CreateInventory(false);
	}

	// Token: 0x06002ED9 RID: 11993 RVA: 0x0012A68C File Offset: 0x0012888C
	public void OnIndustrialItemTransferBegins()
	{
		this.isTransferringIndustrialItem = true;
		this.triggerInventoryDirty = false;
	}

	// Token: 0x06002EDA RID: 11994 RVA: 0x0012A69C File Offset: 0x0012889C
	public void OnIndustrialItemTransferEnd()
	{
		this.isTransferringIndustrialItem = false;
		if (this.triggerInventoryDirty)
		{
			this.OnInventoryDirty();
		}
	}

	// Token: 0x06002EDB RID: 11995 RVA: 0x0012A6B4 File Offset: 0x001288B4
	protected virtual void OnInventoryDirty()
	{
		if (this.isTransferringIndustrialItem)
		{
			this.triggerInventoryDirty = true;
			return;
		}
		global::IndustrialStorageAdaptor industrialStorageAdaptor;
		if (this.HasAttachedStorageAdaptor(out industrialStorageAdaptor))
		{
			industrialStorageAdaptor.RequestSort();
		}
		base.InvalidateNetworkCache();
	}

	// Token: 0x06002EDC RID: 11996 RVA: 0x0012A6E8 File Offset: 0x001288E8
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this._inventory != null && !this._inventory.uid.IsValid)
		{
			this._inventory.GiveUID();
		}
		base.SetFlag(global::BaseEntity.Flags.Open, false, false, true);
	}

	// Token: 0x06002EDD RID: 11997 RVA: 0x0012A720 File Offset: 0x00128920
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (this._inventory != null)
		{
			Facepunch.Pool.Free<global::ItemContainer>(ref this._inventory);
		}
	}

	// Token: 0x06002EDE RID: 11998 RVA: 0x0012A73C File Offset: 0x0012893C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_OpenLoot(global::BaseEntity.RPCMessage rpc)
	{
		if (!this.isLootable)
		{
			return;
		}
		global::BasePlayer player = rpc.player;
		if (!player || !player.CanInteract())
		{
			return;
		}
		this.PlayerOpenLoot(player, "", true);
	}

	// Token: 0x06002EDF RID: 11999 RVA: 0x0012A778 File Offset: 0x00128978
	public virtual string GetPanelName()
	{
		return this.panelName;
	}

	// Token: 0x06002EE0 RID: 12000 RVA: 0x0012A780 File Offset: 0x00128980
	public virtual global::PlayerInventory.CanMoveFromResponse CanMoveFrom(global::BasePlayer player, global::Item item)
	{
		return new global::PlayerInventory.CanMoveFromResponse(!this._inventory.IsLocked(), global::PlayerInventoryErrors.ContainerLocked);
	}

	// Token: 0x06002EE1 RID: 12001 RVA: 0x0012A79C File Offset: 0x0012899C
	public virtual bool CanOpenLootPanel(global::BasePlayer player, string panelName)
	{
		if (!this.CanBeLooted(player))
		{
			return false;
		}
		global::BaseLock @lock = base.GetLock();
		if (@lock != null && !@lock.OnTryToOpen(player))
		{
			player.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.ContainerLocked, false, Array.Empty<string>());
			return false;
		}
		return true;
	}

	// Token: 0x06002EE2 RID: 12002 RVA: 0x0012A7E4 File Offset: 0x001289E4
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return ((!this.needsBuildingPrivilegeToUse && !global::StorageContainer.ShouldRequireAuthIfNoCodelock(this, this.requireAuthIfNotLocked)) || player.CanBuild()) && (!this.mustBeMountedToUse || player.isMounted) && base.CanBeLooted(player);
	}

	// Token: 0x06002EE3 RID: 12003 RVA: 0x0012A824 File Offset: 0x00128A24
	public virtual void AddContainers(global::PlayerLoot loot)
	{
		loot.AddContainer(this._inventory);
	}

	// Token: 0x06002EE4 RID: 12004 RVA: 0x0012A834 File Offset: 0x00128A34
	public virtual bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		if (Interface.CallHook("CanLootEntity", player, this) != null)
		{
			return false;
		}
		if (base.IsLocked() || base.IsTransferring())
		{
			player.ShowToast(global::GameTip.Styles.Red_Normal, global::StorageContainer.LockedMessage, false, Array.Empty<string>());
			return false;
		}
		if (this.onlyOneUser && base.IsOpen())
		{
			player.ShowToast(global::GameTip.Styles.Red_Normal, global::StorageContainer.InUseMessage, false, Array.Empty<string>());
			return false;
		}
		if (panelToOpen == "")
		{
			panelToOpen = this.panelName;
		}
		if (!this.CanOpenLootPanel(player, panelToOpen))
		{
			return false;
		}
		if (player.inventory.loot.StartLootingEntity(this, doPositionChecks))
		{
			base.SetFlag(global::BaseEntity.Flags.Open, true, false, true);
			this.AddContainers(player.inventory.loot);
			player.inventory.loot.SendImmediate();
			player.ClientRPC(global::RpcTarget.Player("RPC_OpenLootPanel", player), panelToOpen);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return true;
		}
		return false;
	}

	// Token: 0x06002EE5 RID: 12005 RVA: 0x0012A918 File Offset: 0x00128B18
	public virtual void PlayerStoppedLooting(global::BasePlayer player)
	{
		Interface.CallHook("OnLootEntityEnd", player, this);
		base.SetFlag(global::BaseEntity.Flags.Open, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002EE6 RID: 12006 RVA: 0x0012A938 File Offset: 0x00128B38
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			if (this._inventory != null)
			{
				info.msg.storageBox = Facepunch.Pool.Get<StorageBox>();
				info.msg.storageBox.contents = this._inventory.Save(true);
				return;
			}
			Debug.LogWarning("Storage container without inventory: " + this.ToString());
		}
	}

	// Token: 0x06002EE7 RID: 12007 RVA: 0x0012A9A0 File Offset: 0x00128BA0
	public override void OnDied(global::HitInfo info)
	{
		this.DropItems((info != null) ? info.Initiator : null);
		base.OnDied(info);
	}

	// Token: 0x06002EE8 RID: 12008 RVA: 0x0012A9BC File Offset: 0x00128BBC
	public override void OnDeployableCorpseSpawned(global::BaseEntity corpse)
	{
		base.OnDeployableCorpseSpawned(corpse);
		global::ContainerCorpse containerCorpse = corpse as global::ContainerCorpse;
		if (containerCorpse != null)
		{
			containerCorpse.TakeFrom(new global::ItemContainer[]
			{
				this.inventory
			}, global::StorageContainer.corpseItemsSavedPercent);
		}
	}

	// Token: 0x06002EE9 RID: 12009 RVA: 0x0012A9F4 File Offset: 0x00128BF4
	public virtual void DropItems(global::BaseEntity initiator = null)
	{
		global::StorageContainer.DropItems(this, initiator);
	}

	// Token: 0x06002EEA RID: 12010 RVA: 0x0012AA00 File Offset: 0x00128C00
	public static void DropItems(global::IItemContainerEntity containerEntity, global::BaseEntity initiator = null)
	{
		global::ItemContainer inventory = containerEntity.inventory;
		if (inventory == null || inventory.itemList == null || inventory.itemList.Count == 0)
		{
			return;
		}
		if (!containerEntity.DropsLoot)
		{
			return;
		}
		if (containerEntity.ShouldDropItemsIndividually() || (inventory.itemList.Count == 1 && !containerEntity.DropFloats))
		{
			if (initiator != null)
			{
				containerEntity.DropBonusItems(initiator, inventory);
			}
			global::DropUtil.DropItems(inventory, containerEntity.GetDropPosition());
			return;
		}
		string prefab = containerEntity.DropFloats ? "assets/prefabs/misc/item drop/item_drop_buoyant.prefab" : "assets/prefabs/misc/item drop/item_drop.prefab";
		inventory.Drop(prefab, containerEntity.GetDropPosition(), containerEntity.Transform.rotation, containerEntity.DestroyLootPercent) != null;
	}

	// Token: 0x06002EEB RID: 12011 RVA: 0x0012AAAC File Offset: 0x00128CAC
	public virtual void DropBonusItems(global::BaseEntity initiator, global::ItemContainer container)
	{
	}

	// Token: 0x06002EEC RID: 12012 RVA: 0x0012AAB0 File Offset: 0x00128CB0
	public override Vector3 GetDropPosition()
	{
		return base.transform.localToWorldMatrix.MultiplyPoint(this.dropPosition);
	}

	// Token: 0x06002EED RID: 12013 RVA: 0x0012AAD8 File Offset: 0x00128CD8
	public override Vector3 GetDropVelocity()
	{
		return this.GetInheritedDropVelocity() + base.transform.localToWorldMatrix.MultiplyVector(this.dropPosition);
	}

	// Token: 0x06002EEE RID: 12014 RVA: 0x0012AB0C File Offset: 0x00128D0C
	public virtual bool ShouldDropItemsIndividually()
	{
		return false;
	}

	// Token: 0x06002EEF RID: 12015 RVA: 0x0012AB10 File Offset: 0x00128D10
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.storageBox != null)
		{
			if (this._inventory != null)
			{
				this._inventory.Load(info.msg.storageBox.contents);
				this._inventory.capacity = this.inventorySlots;
				return;
			}
			Debug.LogWarning("Storage container without inventory: " + this.ToString());
		}
	}

	// Token: 0x06002EF0 RID: 12016 RVA: 0x0012AB7C File Offset: 0x00128D7C
	public virtual int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item)
	{
		return -1;
	}

	// Token: 0x06002EF1 RID: 12017 RVA: 0x0012AB80 File Offset: 0x00128D80
	public virtual ItemContainerId GetIdealContainer(global::BasePlayer player, global::Item item, ItemMoveModifier modifier)
	{
		return default(ItemContainerId);
	}

	// Token: 0x06002EF2 RID: 12018 RVA: 0x0012AB98 File Offset: 0x00128D98
	public virtual void GetAllInventories(List<global::ItemContainer> list)
	{
		list.Add(this.inventory);
	}

	// Token: 0x06002EF3 RID: 12019 RVA: 0x0012ABA8 File Offset: 0x00128DA8
	public static bool ShouldRequireAuthIfNoCodelock(global::BaseEntity container, bool containerRequiresAuth)
	{
		return global::StorageContainer.canRequireAuthIfNoLock && containerRequiresAuth && container.GetLock() == null;
	}

	// Token: 0x06002EF4 RID: 12020 RVA: 0x0012ABC4 File Offset: 0x00128DC4
	public bool OccupiedCheck(global::BasePlayer player = null)
	{
		return (player != null && player.inventory.loot.entitySource == this) || !this.onlyOneUser || !base.IsOpen();
	}

	// Token: 0x06002EF5 RID: 12021 RVA: 0x0012ABFC File Offset: 0x00128DFC
	protected bool HasAttachedStorageAdaptor()
	{
		if (this.children == null)
		{
			return false;
		}
		using (List<global::BaseEntity>.Enumerator enumerator = this.children.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is global::IndustrialStorageAdaptor)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06002EF6 RID: 12022 RVA: 0x0012AC60 File Offset: 0x00128E60
	public bool HasAttachedStorageAdaptor(out global::IndustrialStorageAdaptor adaptor)
	{
		bool result;
		using (TimeWarning.New("HasAttachedStorageAdaptor", 0))
		{
			if (this.cachedAdaptor != null)
			{
				adaptor = this.cachedAdaptor;
				result = true;
			}
			else
			{
				adaptor = null;
				if (this.children == null)
				{
					result = false;
				}
				else
				{
					foreach (global::BaseEntity baseEntity in this.children)
					{
						global::IndustrialStorageAdaptor industrialStorageAdaptor = baseEntity as global::IndustrialStorageAdaptor;
						if (industrialStorageAdaptor != null)
						{
							adaptor = industrialStorageAdaptor;
							this.cachedAdaptor = industrialStorageAdaptor;
							return true;
						}
					}
					result = false;
				}
			}
		}
		return result;
	}

	// Token: 0x06002EF7 RID: 12023 RVA: 0x0012AD14 File Offset: 0x00128F14
	protected bool HasAttachedStorageMonitor()
	{
		if (this.children == null)
		{
			return false;
		}
		using (List<global::BaseEntity>.Enumerator enumerator = this.children.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is global::StorageMonitor)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x04001A62 RID: 6754
	[Header("Storage Container")]
	public static readonly Translate.Phrase LockedMessage = new Translate.Phrase("storage.locked", "Can't loot right now");

	// Token: 0x04001A63 RID: 6755
	public static readonly Translate.Phrase InUseMessage = new Translate.Phrase("storage.in_use", "Already in use");

	// Token: 0x04001A64 RID: 6756
	public int inventorySlots = 6;

	// Token: 0x04001A65 RID: 6757
	public bool dropsLoot = true;

	// Token: 0x04001A66 RID: 6758
	public float dropLootDestroyPercent;

	// Token: 0x04001A67 RID: 6759
	public bool dropFloats;

	// Token: 0x04001A68 RID: 6760
	public bool isLootable = true;

	// Token: 0x04001A69 RID: 6761
	public bool isLockable = true;

	// Token: 0x04001A6A RID: 6762
	public bool isMonitorable;

	// Token: 0x04001A6B RID: 6763
	public string panelName = "generic";

	// Token: 0x04001A6C RID: 6764
	public Translate.Phrase panelTitle = new Translate.Phrase("loot", "Loot");

	// Token: 0x04001A6D RID: 6765
	public global::ItemContainer.ContentsType allowedContents;

	// Token: 0x04001A6E RID: 6766
	public global::ItemDefinition allowedItem;

	// Token: 0x04001A6F RID: 6767
	public global::ItemDefinition allowedItem2;

	// Token: 0x04001A70 RID: 6768
	public global::ItemDefinition[] allowedItems;

	// Token: 0x04001A71 RID: 6769
	public global::ItemDefinition[] blockedItems;

	// Token: 0x04001A72 RID: 6770
	public int maxStackSize;

	// Token: 0x04001A73 RID: 6771
	public bool needsBuildingPrivilegeToUse;

	// Token: 0x04001A74 RID: 6772
	public bool requireAuthIfNotLocked;

	// Token: 0x04001A75 RID: 6773
	public bool allowSorting;

	// Token: 0x04001A76 RID: 6774
	[ServerVar]
	public static bool canRequireAuthIfNoLock = false;

	// Token: 0x04001A77 RID: 6775
	public bool mustBeMountedToUse;

	// Token: 0x04001A78 RID: 6776
	public global::SoundDefinition openSound;

	// Token: 0x04001A79 RID: 6777
	public global::SoundDefinition closeSound;

	// Token: 0x04001A7A RID: 6778
	[Header("Item Dropping")]
	public Vector3 dropPosition;

	// Token: 0x04001A7B RID: 6779
	public Vector3 dropVelocity = Vector3.forward;

	// Token: 0x04001A7C RID: 6780
	public global::ItemCategory onlyAcceptCategory = global::ItemCategory.All;

	// Token: 0x04001A7D RID: 6781
	public bool onlyOneUser;

	// Token: 0x04001A7E RID: 6782
	[ServerVar]
	public static bool dropCorpseOnDeath;

	// Token: 0x04001A7F RID: 6783
	[ServerVar]
	public static float corpseItemsSavedPercent = 0.5f;

	// Token: 0x04001A80 RID: 6784
	public global::ItemContainer _inventory;

	// Token: 0x04001A83 RID: 6787
	public bool isTransferringIndustrialItem;

	// Token: 0x04001A84 RID: 6788
	private bool triggerInventoryDirty;

	// Token: 0x04001A85 RID: 6789
	private global::IndustrialStorageAdaptor cachedAdaptor;
}
