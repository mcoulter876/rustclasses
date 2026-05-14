using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002A7 RID: 679
public class ShopFront : global::StorageContainer
{
	// Token: 0x06002C6A RID: 11370 RVA: 0x0011A060 File Offset: 0x00118260
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ShopFront.OnRpcMessage", 0))
		{
			if (rpc == 1159607245U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - AcceptClicked ");
				}
				using (TimeWarning.New("AcceptClicked", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1159607245U, "AcceptClicked", this, player, 3f))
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
							this.AcceptClicked(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in AcceptClicked", true);
					}
				}
				return true;
			}
			if (rpc == 3168107540U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - CancelClicked ");
				}
				using (TimeWarning.New("CancelClicked", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3168107540U, "CancelClicked", this, player, 3f))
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
							this.CancelClicked(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in CancelClicked", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x06002C6B RID: 11371 RVA: 0x0011A37C File Offset: 0x0011857C
	private float AngleDotProduct
	{
		get
		{
			return 1f - this.maxUseAngle / 90f;
		}
	}

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x06002C6C RID: 11372 RVA: 0x0011A390 File Offset: 0x00118590
	public global::ItemContainer vendorInventory
	{
		get
		{
			return base.inventory;
		}
	}

	// Token: 0x06002C6D RID: 11373 RVA: 0x0011A398 File Offset: 0x00118598
	public bool TradeLocked()
	{
		return false;
	}

	// Token: 0x06002C6E RID: 11374 RVA: 0x0011A39C File Offset: 0x0011859C
	public bool IsTradingPlayer(global::BasePlayer player)
	{
		return player != null && (this.IsPlayerCustomer(player) || this.IsPlayerVendor(player));
	}

	// Token: 0x06002C6F RID: 11375 RVA: 0x0011A3BC File Offset: 0x001185BC
	public bool IsPlayerCustomer(global::BasePlayer player)
	{
		return player == this.customerPlayer;
	}

	// Token: 0x06002C70 RID: 11376 RVA: 0x0011A3CC File Offset: 0x001185CC
	public bool IsPlayerVendor(global::BasePlayer player)
	{
		return player == this.vendorPlayer;
	}

	// Token: 0x06002C71 RID: 11377 RVA: 0x0011A3DC File Offset: 0x001185DC
	public bool PlayerInVendorPos(global::BasePlayer player)
	{
		return Vector3.Dot(base.transform.right, (player.transform.position - base.transform.position).normalized) <= -this.AngleDotProduct;
	}

	// Token: 0x06002C72 RID: 11378 RVA: 0x0011A428 File Offset: 0x00118628
	public bool PlayerInCustomerPos(global::BasePlayer player)
	{
		return Vector3.Dot(base.transform.right, (player.transform.position - base.transform.position).normalized) >= this.AngleDotProduct;
	}

	// Token: 0x06002C73 RID: 11379 RVA: 0x0011A474 File Offset: 0x00118674
	public bool LootEligable(global::BasePlayer player)
	{
		return !(player == null) && ((this.PlayerInVendorPos(player) && this.vendorPlayer == null) || (this.PlayerInCustomerPos(player) && this.customerPlayer == null));
	}

	// Token: 0x06002C74 RID: 11380 RVA: 0x0011A4B4 File Offset: 0x001186B4
	public void ResetTrade()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		this.vendorInventory.SetLocked(false, false);
		this.customerInventory.SetLocked(false, false);
		base.CancelInvoke(new Action(this.CompleteTrade));
	}

	// Token: 0x06002C75 RID: 11381 RVA: 0x0011A518 File Offset: 0x00118718
	public void CompleteTrade()
	{
		if (this.vendorPlayer != null && this.customerPlayer != null && base.HasFlag(global::BaseEntity.Flags.Reserved1) && base.HasFlag(global::BaseEntity.Flags.Reserved2))
		{
			if (Interface.CallHook("OnShopCompleteTrade", this) != null)
			{
				return;
			}
			try
			{
				this.swappingItems = true;
				for (int i = this.vendorInventory.capacity - 1; i >= 0; i--)
				{
					global::Item slot = this.vendorInventory.GetSlot(i);
					global::Item slot2 = this.customerInventory.GetSlot(i);
					if (this.customerPlayer && slot != null)
					{
						this.customerPlayer.GiveItem(slot, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
					}
					if (this.vendorPlayer && slot2 != null)
					{
						this.vendorPlayer.GiveItem(slot2, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
					}
				}
			}
			finally
			{
				this.swappingItems = false;
			}
			global::Effect.server.Run(this.transactionCompleteEffect.resourcePath, this, 0U, new Vector3(0f, 1f, 0f), Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
		this.ResetTrade();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002C76 RID: 11382 RVA: 0x0011A644 File Offset: 0x00118844
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void AcceptClicked(global::BaseEntity.RPCMessage msg)
	{
		if (!this.IsTradingPlayer(msg.player))
		{
			return;
		}
		if (this.vendorPlayer == null || this.customerPlayer == null)
		{
			return;
		}
		if (Interface.CallHook("OnShopAcceptClick", this, msg.player) != null)
		{
			return;
		}
		if (this.IsPlayerVendor(msg.player))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
			this.vendorInventory.SetLocked(true, false);
		}
		else if (this.IsPlayerCustomer(msg.player))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
			this.customerInventory.SetLocked(true, false);
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1) && base.HasFlag(global::BaseEntity.Flags.Reserved2))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
			base.Invoke(new Action(this.CompleteTrade), 2f);
		}
	}

	// Token: 0x06002C77 RID: 11383 RVA: 0x0011A728 File Offset: 0x00118928
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void CancelClicked(global::BaseEntity.RPCMessage msg)
	{
		if (!this.IsTradingPlayer(msg.player))
		{
			return;
		}
		if (Interface.CallHook("OnShopCancelClick", this, msg.player) != null)
		{
			return;
		}
		this.vendorPlayer;
		this.customerPlayer;
		this.ResetTrade();
	}

	// Token: 0x06002C78 RID: 11384 RVA: 0x0011A778 File Offset: 0x00118978
	public override void ServerInit()
	{
		base.ServerInit();
		global::ItemContainer vendorInventory = this.vendorInventory;
		vendorInventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(vendorInventory.canAcceptItem, new Func<global::Item, int, bool>(this.CanAcceptVendorItem));
		if (this.customerInventory == null)
		{
			this.customerInventory = Facepunch.Pool.Get<global::ItemContainer>();
			this.customerInventory.allowedContents = ((this.allowedContents == (global::ItemContainer.ContentsType)0) ? global::ItemContainer.ContentsType.Generic : this.allowedContents);
			this.customerInventory.SetOnlyAllowedItem(this.allowedItem);
			this.customerInventory.entityOwner = this;
			this.customerInventory.maxStackSize = this.maxStackSize;
			this.customerInventory.ServerInitialize(null, this.inventorySlots);
			this.customerInventory.GiveUID();
			this.customerInventory.onDirty += this.OnInventoryDirty;
			this.customerInventory.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
			this.customerInventory.onItemAddedToStack = new Action<global::Item, int>(this.OnItemAddedToStack);
			this.customerInventory.onItemRemovedFromStack = new Action<global::Item, int>(this.OnItemRemovedFromStack);
			global::ItemContainer itemContainer = this.customerInventory;
			itemContainer.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(itemContainer.canAcceptItem, new Func<global::Item, int, bool>(this.CanAcceptCustomerItem));
			this.OnInventoryFirstCreated(this.customerInventory);
		}
	}

	// Token: 0x06002C79 RID: 11385 RVA: 0x0011A8C4 File Offset: 0x00118AC4
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		Facepunch.Pool.Free<global::ItemContainer>(ref this.customerInventory);
	}

	// Token: 0x06002C7A RID: 11386 RVA: 0x0011A8D8 File Offset: 0x00118AD8
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		this.ResetTrade();
	}

	// Token: 0x06002C7B RID: 11387 RVA: 0x0011A8E8 File Offset: 0x00118AE8
	public override void OnItemAddedToStack(global::Item item, int amount)
	{
		base.OnItemAddedToStack(item, amount);
		this.ResetTrade();
	}

	// Token: 0x06002C7C RID: 11388 RVA: 0x0011A8F8 File Offset: 0x00118AF8
	public override void OnItemRemovedFromStack(global::Item item, int amount)
	{
		base.OnItemRemovedFromStack(item, amount);
		this.ResetTrade();
	}

	// Token: 0x06002C7D RID: 11389 RVA: 0x0011A908 File Offset: 0x00118B08
	private bool CanAcceptVendorItem(global::Item item, int targetSlot)
	{
		return this.swappingItems || (this.vendorPlayer != null && item.GetOwnerPlayer() == this.vendorPlayer) || this.vendorInventory.itemList.Contains(item);
	}

	// Token: 0x06002C7E RID: 11390 RVA: 0x0011A954 File Offset: 0x00118B54
	private bool CanAcceptCustomerItem(global::Item item, int targetSlot)
	{
		return this.swappingItems || (this.customerPlayer != null && item.GetOwnerPlayer() == this.customerPlayer) || this.customerInventory.itemList.Contains(item);
	}

	// Token: 0x06002C7F RID: 11391 RVA: 0x0011A9A0 File Offset: 0x00118BA0
	public override global::PlayerInventory.CanMoveFromResponse CanMoveFrom(global::BasePlayer player, global::Item item)
	{
		if (this.TradeLocked())
		{
			return global::PlayerInventory.CanMoveFromResponse.Failure(global::ShopFront.TradeLockedError);
		}
		if (this.IsTradingPlayer(player))
		{
			if (this.IsPlayerCustomer(player) && this.customerInventory.itemList.Contains(item) && !this.customerInventory.IsLocked())
			{
				return global::PlayerInventory.CanMoveFromResponse.Success();
			}
			if (this.IsPlayerVendor(player) && this.vendorInventory.itemList.Contains(item) && !this.vendorInventory.IsLocked())
			{
				return global::PlayerInventory.CanMoveFromResponse.Success();
			}
		}
		return global::PlayerInventory.CanMoveFromResponse.Failure(global::ShopFront.TradeUnsuccessfulError);
	}

	// Token: 0x06002C80 RID: 11392 RVA: 0x0011AA34 File Offset: 0x00118C34
	public override bool CanOpenLootPanel(global::BasePlayer player, string panelName)
	{
		return base.CanOpenLootPanel(player, panelName) && this.LootEligable(player);
	}

	// Token: 0x06002C81 RID: 11393 RVA: 0x0011AA4C File Offset: 0x00118C4C
	public void ReturnPlayerItems(global::BasePlayer player)
	{
		if (this.IsTradingPlayer(player))
		{
			global::ItemContainer itemContainer = null;
			if (this.IsPlayerVendor(player))
			{
				itemContainer = this.vendorInventory;
			}
			else if (this.IsPlayerCustomer(player))
			{
				itemContainer = this.customerInventory;
			}
			if (itemContainer != null)
			{
				for (int i = itemContainer.itemList.Count - 1; i >= 0; i--)
				{
					global::Item item = itemContainer.itemList[i];
					player.GiveItem(item, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
				}
			}
		}
	}

	// Token: 0x06002C82 RID: 11394 RVA: 0x0011AAB8 File Offset: 0x00118CB8
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		if (!this.IsTradingPlayer(player))
		{
			return;
		}
		this.ReturnPlayerItems(player);
		if (player == this.vendorPlayer)
		{
			this.vendorPlayer = null;
		}
		if (player == this.customerPlayer)
		{
			this.customerPlayer = null;
		}
		this.UpdatePlayers();
		this.ResetTrade();
		base.PlayerStoppedLooting(player);
	}

	// Token: 0x06002C83 RID: 11395 RVA: 0x0011AB14 File Offset: 0x00118D14
	public override bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		bool flag = base.PlayerOpenLoot(player, panelToOpen, true);
		if (flag)
		{
			player.inventory.loot.AddContainer(this.customerInventory);
			player.inventory.loot.SendImmediate();
		}
		if (this.PlayerInVendorPos(player) && this.vendorPlayer == null)
		{
			this.vendorPlayer = player;
		}
		else
		{
			if (!this.PlayerInCustomerPos(player) || !(this.customerPlayer == null))
			{
				return false;
			}
			this.customerPlayer = player;
		}
		this.ResetTrade();
		this.UpdatePlayers();
		return flag;
	}

	// Token: 0x06002C84 RID: 11396 RVA: 0x0011ABA4 File Offset: 0x00118DA4
	public void UpdatePlayers()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_ReceivePlayers"), (this.vendorPlayer == null) ? default(NetworkableId) : this.vendorPlayer.net.ID, (this.customerPlayer == null) ? default(NetworkableId) : this.customerPlayer.net.ID);
	}

	// Token: 0x06002C85 RID: 11397 RVA: 0x0011AC14 File Offset: 0x00118E14
	public override void GetAllInventories(List<global::ItemContainer> list)
	{
		base.GetAllInventories(list);
		list.Add(this.customerInventory);
	}

	// Token: 0x040018D6 RID: 6358
	public float maxUseAngle = 27f;

	// Token: 0x040018D7 RID: 6359
	public global::BasePlayer vendorPlayer;

	// Token: 0x040018D8 RID: 6360
	public global::BasePlayer customerPlayer;

	// Token: 0x040018D9 RID: 6361
	public global::GameObjectRef transactionCompleteEffect;

	// Token: 0x040018DA RID: 6362
	[NonSerialized]
	public global::ItemContainer customerInventory;

	// Token: 0x040018DB RID: 6363
	private bool swappingItems;

	// Token: 0x040018DC RID: 6364
	private static readonly Translate.Phrase TradeLockedError = new Translate.Phrase("error.tradelocked", "Trade Locked!");

	// Token: 0x040018DD RID: 6365
	private static readonly Translate.Phrase TradeUnsuccessfulError = new Translate.Phrase("error.tradeunsuccessful", "Trade Unsuccessful!");

	// Token: 0x020002A8 RID: 680
	public static class ShopFrontFlags
	{
		// Token: 0x040018DE RID: 6366
		public const global::BaseEntity.Flags VendorAccepted = global::BaseEntity.Flags.Reserved1;

		// Token: 0x040018DF RID: 6367
		public const global::BaseEntity.Flags CustomerAccepted = global::BaseEntity.Flags.Reserved2;

		// Token: 0x040018E0 RID: 6368
		public const global::BaseEntity.Flags Exchanging = global::BaseEntity.Flags.Reserved3;
	}
}
