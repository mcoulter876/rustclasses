using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Network.Visibility;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200026C RID: 620
public class PlayerInventory : global::EntityComponent<global::BasePlayer>, global::IAmmoContainer
{
	// Token: 0x060028C6 RID: 10438 RVA: 0x0010118C File Offset: 0x000FF38C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PlayerInventory.OnRpcMessage", 0))
		{
			if (rpc == 3482449460U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ItemCmd ");
				}
				using (TimeWarning.New("ItemCmd", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3482449460U, "ItemCmd", this.GetBaseEntity(), player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ItemCmd(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ItemCmd", true);
					}
				}
				return true;
			}
			if (rpc == 3041092525U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - MoveItem ");
				}
				using (TimeWarning.New("MoveItem", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3041092525U, "MoveItem", this.GetBaseEntity(), player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.MoveItem(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in MoveItem", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x060028C7 RID: 10439 RVA: 0x001014A8 File Offset: 0x000FF6A8
	// (remove) Token: 0x060028C8 RID: 10440 RVA: 0x001014E0 File Offset: 0x000FF6E0
	public event Action<float, bool> onRadioactivityChanged;

	// Token: 0x060028C9 RID: 10441 RVA: 0x00101518 File Offset: 0x000FF718
	protected void Initialize(global::BasePlayer owner)
	{
		Debug.Assert(this.containerMain == null, "Double init of main container!");
		this.containerMain = Facepunch.Pool.Get<global::ItemContainer>();
		this.containerMain.SetFlag(global::ItemContainer.Flag.IsPlayer, true);
		Debug.Assert(this.containerBelt == null, "Double init of belt container!");
		this.containerBelt = Facepunch.Pool.Get<global::ItemContainer>();
		this.containerBelt.SetFlag(global::ItemContainer.Flag.IsPlayer, true);
		this.containerBelt.SetFlag(global::ItemContainer.Flag.Belt, true);
		Debug.Assert(this.containerWear == null, "Double init of wear container!");
		this.containerWear = Facepunch.Pool.Get<global::ItemContainer>();
		this.containerWear.SetFlag(global::ItemContainer.Flag.IsPlayer, true);
		this.containerWear.SetFlag(global::ItemContainer.Flag.Clothing, true);
		this.containerWear.containerVolume = 2;
		this.crafting = base.GetComponent<global::ItemCrafter>();
		if (this.crafting != null)
		{
			this.crafting.owner = owner;
			this.crafting.AddContainer(this.containerMain);
			this.crafting.AddContainer(this.containerBelt);
		}
		this.loot = base.GetComponent<global::PlayerLoot>();
		if (!this.loot)
		{
			this.loot = base.baseEntity.AddComponent<global::PlayerLoot>();
		}
	}

	// Token: 0x060028CA RID: 10442 RVA: 0x00101640 File Offset: 0x000FF840
	public void DoDestroy()
	{
		if (this.containerMain != null)
		{
			Facepunch.Pool.Free<global::ItemContainer>(ref this.containerMain);
		}
		if (this.containerBelt != null)
		{
			Facepunch.Pool.Free<global::ItemContainer>(ref this.containerBelt);
		}
		if (this.containerWear != null)
		{
			Facepunch.Pool.Free<global::ItemContainer>(ref this.containerWear);
		}
	}

	// Token: 0x060028CB RID: 10443 RVA: 0x0010167C File Offset: 0x000FF87C
	public void SetLockedByRestraint(bool flag)
	{
		this.containerMain.SetLocked(flag, true);
		this.containerWear.SetLocked(flag, true);
		this.containerBelt.SetLocked(flag, true);
		global::ItemContainer container = this.GetContainer(global::PlayerInventory.Type.BackpackContents);
		if (container != null)
		{
			container.SetLocked(flag, true);
		}
	}

	// Token: 0x060028CC RID: 10444 RVA: 0x001016C4 File Offset: 0x000FF8C4
	public void ServerInit(global::BasePlayer owner)
	{
		this.Initialize(owner);
		this.containerMain.ServerInitialize(null, 24);
		if (!this.containerMain.uid.IsValid)
		{
			this.containerMain.GiveUID();
		}
		this.containerBelt.ServerInitialize(null, 6);
		if (!this.containerBelt.uid.IsValid)
		{
			this.containerBelt.GiveUID();
		}
		this.containerWear.ServerInitialize(null, 8);
		if (!this.containerWear.uid.IsValid)
		{
			this.containerWear.GiveUID();
		}
		this.containerMain.playerOwner = owner;
		this.containerBelt.playerOwner = owner;
		this.containerWear.playerOwner = owner;
		this.containerWear.onItemContentsChanged = new Action<global::Item, bool>(this.OnClothingItemContentsChanged);
		this.containerWear.onItemAddedRemoved = new Action<global::Item, bool>(this.OnClothingChanged);
		this.containerWear.canAcceptItem = new Func<global::Item, int, bool>(this.CanWearItem);
		this.containerBelt.canAcceptItem = new Func<global::Item, int, bool>(this.CanEquipItem);
		this.containerMain.canAcceptItem = new Func<global::Item, int, bool>(this.CanStoreInInventory);
		this.containerMain.onPreItemRemove = new Action<global::Item>(this.OnItemRemoved);
		this.containerWear.onPreItemRemove = new Action<global::Item>(this.OnItemRemoved);
		this.containerBelt.onPreItemRemove = new Action<global::Item>(this.OnItemRemoved);
		this.containerMain.onDirty += this.OnContentsDirty;
		this.containerBelt.onDirty += this.OnContentsDirty;
		this.containerWear.onDirty += this.OnContentsDirty;
		this.containerBelt.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
		this.containerMain.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
		global::ItemContainer itemContainer = this.containerWear;
		itemContainer.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Combine(itemContainer.onItemAddedRemoved, new Action<global::Item, bool>(this.OnItemAddedOrRemoved));
		this.containerWear.onItemRadiationChanged = new Action<global::Item, float>(this.OnItemRadiationChanged);
		this.containerBelt.onItemRadiationChanged = new Action<global::Item, float>(this.OnItemRadiationChanged);
		this.containerMain.onItemRadiationChanged = new Action<global::Item, float>(this.OnItemRadiationChanged);
		this.onRadioactivityChanged += owner.PlayerInventoryRadioactivityChange;
		this.CalculateInventoryRadioactivity();
	}

	// Token: 0x060028CD RID: 10445 RVA: 0x0010192C File Offset: 0x000FFB2C
	public void OnItemAddedOrRemoved(global::Item item, bool bAdded)
	{
		if (item != null && (item.radioactivity > 0f || item.contents != null))
		{
			this.CalculateInventoryRadioactivity();
		}
		if (item.info.isHoldable)
		{
			base.Invoke(new Action(this.UpdatedVisibleHolsteredItems), 0.1f);
		}
		if (item.parent == this.containerBelt)
		{
			this.OnBeltItemAddedOrRemoved(item, bAdded);
		}
		if (!bAdded)
		{
			return;
		}
		global::BasePlayer baseEntity = base.baseEntity;
		if (!baseEntity.HasPlayerFlag(global::BasePlayer.PlayerFlags.DisplaySash) && baseEntity.IsHostileItem(item))
		{
			base.baseEntity.SetPlayerFlag(global::BasePlayer.PlayerFlags.DisplaySash, true);
		}
		if (bAdded)
		{
			baseEntity.ProcessMissionEvent(global::BaseMission.MissionEventType.ACQUIRE_ITEM, item.info.itemid, (float)item.amount);
		}
	}

	// Token: 0x060028CE RID: 10446 RVA: 0x001019E0 File Offset: 0x000FFBE0
	private void OnBeltItemAddedOrRemoved(global::Item item, bool added)
	{
		if (!added)
		{
			return;
		}
		global::ItemModForceWearFromBelt component = item.info.GetComponent<global::ItemModForceWearFromBelt>();
		if (component == null)
		{
			return;
		}
		if (component.IfPlayerRestrained && !base.baseEntity.IsRestrained)
		{
			return;
		}
		bool flag = this.containerWear.IsLocked();
		if (flag)
		{
			this.containerWear.SetLocked(false, false);
		}
		if (!item.MoveToContainer(this.containerWear, -1, true, false, null, true))
		{
			item.MoveToContainer(this.containerWear, 0, false, false, null, true);
		}
		if (flag)
		{
			this.containerWear.SetLocked(true, false);
		}
	}

	// Token: 0x060028CF RID: 10447 RVA: 0x00101A6C File Offset: 0x000FFC6C
	private static int CompareHostility(global::HeldEntity a, global::HeldEntity b)
	{
		if (a == null || b == null)
		{
			return 0;
		}
		if (a.hostileScore < b.hostileScore)
		{
			return 1;
		}
		if (a.hostileScore > b.hostileScore)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x060028D0 RID: 10448 RVA: 0x00101AA4 File Offset: 0x000FFCA4
	public void UpdatedVisibleHolsteredItems()
	{
		List<global::HeldEntity> list = Facepunch.Pool.Get<List<global::HeldEntity>>();
		List<global::Item> list2 = Facepunch.Pool.Get<List<global::Item>>();
		this.GetAllItems(list2);
		this.AddBackpackContentsToList(list2);
		foreach (global::Item item in list2)
		{
			if (item.info.isHoldable && !(item.GetHeldEntity() == null))
			{
				global::HeldEntity component = item.GetHeldEntity().GetComponent<global::HeldEntity>();
				if (!(component == null) && (!component.IsShield || this.containerWear.itemList.Contains(item)))
				{
					list.Add(component);
				}
			}
		}
		Facepunch.Pool.Free<global::Item>(ref list2, false);
		using (TimeWarning.New("Sort", 0))
		{
			if (global::PlayerInventory.hostileComparer == null)
			{
				global::PlayerInventory.hostileComparer = new Comparison<global::HeldEntity>(global::PlayerInventory.CompareHostility);
			}
			list.Sort(global::PlayerInventory.hostileComparer);
		}
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		bool flag4 = true;
		foreach (global::HeldEntity heldEntity in list)
		{
			if (!(heldEntity == null) && heldEntity.holsterInfo.displayWhenHolstered)
			{
				if (flag4 && !heldEntity.IsDeployed() && heldEntity.holsterInfo.slot == global::HeldEntity.HolsterInfo.HolsterSlot.BACK_SHIELD)
				{
					heldEntity.SetVisibleWhileHolstered(true);
					flag4 = false;
				}
				else if (flag3 && !heldEntity.IsDeployed() && heldEntity.holsterInfo.slot == global::HeldEntity.HolsterInfo.HolsterSlot.BACK)
				{
					heldEntity.SetVisibleWhileHolstered(true);
					flag3 = false;
				}
				else if (flag2 && !heldEntity.IsDeployed() && heldEntity.holsterInfo.slot == global::HeldEntity.HolsterInfo.HolsterSlot.RIGHT_THIGH)
				{
					heldEntity.SetVisibleWhileHolstered(true);
					flag2 = false;
				}
				else if (flag && !heldEntity.IsDeployed() && heldEntity.holsterInfo.slot == global::HeldEntity.HolsterInfo.HolsterSlot.LEFT_THIGH)
				{
					heldEntity.SetVisibleWhileHolstered(true);
					flag = false;
				}
				else
				{
					heldEntity.SetVisibleWhileHolstered(false);
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::HeldEntity>(ref list);
	}

	// Token: 0x060028D1 RID: 10449 RVA: 0x00101CC8 File Offset: 0x000FFEC8
	public void AddBackpackContentsToList(List<global::Item> items)
	{
		global::Item backpackWithInventory = this.GetBackpackWithInventory();
		if (backpackWithInventory != null && backpackWithInventory.contents != null)
		{
			items.AddRange(backpackWithInventory.contents.itemList);
		}
	}

	// Token: 0x060028D2 RID: 10450 RVA: 0x00101CF8 File Offset: 0x000FFEF8
	public void OnContentsDirty()
	{
		if (base.baseEntity != null)
		{
			base.baseEntity.InvalidateNetworkCache();
		}
	}

	// Token: 0x060028D3 RID: 10451 RVA: 0x00101D14 File Offset: 0x000FFF14
	public global::PlayerInventory.CanMoveFromResponse CanMoveItemsFrom(global::BaseEntity entity, global::Item item)
	{
		global::PlayerInventory.ICanMoveFrom canMoveFrom = entity as global::PlayerInventory.ICanMoveFrom;
		if (canMoveFrom != null)
		{
			global::PlayerInventory.CanMoveFromResponse canMoveFromResponse = canMoveFrom.CanMoveFrom(base.baseEntity, item);
			if (!canMoveFromResponse.allowed)
			{
				return canMoveFromResponse;
			}
		}
		if (global::BaseGameMode.GetActiveGameMode(true))
		{
			return global::BaseGameMode.GetActiveGameMode(true).CanMoveItemsFrom(this, entity, item);
		}
		return global::PlayerInventory.CanMoveFromResponse.Success();
	}

	// Token: 0x060028D4 RID: 10452 RVA: 0x00101D64 File Offset: 0x000FFF64
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	private void ItemCmd(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != null && msg.player.IsWounded())
		{
			return;
		}
		if (base.baseEntity.IsTransferring())
		{
			return;
		}
		ItemId id = msg.read.ItemID();
		string text = msg.read.String(256, false);
		global::Item item = this.FindItemByUID(id);
		if (item == null)
		{
			return;
		}
		if (Interface.CallHook("OnItemAction", item, text, msg.player) != null)
		{
			return;
		}
		global::BaseEntity entityOwner = item.GetEntityOwner();
		if (entityOwner != null && entityOwner == msg.player && msg.player.IsRestrainedOrSurrendering)
		{
			return;
		}
		if (item.IsLocked() || (item.parent != null && item.parent.IsLocked()))
		{
			return;
		}
		if (!this.CanMoveItemsFrom(item.GetEntityOwner(), item).allowed)
		{
			return;
		}
		if (!(text == "drop"))
		{
			item.ServerCommand(text, base.baseEntity);
			global::ItemManager.DoRemoves(false);
			this.ServerUpdate(0f);
			return;
		}
		int num = item.amount;
		if (msg.read.Unread >= 4)
		{
			num = msg.read.Int32();
		}
		if (!msg.player.isMounted && !msg.player.HasParent() && !global::GamePhysics.LineOfSight(msg.player.transform.position, msg.player.eyes.position, 1218519041, null))
		{
			return;
		}
		base.baseEntity.stats.Add("item_drop", 1, (global::Stats)5);
		if (num < item.amount)
		{
			global::Item item2 = item.SplitItem(num);
			global::ItemContainer parent = item.parent;
			if (item2 != null)
			{
				Vector3 dropVelocity = this.GetDropVelocity(msg);
				global::DroppedItem droppedItem = item2.Drop(base.baseEntity.GetDropPosition(), dropVelocity, default(Quaternion)) as global::DroppedItem;
				if (droppedItem != null)
				{
					droppedItem.DropReason = global::DroppedItem.DropReasonEnum.Player;
					droppedItem.DroppedBy = base.baseEntity.userID;
					droppedItem.DroppedTime = DateTime.UtcNow;
					Facepunch.Rust.Analytics.Azure.OnItemDropped(base.baseEntity, droppedItem, global::DroppedItem.DropReasonEnum.Player);
				}
			}
			if (parent != null)
			{
				Action<global::Item, int> onItemRemovedFromStack = parent.onItemRemovedFromStack;
				if (onItemRemovedFromStack != null)
				{
					onItemRemovedFromStack(item, num);
				}
			}
		}
		else
		{
			Vector3 dropVelocity2 = this.GetDropVelocity(msg);
			global::ItemContainer parent2 = item.parent;
			global::DroppedItem droppedItem2 = item.Drop(base.baseEntity.GetDropPosition(), dropVelocity2, default(Quaternion)) as global::DroppedItem;
			if (droppedItem2 != null)
			{
				droppedItem2.DropReason = global::DroppedItem.DropReasonEnum.Player;
				droppedItem2.DroppedBy = base.baseEntity.userID;
				droppedItem2.DroppedTime = DateTime.UtcNow;
				Facepunch.Rust.Analytics.Azure.OnItemDropped(base.baseEntity, droppedItem2, global::DroppedItem.DropReasonEnum.Player);
			}
			if (parent2 != null)
			{
				Action<global::Item, bool> onItemAddedRemoved = parent2.onItemAddedRemoved;
				if (onItemAddedRemoved != null)
				{
					onItemAddedRemoved(item, false);
				}
			}
		}
		base.baseEntity.SignalBroadcast(global::BaseEntity.Signal.Gesture, "drop_item", null);
	}

	// Token: 0x060028D5 RID: 10453 RVA: 0x00102048 File Offset: 0x00100248
	private Vector3 GetDropVelocity(global::BaseEntity.RPCMessage msg)
	{
		float angle = 0f;
		if (msg.read.Unread >= 4)
		{
			angle = msg.read.Float();
		}
		if (!global::PlayerInventory.directionalDropEnabled)
		{
			angle = 0f;
		}
		Vector3 inheritedDropVelocity = base.baseEntity.GetInheritedDropVelocity();
		Vector3 vector = base.baseEntity.eyes.BodyForward();
		Vector3 a = Quaternion.AngleAxis(angle, Vector3.up) * new Vector3(vector.x, 0f, vector.z);
		a.y = vector.y;
		return inheritedDropVelocity + a * 4f + Vector3Ex.Range(-0.5f, 0.5f);
	}

	// Token: 0x060028D6 RID: 10454 RVA: 0x001020F8 File Offset: 0x001002F8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	public void MoveItem(global::BaseEntity.RPCMessage msg)
	{
		if (base.baseEntity.IsTransferring())
		{
			return;
		}
		ItemId id = msg.read.ItemID();
		ItemContainerId itemContainerId = msg.read.ItemContainerID();
		int num = (int)msg.read.Int8();
		int num2 = (int)msg.read.UInt32();
		ItemMoveModifier itemMoveModifier = (ItemMoveModifier)msg.read.Int32();
		global::Item item = this.FindItemByUID(id);
		if (item == null)
		{
			msg.player.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.InvalidItem, false, Array.Empty<string>());
			global::ConstructionErrors.Log(msg.player, id.ToString());
			return;
		}
		if (Interface.CallHook("CanMoveItem", item, this, itemContainerId, num, num2, itemMoveModifier) != null)
		{
			return;
		}
		global::BaseEntity entityOwner = item.GetEntityOwner();
		if (entityOwner != null && entityOwner == msg.player && msg.player.IsRestrainedOrSurrendering)
		{
			return;
		}
		global::PlayerInventory.CanMoveFromResponse canMoveFromResponse = this.CanMoveItemsFrom(entityOwner, item);
		if (!canMoveFromResponse.allowed)
		{
			msg.player.ShowToast(global::GameTip.Styles.Error, canMoveFromResponse.reasonForFailure ?? global::PlayerInventoryErrors.CannotMoveItem, canMoveFromResponse.reasonForFailure != null, Array.Empty<string>());
			return;
		}
		if (num2 <= 0)
		{
			num2 = item.amount;
		}
		num2 = Mathf.Clamp(num2, 1, item.MaxStackable());
		if (msg.player.GetActiveItem() == item)
		{
			msg.player.UpdateActiveItem(default(ItemId));
		}
		if (!itemContainerId.IsValid)
		{
			global::BaseEntity baseEntity = entityOwner;
			if (this.loot.containers.Count > 0)
			{
				if (entityOwner == base.baseEntity)
				{
					if (!itemMoveModifier.HasFlag(ItemMoveModifier.Alt))
					{
						baseEntity = this.loot.entitySource;
					}
				}
				else
				{
					baseEntity = base.baseEntity;
				}
			}
			global::IIdealSlotEntity idealSlotEntity = baseEntity as global::IIdealSlotEntity;
			if (idealSlotEntity != null)
			{
				itemContainerId = idealSlotEntity.GetIdealContainer(base.baseEntity, item, itemMoveModifier);
				if (itemContainerId == ItemContainerId.Invalid)
				{
					return;
				}
			}
			global::ItemContainer parent = item.parent;
			if (parent != null && parent.IsLocked())
			{
				msg.player.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.ContainerLocked, false, Array.Empty<string>());
				return;
			}
			if (!itemContainerId.IsValid)
			{
				if (baseEntity == this.loot.entitySource)
				{
					foreach (global::ItemContainer itemContainer in this.loot.containers)
					{
						if (!itemContainer.PlayerItemInputBlocked() && !itemContainer.IsLocked() && item.MoveToContainer(itemContainer, -1, true, false, base.baseEntity, true))
						{
							break;
						}
					}
					return;
				}
				if (!this.GiveItem(item, itemMoveModifier, null, global::GiveItemOptions.None))
				{
					msg.player.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.GiveItemFailedError, true, Array.Empty<string>());
				}
				return;
			}
		}
		global::ItemContainer itemContainer2 = this.FindContainer(itemContainerId);
		if (itemContainer2 == null)
		{
			msg.player.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.InvalidContainer, false, Array.Empty<string>());
			global::ConstructionErrors.Log(msg.player, itemContainerId.ToString());
			return;
		}
		if (itemContainer2.IsLocked())
		{
			msg.player.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.ContainerLocked, false, Array.Empty<string>());
			return;
		}
		if (itemContainer2.PlayerItemInputBlocked())
		{
			msg.player.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.DoesntAcceptPlayerItems, false, Array.Empty<string>());
			return;
		}
		if (itemContainer2.maxStackSize > 0)
		{
			num2 = Mathf.Clamp(num2, 1, itemContainer2.maxStackSize);
		}
		bool allowSwap = !itemContainer2.PlayerItemInputBlocked() && item.parent != null && !item.parent.PlayerItemInputBlocked();
		using (TimeWarning.New("Split", 0))
		{
			if (item.amount > num2)
			{
				int split_Amount = num2;
				global::Item item2 = item.SplitItem(split_Amount);
				global::Item slot = itemContainer2.GetSlot(num);
				if (slot != null && !item.CanStack(slot) && item.parent != null && !item2.MoveToContainer(item.parent, -1, false, false, base.baseEntity, false))
				{
					item.amount += item2.amount;
					item2.Remove(0f);
					global::ItemManager.DoRemoves(false);
					this.ServerUpdate(0f);
					return;
				}
				if (!item2.MoveToContainer(itemContainer2, num, true, false, base.baseEntity, allowSwap))
				{
					item.amount += item2.amount;
					item2.Remove(0f);
				}
				else
				{
					Action<global::Item, int> onItemRemovedFromStack = item.parent.onItemRemovedFromStack;
					if (onItemRemovedFromStack != null)
					{
						onItemRemovedFromStack(item, num2);
					}
				}
				global::ItemManager.DoRemoves(false);
				this.ServerUpdate(0f);
				return;
			}
		}
		if (!item.MoveToContainer(itemContainer2, num, true, false, base.baseEntity, allowSwap))
		{
			return;
		}
		global::ItemManager.DoRemoves(false);
		this.ServerUpdate(0f);
	}

	// Token: 0x170002CF RID: 719
	// (get) Token: 0x060028D7 RID: 10455 RVA: 0x001025DC File Offset: 0x001007DC
	private Action DeferredServerUpdateAction
	{
		get
		{
			Action result;
			if ((result = this._deferredServerUpdateAction) == null)
			{
				result = (this._deferredServerUpdateAction = new Action(this.DeferredServerUpdate));
			}
			return result;
		}
	}

	// Token: 0x060028D8 RID: 10456 RVA: 0x00102608 File Offset: 0x00100808
	private void OnClothingItemContentsChanged(global::Item item, bool bAdded)
	{
		this.OnClothingChanged(item, bAdded);
	}

	// Token: 0x060028D9 RID: 10457 RVA: 0x00102614 File Offset: 0x00100814
	public void OnClothingChanged(global::Item item, bool bAdded)
	{
		base.baseEntity.SV_ClothingChanged();
		if (global::ItemManager.EnablePooling)
		{
			if (!base.IsInvoking(this.DeferredServerUpdateAction))
			{
				base.Invoke(this.DeferredServerUpdateAction, 0f);
			}
		}
		else
		{
			global::ItemManager.DoRemoves(false);
			this.ServerUpdate(0f);
		}
		if (item.position == 7)
		{
			item.RecalulateParentEntity(true);
			base.Invoke(new Action(this.UpdatedVisibleHolsteredItems), 0.1f);
			if (base.baseEntity.GetHeldEntity() != null)
			{
				base.baseEntity.GetHeldEntity().UpdateShieldState(true);
			}
			if (item != null)
			{
				global::ItemContainer contents = item.contents;
				if (contents != null)
				{
					Action<global::Item, bool> onItemAddedRemoved = contents.onItemAddedRemoved;
					if (onItemAddedRemoved != null)
					{
						onItemAddedRemoved(item, bAdded);
					}
				}
			}
		}
		base.baseEntity.ProcessMissionEvent(global::BaseMission.MissionEventType.CLOTHINGCHANGED, 0, 0f);
		Interface.CallHook("OnClothingItemChanged", this, item, bAdded);
	}

	// Token: 0x060028DA RID: 10458 RVA: 0x001026F8 File Offset: 0x001008F8
	private void DeferredServerUpdate()
	{
		this.ServerUpdate(0f);
	}

	// Token: 0x060028DB RID: 10459 RVA: 0x00102708 File Offset: 0x00100908
	public void OnItemRemoved(global::Item item)
	{
		base.baseEntity.InvalidateNetworkCache();
	}

	// Token: 0x060028DC RID: 10460 RVA: 0x00102718 File Offset: 0x00100918
	public bool CanStoreInInventory(global::Item item, int targetSlot)
	{
		return true;
	}

	// Token: 0x060028DD RID: 10461 RVA: 0x0010271C File Offset: 0x0010091C
	public bool CanEquipItem(global::Item item, int targetSlot)
	{
		object obj = Interface.CallHook("CanEquipItem", this, item, targetSlot);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if ((item.info.flags & global::ItemDefinition.Flag.NotAllowedInBelt) != (global::ItemDefinition.Flag)0)
		{
			return false;
		}
		if (base.baseEntity != null && base.baseEntity.IsRestrained)
		{
			global::Handcuffs restraintItem = base.baseEntity.Belt.GetRestraintItem();
			if (restraintItem != null && restraintItem.GetItem().position == targetSlot)
			{
				return false;
			}
		}
		global::ItemModContainerRestriction component = item.info.GetComponent<global::ItemModContainerRestriction>();
		if (component == null)
		{
			return true;
		}
		BufferList<global::Item> bufferList = Facepunch.Pool.Get<BufferList<global::Item>>();
		bufferList.CopyFrom(this.containerBelt.itemList);
		foreach (global::Item item2 in bufferList)
		{
			if (item2 != item)
			{
				global::ItemModContainerRestriction component2 = item2.info.GetComponent<global::ItemModContainerRestriction>();
				if (!(component2 == null) && !component.CanExistWith(component2) && !item2.MoveToContainer(this.containerMain, -1, true, false, null, true))
				{
					item2.Drop(base.baseEntity.GetDropPosition(), base.baseEntity.GetDropVelocity(), default(Quaternion));
				}
			}
		}
		Facepunch.Pool.Free<global::Item>(ref bufferList, false);
		return true;
	}

	// Token: 0x060028DE RID: 10462 RVA: 0x0010287C File Offset: 0x00100A7C
	public bool CanWearItem(global::Item item, int targetSlot)
	{
		object obj = Interface.CallHook("CanWearItem", this, item, targetSlot);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.CanWearItem(item, true, targetSlot);
	}

	// Token: 0x060028DF RID: 10463 RVA: 0x001028B8 File Offset: 0x00100AB8
	public bool CanWearItem(global::Item item, bool canAdjustClothing, int targetSlot)
	{
		return this.WearItemCheck(item, canAdjustClothing, targetSlot, false).Result;
	}

	// Token: 0x060028E0 RID: 10464 RVA: 0x001028CC File Offset: 0x00100ACC
	public bool CanReplaceBackpack(global::Item itemToWear)
	{
		global::Item slot = this.containerWear.GetSlot(7);
		if (slot == null)
		{
			return true;
		}
		global::ItemContainer contents = slot.contents;
		bool flag;
		if (contents == null)
		{
			flag = false;
		}
		else
		{
			List<global::Item> itemList = contents.itemList;
			int? num = (itemList != null) ? new int?(itemList.Count) : null;
			int num2 = 0;
			flag = (num.GetValueOrDefault() > num2 & num != null);
		}
		if (flag)
		{
			if (base.baseEntity.InSafeZone())
			{
				return false;
			}
			if (!itemToWear.IsDroppedInWorld(true))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060028E1 RID: 10465 RVA: 0x00102948 File Offset: 0x00100B48
	public void ServerUpdate(float delta)
	{
		this.loot.Check();
		if (delta > 0f && !base.baseEntity.IsSleeping() && !base.baseEntity.IsTransferring())
		{
			this.crafting.ServerUpdate(delta);
		}
		float currentTemperature = base.baseEntity.currentTemperature;
		this.UpdateContainer(delta, global::PlayerInventory.Type.Main, this.containerMain, false, currentTemperature);
		this.UpdateContainer(delta, global::PlayerInventory.Type.Belt, this.containerBelt, true, currentTemperature);
		this.UpdateContainer(delta, global::PlayerInventory.Type.Wear, this.containerWear, true, currentTemperature);
	}

	// Token: 0x060028E2 RID: 10466 RVA: 0x001029CC File Offset: 0x00100BCC
	public void UpdateContainer(float delta, global::PlayerInventory.Type type, global::ItemContainer container, bool bSendInventoryToEveryone, float temperature)
	{
		if (container == null)
		{
			return;
		}
		container.temperature = temperature;
		if (delta > 0f)
		{
			container.OnCycle(delta);
		}
		if (container.dirty)
		{
			this.SendUpdatedInventory(type, container, bSendInventoryToEveryone);
			base.baseEntity.InvalidateNetworkCache();
		}
	}

	// Token: 0x060028E3 RID: 10467 RVA: 0x00102A08 File Offset: 0x00100C08
	public void SendSnapshot()
	{
		using (TimeWarning.New("PlayerInventory.SendSnapshot", 0))
		{
			this.SendUpdatedInventory(global::PlayerInventory.Type.Main, this.containerMain, false);
			this.SendUpdatedInventory(global::PlayerInventory.Type.Belt, this.containerBelt, true);
			this.SendUpdatedInventory(global::PlayerInventory.Type.Wear, this.containerWear, true);
		}
	}

	// Token: 0x060028E4 RID: 10468 RVA: 0x00102A68 File Offset: 0x00100C68
	public void SendUpdatedInventory(global::PlayerInventory.Type type, global::ItemContainer container, bool bSendInventoryToEveryone = false)
	{
		if (type != global::PlayerInventory.Type.Wear)
		{
			this.SendUpdatedInventoryInternal(type, container, bSendInventoryToEveryone ? global::PlayerInventory.NetworkInventoryMode.Everyone : global::PlayerInventory.NetworkInventoryMode.LocalPlayer);
			return;
		}
		if (bSendInventoryToEveryone)
		{
			this.SendUpdatedInventoryInternal(type, container, global::PlayerInventory.NetworkInventoryMode.LocalPlayer);
			this.SendUpdatedInventoryInternal(type, container, global::PlayerInventory.NetworkInventoryMode.EveryoneButLocal);
			return;
		}
		this.SendUpdatedInventoryInternal(type, container, global::PlayerInventory.NetworkInventoryMode.LocalPlayer);
	}

	// Token: 0x060028E5 RID: 10469 RVA: 0x00102AA0 File Offset: 0x00100CA0
	public void SendUpdatedInventoryInternal(global::PlayerInventory.Type type, global::ItemContainer container, global::PlayerInventory.NetworkInventoryMode mode)
	{
		using (UpdateItemContainer updateItemContainer = Facepunch.Pool.Get<UpdateItemContainer>())
		{
			updateItemContainer.type = (int)type;
			if (base.baseEntity.IsSpectating())
			{
				mode = global::PlayerInventory.NetworkInventoryMode.LocalPlayer;
			}
			if (container != null)
			{
				container.dirty = false;
				updateItemContainer.container = Facepunch.Pool.Get<List<ProtoBuf.ItemContainer>>();
				bool bIncludeContainer = type != global::PlayerInventory.Type.Wear || mode == global::PlayerInventory.NetworkInventoryMode.LocalPlayer;
				updateItemContainer.container.Add(container.Save(bIncludeContainer));
			}
			if (Interface.CallHook("OnInventoryNetworkUpdate", this, container, updateItemContainer, type, mode) != null)
			{
				return;
			}
			if (mode == global::PlayerInventory.NetworkInventoryMode.Everyone)
			{
				base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("UpdatedItemContainer"), updateItemContainer);
			}
			else if (mode == global::PlayerInventory.NetworkInventoryMode.LocalPlayer)
			{
				base.baseEntity.ClientRPC(global::RpcTarget.Player("UpdatedItemContainer", base.baseEntity), updateItemContainer);
			}
			else if (mode == global::PlayerInventory.NetworkInventoryMode.EveryoneButLocal)
			{
				Networkable net = base.baseEntity.net;
				bool flag;
				if (net == null)
				{
					flag = (null != null);
				}
				else
				{
					Group group = net.group;
					flag = (((group != null) ? group.subscribers : null) != null);
				}
				if (flag)
				{
					foreach (Connection connection in base.baseEntity.net.group.subscribers)
					{
						global::BasePlayer basePlayer = connection.player as global::BasePlayer;
						if (basePlayer != null && basePlayer != base.baseEntity)
						{
							base.baseEntity.ClientRPC(global::RpcTarget.Player("UpdatedItemContainer", basePlayer), updateItemContainer);
						}
					}
				}
			}
		}
	}

	// Token: 0x060028E6 RID: 10470 RVA: 0x00102C3C File Offset: 0x00100E3C
	private global::PlayerInventory.WearCheckResult WearItemCheck(global::Item item, bool canAdjustClothing, int targetSlot, bool dontMove = false)
	{
		global::PlayerInventory.<>c__DisplayClass50_0 CS$<>8__locals1;
		CS$<>8__locals1.item = item;
		global::ItemModWearable component = CS$<>8__locals1.item.info.GetComponent<global::ItemModWearable>();
		if (component == null)
		{
			global::PlayerInventory.WearCheckResult result = new global::PlayerInventory.WearCheckResult
			{
				Result = false,
				ChangedItem = null
			};
			return result;
		}
		if (component.npcOnly && !ConVar.Inventory.disableAttireLimitations)
		{
			global::BasePlayer baseEntity = base.baseEntity;
			if (baseEntity != null && !baseEntity.IsNpc)
			{
				global::PlayerInventory.WearCheckResult result = new global::PlayerInventory.WearCheckResult
				{
					Result = false,
					ChangedItem = null
				};
				return result;
			}
		}
		bool flag = CS$<>8__locals1.item.IsBackpack();
		if (flag)
		{
			if (targetSlot != 7)
			{
				global::PlayerInventory.WearCheckResult result = new global::PlayerInventory.WearCheckResult
				{
					Result = false,
					ChangedItem = null
				};
				return result;
			}
			if (!this.CanReplaceBackpack(CS$<>8__locals1.item))
			{
				global::PlayerInventory.WearCheckResult result = new global::PlayerInventory.WearCheckResult
				{
					Result = false,
					ChangedItem = null
				};
				return result;
			}
		}
		else if (!flag && targetSlot == 7)
		{
			global::PlayerInventory.WearCheckResult result = new global::PlayerInventory.WearCheckResult
			{
				Result = false,
				ChangedItem = null
			};
			return result;
		}
		if (CS$<>8__locals1.item.info.GetComponent<global::ItemModParachute>() != null && !this.CanEquipParachute())
		{
			base.baseEntity.ShowToast(global::GameTip.Styles.Red_Normal, global::PlayerInventory.BackpackGroundedError, false, Array.Empty<string>());
			global::PlayerInventory.WearCheckResult result = new global::PlayerInventory.WearCheckResult
			{
				Result = false,
				ChangedItem = null
			};
			return result;
		}
		if (component.preventsMounting && base.baseEntity.isMounted)
		{
			global::PlayerInventory.WearCheckResult result = new global::PlayerInventory.WearCheckResult
			{
				Result = false,
				ChangedItem = null
			};
			return result;
		}
		BufferList<global::Item> bufferList = Facepunch.Pool.Get<BufferList<global::Item>>();
		bufferList.CopyFrom(this.containerWear.itemList);
		foreach (global::Item clothingItem in bufferList)
		{
			global::PlayerInventory.<>c__DisplayClass50_1 CS$<>8__locals2;
			CS$<>8__locals2.clothingItem = clothingItem;
			if (CS$<>8__locals2.clothingItem != CS$<>8__locals1.item)
			{
				global::ItemModWearable component2 = CS$<>8__locals2.clothingItem.info.GetComponent<global::ItemModWearable>();
				if (!(component2 == null) && !ConVar.Inventory.disableAttireLimitations && !component.CanExistWith(component2))
				{
					if (!canAdjustClothing)
					{
						Facepunch.Pool.Free<global::Item>(ref bufferList, false);
						global::PlayerInventory.WearCheckResult result = default(global::PlayerInventory.WearCheckResult);
						result.Result = false;
						result.ChangedItem = null;
						return result;
					}
					if (!dontMove && (targetSlot != CS$<>8__locals2.clothingItem.position || targetSlot == 7) && !global::PlayerInventory.<WearItemCheck>g__DirectSwap|50_0(this.containerMain, ref CS$<>8__locals1, ref CS$<>8__locals2) && !global::PlayerInventory.<WearItemCheck>g__DirectSwap|50_0(this.containerBelt, ref CS$<>8__locals1, ref CS$<>8__locals2) && !CS$<>8__locals2.clothingItem.MoveToContainer(this.containerMain, -1, true, false, null, true) && !CS$<>8__locals2.clothingItem.MoveToContainer(this.containerBelt, -1, true, false, null, true))
					{
						CS$<>8__locals2.clothingItem.Drop(base.baseEntity.GetDropPosition(), base.baseEntity.GetDropVelocity(), default(Quaternion));
					}
				}
			}
		}
		Facepunch.Pool.Free<global::Item>(ref bufferList, false);
		return new global::PlayerInventory.WearCheckResult
		{
			Result = true,
			ChangedItem = this.returnItems
		};
	}

	// Token: 0x060028E7 RID: 10471 RVA: 0x00102F78 File Offset: 0x00101178
	public global::Item FindItemByUID(ItemId id)
	{
		if (!id.IsValid)
		{
			return null;
		}
		if (this.containerMain != null)
		{
			global::Item item = this.containerMain.FindItemByUID(id);
			if (item != null && item.IsValid())
			{
				return item;
			}
		}
		if (this.containerBelt != null)
		{
			global::Item item2 = this.containerBelt.FindItemByUID(id);
			if (item2 != null && item2.IsValid())
			{
				return item2;
			}
		}
		if (this.containerWear != null)
		{
			global::Item item3 = this.containerWear.FindItemByUID(id);
			if (item3 != null && item3.IsValid())
			{
				return item3;
			}
		}
		return this.loot.FindItem(id);
	}

	// Token: 0x060028E8 RID: 10472 RVA: 0x00103004 File Offset: 0x00101204
	public global::Item FindItemByItemID(string itemName)
	{
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(itemName);
		if (itemDefinition == null)
		{
			return null;
		}
		return this.FindItemByItemID(itemDefinition.itemid);
	}

	// Token: 0x060028E9 RID: 10473 RVA: 0x00103030 File Offset: 0x00101230
	public global::Item FindItemByItemID(int id)
	{
		object obj = Interface.CallHook("OnInventoryItemFind", this, id);
		if (obj is global::Item)
		{
			return (global::Item)obj;
		}
		if (this.containerMain != null)
		{
			global::Item item = this.containerMain.FindItemByItemID(id);
			if (item != null && item.IsValid())
			{
				return item;
			}
		}
		if (this.containerBelt != null)
		{
			global::Item item2 = this.containerBelt.FindItemByItemID(id);
			if (item2 != null && item2.IsValid())
			{
				return item2;
			}
		}
		if (this.containerWear != null)
		{
			global::Item item3 = this.containerWear.FindItemByItemID(id);
			if (item3 != null && item3.IsValid())
			{
				return item3;
			}
		}
		return null;
	}

	// Token: 0x060028EA RID: 10474 RVA: 0x001030C8 File Offset: 0x001012C8
	public global::Item FindItemByItemName(string name)
	{
		if (this.containerMain != null)
		{
			global::Item item = this.containerMain.FindItemByItemName(name);
			if (item != null && item.IsValid())
			{
				return item;
			}
		}
		if (this.containerBelt != null)
		{
			global::Item item2 = this.containerBelt.FindItemByItemName(name);
			if (item2 != null && item2.IsValid())
			{
				return item2;
			}
		}
		if (this.containerWear != null)
		{
			global::Item item3 = this.containerWear.FindItemByItemName(name);
			if (item3 != null && item3.IsValid())
			{
				return item3;
			}
		}
		return null;
	}

	// Token: 0x060028EB RID: 10475 RVA: 0x0010313C File Offset: 0x0010133C
	public global::Item FindBySubEntityID(NetworkableId subEntityID)
	{
		if (this.containerMain != null)
		{
			global::Item item = this.containerMain.FindBySubEntityID(subEntityID);
			if (item != null && item.IsValid())
			{
				return item;
			}
		}
		if (this.containerBelt != null)
		{
			global::Item item2 = this.containerBelt.FindBySubEntityID(subEntityID);
			if (item2 != null && item2.IsValid())
			{
				return item2;
			}
		}
		if (this.containerWear != null)
		{
			global::Item item3 = this.containerWear.FindBySubEntityID(subEntityID);
			if (item3 != null && item3.IsValid())
			{
				return item3;
			}
		}
		return null;
	}

	// Token: 0x060028EC RID: 10476 RVA: 0x001031B0 File Offset: 0x001013B0
	public void FindItemsByItemID(List<global::Item> list, int id)
	{
		if (Interface.CallHook("OnInventoryItemsFind", this, id, list) != null)
		{
			return;
		}
		if (this.containerMain != null)
		{
			this.containerMain.FindItemsByItemID(list, id);
		}
		if (this.containerBelt != null)
		{
			this.containerBelt.FindItemsByItemID(list, id);
		}
		if (this.containerWear != null)
		{
			this.containerWear.FindItemsByItemID(list, id);
		}
	}

	// Token: 0x060028ED RID: 10477 RVA: 0x00103214 File Offset: 0x00101414
	public global::ItemContainer FindContainer(ItemContainerId id)
	{
		global::ItemContainer result;
		using (TimeWarning.New("FindContainer", 0))
		{
			global::ItemContainer itemContainer = this.containerMain.FindContainer(id);
			if (itemContainer != null)
			{
				result = itemContainer;
			}
			else
			{
				itemContainer = this.containerBelt.FindContainer(id);
				if (itemContainer != null)
				{
					result = itemContainer;
				}
				else
				{
					itemContainer = this.containerWear.FindContainer(id);
					if (itemContainer != null)
					{
						result = itemContainer;
					}
					else
					{
						result = this.loot.FindContainer(id);
					}
				}
			}
		}
		return result;
	}

	// Token: 0x060028EE RID: 10478 RVA: 0x00103294 File Offset: 0x00101494
	public global::ItemContainer GetContainer(global::PlayerInventory.Type id)
	{
		if (id == global::PlayerInventory.Type.Main)
		{
			return this.containerMain;
		}
		if (global::PlayerInventory.Type.Belt == id)
		{
			return this.containerBelt;
		}
		if (global::PlayerInventory.Type.Wear == id)
		{
			return this.containerWear;
		}
		if (global::PlayerInventory.Type.BackpackContents != id)
		{
			return null;
		}
		global::Item backpackWithInventory = this.GetBackpackWithInventory();
		if (backpackWithInventory == null)
		{
			return null;
		}
		return backpackWithInventory.contents;
	}

	// Token: 0x060028EF RID: 10479 RVA: 0x001032D0 File Offset: 0x001014D0
	public global::Item GetAnyBackpack()
	{
		global::ItemContainer itemContainer = this.containerWear;
		if (itemContainer == null)
		{
			return null;
		}
		return itemContainer.GetSlot(7);
	}

	// Token: 0x060028F0 RID: 10480 RVA: 0x001032E4 File Offset: 0x001014E4
	public bool HasBackpackItem()
	{
		return this.GetAnyBackpack() != null;
	}

	// Token: 0x060028F1 RID: 10481 RVA: 0x001032F0 File Offset: 0x001014F0
	public global::Item GetBackpackWithInventory()
	{
		global::Item anyBackpack = this.GetAnyBackpack();
		if (anyBackpack == null || anyBackpack.contents == null)
		{
			return null;
		}
		return anyBackpack;
	}

	// Token: 0x060028F2 RID: 10482 RVA: 0x00103314 File Offset: 0x00101514
	public void DropBackpackOnDeath(bool wounded)
	{
		if (base.baseEntity.InSafeZone())
		{
			return;
		}
		if (wounded)
		{
			if (!ConVar.Player.dropbackpackondowned)
			{
				return;
			}
		}
		else if (!ConVar.Player.dropbackpackondeath)
		{
			return;
		}
		global::Item anyBackpack = this.GetAnyBackpack();
		if (anyBackpack == null)
		{
			return;
		}
		global::ItemModBackpack component = anyBackpack.info.GetComponent<global::ItemModBackpack>();
		if (component == null || !component.DropWhenDowned)
		{
			return;
		}
		this.TryDropBackpack();
	}

	// Token: 0x060028F3 RID: 10483 RVA: 0x00103374 File Offset: 0x00101574
	public global::Item GetEquippedPrisonerHoodItem()
	{
		return this.containerWear.FindItemByItemID(global::Handcuffs.PrisonerHoodItemID);
	}

	// Token: 0x060028F4 RID: 10484 RVA: 0x00103388 File Offset: 0x00101588
	public global::Item GetUsableHoodItem()
	{
		return this.FindItemByItemID(global::Handcuffs.PrisonerHoodItemID);
	}

	// Token: 0x060028F5 RID: 10485 RVA: 0x00103398 File Offset: 0x00101598
	public bool GiveItem(global::Item item, global::ItemContainer container = null, global::GiveItemOptions options = global::GiveItemOptions.None)
	{
		return this.GiveItem(item, ItemMoveModifier.None, container, options);
	}

	// Token: 0x060028F6 RID: 10486 RVA: 0x001033A4 File Offset: 0x001015A4
	public bool GiveItem(global::Item item, ItemMoveModifier modifiers, global::ItemContainer container = null, global::GiveItemOptions options = global::GiveItemOptions.None)
	{
		bool tryWearClothing = modifiers.HasFlag(ItemMoveModifier.Alt);
		bool flag = modifiers.HasFlag(ItemMoveModifier.BackpackOpen);
		if (item == null)
		{
			return false;
		}
		if (container == null)
		{
			container = this.GetIdealPickupContainer(item, tryWearClothing);
		}
		if (container != null && item.MoveToContainer(container, -1, true, false, null, true))
		{
			return true;
		}
		if (item.MoveToContainer(this.containerMain, -1, true, false, null, true))
		{
			return true;
		}
		if (flag || options.HasFlag(global::GiveItemOptions.BackpackOverflow))
		{
			global::Item backpackWithInventory = this.GetBackpackWithInventory();
			if (backpackWithInventory != null && item.MoveToContainer(backpackWithInventory.contents, -1, true, false, null, true))
			{
				return true;
			}
		}
		return item.MoveToContainer(this.containerBelt, -1, true, false, null, true);
	}

	// Token: 0x060028F7 RID: 10487 RVA: 0x0010345C File Offset: 0x0010165C
	public global::ItemContainer GetIdealPickupContainer(global::Item item, bool tryWearClothing)
	{
		if (item.MaxStackable() > 1)
		{
			if (this.containerBelt != null && this.containerBelt.FindItemByItemID(item.info.itemid) != null)
			{
				return this.containerBelt;
			}
			if (this.containerMain != null && this.containerMain.FindItemByItemID(item.info.itemid) != null)
			{
				return this.containerMain;
			}
		}
		if (item.info.isWearable && item.info.ItemModWearable.equipOnPickup && item.IsDroppedInWorld(true))
		{
			global::Item anyBackpack = this.GetAnyBackpack();
			if (item.info.GetComponent<global::ItemModShield>() != null && anyBackpack != null && anyBackpack.info.GetComponent<global::ItemModShield>() != null)
			{
				if (!this.containerMain.IsFull(false))
				{
					return this.containerMain;
				}
				return this.containerBelt;
			}
			else
			{
				if (anyBackpack == null || anyBackpack.GetItemVolume() <= this.containerMain.containerVolume || item.GetItemVolume() > this.containerMain.containerVolume)
				{
					return this.containerWear;
				}
				if (!this.containerMain.IsFull(false))
				{
					return this.containerMain;
				}
				return this.containerBelt;
			}
		}
		else
		{
			if (tryWearClothing && item.info.isWearable && this.CanWearItem(item, false, item.IsBackpack() ? 7 : -1))
			{
				return this.containerWear;
			}
			if (item.info.isUsable && !item.info.HasFlag(global::ItemDefinition.Flag.NotStraightToBelt))
			{
				return this.containerBelt;
			}
			return null;
		}
	}

	// Token: 0x060028F8 RID: 10488 RVA: 0x001035DC File Offset: 0x001017DC
	public void Strip()
	{
		this.containerMain.Clear();
		this.containerBelt.Clear();
		this.containerWear.Clear();
		global::ItemManager.DoRemoves(false);
	}

	// Token: 0x060028F9 RID: 10489 RVA: 0x00103608 File Offset: 0x00101808
	public static bool IsBirthday()
	{
		if (global::PlayerInventory.forceBirthday)
		{
			return true;
		}
		if (UnityEngine.Time.time < global::PlayerInventory.nextCheckTime)
		{
			return global::PlayerInventory.wasBirthday;
		}
		global::PlayerInventory.nextCheckTime = UnityEngine.Time.time + 60f;
		DateTime now = DateTime.Now;
		global::PlayerInventory.wasBirthday = (now.Month == 12 && now.Day >= 7 && now.Day <= 16);
		return global::PlayerInventory.wasBirthday;
	}

	// Token: 0x060028FA RID: 10490 RVA: 0x00103678 File Offset: 0x00101878
	public static bool IsChristmas()
	{
		return ConVar.XMas.enabled;
	}

	// Token: 0x060028FB RID: 10491 RVA: 0x00103680 File Offset: 0x00101880
	public void GiveDefaultItems()
	{
		if (Interface.CallHook("OnDefaultItemsReceive", this) != null)
		{
			return;
		}
		this.Strip();
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode != null && activeGameMode.HasLoadouts())
		{
			global::BaseGameMode.GetActiveGameMode(true).LoadoutPlayer(base.baseEntity);
			return;
		}
		this.<GiveDefaultItems>g__GiveDefaultItemWithSkin|75_1("client.rockskin", "rock");
		this.<GiveDefaultItems>g__GiveDefaultItemWithSkin|75_1("client.torchskin", "torch");
		if (global::PlayerInventory.IsBirthday() && !base.baseEntity.IsInTutorial)
		{
			this.<GiveDefaultItems>g__TryGiveItem|75_0("cakefiveyear", 0UL, this.containerBelt);
			this.<GiveDefaultItems>g__TryGiveItem|75_0("partyhat", 0UL, this.containerWear);
		}
		if (global::PlayerInventory.IsChristmas() && !base.baseEntity.IsInTutorial)
		{
			this.<GiveDefaultItems>g__TryGiveItem|75_0("snowball", 0UL, this.containerBelt);
			this.<GiveDefaultItems>g__TryGiveItem|75_0("snowball", 0UL, this.containerBelt);
			this.<GiveDefaultItems>g__TryGiveItem|75_0("snowball", 0UL, this.containerBelt);
		}
		Interface.CallHook("OnDefaultItemsReceived", this);
	}

	// Token: 0x060028FC RID: 10492 RVA: 0x00103784 File Offset: 0x00101984
	public bool CanEquipParachute()
	{
		return ConVar.Server.canEquipBackpacksInAir || global::Parachute.BypassRepack || base.baseEntity.WaterFactor() > 0.5f || (base.baseEntity.IsOnGround() && (!base.baseEntity.isMounted || !base.baseEntity.GetMounted() || !(base.baseEntity.GetMounted().VehicleParent() is global::Parachute)));
	}

	// Token: 0x060028FD RID: 10493 RVA: 0x00103800 File Offset: 0x00101A00
	public ProtoBuf.PlayerInventory Save(bool bForDisk)
	{
		ProtoBuf.PlayerInventory playerInventory = Facepunch.Pool.Get<ProtoBuf.PlayerInventory>();
		if (bForDisk)
		{
			playerInventory.invMain = this.containerMain.Save(true);
		}
		playerInventory.invBelt = this.containerBelt.Save(true);
		playerInventory.invWear = this.containerWear.Save(true);
		return playerInventory;
	}

	// Token: 0x060028FE RID: 10494 RVA: 0x00103850 File Offset: 0x00101A50
	public void Load(ProtoBuf.PlayerInventory msg)
	{
		if (msg.invMain != null)
		{
			this.containerMain.Load(msg.invMain);
		}
		if (msg.invBelt != null)
		{
			this.containerBelt.Load(msg.invBelt);
		}
		if (msg.invWear != null)
		{
			this.containerWear.Load(msg.invWear);
		}
		if (base.baseEntity && base.baseEntity.isServer && this.containerWear.capacity == 7)
		{
			this.containerWear.capacity = 8;
		}
	}

	// Token: 0x060028FF RID: 10495 RVA: 0x001038DC File Offset: 0x00101ADC
	public void TryDropBackpack()
	{
		global::Item anyBackpack = this.GetAnyBackpack();
		if (anyBackpack != null && base.baseEntity.isServer)
		{
			if (Interface.CallHook("OnBackpackDrop", anyBackpack, this) != null)
			{
				return;
			}
			anyBackpack.Drop(base.baseEntity.GetDropPosition(), base.baseEntity.GetDropVelocity(), default(Quaternion));
		}
	}

	// Token: 0x06002900 RID: 10496 RVA: 0x00103938 File Offset: 0x00101B38
	public int Take(List<global::Item> collect, int itemid, int amount)
	{
		object obj = Interface.CallHook("OnInventoryItemsTake", this, collect, itemid, amount);
		if (obj is int)
		{
			return (int)obj;
		}
		int num = 0;
		if (this.containerMain != null)
		{
			int num2 = this.containerMain.Take(collect, itemid, amount, true);
			num += num2;
			amount -= num2;
		}
		if (amount <= 0)
		{
			return num;
		}
		if (this.containerBelt != null)
		{
			int num3 = this.containerBelt.Take(collect, itemid, amount, true);
			num += num3;
			amount -= num3;
		}
		if (amount <= 0)
		{
			return num;
		}
		if (this.containerWear != null)
		{
			int num4 = this.containerWear.Take(collect, itemid, amount, true);
			num += num4;
			amount -= num4;
		}
		return num;
	}

	// Token: 0x06002901 RID: 10497 RVA: 0x001039E4 File Offset: 0x00101BE4
	public bool HasEmptySlotInBeltOrMain()
	{
		return (this.containerMain != null && this.containerMain.capacity > this.containerMain.itemList.Count) || (this.containerBelt != null && this.containerBelt.capacity > this.containerBelt.itemList.Count);
	}

	// Token: 0x06002902 RID: 10498 RVA: 0x00103A40 File Offset: 0x00101C40
	public bool HasEmptySlots(int requiredSlots)
	{
		int num = 0;
		if (this.containerMain != null)
		{
			num += this.containerMain.capacity - this.containerMain.itemList.Count;
		}
		if (this.containerBelt != null)
		{
			num += this.containerBelt.capacity - this.containerBelt.itemList.Count;
		}
		return num >= requiredSlots;
	}

	// Token: 0x06002903 RID: 10499 RVA: 0x00103AA4 File Offset: 0x00101CA4
	public int GetAmount(global::ItemDefinition definition)
	{
		if (!(definition != null))
		{
			return 0;
		}
		return this.GetAmount(definition.itemid, false);
	}

	// Token: 0x06002904 RID: 10500 RVA: 0x00103AC0 File Offset: 0x00101CC0
	public int GetAmount(int itemid, bool includeBackpack = false)
	{
		if (itemid == 0)
		{
			return 0;
		}
		object obj = Interface.CallHook("OnInventoryItemsCount", this, itemid, includeBackpack);
		if (obj is int)
		{
			return (int)obj;
		}
		int num = 0;
		if (this.containerMain != null)
		{
			num += this.containerMain.GetAmount(itemid, true);
		}
		if (this.containerBelt != null)
		{
			num += this.containerBelt.GetAmount(itemid, true);
		}
		if (this.containerWear != null)
		{
			num += this.containerWear.GetAmount(itemid, true);
		}
		if (includeBackpack)
		{
			global::Item backpackWithInventory = this.GetBackpackWithInventory();
			if (backpackWithInventory != null && backpackWithInventory.contents != null)
			{
				num += backpackWithInventory.contents.GetAmount(itemid, true);
			}
		}
		return num;
	}

	// Token: 0x06002905 RID: 10501 RVA: 0x00103B6C File Offset: 0x00101D6C
	public int GetOkConditionAmount(int itemid)
	{
		if (itemid == 0)
		{
			return 0;
		}
		int num = 0;
		if (this.containerMain != null)
		{
			num += this.containerMain.GetOkConditionAmount(itemid, true);
		}
		if (this.containerBelt != null)
		{
			num += this.containerBelt.GetOkConditionAmount(itemid, true);
		}
		if (this.containerWear != null)
		{
			num += this.containerWear.GetOkConditionAmount(itemid, true);
		}
		return num;
	}

	// Token: 0x06002906 RID: 10502 RVA: 0x00103BCC File Offset: 0x00101DCC
	public bool Contains(global::Item item)
	{
		global::ItemContainer itemContainer = this.containerMain;
		bool flag = itemContainer != null && itemContainer.itemList.Contains(item);
		if (!flag)
		{
			global::ItemContainer itemContainer2 = this.containerBelt;
			flag = (itemContainer2 != null && itemContainer2.itemList.Contains(item));
		}
		if (!flag)
		{
			global::ItemContainer itemContainer3 = this.containerWear;
			flag = (itemContainer3 != null && itemContainer3.itemList.Contains(item));
		}
		return flag;
	}

	// Token: 0x06002907 RID: 10503 RVA: 0x00103C2C File Offset: 0x00101E2C
	public int GetAllItems(List<global::Item> items)
	{
		items.Clear();
		if (this.containerMain != null)
		{
			items.AddRange(this.containerMain.itemList);
		}
		if (this.containerBelt != null)
		{
			items.AddRange(this.containerBelt.itemList);
		}
		if (this.containerWear != null)
		{
			items.AddRange(this.containerWear.itemList);
		}
		return items.Count;
	}

	// Token: 0x06002908 RID: 10504 RVA: 0x00103C90 File Offset: 0x00101E90
	public global::Item FindAmmo(AmmoTypes ammoType)
	{
		object obj = Interface.CallHook("OnInventoryAmmoItemFind", this, ammoType);
		if (obj is global::Item)
		{
			return (global::Item)obj;
		}
		global::ItemContainer itemContainer = this.containerMain;
		global::Item item = (itemContainer != null) ? itemContainer.FindAmmo(ammoType) : null;
		if (item == null)
		{
			global::ItemContainer itemContainer2 = this.containerBelt;
			item = ((itemContainer2 != null) ? itemContainer2.FindAmmo(ammoType) : null);
		}
		return item;
	}

	// Token: 0x06002909 RID: 10505 RVA: 0x00103CEC File Offset: 0x00101EEC
	public void FindAmmo(List<global::Item> list, AmmoTypes ammoType)
	{
		if (Interface.CallHook("OnInventoryAmmoFind", this, list, ammoType) != null)
		{
			return;
		}
		global::ItemContainer itemContainer = this.containerMain;
		if (itemContainer != null)
		{
			itemContainer.FindAmmo(list, ammoType);
		}
		global::ItemContainer itemContainer2 = this.containerBelt;
		if (itemContainer2 == null)
		{
			return;
		}
		itemContainer2.FindAmmo(list, ammoType);
	}

	// Token: 0x0600290A RID: 10506 RVA: 0x00103D2C File Offset: 0x00101F2C
	public bool HasAmmo(AmmoTypes ammoType)
	{
		return this.containerMain.HasAmmo(ammoType) || this.containerBelt.HasAmmo(ammoType);
	}

	// Token: 0x0600290B RID: 10507 RVA: 0x00103D4C File Offset: 0x00101F4C
	private void OnItemRadiationChanged(global::Item item, float rads)
	{
		this.CalculateInventoryRadioactivity();
	}

	// Token: 0x0600290C RID: 10508 RVA: 0x00103D54 File Offset: 0x00101F54
	private void CalculateInventoryRadioactivity()
	{
		float num = 0f;
		if (this.containerMain != null)
		{
			num += this.containerMain.GetRadioactiveMaterialInContainer();
		}
		if (this.containerBelt != null)
		{
			num += this.containerBelt.GetRadioactiveMaterialInContainer();
		}
		if (this.containerWear != null)
		{
			num += this.containerWear.GetRadioactiveMaterialInContainer();
		}
		this.inventoryRadioactivity = num;
		bool arg = num > 0f;
		this.containsRadioactiveItems = arg;
		Action<float, bool> action = this.onRadioactivityChanged;
		if (action == null)
		{
			return;
		}
		action(num, arg);
	}

	// Token: 0x0600290D RID: 10509 RVA: 0x00103DD4 File Offset: 0x00101FD4
	private void CalculateInventoryRadioactivityCheckFast()
	{
		if (!this.containsRadioactiveItems)
		{
			return;
		}
		this.CalculateInventoryRadioactivity();
	}

	// Token: 0x06002910 RID: 10512 RVA: 0x00103E28 File Offset: 0x00102028
	[CompilerGenerated]
	internal static bool <WearItemCheck>g__DirectSwap|50_0(global::ItemContainer container, ref global::PlayerInventory.<>c__DisplayClass50_0 A_1, ref global::PlayerInventory.<>c__DisplayClass50_1 A_2)
	{
		if (container.itemList.Count != container.capacity || !container.itemList.Contains(A_1.item))
		{
			return false;
		}
		if (!A_2.clothingItem.MoveToContainer(container, -1, true, false, null, true))
		{
			return false;
		}
		A_1.item.RemoveFromContainer();
		return true;
	}

	// Token: 0x06002911 RID: 10513 RVA: 0x00103E80 File Offset: 0x00102080
	[CompilerGenerated]
	private bool <GiveDefaultItems>g__TryGiveItem|75_0(string itemShortName, ulong skin, global::ItemContainer container)
	{
		global::Item item = global::ItemManager.CreateByName(itemShortName, 1, skin);
		if (item != null)
		{
			item.SetItemOwnership(base.baseEntity, global::ItemOwnershipPhrases.BornPhrase);
			this.GiveItem(item, container, global::GiveItemOptions.None);
			return true;
		}
		Debug.LogError(string.Format("Failed to spawn {0} with {1}!", itemShortName, skin));
		return false;
	}

	// Token: 0x06002912 RID: 10514 RVA: 0x00103ED0 File Offset: 0x001020D0
	[CompilerGenerated]
	private void <GiveDefaultItems>g__GiveDefaultItemWithSkin|75_1(string convarSkinName, string itemShortName)
	{
		ulong num = 0UL;
		int infoInt = base.baseEntity.GetInfoInt(convarSkinName, 0);
		bool flag = false;
		if (infoInt > 0 && !base.baseEntity.AllSkinsLocked && (base.baseEntity.AllSkinsUnlocked || base.baseEntity.blueprints.CheckSkinOwnership(infoInt, base.baseEntity.userID)))
		{
			global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(itemShortName);
			if (itemDefinition != null && global::ItemDefinition.FindSkin(itemDefinition.itemid, infoInt) != 0UL)
			{
				IPlayerItemDefinition itemDefinition2 = PlatformService.Instance.GetItemDefinition(infoInt);
				if (itemDefinition2 != null)
				{
					num = itemDefinition2.WorkshopDownload;
				}
				if (num == 0UL && itemDefinition.skins != null)
				{
					foreach (global::ItemSkinDirectory.Skin skin in itemDefinition.skins)
					{
						if (skin.id == infoInt && skin.invItem != null)
						{
							global::ItemSkin itemSkin = skin.invItem as global::ItemSkin;
							if (itemSkin != null && itemSkin.Redirect != null)
							{
								this.<GiveDefaultItems>g__TryGiveItem|75_0(itemSkin.Redirect.shortname, 0UL, this.containerBelt);
								flag = true;
								break;
							}
						}
					}
				}
			}
		}
		if (!flag)
		{
			this.<GiveDefaultItems>g__TryGiveItem|75_0(itemShortName, num, this.containerBelt);
		}
	}

	// Token: 0x04001655 RID: 5717
	public global::ItemContainer containerMain;

	// Token: 0x04001656 RID: 5718
	public global::ItemContainer containerBelt;

	// Token: 0x04001657 RID: 5719
	public global::ItemContainer containerWear;

	// Token: 0x04001658 RID: 5720
	public global::ItemCrafter crafting;

	// Token: 0x04001659 RID: 5721
	public global::PlayerLoot loot;

	// Token: 0x0400165A RID: 5722
	public static Translate.Phrase BackpackGroundedError = new Translate.Phrase("error.backpackGrounded", "You must be on a solid surface to equip a backpack");

	// Token: 0x0400165B RID: 5723
	public float inventoryRadioactivity;

	// Token: 0x0400165C RID: 5724
	public bool containsRadioactiveItems;

	// Token: 0x0400165E RID: 5726
	private static Comparison<global::HeldEntity> hostileComparer = null;

	// Token: 0x0400165F RID: 5727
	private Action _deferredServerUpdateAction;

	// Token: 0x04001660 RID: 5728
	private List<global::Item> returnItems;

	// Token: 0x04001661 RID: 5729
	[ServerVar]
	public static bool forceBirthday = false;

	// Token: 0x04001662 RID: 5730
	[ServerVar]
	public static bool directionalDropEnabled = true;

	// Token: 0x04001663 RID: 5731
	private static float nextCheckTime = 0f;

	// Token: 0x04001664 RID: 5732
	private static bool wasBirthday = false;

	// Token: 0x0200026D RID: 621
	public enum Type
	{
		// Token: 0x04001666 RID: 5734
		Main,
		// Token: 0x04001667 RID: 5735
		Belt,
		// Token: 0x04001668 RID: 5736
		Wear,
		// Token: 0x04001669 RID: 5737
		BackpackContents
	}

	// Token: 0x0200026E RID: 622
	public readonly struct CanMoveFromResponse
	{
		// Token: 0x06002913 RID: 10515 RVA: 0x00104018 File Offset: 0x00102218
		public static global::PlayerInventory.CanMoveFromResponse Success()
		{
			return new global::PlayerInventory.CanMoveFromResponse(true, null);
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x00104024 File Offset: 0x00102224
		public static global::PlayerInventory.CanMoveFromResponse Failure(Translate.Phrase reasonForFailure)
		{
			return new global::PlayerInventory.CanMoveFromResponse(false, reasonForFailure);
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x00104030 File Offset: 0x00102230
		public CanMoveFromResponse(bool allowed, Translate.Phrase reasonForFailure)
		{
			this.allowed = allowed;
			this.reasonForFailure = reasonForFailure;
		}

		// Token: 0x0400166A RID: 5738
		public readonly bool allowed;

		// Token: 0x0400166B RID: 5739
		public readonly Translate.Phrase reasonForFailure;
	}

	// Token: 0x0200026F RID: 623
	public interface ICanMoveFrom
	{
		// Token: 0x06002916 RID: 10518
		global::PlayerInventory.CanMoveFromResponse CanMoveFrom(global::BasePlayer player, global::Item item);
	}

	// Token: 0x02000270 RID: 624
	public enum NetworkInventoryMode
	{
		// Token: 0x0400166D RID: 5741
		LocalPlayer,
		// Token: 0x0400166E RID: 5742
		Everyone,
		// Token: 0x0400166F RID: 5743
		EveryoneButLocal
	}

	// Token: 0x02000271 RID: 625
	private struct WearCheckResult
	{
		// Token: 0x04001670 RID: 5744
		public bool Result;

		// Token: 0x04001671 RID: 5745
		public List<global::Item> ChangedItem;
	}
}
