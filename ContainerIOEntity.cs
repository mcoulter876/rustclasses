using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001AF RID: 431
public class ContainerIOEntity : global::IOEntity, global::IItemContainerEntity, global::IIdealSlotEntity, global::ILootableEntity, global::IInventoryProvider, global::LootPanel.IHasLootPanel, global::IContainerSounds
{
	// Token: 0x06001E4F RID: 7759 RVA: 0x000BCE78 File Offset: 0x000BB078
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ContainerIOEntity.OnRpcMessage", 0))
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

	// Token: 0x170001C6 RID: 454
	// (get) Token: 0x06001E50 RID: 7760 RVA: 0x000BD02C File Offset: 0x000BB22C
	public Translate.Phrase LootPanelTitle
	{
		get
		{
			return this.panelTitle;
		}
	}

	// Token: 0x170001C7 RID: 455
	// (get) Token: 0x06001E51 RID: 7761 RVA: 0x000BD034 File Offset: 0x000BB234
	public global::ItemContainer inventory
	{
		get
		{
			return this._inventory;
		}
	}

	// Token: 0x170001C8 RID: 456
	// (get) Token: 0x06001E52 RID: 7762 RVA: 0x000BD03C File Offset: 0x000BB23C
	public Transform Transform
	{
		get
		{
			return base.transform;
		}
	}

	// Token: 0x170001C9 RID: 457
	// (get) Token: 0x06001E53 RID: 7763 RVA: 0x000BD044 File Offset: 0x000BB244
	public bool DropsLoot
	{
		get
		{
			return this.dropsLoot;
		}
	}

	// Token: 0x170001CA RID: 458
	// (get) Token: 0x06001E54 RID: 7764 RVA: 0x000BD04C File Offset: 0x000BB24C
	public bool DropFloats
	{
		get
		{
			return this.dropFloats;
		}
	}

	// Token: 0x170001CB RID: 459
	// (get) Token: 0x06001E55 RID: 7765 RVA: 0x000BD054 File Offset: 0x000BB254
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

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x06001E56 RID: 7766 RVA: 0x000BD078 File Offset: 0x000BB278
	// (set) Token: 0x06001E57 RID: 7767 RVA: 0x000BD080 File Offset: 0x000BB280
	public ulong LastLootedBy { get; set; }

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x06001E58 RID: 7768 RVA: 0x000BD08C File Offset: 0x000BB28C
	// (set) Token: 0x06001E59 RID: 7769 RVA: 0x000BD094 File Offset: 0x000BB294
	public global::BasePlayer LastLootedByPlayer { get; set; }

