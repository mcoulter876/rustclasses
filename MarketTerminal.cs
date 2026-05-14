using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.UI;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000238 RID: 568
public class MarketTerminal : global::StorageContainer
{
	// Token: 0x06002569 RID: 9577 RVA: 0x000E90C4 File Offset: 0x000E72C4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("MarketTerminal.OnRpcMessage", 0))
		{
			if (rpc == 3793918752U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_Purchase ");
				}
				using (TimeWarning.New("Server_Purchase", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3793918752U, "Server_Purchase", this, player, 10UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3793918752U, "Server_Purchase", this, player, 3f))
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
							this.Server_Purchase(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_Purchase", true);
					}
				}
				return true;
			}
			if (rpc == 1382511247U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_TryOpenMarket ");
				}
				using (TimeWarning.New("Server_TryOpenMarket", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1382511247U, "Server_TryOpenMarket", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1382511247U, "Server_TryOpenMarket", this, player, 3f))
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
							this.Server_TryOpenMarket(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Server_TryOpenMarket", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600256A RID: 9578 RVA: 0x000E9418 File Offset: 0x000E7618
	public bool CanPlayerAffordOrderAndDeliveryFee(global::BasePlayer player, ProtoBuf.VendingMachine.SellOrder sellOrder, int numberOfTransactions)
	{
		bool result;
		using (PooledList<global::Item> pooledList = Facepunch.Pool.Get<PooledList<global::Item>>())
		{
			player.inventory.FindItemsByItemID(pooledList, this.deliveryFeeCurrency.itemid);
			int num = pooledList.Sum((global::Item i) => i.amount);
			int num2 = this.deliveryFeeAmount;
			if (num < num2)
			{
				result = false;
			}
			else
			{
				if (sellOrder != null)
				{
					int num3 = global::VendingMachine.GetTotalPriceForOrder(sellOrder) * numberOfTransactions;
					if (sellOrder.currencyID == this.deliveryFeeCurrency.itemid && !sellOrder.currencyIsBP && num < num2 + num3)
					{
						return false;
					}
				}
				result = true;
			}
		}
		return result;
	}

	// Token: 0x0600256B RID: 9579 RVA: 0x000E94CC File Offset: 0x000E76CC
	public bool HasPendingOrderFor(NetworkableId vendingMachineId)
	{
		List<ProtoBuf.MarketTerminal.PendingOrder> list = this.pendingOrders;
		object obj;
		if (list == null)
		{
			obj = null;
		}
		else
		{
			obj = list.FindWith((ProtoBuf.MarketTerminal.PendingOrder o) => o.vendingMachineId, vendingMachineId, null);
		}
		return obj != null;
	}

	// Token: 0x0600256C RID: 9580 RVA: 0x000E9504 File Offset: 0x000E7704
	public bool CanPlayerInteract(global::BasePlayer player)
	{
		return !(player == null) && (this._customerSteamId == 0UL || this._timeUntilCustomerExpiry <= 0f || player.userID == this._customerSteamId);
	}

	// Token: 0x0600256D RID: 9581 RVA: 0x000E9540 File Offset: 0x000E7740
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.marketTerminal != null)
		{
			this._customerSteamId = info.msg.marketTerminal.customerSteamId;
			this._customerName = info.msg.marketTerminal.customerName;
			this._timeUntilCustomerExpiry = info.msg.marketTerminal.timeUntilExpiry;
			this._marketplace = new global::EntityRef<global::Marketplace>(info.msg.marketTerminal.marketplaceId);
			if (info.msg.marketTerminal.deliveryFeeCurrency != 0)
			{
				this.deliveryFeeCurrency = global::ItemManager.FindItemDefinition(info.msg.marketTerminal.deliveryFeeCurrency);
			}
			if (info.msg.marketTerminal.deliveryFeeAmount != 0)
			{
				this.deliveryFeeAmount = info.msg.marketTerminal.deliveryFeeAmount;
			}
			if (this.pendingOrders == null)
			{
				this.pendingOrders = Facepunch.Pool.Get<List<ProtoBuf.MarketTerminal.PendingOrder>>();
			}
			if (this.pendingOrders.Count > 0)
			{
				foreach (ProtoBuf.MarketTerminal.PendingOrder pendingOrder in this.pendingOrders)
				{
					Facepunch.Pool.Free<ProtoBuf.MarketTerminal.PendingOrder>(ref pendingOrder);
				}
				this.pendingOrders.Clear();
			}
			foreach (ProtoBuf.MarketTerminal.PendingOrder pendingOrder2 in info.msg.marketTerminal.orders)
			{
				ProtoBuf.MarketTerminal.PendingOrder item = pendingOrder2.Copy();
				this.pendingOrders.Add(item);
			}
		}
	}

	// Token: 0x0600256E RID: 9582 RVA: 0x000E96E0 File Offset: 0x000E78E0
	public void Setup(global::Marketplace marketplace)
	{
		this._marketplace = new global::EntityRef<global::Marketplace>(marketplace.net.ID);
	}

	// Token: 0x0600256F RID: 9583 RVA: 0x000E96F8 File Offset: 0x000E78F8
	public override void ServerInit()
	{
		base.ServerInit();
		this._onCurrencyRemovedCached = new Action<global::BasePlayer, global::Item>(this.OnCurrencyRemoved);
		this._onItemPurchasedCached = new Action<global::BasePlayer, global::Item>(this.OnItemPurchased);
		this._checkForExpiredOrdersCached = new Action(this.CheckForExpiredOrders);
	}

	// Token: 0x06002570 RID: 9584 RVA: 0x000E9738 File Offset: 0x000E7938
	private void RegisterOrder(global::BasePlayer player, global::VendingMachine vendingMachine)
	{
		if (this.pendingOrders == null)
		{
			this.pendingOrders = Facepunch.Pool.Get<List<ProtoBuf.MarketTerminal.PendingOrder>>();
		}
		if (this.HasPendingOrderFor(vendingMachine.net.ID))
		{
			return;
		}
		global::Marketplace marketplace;
		if (!this._marketplace.TryGet(true, out marketplace))
		{
			Debug.LogError("Marketplace is not set", this);
			return;
		}
		NetworkableId droneId = marketplace.SendDrone(player, this, vendingMachine);
		if (!droneId.IsValid)
		{
			Debug.LogError("Failed to spawn delivery drone");
			return;
		}
		ProtoBuf.MarketTerminal.PendingOrder pendingOrder = Facepunch.Pool.Get<ProtoBuf.MarketTerminal.PendingOrder>();
		pendingOrder.vendingMachineId = vendingMachine.net.ID;
		pendingOrder.timeUntilExpiry = this.orderTimeout;
		pendingOrder.droneId = droneId;
		this.pendingOrders.Add(pendingOrder);
		this.CheckForExpiredOrders();
		this.UpdateHasItems(false);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06002571 RID: 9585 RVA: 0x000E97F8 File Offset: 0x000E79F8
	public void CompleteOrder(NetworkableId vendingMachineId)
	{
		if (this.pendingOrders == null)
		{
			return;
		}
		int num = this.pendingOrders.FindIndexWith((ProtoBuf.MarketTerminal.PendingOrder o) => o.vendingMachineId, vendingMachineId, null);
		if (num < 0)
		{
			Debug.LogError("Completed market order that doesn't exist?");
			return;
		}
		this.pendingOrders[num].Dispose();
		this.pendingOrders.RemoveAt(num);
		this.CheckForExpiredOrders();
		this.UpdateHasItems(false);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06002572 RID: 9586 RVA: 0x000E987C File Offset: 0x000E7A7C
	private void CheckForExpiredOrders()
	{
		if (this.pendingOrders != null && this.pendingOrders.Count > 0)
		{
			bool flag = false;
			float? num = null;
			for (int i = 0; i < this.pendingOrders.Count; i++)
			{
				ProtoBuf.MarketTerminal.PendingOrder pendingOrder = this.pendingOrders[i];
				if (pendingOrder.timeUntilExpiry <= 0f)
				{
					global::EntityRef<global::DeliveryDrone> entityRef = new global::EntityRef<global::DeliveryDrone>(pendingOrder.droneId);
					global::DeliveryDrone deliveryDrone;
					if (entityRef.TryGet(true, out deliveryDrone))
					{
						Debug.LogError("Delivery timed out waiting for drone (too slow speed?)", this);
						deliveryDrone.Kill(global::BaseNetworkable.DestroyMode.None);
					}
					else
					{
						Debug.LogError("Delivery timed out waiting for drone, and the drone seems to have been destroyed?", this);
					}
					this.pendingOrders.RemoveAt(i);
					i--;
					flag = true;
				}
				else if (num == null || pendingOrder.timeUntilExpiry < num.Value)
				{
					num = new float?(pendingOrder.timeUntilExpiry);
				}
			}
			if (flag)
			{
				this.UpdateHasItems(false);
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
			if (num != null)
			{
				base.Invoke(this._checkForExpiredOrdersCached, num.Value);
				return;
			}
		}
		else
		{
			base.CancelInvoke(this._checkForExpiredOrdersCached);
		}
	}

	// Token: 0x06002573 RID: 9587 RVA: 0x000E99A0 File Offset: 0x000E7BA0
	private void RestrictToPlayer(global::BasePlayer player)
	{
		if (this._customerSteamId == player.userID)
		{
			this._timeUntilCustomerExpiry = this.lockToCustomerDuration;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return;
		}
		if (this._customerSteamId != 0UL)
		{
			Debug.LogError("Overwriting player restriction! It should be cleared first.", this);
		}
		this._customerSteamId = player.userID;
		this._customerName = player.displayName;
		this._timeUntilCustomerExpiry = this.lockToCustomerDuration;
		base.SendNetworkUpdateImmediate();
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_CloseMarketUI"), this._customerSteamId);
		this.RemoveAnyLooters();
		if (base.IsOpen())
		{
			Debug.LogError("Market terminal's inventory is still open after removing looters!", this);
		}
	}

	// Token: 0x06002574 RID: 9588 RVA: 0x000E9A54 File Offset: 0x000E7C54
	private void ClearRestriction()
	{
		if (this._customerSteamId == 0UL)
		{
			return;
		}
		this._customerSteamId = 0UL;
		this._customerName = null;
		this._timeUntilCustomerExpiry = 0f;
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06002575 RID: 9589 RVA: 0x000E9A84 File Offset: 0x000E7C84
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void Server_TryOpenMarket(global::BaseEntity.RPCMessage msg)
	{
		if (!this.CanPlayerInteract(msg.player))
		{
			return;
		}
		if (!this._marketplace.IsValid(true))
		{
			Debug.LogError("Marketplace is not set", this);
			return;
		}
		using (EntityIdList entityIdList = Facepunch.Pool.Get<EntityIdList>())
		{
			entityIdList.entityIds = Facepunch.Pool.Get<List<NetworkableId>>();
			this.GetDeliveryEligibleVendingMachines(entityIdList.entityIds);
			base.ClientRPC(global::RpcTarget.Player("Client_OpenMarket", msg.player), entityIdList);
		}
	}

	// Token: 0x06002576 RID: 9590 RVA: 0x000E9B0C File Offset: 0x000E7D0C
	[global::BaseEntity.RPC_Server.CallsPerSecond(10UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void Server_Purchase(global::BaseEntity.RPCMessage msg)
	{
		if (!this.CanPlayerInteract(msg.player))
		{
			return;
		}
		if (!this._marketplace.IsValid(true))
		{
			Debug.LogError("Marketplace is not set", this);
			return;
		}
		NetworkableId networkableId = msg.read.EntityID();
		int num = msg.read.Int32();
		int num2 = msg.read.Int32();
		global::VendingMachine vendingMachine = global::BaseNetworkable.serverEntities.Find(networkableId) as global::VendingMachine;
		if (vendingMachine == null || !vendingMachine.IsValid() || num < 0 || num >= vendingMachine.sellOrders.sellOrders.Count || num2 <= 0 || base.inventory.IsFull(false))
		{
			return;
		}
		this.GetDeliveryEligibleVendingMachines(null);
		if (global::MarketTerminal._deliveryEligible == null || !global::MarketTerminal._deliveryEligible.Contains(networkableId))
		{
			return;
		}
		try
		{
			this._transactionActive = true;
			int num3 = this.deliveryFeeAmount;
			ProtoBuf.VendingMachine.SellOrder sellOrder = vendingMachine.sellOrders.sellOrders[num];
			if (this.CanPlayerAffordOrderAndDeliveryFee(msg.player, sellOrder, num2))
			{
				int num4 = msg.player.inventory.Take(null, this.deliveryFeeCurrency.itemid, num3);
				if (num4 != num3)
				{
					Debug.LogError(string.Format("Took an incorrect number of items for the delivery fee (took {0}, should have taken {1})", num4, num3));
				}
				base.ClientRPC(global::RpcTarget.Player("Client_ShowItemNotice", msg.player), this.deliveryFeeCurrency.itemid, -num3, false);
				int? slotsRequiredForTransaction = vendingMachine.GetSlotsRequiredForTransaction(num, num2);
				if (slotsRequiredForTransaction != null && !global::CheckItem.CanFitSimple(base.inventory, slotsRequiredForTransaction.Value))
				{
					msg.player.ShowToast(global::GameTip.Styles.Red_Normal, global::MarketTerminal._cantFitPhrase, true, Array.Empty<string>());
				}
				else if (!vendingMachine.DoTransaction(msg.player, num, num2, base.inventory, this._onCurrencyRemovedCached, this._onItemPurchasedCached, this))
				{
					global::Item item = global::ItemManager.CreateByItemID(this.deliveryFeeCurrency.itemid, num3, 0UL);
					if (!msg.player.inventory.GiveItem(item, null, global::GiveItemOptions.None))
					{
						item.Drop(msg.player.inventory.containerMain.dropPosition, msg.player.inventory.containerMain.dropVelocity, default(Quaternion));
					}
				}
				else
				{
					this.RestrictToPlayer(msg.player);
					this.RegisterOrder(msg.player, vendingMachine);
				}
			}
		}
		finally
		{
			this._transactionActive = false;
		}
	}

	// Token: 0x06002577 RID: 9591 RVA: 0x000E9D80 File Offset: 0x000E7F80
	private void UpdateHasItems(bool sendNetworkUpdate = true)
	{
		if (Rust.Application.isLoadingSave)
		{
			return;
		}
		bool flag = base.inventory.itemList.Count > 0;
		bool flag2 = this.pendingOrders != null && this.pendingOrders.Count != 0;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, flag && !flag2, false, sendNetworkUpdate);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, base.inventory.IsFull(false), false, sendNetworkUpdate);
		if (!flag && !flag2)
		{
			this.ClearRestriction();
		}
	}

	// Token: 0x06002578 RID: 9592 RVA: 0x000E9E00 File Offset: 0x000E8000
	private void OnCurrencyRemoved(global::BasePlayer player, global::Item currencyItem)
	{
		if (player != null && currencyItem != null)
		{
			base.ClientRPC(global::RpcTarget.Player("Client_ShowItemNotice", player), currencyItem.info.itemid, -currencyItem.amount, false);
		}
	}

	// Token: 0x06002579 RID: 9593 RVA: 0x000E9E34 File Offset: 0x000E8034
	private void OnItemPurchased(global::BasePlayer player, global::Item purchasedItem)
	{
		if (player != null && purchasedItem != null)
		{
			base.ClientRPC(global::RpcTarget.Player("Client_ShowItemNotice", player), purchasedItem.info.itemid, purchasedItem.amount, true);
		}
	}

	// Token: 0x0600257A RID: 9594 RVA: 0x000E9E68 File Offset: 0x000E8068
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.marketTerminal = Facepunch.Pool.Get<ProtoBuf.MarketTerminal>();
		info.msg.marketTerminal.customerSteamId = this._customerSteamId;
		info.msg.marketTerminal.customerName = this._customerName;
		info.msg.marketTerminal.timeUntilExpiry = this._timeUntilCustomerExpiry;
		info.msg.marketTerminal.marketplaceId = this._marketplace.uid;
		if (!info.forDisk)
		{
			info.msg.marketTerminal.deliveryFeeAmount = this.deliveryFeeAmount;
			ProtoBuf.MarketTerminal marketTerminal = info.msg.marketTerminal;
			global::ItemDefinition itemDefinition = this.deliveryFeeCurrency;
			marketTerminal.deliveryFeeCurrency = ((itemDefinition != null) ? itemDefinition.itemid : 0);
		}
		info.msg.marketTerminal.orders = Facepunch.Pool.Get<List<ProtoBuf.MarketTerminal.PendingOrder>>();
		if (this.pendingOrders != null)
		{
			foreach (ProtoBuf.MarketTerminal.PendingOrder pendingOrder in this.pendingOrders)
			{
				ProtoBuf.MarketTerminal.PendingOrder item = pendingOrder.Copy();
				info.msg.marketTerminal.orders.Add(item);
			}
		}
	}

	// Token: 0x0600257B RID: 9595 RVA: 0x000E9FA0 File Offset: 0x000E81A0
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		return this._transactionActive || item.parent == null || item.parent == base.inventory;
	}

	// Token: 0x0600257C RID: 9596 RVA: 0x000E9FC8 File Offset: 0x000E81C8
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		this.UpdateHasItems(true);
	}

	// Token: 0x0600257D RID: 9597 RVA: 0x000E9FD4 File Offset: 0x000E81D4
	public override bool CanOpenLootPanel(global::BasePlayer player, string panelName)
	{
		return this.CanPlayerInteract(player) && base.HasFlag(global::BaseEntity.Flags.Reserved1) && base.CanOpenLootPanel(player, panelName);
	}

	// Token: 0x0600257E RID: 9598 RVA: 0x000E9FF8 File Offset: 0x000E81F8
	private void RemoveAnyLooters()
	{
		global::ItemContainer inventory = base.inventory;
		foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
		{
			if (!(basePlayer == null) && !(basePlayer.inventory == null) && !(basePlayer.inventory.loot == null) && basePlayer.inventory.loot.containers.Contains(inventory))
			{
				basePlayer.inventory.loot.Clear();
			}
		}
	}

	// Token: 0x0600257F RID: 9599 RVA: 0x000EA09C File Offset: 0x000E829C
	public void GetDeliveryEligibleVendingMachines(List<NetworkableId> vendingMachineIds)
	{
		if (global::MarketTerminal._deliveryEligibleLastCalculated < 5f)
		{
			if (vendingMachineIds != null)
			{
				foreach (NetworkableId item in global::MarketTerminal._deliveryEligible)
				{
					vendingMachineIds.Add(item);
				}
			}
			return;
		}
		global::MarketTerminal._deliveryEligibleLastCalculated = 0f;
		global::MarketTerminal._deliveryEligible.Clear();
		foreach (global::MapMarker mapMarker in global::MapMarker.serverMapMarkers)
		{
			global::VendingMachineMapMarker vendingMachineMapMarker = mapMarker as global::VendingMachineMapMarker;
			if (vendingMachineMapMarker != null && !(vendingMachineMapMarker.server_vendingMachine == null))
			{
				global::VendingMachine server_vendingMachine = vendingMachineMapMarker.server_vendingMachine;
				if (!(server_vendingMachine == null) && (this.<GetDeliveryEligibleVendingMachines>g__IsEligible|43_0(server_vendingMachine, this.config.vendingMachineOffset, 1) || this.<GetDeliveryEligibleVendingMachines>g__IsEligible|43_0(server_vendingMachine, this.config.vendingMachineOffset + Vector3.forward * this.config.maxDistanceFromVendingMachine, 2)))
				{
					global::MarketTerminal._deliveryEligible.Add(server_vendingMachine.net.ID);
				}
			}
		}
		if (vendingMachineIds != null)
		{
			foreach (NetworkableId item2 in global::MarketTerminal._deliveryEligible)
			{
				vendingMachineIds.Add(item2);
			}
		}
	}

	// Token: 0x06002582 RID: 9602 RVA: 0x000EA270 File Offset: 0x000E8470
	[CompilerGenerated]
	private bool <GetDeliveryEligibleVendingMachines>g__IsEligible|43_0(global::VendingMachine vendingMachine, Vector3 offset, int n)
	{
		object obj = Interface.CallHook("CanAccessVendingMachine", this.config, vendingMachine);
		if (obj is bool)
		{
			return (bool)obj;
		}
		RaycastHit raycastHit;
		return !vendingMachine.IsInDeepSeaCached && (vendingMachine is global::NPCVendingMachine || (vendingMachine.IsBroadcasting() && this.config.IsVendingMachineAccessible(vendingMachine, offset, out raycastHit)));
	}

	// Token: 0x040013B7 RID: 5047
	public const global::BaseEntity.Flags Flag_HasItems = global::BaseEntity.Flags.Reserved1;

	// Token: 0x040013B8 RID: 5048
	public const global::BaseEntity.Flags Flag_InventoryFull = global::BaseEntity.Flags.Reserved2;

	// Token: 0x040013B9 RID: 5049
	[Header("Market Terminal")]
	public global::GameObjectRef menuPrefab;

	// Token: 0x040013BA RID: 5050
	public ulong lockToCustomerDuration = 300UL;

	// Token: 0x040013BB RID: 5051
	public ulong orderTimeout = 180UL;

	// Token: 0x040013BC RID: 5052
	public global::ItemDefinition deliveryFeeCurrency;

	// Token: 0x040013BD RID: 5053
	public int deliveryFeeAmount;

	// Token: 0x040013BE RID: 5054
	public global::DeliveryDroneConfig config;

	// Token: 0x040013BF RID: 5055
	public RustText userLabel;

	// Token: 0x040013C0 RID: 5056
	private ulong _customerSteamId;

	// Token: 0x040013C1 RID: 5057
	private string _customerName;

	// Token: 0x040013C2 RID: 5058
	private TimeUntil _timeUntilCustomerExpiry;

	// Token: 0x040013C3 RID: 5059
	private global::EntityRef<global::Marketplace> _marketplace;

	// Token: 0x040013C4 RID: 5060
	public List<ProtoBuf.MarketTerminal.PendingOrder> pendingOrders;

	// Token: 0x040013C5 RID: 5061
	private static readonly Translate.Phrase _cantFitPhrase = new Translate.Phrase("marketterminal.cantfit", "This drone marketplace is full. Can't process sale.");

	// Token: 0x040013C6 RID: 5062
	public Action<global::BasePlayer, global::Item> _onCurrencyRemovedCached;

	// Token: 0x040013C7 RID: 5063
	public Action<global::BasePlayer, global::Item> _onItemPurchasedCached;

	// Token: 0x040013C8 RID: 5064
	private Action _checkForExpiredOrdersCached;

	// Token: 0x040013C9 RID: 5065
	private bool _transactionActive;

	// Token: 0x040013CA RID: 5066
	private static readonly List<NetworkableId> _deliveryEligible = new List<NetworkableId>(128);

	// Token: 0x040013CB RID: 5067
	private static RealTimeSince _deliveryEligibleLastCalculated;
}