	// Token: 0x06001E5A RID: 7770 RVA: 0x000BD0A0 File Offset: 0x000BB2A0
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		this.pickupErrorToFormat.Item2 = this.pickup.itemTarget.displayName;
		if (this.isLockable && base.GetSlot(global::BaseEntity.Slot.Lock) != null)
		{
			this.pickupErrorToFormat.Item1 = global::BaseCombatEntity.PickupErrors.ItemHasLock;
			return false;
		}
		if (this.children.Count != 0)
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemHasAttachment, this.pickup.itemTarget.displayName);
			return false;
		}
		if (this.pickup.requireEmptyInv && this._inventory != null && !this._inventory.IsEmpty())
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemInventoryMustBeEmpty, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x06001E5B RID: 7771 RVA: 0x000BD16C File Offset: 0x000BB36C
	public override void ServerInit()
	{
		if (this._inventory == null)
		{
			this.CreateInventory(true);
			this.OnInventoryFirstCreated(this._inventory);
		}
		base.ServerInit();
	}

	// Token: 0x06001E5C RID: 7772 RVA: 0x000BD190 File Offset: 0x000BB390
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		Facepunch.Pool.Free<global::ItemContainer>(ref this._inventory);
	}

	// Token: 0x06001E5D RID: 7773 RVA: 0x000BD1A4 File Offset: 0x000BB3A4
	public override void PreServerLoad()
	{
		base.PreServerLoad();
		this.CreateInventory(false);
	}

	// Token: 0x06001E5E RID: 7774 RVA: 0x000BD1B4 File Offset: 0x000BB3B4
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this._inventory != null && !this._inventory.uid.IsValid)
		{
			this._inventory.GiveUID();
		}
		base.SetFlag(global::BaseEntity.Flags.Open, false, false, true);
	}

	// Token: 0x06001E5F RID: 7775 RVA: 0x000BD1EC File Offset: 0x000BB3EC
	public void CreateInventory(bool giveUID)
	{
		Debug.Assert(this._inventory == null, "Double init of inventory!");
		this._inventory = Facepunch.Pool.Get<global::ItemContainer>();
		this._inventory.entityOwner = this;
		this._inventory.allowedContents = ((this.allowedContents == (global::ItemContainer.ContentsType)0) ? global::ItemContainer.ContentsType.Generic : this.allowedContents);
		this._inventory.SetOnlyAllowedItem(this.onlyAllowedItem);
		this._inventory.maxStackSize = this.maxStackSize;
		this._inventory.ServerInitialize(null, this.numSlots);
		if (giveUID)
		{
			this._inventory.GiveUID();
		}
		this._inventory.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
		this._inventory.onDirty += this.OnInventoryDirty;
	}

	// Token: 0x06001E60 RID: 7776 RVA: 0x000BD2B4 File Offset: 0x000BB4B4
	public virtual void ReceiveInventoryFromItem(global::Item item)
	{
		if (item.contents != null)
		{
			this.MoveAllInventoryItems(item.contents, this.inventory);
		}
	}

	// Token: 0x06001E61 RID: 7777 RVA: 0x000BD2D4 File Offset: 0x000BB4D4
	public override void OnPickedUp(global::Item createdItem, global::BasePlayer player)
	{
		base.OnPickedUp(createdItem, player);
		if (createdItem != null && createdItem.contents != null)
		{
			this.MoveAllInventoryItems(this._inventory, createdItem.contents);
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

	// Token: 0x06001E62 RID: 7778 RVA: 0x000BD340 File Offset: 0x000BB540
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

	// Token: 0x06001E63 RID: 7779 RVA: 0x000BD3A8 File Offset: 0x000BB5A8
	public virtual void OnInventoryFirstCreated(global::ItemContainer container)
	{
	}

	// Token: 0x06001E64 RID: 7780 RVA: 0x000BD3AC File Offset: 0x000BB5AC
	public virtual void OnItemAddedOrRemoved(global::Item item, bool added)
	{
	}

	// Token: 0x06001E65 RID: 7781 RVA: 0x000BD3B0 File Offset: 0x000BB5B0
	protected virtual void OnInventoryDirty()
	{
	}

	// Token: 0x06001E66 RID: 7782 RVA: 0x000BD3B4 File Offset: 0x000BB5B4
	public override void OnDied(global::HitInfo info)
	{
		this.DropItems(null);
		base.OnDied(info);
	}

	// Token: 0x06001E67 RID: 7783 RVA: 0x000BD3C4 File Offset: 0x000BB5C4
	public void DropItems(global::BaseEntity initiator = null)
	{
		global::StorageContainer.DropItems(this, initiator);
	}

	// Token: 0x06001E68 RID: 7784 RVA: 0x000BD3D0 File Offset: 0x000BB5D0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void RPC_OpenLoot(global::BaseEntity.RPCMessage rpc)
	{
		if (this._inventory == null)
		{
			return;
		}
		global::BasePlayer player = rpc.player;
		if (!player || !player.CanInteract())
		{
			return;
		}
		this.PlayerOpenLoot(player, this.lootPanelName, true);
	}

	// Token: 0x06001E69 RID: 7785 RVA: 0x000BD410 File Offset: 0x000BB610
	public virtual bool CanOpenLootPanel(global::BasePlayer player, string panelName)
	{
		if (!this.CanBeLooted(player))
		{
			return false;
		}
		global::BaseLock baseLock = base.GetSlot(global::BaseEntity.Slot.Lock) as global::BaseLock;
		if (baseLock != null && !baseLock.OnTryToOpen(player))
		{
			player.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.ContainerLocked, false, Array.Empty<string>());
			return false;
		}
		return true;
	}

	// Token: 0x06001E6A RID: 7786 RVA: 0x000BD45C File Offset: 0x000BB65C
	public virtual bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		if (Interface.CallHook("CanLootEntity", player, this) != null)
		{
			return false;
		}
		if ((this.needsBuildingPrivilegeToUse || global::StorageContainer.ShouldRequireAuthIfNoCodelock(this, this.requireAuthIfNotLocked)) && !player.CanBuild())
		{
			return false;
		}
		if (this.needsBuildingPrivilegeToUse && !player.CanBuild())
		{
			return false;
		}
		if ((this.onlyOneUser && base.IsOpen()) || base.IsTransferring())
		{
			player.ShowToast(global::GameTip.Styles.Red_Normal, global::StorageContainer.LockedMessage, false, Array.Empty<string>());
			return false;
		}
		if (panelToOpen == "")
		{
			panelToOpen = this.lootPanelName;
		}
		if (!this.CanOpenLootPanel(player, panelToOpen))
		{
			return false;
		}
		if (player.inventory.loot.StartLootingEntity(this, doPositionChecks))
		{
			base.SetFlag(global::BaseEntity.Flags.Open, true, false, true);
			player.inventory.loot.AddContainer(this._inventory);
			player.inventory.loot.SendImmediate();
			player.ClientRPC(global::RpcTarget.Player("RPC_OpenLootPanel", player), panelToOpen);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return true;
		}
		return false;
	}

	// Token: 0x06001E6B RID: 7787 RVA: 0x000BD55C File Offset: 0x000BB75C
	public virtual void PlayerStoppedLooting(global::BasePlayer player)
	{
		Interface.CallHook("OnLootEntityEnd", player, this);
		base.SetFlag(global::BaseEntity.Flags.Open, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001E6C RID: 7788 RVA: 0x000BD57C File Offset: 0x000BB77C
	public bool ShouldDropItemsIndividually()
	{
		return false;
	}

	// Token: 0x06001E6D RID: 7789 RVA: 0x000BD580 File Offset: 0x000BB780
	public virtual int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item)
	{
		return -1;
	}

	// Token: 0x06001E6E RID: 7790 RVA: 0x000BD584 File Offset: 0x000BB784
	public virtual ItemContainerId GetIdealContainer(global::BasePlayer player, global::Item item, ItemMoveModifier modifier)
	{
		return default(ItemContainerId);
	}

	// Token: 0x06001E6F RID: 7791 RVA: 0x000BD59C File Offset: 0x000BB79C
	public virtual void DropBonusItems(global::BaseEntity initiator, global::ItemContainer container)
	{
	}

	// Token: 0x06001E70 RID: 7792 RVA: 0x000BD5A0 File Offset: 0x000BB7A0
	public void GetAllInventories(List<global::ItemContainer> list)
	{
		list.Add(this.inventory);
	}

	// Token: 0x06001E71 RID: 7793 RVA: 0x000BD5B0 File Offset: 0x000BB7B0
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

	// Token: 0x06001E72 RID: 7794 RVA: 0x000BD5E8 File Offset: 0x000BB7E8
	public bool MoveAllInventoryItems(global::ItemContainer source, global::ItemContainer dest)
	{
		return global::StorageContainer.MoveAllInventoryItems(source, dest);
	}

	// Token: 0x06001E73 RID: 7795 RVA: 0x000BD5F4 File Offset: 0x000BB7F4
	public bool MoveAllInventoryItems(global::ItemContainer from)
	{
		return this.MoveAllInventoryItems(from, this.inventory);
	}

	// Token: 0x06001E74 RID: 7796 RVA: 0x000BD604 File Offset: 0x000BB804
	public override bool HasSlot(global::BaseEntity.Slot slot)
	{
		return (this.isLockable && slot == global::BaseEntity.Slot.Lock) || (this.isMonitorable && slot == global::BaseEntity.Slot.StorageMonitor) || base.HasSlot(slot);
	}

	// Token: 0x06001E75 RID: 7797 RVA: 0x000BD628 File Offset: 0x000BB828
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

	// Token: 0x06001E76 RID: 7798 RVA: 0x000BD68C File Offset: 0x000BB88C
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

	// Token: 0x06001E77 RID: 7799 RVA: 0x000BD6F0 File Offset: 0x000BB8F0
	public bool OccupiedCheck(global::BasePlayer player = null)
	{
		return (player != null && player.inventory.loot.entitySource == this) || !this.onlyOneUser || !base.IsOpen();
	}

	// Token: 0x06001E78 RID: 7800 RVA: 0x000BD728 File Offset: 0x000BB928
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && info.msg.storageBox != null)
		{
			if (this._inventory != null)
			{
				this._inventory.Load(info.msg.storageBox.contents);
				this._inventory.capacity = this.numSlots;
				return;
			}
			Debug.LogWarning("Storage container without inventory: " + this.ToString());
		}
	}

	// Token: 0x06001E79 RID: 7801 RVA: 0x000BD79C File Offset: 0x000BB99C
	public override bool SupportsChildDeployables()
	{
		return this.supportsChildDeployables;
	}

	// Token: 0x04000EC9 RID: 3785
	public global::ItemDefinition onlyAllowedItem;

	// Token: 0x04000ECA RID: 3786
	public global::ItemContainer.ContentsType allowedContents = global::ItemContainer.ContentsType.Generic;

	// Token: 0x04000ECB RID: 3787
	public int maxStackSize = 1;

	// Token: 0x04000ECC RID: 3788
	public int numSlots;

	// Token: 0x04000ECD RID: 3789
	public string lootPanelName = "generic";

	// Token: 0x04000ECE RID: 3790
	public Translate.Phrase panelTitle = new Translate.Phrase("loot", "Loot");

	// Token: 0x04000ECF RID: 3791
	public bool needsBuildingPrivilegeToUse;

	// Token: 0x04000ED0 RID: 3792
	public bool requireAuthIfNotLocked;

	// Token: 0x04000ED1 RID: 3793
	public bool isLootable = true;

	// Token: 0x04000ED2 RID: 3794
	public bool isMonitorable;

	// Token: 0x04000ED3 RID: 3795
	public bool dropsLoot;

	// Token: 0x04000ED4 RID: 3796
	public float dropLootDestroyPercent;

	// Token: 0x04000ED5 RID: 3797
	public bool dropFloats;

	// Token: 0x04000ED6 RID: 3798
	public bool onlyOneUser;

	// Token: 0x04000ED7 RID: 3799
	public bool supportsChildDeployables;

	// Token: 0x04000ED8 RID: 3800
	public bool isLockable;

	// Token: 0x04000ED9 RID: 3801
	public global::SoundDefinition openSound;

	// Token: 0x04000EDA RID: 3802
	public global::SoundDefinition closeSound;

	// Token: 0x04000EDB RID: 3803
	private global::ItemContainer _inventory;
}
