using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using Facepunch.Math;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000301 RID: 769
public class VendingMachine : global::ContainerIOEntity, global::IUGCBrowserEntity, global::IFoodSpoilModifier, global::IIndustrialStorageCallbackReceiver, global::PlayerInventory.ICanMoveFrom
{
	// Token: 0x06003175 RID: 12661 RVA: 0x0013C174 File Offset: 0x0013A374
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("VendingMachine.OnRpcMessage", 0))
		{
			if (rpc == 3011053703U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - BuyItem ");
				}
				using (TimeWarning.New("BuyItem", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3011053703U, "BuyItem", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3011053703U, "BuyItem", this, player, 3f))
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
							this.BuyItem(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in BuyItem", true);
					}
				}
				return true;
			}
			if (rpc == 1626480840U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_AddSellOrder ");
				}
				using (TimeWarning.New("RPC_AddSellOrder", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1626480840U, "RPC_AddSellOrder", this, player, 3f))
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
							this.RPC_AddSellOrder(msg2);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_AddSellOrder", true);
					}
				}
				return true;
			}
			if (rpc == 169239598U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Broadcast ");
				}
				using (TimeWarning.New("RPC_Broadcast", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(169239598U, "RPC_Broadcast", this, player, 3f))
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
							this.RPC_Broadcast(msg3);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_Broadcast", true);
					}
				}
				return true;
			}
			if (rpc == 3680901137U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_DeleteSellOrder ");
				}
				using (TimeWarning.New("RPC_DeleteSellOrder", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3680901137U, "RPC_DeleteSellOrder", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_DeleteSellOrder(msg4);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RPC_DeleteSellOrder", true);
					}
				}
				return true;
			}
			if (rpc == 2555993359U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenAdmin ");
				}
				using (TimeWarning.New("RPC_OpenAdmin", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2555993359U, "RPC_OpenAdmin", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_OpenAdmin(msg5);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in RPC_OpenAdmin", true);
					}
				}
				return true;
			}
			if (rpc == 36164441U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenShop ");
				}
				using (TimeWarning.New("RPC_OpenShop", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(36164441U, "RPC_OpenShop", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg6 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_OpenShop(msg6);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in RPC_OpenShop", true);
					}
				}
				return true;
			}
			if (rpc == 2947824655U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenShopNoLOS ");
				}
				using (TimeWarning.New("RPC_OpenShopNoLOS", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2947824655U, "RPC_OpenShopNoLOS", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg7 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_OpenShopNoLOS(msg7);
						}
					}
					catch (Exception exception7)
					{
						Debug.LogException(exception7);
						player.Kick("RPC Error in RPC_OpenShopNoLOS", true);
					}
				}
				return true;
			}
			if (rpc == 3346513099U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RotateVM ");
				}
				using (TimeWarning.New("RPC_RotateVM", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3346513099U, "RPC_RotateVM", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg8 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_RotateVM(msg8);
						}
					}
					catch (Exception exception8)
					{
						Debug.LogException(exception8);
						player.Kick("RPC Error in RPC_RotateVM", true);
					}
				}
				return true;
			}
			if (rpc == 1012779214U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_UpdateShopName ");
				}
				using (TimeWarning.New("RPC_UpdateShopName", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1012779214U, "RPC_UpdateShopName", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg9 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_UpdateShopName(msg9);
						}
					}
					catch (Exception exception9)
					{
						Debug.LogException(exception9);
						player.Kick("RPC Error in RPC_UpdateShopName", true);
					}
				}
				return true;
			}
			if (rpc == 1147600716U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_RequestLongTermData ");
				}
				using (TimeWarning.New("SV_RequestLongTermData", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1147600716U, "SV_RequestLongTermData", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1147600716U, "SV_RequestLongTermData", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg10 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SV_RequestLongTermData(msg10);
						}
					}
					catch (Exception exception10)
					{
						Debug.LogException(exception10);
						player.Kick("RPC Error in SV_RequestLongTermData", true);
					}
				}
				return true;
			}
			if (rpc == 3957849636U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_RequestPurchaseData ");
				}
				using (TimeWarning.New("SV_RequestPurchaseData", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3957849636U, "SV_RequestPurchaseData", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3957849636U, "SV_RequestPurchaseData", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg11 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SV_RequestPurchaseData(msg11);
						}
					}
					catch (Exception exception11)
					{
						Debug.LogException(exception11);
						player.Kick("RPC Error in SV_RequestPurchaseData", true);
					}
				}
				return true;
			}
			if (rpc == 3559014831U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - TransactionStart ");
				}
				using (TimeWarning.New("TransactionStart", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3559014831U, "TransactionStart", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.TransactionStart(rpc3);
						}
					}
					catch (Exception exception12)
					{
						Debug.LogException(exception12);
						player.Kick("RPC Error in TransactionStart", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06003176 RID: 12662 RVA: 0x0013D2F4 File Offset: 0x0013B4F4
	public override int ConsumptionAmount()
	{
		return this.PowerConsumption;
	}

	// Token: 0x06003177 RID: 12663 RVA: 0x0013D2FC File Offset: 0x0013B4FC
	public float GetSpoilMultiplier(global::Item arg)
	{
		if (this.IsPowered())
		{
			return this.PoweredFoodSpoilageRateMultiplier;
		}
		return 1f;
	}

	// Token: 0x06003178 RID: 12664 RVA: 0x0013D314 File Offset: 0x0013B514
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && info.msg.vendingMachineStats != null)
		{
			this.purchaseHistory = this.GetListFromProto(info.msg.vendingMachineStats.purchaseHistory);
			for (int i = 0; i < info.msg.vendingMachineStats.customers.Count; i++)
			{
				this.uniqueCustomers.Add(info.msg.vendingMachineStats.customers[i], info.msg.vendingMachineStats.customersVisits[i]);
			}
		}
		if (info.msg.vendingMachine != null)
		{
			if (!this.IsLocalized)
			{
				this.shopName = info.msg.vendingMachine.shopName;
			}
			if (info.msg.vendingMachine.sellOrderContainer != null)
			{
				this.sellOrders = info.msg.vendingMachine.sellOrderContainer;
				this.sellOrders.ShouldPool = false;
			}
			if (info.fromDisk && base.isServer)
			{
				this.nameLastEditedBy = info.msg.vendingMachine.nameLastEditedBy;
				this.RefreshSellOrderStockLevel(null);
			}
		}
	}

	// Token: 0x06003179 RID: 12665 RVA: 0x0013D440 File Offset: 0x0013B640
	public static int GetTotalReceivedMerchandiseForOrder(ProtoBuf.VendingMachine.SellOrder order)
	{
		return global::VendingMachine.GetTotalReceivedMerchandiseForOrder(order.itemToSellAmount, order.receivedQuantityMultiplier);
	}

	// Token: 0x0600317A RID: 12666 RVA: 0x0013D454 File Offset: 0x0013B654
	public static int GetTotalReceivedMerchandiseForOrder(int merchAmountPerOrder, float multiplier)
	{
		float num = (multiplier != 0f) ? multiplier : 1f;
		return Mathf.Max(Mathf.RoundToInt((float)merchAmountPerOrder * num), 1);
	}

	// Token: 0x0600317B RID: 12667 RVA: 0x0013D484 File Offset: 0x0013B684
	public static int GetTotalPriceForOrder(ProtoBuf.VendingMachine.SellOrder order)
	{
		return global::VendingMachine.GetTotalPriceForOrder(order.currencyAmountPerItem, order.priceMultiplier);
	}

	// Token: 0x0600317C RID: 12668 RVA: 0x0013D498 File Offset: 0x0013B698
	public static int GetTotalPriceForOrder(int currencyAmountPerItem, float multiplier)
	{
		float num = (multiplier != 0f) ? multiplier : 1f;
		return Mathf.Max(Mathf.RoundToInt((float)currencyAmountPerItem * num), 1);
	}

	// Token: 0x0600317D RID: 12669 RVA: 0x0013D4C8 File Offset: 0x0013B6C8
	private void OnPhysicsNeighbourChanged()
	{
		if (this.predictionConfig != null)
		{
			this.UpdateDronePrediction(true);
		}
	}

	// Token: 0x0600317E RID: 12670 RVA: 0x0013D4E0 File Offset: 0x0013B6E0
	protected void UpdateDronePrediction(bool checkForUpdate = true)
	{
		if (this.predictionConfig == null)
		{
			this.droneAccessible = false;
			return;
		}
		using (TimeWarning.New("VendingMachine.UpdateDronePrediction", 0))
		{
			RaycastHit raycastHit;
			bool flag = this.predictionConfig.IsVendingMachineAccessible(this, this.predictionConfig.vendingMachineOffset, out raycastHit);
			flag |= this.predictionConfig.IsVendingMachineAccessible(this, this.predictionConfig.vendingMachineOffset + Vector3.forward * this.predictionConfig.maxDistanceFromVendingMachine, out raycastHit);
			bool flag2 = this.droneAccessible;
			bool flag3 = flag;
			this.droneAccessible = flag;
			if (checkForUpdate && flag2 != flag3)
			{
				base.CancelInvoke(this.fullUpdateCached);
				base.Invoke(this.fullUpdateCached, 0.2f);
			}
		}
	}

	// Token: 0x0600317F RID: 12671 RVA: 0x0013D5B0 File Offset: 0x0013B7B0
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
	}

	// Token: 0x17000385 RID: 901
	// (get) Token: 0x06003180 RID: 12672 RVA: 0x0013D5BC File Offset: 0x0013B7BC
	public global::ItemDefinition blueprintBaseDef
	{
		get
		{
			return global::ItemManager.blueprintBaseDef;
		}
	}

	// Token: 0x06003181 RID: 12673 RVA: 0x0013D5C4 File Offset: 0x0013B7C4
	public bool IsDroneAccessible()
	{
		return this.droneAccessible;
	}

	// Token: 0x06003182 RID: 12674 RVA: 0x0013D5CC File Offset: 0x0013B7CC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.vendingMachine = new ProtoBuf.VendingMachine();
		info.msg.vendingMachine.ShouldPool = false;
		info.msg.vendingMachine.shopName = this.shopName;
		if (info.forDisk)
		{
			info.msg.vendingMachine.nameLastEditedBy = this.nameLastEditedBy;
			if (this.ShouldRecordStats)
			{
				info.msg.vendingMachineStats = Facepunch.Pool.Get<VendingMachineStats>();
				info.msg.vendingMachineStats.purchaseHistory = this.GetEntriesProto(this.purchaseHistory);
				info.msg.vendingMachineStats.customers = this.uniqueCustomers.Keys.ToList<ulong>();
				info.msg.vendingMachineStats.customersVisits = this.uniqueCustomers.Values.ToList<int>();
			}
		}
		if (this is global::NPCVendingMachine)
		{
			info.msg.vendingMachine.translationToken = this.GetTranslationToken();
			info.msg.vendingMachine.inDeepSea = this.IsInDeepSeaCached;
		}
		if (this.sellOrders != null)
		{
			info.msg.vendingMachine.sellOrderContainer = new ProtoBuf.VendingMachine.SellOrderContainer();
			info.msg.vendingMachine.sellOrderContainer.ShouldPool = false;
			info.msg.vendingMachine.sellOrderContainer.sellOrders = new List<ProtoBuf.VendingMachine.SellOrder>();
			foreach (ProtoBuf.VendingMachine.SellOrder sellOrder in this.sellOrders.sellOrders)
			{
				if (this.CanSellOrBuyItem(sellOrder.itemToSellID, sellOrder.currencyID))
				{
					ProtoBuf.VendingMachine.SellOrder sellOrder2 = new ProtoBuf.VendingMachine.SellOrder();
					sellOrder2.ShouldPool = false;
					sellOrder.CopyTo(sellOrder2);
					info.msg.vendingMachine.sellOrderContainer.sellOrders.Add(sellOrder2);
				}
			}
		}
	}

	// Token: 0x06003183 RID: 12675 RVA: 0x0013D7B8 File Offset: 0x0013B9B8
	public override void ServerInit()
	{
		base.ServerInit();
		if (base.isServer)
		{
			this.fullUpdateCached = new Action(this.FullUpdate);
			this.UpdateDronePrediction(false);
			this.InstallDefaultSellOrders();
			base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
			base.inventory.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
			this.RefreshSellOrderStockLevel(null);
			global::ItemContainer inventory = base.inventory;
			inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.CanAcceptItem));
			this.UpdateMapMarker(false);
		}
	}

	// Token: 0x06003184 RID: 12676 RVA: 0x0013D850 File Offset: 0x0013BA50
	public override void DestroyShared()
	{
		if (this.myMarker)
		{
			this.myMarker.Kill(global::BaseNetworkable.DestroyMode.None);
			this.myMarker = null;
		}
		base.DestroyShared();
	}

	// Token: 0x06003185 RID: 12677 RVA: 0x0013D878 File Offset: 0x0013BA78
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
	}

	// Token: 0x06003186 RID: 12678 RVA: 0x0013D884 File Offset: 0x0013BA84
	public override bool ShouldUseCastNoClipChecks()
	{
		return true;
	}

	// Token: 0x06003187 RID: 12679 RVA: 0x0013D888 File Offset: 0x0013BA88
	public void FullUpdate()
	{
		this.RefreshSellOrderStockLevel(null);
		this.UpdateMapMarker(false);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003188 RID: 12680 RVA: 0x0013D8A0 File Offset: 0x0013BAA0
	protected override void OnInventoryDirty()
	{
		base.OnInventoryDirty();
		base.CancelInvoke(this.fullUpdateCached);
		base.Invoke(this.fullUpdateCached, 0.2f);
	}

	// Token: 0x06003189 RID: 12681 RVA: 0x0013D8C8 File Offset: 0x0013BAC8
	public void RefreshSellOrderStockLevel(global::ItemDefinition itemDef = null)
	{
		int num = 0;
		foreach (ProtoBuf.VendingMachine.SellOrder sellOrder in this.sellOrders.sellOrders)
		{
			if (itemDef == null || itemDef.itemid == sellOrder.itemToSellID)
			{
				List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
				this.GetItemsToSell(sellOrder, list);
				int num2 = sellOrder.itemToSellAmount;
				if (global::ItemManager.FindItemDefinition(sellOrder.itemToSellID) == global::NPCVendingMachine.ScrapItem && sellOrder.receivedQuantityMultiplier != 1f)
				{
					num2 = global::VendingMachine.GetTotalPriceForOrder(num2, sellOrder.receivedQuantityMultiplier);
				}
				ProtoBuf.VendingMachine.SellOrder sellOrder2 = sellOrder;
				int inStock;
				if (list.Count < 0)
				{
					inStock = 0;
				}
				else
				{
					IEnumerable<global::Item> source = list;
					Func<global::Item, int> selector = (global::Item x) => x.amount;
					Interface.CallHook("OnRefreshVendingStock", this, itemDef);
					inStock = source.Sum(selector) / num2;
				}
				sellOrder2.inStock = inStock;
				float itemCondition = 0f;
				float itemConditionMax = 0f;
				int instanceData = 0;
				List<int> list2 = Facepunch.Pool.Get<List<int>>();
				int totalAttachmentSlots = 0;
				int ammoType = 0;
				int ammoCount = 0;
				if (list.Count > 0)
				{
					if (list[0].hasCondition)
					{
						itemCondition = list[0].condition;
						itemConditionMax = list[0].maxCondition;
					}
					if (list[0].info != null && (list[0].info.amountType == global::ItemDefinition.AmountType.Genetics || list[0].info.amountType == global::ItemDefinition.AmountType.NucleusGrades) && list[0].instanceData != null)
					{
						instanceData = list[0].instanceData.dataInt;
						sellOrder.inStock = list[0].amount;
					}
					if (list[0].contents != null && list[0].contents.capacity > 0 && list[0].contents.HasFlag(global::ItemContainer.Flag.ShowSlotsOnIcon))
					{
						foreach (global::Item item in list[0].contents.itemList)
						{
							list2.Add(item.info.itemid);
						}
						totalAttachmentSlots = list[0].contents.capacity;
					}
					global::BaseProjectile baseProjectile = list[0].GetHeldEntity() as global::BaseProjectile;
					if (baseProjectile != null && baseProjectile.primaryMagazine != null)
					{
						ammoCount = baseProjectile.primaryMagazine.contents;
						if (baseProjectile.primaryMagazine.ammoType != null)
						{
							ammoType = baseProjectile.primaryMagazine.ammoType.itemid;
						}
					}
				}
				sellOrder.ammoType = ammoType;
				sellOrder.ammoCount = ammoCount;
				sellOrder.itemCondition = itemCondition;
				sellOrder.itemConditionMax = itemConditionMax;
				sellOrder.instanceData = instanceData;
				if (sellOrder.attachmentsList != null)
				{
					Facepunch.Pool.FreeUnmanaged<int>(ref sellOrder.attachmentsList);
				}
				sellOrder.attachmentsList = list2;
				sellOrder.totalAttachmentSlots = totalAttachmentSlots;
				sellOrder.priceMultiplier = this.GetDiscountForSlot(num, sellOrder);
				sellOrder.receivedQuantityMultiplier = this.GetReceivedQuantityMultiplier(num, sellOrder);
				num++;
				Facepunch.Pool.Free<global::Item>(ref list, false);
			}
		}
	}

	// Token: 0x0600318A RID: 12682 RVA: 0x0013DC1C File Offset: 0x0013BE1C
	protected virtual float GetDiscountForSlot(int sellOrderSlot, ProtoBuf.VendingMachine.SellOrder forOrder)
	{
		return 1f;
	}

	// Token: 0x0600318B RID: 12683 RVA: 0x0013DC24 File Offset: 0x0013BE24
	protected virtual float GetReceivedQuantityMultiplier(int sellOrderSlot, ProtoBuf.VendingMachine.SellOrder forOrder)
	{
		return 1f;
	}

	// Token: 0x0600318C RID: 12684 RVA: 0x0013DC2C File Offset: 0x0013BE2C
	public bool OutOfStock()
	{
		using (List<ProtoBuf.VendingMachine.SellOrder>.Enumerator enumerator = this.sellOrders.sellOrders.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.inStock > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600318D RID: 12685 RVA: 0x0013DC8C File Offset: 0x0013BE8C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		this.RefreshSellOrderStockLevel(null);
		this.UpdateMapMarker(false);
	}

	// Token: 0x0600318E RID: 12686 RVA: 0x0013DCB0 File Offset: 0x0013BEB0
	public void UpdateEmptyFlag()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, base.inventory.itemList.Count == 0, false, true);
	}

	// Token: 0x0600318F RID: 12687 RVA: 0x0013DCD4 File Offset: 0x0013BED4
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		base.PlayerStoppedLooting(player);
		this.UpdateEmptyFlag();
		if (this.vend_Player != null && this.vend_Player == player)
		{
			this.ClearPendingOrder();
		}
	}

	// Token: 0x06003190 RID: 12688 RVA: 0x0013DD08 File Offset: 0x0013BF08
	public virtual void InstallDefaultSellOrders()
	{
		this.sellOrders = new ProtoBuf.VendingMachine.SellOrderContainer();
		this.sellOrders.ShouldPool = false;
		this.sellOrders.sellOrders = new List<ProtoBuf.VendingMachine.SellOrder>();
	}

	// Token: 0x06003191 RID: 12689 RVA: 0x0013DD34 File Offset: 0x0013BF34
	public virtual bool HasVendingSounds()
	{
		return true;
	}

	// Token: 0x06003192 RID: 12690 RVA: 0x0013DD38 File Offset: 0x0013BF38
	public virtual float GetBuyDuration()
	{
		return 2.5f;
	}

	// Token: 0x06003193 RID: 12691 RVA: 0x0013DD40 File Offset: 0x0013BF40
	public void SetPendingOrder(global::BasePlayer buyer, int sellOrderId, int numberOfTransactions)
	{
		this.ClearPendingOrder();
		this.vend_Player = buyer;
		this.vend_sellOrderID = sellOrderId;
		this.vend_numberOfTransactions = numberOfTransactions;
		base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
		if (this.HasVendingSounds())
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_StartVendingSounds"), sellOrderId);
		}
	}

	// Token: 0x06003194 RID: 12692 RVA: 0x0013DD90 File Offset: 0x0013BF90
	public void ClearPendingOrder()
	{
		base.CancelInvoke(new Action(this.CompletePendingOrder));
		this.vend_Player = null;
		this.vend_sellOrderID = -1;
		this.vend_numberOfTransactions = -1;
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_CancelVendingSounds"));
	}

	// Token: 0x06003195 RID: 12693 RVA: 0x0013DDE4 File Offset: 0x0013BFE4
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void BuyItem(global::BaseEntity.RPCMessage rpc)
	{
		if (!base.OccupiedCheck(rpc.player))
		{
			return;
		}
		int num = rpc.read.Int32();
		int num2 = rpc.read.Int32();
		if (this.IsVending())
		{
			rpc.player.ShowToast(global::GameTip.Styles.Red_Normal, global::VendingMachine.WaitForVendingMessage, false, Array.Empty<string>());
			return;
		}
		if (Interface.CallHook("OnBuyVendingItem", this, rpc.player, num, num2) != null)
		{
			return;
		}
		int num3 = 0;
		for (int i = 0; i < this.sellOrders.sellOrders.Count; i++)
		{
			global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(this.sellOrders.sellOrders[i].itemToSellID);
			global::ItemDefinition itemDefinition2 = global::ItemManager.FindItemDefinition(this.sellOrders.sellOrders[i].currencyID);
			if (itemDefinition.IsAllowed(this.CurrentEraRestriction) && itemDefinition2.IsAllowed(this.CurrentEraRestriction))
			{
				if (num3 == num)
				{
					num = i;
					break;
				}
				num3++;
			}
		}
		this.SetPendingOrder(rpc.player, num, num2);
		base.Invoke(new Action(this.CompletePendingOrder), this.GetBuyDuration());
	}

	// Token: 0x06003196 RID: 12694 RVA: 0x0013DF00 File Offset: 0x0013C100
	public virtual void CompletePendingOrder()
	{
		this.DoTransaction(this.vend_Player, this.vend_sellOrderID, this.vend_numberOfTransactions, null, null, null, null);
		this.ClearPendingOrder();
		global::Decay.RadialDecayTouch(base.transform.position, 40f, 2097408);
	}

	// Token: 0x06003197 RID: 12695 RVA: 0x0013DF40 File Offset: 0x0013C140
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void TransactionStart(global::BaseEntity.RPCMessage rpc)
	{
	}

	// Token: 0x06003198 RID: 12696 RVA: 0x0013DF44 File Offset: 0x0013C144
	private void GetItemsToSell(ProtoBuf.VendingMachine.SellOrder sellOrder, List<global::Item> items)
	{
		if (sellOrder.itemToSellIsBP)
		{
			using (List<global::Item>.Enumerator enumerator = base.inventory.itemList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::Item item = enumerator.Current;
					if (item.info.itemid == this.blueprintBaseDef.itemid && item.blueprintTarget == sellOrder.itemToSellID)
					{
						items.Add(item);
					}
				}
				return;
			}
		}
		foreach (global::Item item2 in base.inventory.itemList)
		{
			if (item2.info.itemid == sellOrder.itemToSellID)
			{
				items.Add(item2);
			}
		}
	}

	// Token: 0x06003199 RID: 12697 RVA: 0x0013E024 File Offset: 0x0013C224
	public int? GetSlotsRequiredForTransaction(int sellOrderId, int numberOfTransactions)
	{
		ProtoBuf.VendingMachine.SellOrder sellOrder = this.sellOrders.sellOrders[sellOrderId];
		List<global::Item> items = Facepunch.Pool.Get<List<global::Item>>();
		this.GetItemsToSell(sellOrder, items);
		int num = sellOrder.itemToSellAmount * numberOfTransactions;
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(sellOrder.itemToSellID);
		if (!itemDefinition)
		{
			return null;
		}
		if (itemDefinition.stackable <= 1)
		{
			return new int?(num);
		}
		return new int?(num / itemDefinition.stackable);
	}

	// Token: 0x0600319A RID: 12698 RVA: 0x0013E098 File Offset: 0x0013C298
	public bool DoTransaction(global::BasePlayer buyer, int sellOrderId, int numberOfTransactions = 1, global::ItemContainer targetContainer = null, Action<global::BasePlayer, global::Item> onCurrencyRemoved = null, Action<global::BasePlayer, global::Item> onItemPurchased = null, global::MarketTerminal droneMarketTerminal = null)
	{
		if (sellOrderId < 0 || sellOrderId >= this.sellOrders.sellOrders.Count)
		{
			return false;
		}
		if (targetContainer == null && Vector3.Distance(buyer.transform.position, base.transform.position) > 4f)
		{
			return false;
		}
		object obj = Interface.CallHook("OnVendingTransaction", this, buyer, sellOrderId, numberOfTransactions, targetContainer);
		if (obj is bool)
		{
			return (bool)obj;
		}
		ProtoBuf.VendingMachine.SellOrder sellOrder = this.sellOrders.sellOrders[sellOrderId];
		List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
		this.GetItemsToSell(sellOrder, list);
		if (list == null || list.Count == 0)
		{
			Facepunch.Pool.FreeUnmanaged<global::Item>(ref list);
			return false;
		}
		numberOfTransactions = Mathf.Clamp(numberOfTransactions, 1, list[0].hasCondition ? 1 : 1000000);
		int num = sellOrder.itemToSellAmount * numberOfTransactions;
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(sellOrder.itemToSellID);
		global::ItemDefinition itemDefinition2 = global::ItemManager.FindItemDefinition(sellOrder.currencyID);
		if (!itemDefinition.IsAllowed(this.CurrentEraRestriction) || !itemDefinition2.IsAllowed(this.CurrentEraRestriction))
		{
			return false;
		}
		if (itemDefinition == global::NPCVendingMachine.ScrapItem && sellOrder.receivedQuantityMultiplier != 1f)
		{
			num = global::VendingMachine.GetTotalReceivedMerchandiseForOrder(sellOrder.itemToSellAmount, sellOrder.receivedQuantityMultiplier) * numberOfTransactions;
		}
		int num2 = list.Sum((global::Item x) => x.amount);
		if (num > num2)
		{
			Facepunch.Pool.FreeUnmanaged<global::Item>(ref list);
			return false;
		}
		int num3 = 0;
		bool result;
		using (PooledList<global::Item> pooledList = Facepunch.Pool.Get<PooledList<global::Item>>())
		{
			using (PooledList<global::Item> pooledList2 = Facepunch.Pool.Get<PooledList<global::Item>>())
			{
				buyer.inventory.FindItemsByItemID(pooledList2, sellOrder.currencyIsBP ? this.blueprintBaseDef.itemid : sellOrder.currencyID);
				for (int i = 0; i < pooledList2.Count; i++)
				{
					global::Item item = pooledList2[i];
					if ((!sellOrder.currencyIsBP || item.blueprintTarget == sellOrder.currencyID) && (!item.hasCondition || (item.conditionNormalized >= 0.5f && item.maxConditionNormalized > 0.5f)) && item.GetItemVolume() <= this.maxCurrencyVolume)
					{
						pooledList.Add(item);
						num3 += item.amount;
					}
				}
			}
			if (pooledList.Count == 0)
			{
				Facepunch.Pool.FreeUnmanaged<global::Item>(ref list);
				result = false;
			}
			else
			{
				int num4 = global::VendingMachine.GetTotalPriceForOrder(sellOrder) * numberOfTransactions;
				if (num3 < num4)
				{
					Facepunch.Pool.FreeUnmanaged<global::Item>(ref list);
					result = false;
				}
				else
				{
					this.transactionActive = true;
					int num5 = 0;
					for (int j = 0; j < pooledList.Count; j++)
					{
						global::Item item2 = pooledList[j];
						int num6 = Mathf.Min(num4 - num5, item2.amount);
						global::Item item3;
						if (item2.amount <= num6)
						{
							item3 = item2;
						}
						else
						{
							item3 = item2.SplitItem(num6);
						}
						this.TakeCurrencyItem(item3);
						if (onCurrencyRemoved != null)
						{
							onCurrencyRemoved(buyer, item3);
						}
						num5 += num6;
						if (num5 >= num4)
						{
							break;
						}
					}
					int num7 = 0;
					foreach (global::Item item4 in list)
					{
						int num8 = num - num7;
						global::Item item5;
						if (item4.amount <= num8)
						{
							item5 = item4;
						}
						else
						{
							item5 = item4.SplitItem(num8);
						}
						if (item5 == null)
						{
							Debug.LogError("Vending machine error, contact developers!");
						}
						else
						{
							num7 += item5.amount;
							object obj2 = Interface.CallHook("CanPurchaseItem", buyer, item5, onItemPurchased, this, targetContainer);
							if (obj2 != null)
							{
								return obj2 is bool && (bool)obj2;
							}
							this.RecordSaleAnalytics(item5, sellOrderId, sellOrder.currencyAmountPerItem);
							if (targetContainer == null)
							{
								this.GiveSoldItem(item5, buyer);
							}
							else if (!item5.MoveToContainer(targetContainer, -1, true, false, null, true))
							{
								item5.Drop(targetContainer.dropPosition, targetContainer.dropVelocity, default(Quaternion));
							}
							if (this.ShouldRecordStats)
							{
								this.RegisterCustomer(buyer.userID);
							}
							if (onItemPurchased != null)
							{
								onItemPurchased(buyer, item5);
							}
						}
						if (num7 >= num)
						{
							break;
						}
					}
					Facepunch.Rust.Analytics.Azure.OnBuyFromVendingMachine(buyer, this, sellOrder.itemToSellID, num, sellOrder.itemToSellIsBP, sellOrder.currencyID, num5, sellOrder.currencyIsBP, numberOfTransactions, sellOrder.priceMultiplier, droneMarketTerminal);
					if (this.ShouldRecordStats)
					{
						this.AddPurchaseHistory(sellOrder.itemToSellID, num, sellOrder.currencyID, num5, sellOrder.itemToSellIsBP, sellOrder.currencyIsBP);
					}
					Facepunch.Pool.FreeUnmanaged<global::Item>(ref list);
					this.UpdateEmptyFlag();
					this.transactionActive = false;
					result = true;
				}
			}
		}
		return result;
	}

	// Token: 0x0600319B RID: 12699 RVA: 0x0013E570 File Offset: 0x0013C770
	protected virtual void RecordSaleAnalytics(global::Item itemSold, int orderId, int currencyUsed)
	{
	}

	// Token: 0x0600319C RID: 12700 RVA: 0x0013E574 File Offset: 0x0013C774
	public virtual void TakeCurrencyItem(global::Item takenCurrencyItem)
	{
		if (Interface.CallHook("OnTakeCurrencyItem", this, takenCurrencyItem) != null)
		{
			return;
		}
		if (!takenCurrencyItem.MoveToContainer(base.inventory, -1, true, false, null, true))
		{
			takenCurrencyItem.Drop(base.inventory.dropPosition, Vector3.zero, default(Quaternion));
		}
	}

	// Token: 0x0600319D RID: 12701 RVA: 0x0013E5C4 File Offset: 0x0013C7C4
	public virtual void GiveSoldItem(global::Item soldItem, global::BasePlayer buyer)
	{
		if (Interface.CallHook("OnGiveSoldItem", this, soldItem, buyer) != null)
		{
			return;
		}
		while (soldItem.amount > soldItem.MaxStackable())
		{
			global::Item item = soldItem.SplitItem(soldItem.MaxStackable());
			buyer.GiveItem(item, global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
		}
		buyer.GiveItem(soldItem, global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
	}

	// Token: 0x0600319E RID: 12702 RVA: 0x0013E614 File Offset: 0x0013C814
	public void SendSellOrders(global::BasePlayer player = null)
	{
		if (player)
		{
			base.ClientRPC(global::RpcTarget.Player("CLIENT_ReceiveSellOrders", player), this.sellOrders);
			return;
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_ReceiveSellOrders"), this.sellOrders);
	}

	// Token: 0x0600319F RID: 12703 RVA: 0x0013E64C File Offset: 0x0013C84C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_Broadcast(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		bool b = msg.read.Bit();
		if (this.CanPlayerAdmin(player))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved4, b, false, true);
			Interface.CallHook("OnToggleVendingBroadcast", this, player);
			this.UpdateMapMarker(false);
		}
	}

	// Token: 0x060031A0 RID: 12704 RVA: 0x0013E698 File Offset: 0x0013C898
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_UpdateShopName(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		string obj = msg.read.String(32, false);
		if (this.CanPlayerAdmin(player))
		{
			if (Interface.CallHook("OnVendingShopRename", this, obj, player) != null)
			{
				return;
			}
			this.shopName = obj;
			this.nameLastEditedBy = player.userID.Get();
			this.UpdateMapMarker(false);
		}
	}

	// Token: 0x060031A1 RID: 12705 RVA: 0x0013E6F4 File Offset: 0x0013C8F4
	public void UpdateMapMarkerPosition()
	{
		if (this.myMarker == null)
		{
			return;
		}
		this.myMarker.TryUpdatePosition();
	}

	// Token: 0x060031A2 RID: 12706 RVA: 0x0013E710 File Offset: 0x0013C910
	public void UpdateMapMarker(bool updatePosition = false)
	{
		if (!this.mapMarkerPrefab.isValid)
		{
			return;
		}
		if (!this.IsBroadcasting())
		{
			if (this.myMarker)
			{
				this.myMarker.Kill(global::BaseNetworkable.DestroyMode.None);
				this.myMarker = null;
			}
			return;
		}
		bool flag = false;
		if (this.myMarker == null)
		{
			this.myMarker = (global::GameManager.server.CreateEntity(this.mapMarkerPrefab.resourcePath, base.transform.position, Quaternion.identity, true) as global::VendingMachineMapMarker);
			flag = true;
		}
		this.myMarker.SetFlag(global::BaseEntity.Flags.Busy, this.OutOfStock(), false, true);
		this.myMarker.SetVendingMachine(this, this.shopName);
		if (flag)
		{
			this.myMarker.Spawn();
			return;
		}
		this.myMarker.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060031A3 RID: 12707 RVA: 0x0013E7E0 File Offset: 0x0013C9E0
	public void OpenShop(global::BasePlayer ply)
	{
		this.SendSellOrders(ply);
		this.PlayerOpenLoot(ply, this.customerPanel, true);
	}

	// Token: 0x060031A4 RID: 12708 RVA: 0x0013E7F8 File Offset: 0x0013C9F8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_OpenShopNoLOS(global::BaseEntity.RPCMessage msg)
	{
		if (!base.OccupiedCheck(msg.player))
		{
			return;
		}
		this.OpenShop(msg.player);
	}

	// Token: 0x060031A5 RID: 12709 RVA: 0x0013E818 File Offset: 0x0013CA18
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_OpenShop(global::BaseEntity.RPCMessage msg)
	{
		if (!base.OccupiedCheck(msg.player))
		{
			return;
		}
		if (Interface.CallHook("OnVendingShopOpen", this, msg.player) != null)
		{
			return;
		}
		this.OpenShop(msg.player);
		Interface.CallHook("OnVendingShopOpened", this, msg.player);
	}

	// Token: 0x060031A6 RID: 12710 RVA: 0x0013E868 File Offset: 0x0013CA68
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_OpenAdmin(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanPlayerAdmin(player))
		{
			return;
		}
		this.OpenShop(player);
		base.ClientRPC(global::RpcTarget.Player("CLIENT_OpenAdminMenu", player));
		Interface.CallHook("OnOpenVendingAdmin", this, player);
	}

	// Token: 0x060031A7 RID: 12711 RVA: 0x0013E8AC File Offset: 0x0013CAAC
	public void OnIndustrialItemTransferBegins()
	{
		this.industrialItemIncoming = true;
	}

	// Token: 0x060031A8 RID: 12712 RVA: 0x0013E8B8 File Offset: 0x0013CAB8
	public void OnIndustrialItemTransferEnd()
	{
		this.industrialItemIncoming = false;
	}

	// Token: 0x060031A9 RID: 12713 RVA: 0x0013E8C4 File Offset: 0x0013CAC4
	public bool CanAcceptItem(global::Item item, int targetSlot)
	{
		object obj = Interface.CallHook("CanVendingAcceptItem", this, item, targetSlot);
		if (obj is bool)
		{
			return (bool)obj;
		}
		global::ItemContainer rootContainer = item.GetRootContainer();
		global::BasePlayer basePlayer = (rootContainer != null) ? rootContainer.GetOwnerPlayer() : null;
		if (this.transactionActive || this.industrialItemIncoming)
		{
			return true;
		}
		if (item.parent == null)
		{
			return true;
		}
		if (base.inventory.itemList.Contains(item))
		{
			return true;
		}
		if (basePlayer == null)
		{
			return item.GetEntityOwner() is global::ContainerCorpse;
		}
		return this.CanPlayerAdmin(basePlayer);
	}

	// Token: 0x060031AA RID: 12714 RVA: 0x0013E958 File Offset: 0x0013CB58
	public global::PlayerInventory.CanMoveFromResponse CanMoveFrom(global::BasePlayer player, global::Item item)
	{
		return new global::PlayerInventory.CanMoveFromResponse(this.CanPlayerAdmin(player), global::VendingMachine.NotAdministratingError);
	}

	// Token: 0x060031AB RID: 12715 RVA: 0x0013E96C File Offset: 0x0013CB6C
	public override bool CanOpenLootPanel(global::BasePlayer player, string panelName)
	{
		object obj = Interface.CallHook("CanUseVending", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return panelName == this.customerPanel || (base.CanOpenLootPanel(player, panelName) && this.CanPlayerAdmin(player));
	}

	// Token: 0x060031AC RID: 12716 RVA: 0x0013E9BC File Offset: 0x0013CBBC
	public override Vector3 GetDropPosition()
	{
		return base.transform.TransformPoint(this.localDropPosition);
	}

	// Token: 0x060031AD RID: 12717 RVA: 0x0013E9D0 File Offset: 0x0013CBD0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_DeleteSellOrder(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanPlayerAdmin(player))
		{
			return;
		}
		int num = msg.read.Int32();
		Interface.CallHook("OnDeleteVendingOffer", this, num);
		if (num >= 0 && num < this.sellOrders.sellOrders.Count)
		{
			ProtoBuf.VendingMachine.SellOrder sellOrder = this.sellOrders.sellOrders[num];
			Facepunch.Rust.Analytics.Azure.OnVendingMachineOrderChanged(msg.player, this, sellOrder.itemToSellID, sellOrder.itemToSellAmount, sellOrder.itemToSellIsBP, sellOrder.currencyID, sellOrder.currencyAmountPerItem, sellOrder.currencyIsBP, false);
			this.sellOrders.sellOrders.RemoveAt(num);
		}
		this.RefreshSellOrderStockLevel(null);
		this.UpdateMapMarker(false);
		this.SendSellOrders(player);
	}

	// Token: 0x060031AE RID: 12718 RVA: 0x0013EA8C File Offset: 0x0013CC8C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_RotateVM(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnRotateVendingMachine", this, msg.player) != null)
		{
			return;
		}
		if (!this.CanRotate())
		{
			return;
		}
		this.UpdateEmptyFlag();
		if (msg.player.CanBuild() && this.IsInventoryEmpty())
		{
			base.transform.rotation = Quaternion.LookRotation(-base.transform.forward, base.transform.up);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x060031AF RID: 12719 RVA: 0x0013EB04 File Offset: 0x0013CD04
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_AddSellOrder(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanPlayerAdmin(player))
		{
			return;
		}
		if (this.sellOrders.sellOrders.Count >= 7)
		{
			player.ShowToast(global::GameTip.Styles.Error, global::VendingMachine.TooManySellOrders, true, Array.Empty<string>());
			return;
		}
		int num = msg.read.Int32();
		int num2 = msg.read.Int32();
		int num3 = msg.read.Int32();
		int num4 = msg.read.Int32();
		byte b = msg.read.UInt8();
		this.AddSellOrder(num, num2, num3, num4, b);
		Facepunch.Rust.Analytics.Azure.OnVendingMachineOrderChanged(msg.player, this, num, num2, b == 2 || b == 3, num3, num4, b == 1 || b == 3, true);
	}

	// Token: 0x060031B0 RID: 12720 RVA: 0x0013EBC0 File Offset: 0x0013CDC0
	public void AddSellOrder(int itemToSellID, int itemToSellAmount, int currencyToUseID, int currencyAmount, byte bpState)
	{
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(itemToSellID);
		global::ItemDefinition x = global::ItemManager.FindItemDefinition(currencyToUseID);
		if (itemDefinition == null || x == null)
		{
			return;
		}
		currencyAmount = Mathf.Clamp(currencyAmount, 1, 10000);
		itemToSellAmount = Mathf.Clamp(itemToSellAmount, 1, itemDefinition.stackable);
		ProtoBuf.VendingMachine.SellOrder sellOrder = new ProtoBuf.VendingMachine.SellOrder();
		sellOrder.ShouldPool = false;
		sellOrder.itemToSellID = itemToSellID;
		sellOrder.itemToSellAmount = itemToSellAmount;
		sellOrder.currencyID = currencyToUseID;
		sellOrder.currencyAmountPerItem = currencyAmount;
		sellOrder.currencyIsBP = (bpState == 3 || bpState == 2);
		sellOrder.itemToSellIsBP = (bpState == 3 || bpState == 1);
		Interface.CallHook("OnAddVendingOffer", this, sellOrder);
		this.sellOrders.sellOrders.Add(sellOrder);
		this.RefreshSellOrderStockLevel(itemDefinition);
		this.UpdateMapMarker(false);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060031B1 RID: 12721 RVA: 0x0013EC90 File Offset: 0x0013CE90
	public void RefreshAndSendNetworkUpdate()
	{
		this.RefreshSellOrderStockLevel(null);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060031B2 RID: 12722 RVA: 0x0013ECA0 File Offset: 0x0013CEA0
	public void UpdateOrCreateSalesSheet()
	{
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition("note");
		using (PooledList<global::Item> pooledList = Facepunch.Pool.Get<PooledList<global::Item>>())
		{
			base.inventory.FindItemsByItemID(pooledList, itemDefinition.itemid);
			global::Item item = null;
			foreach (global::Item item2 in pooledList)
			{
				if (item2.text.Length == 0)
				{
					item = item2;
					break;
				}
			}
			if (item == null)
			{
				global::ItemDefinition itemDefinition2 = global::ItemManager.FindItemDefinition("paper");
				global::Item item3 = base.inventory.FindItemByItemID(itemDefinition2.itemid);
				if (item3 != null)
				{
					item = global::ItemManager.CreateByItemID(itemDefinition.itemid, 1, 0UL);
					if (!item.MoveToContainer(base.inventory, -1, true, false, null, true))
					{
						item.Drop(this.GetDropPosition(), this.GetDropVelocity(), default(Quaternion));
					}
					item3.UseItem(1);
				}
			}
			if (item != null)
			{
				foreach (ProtoBuf.VendingMachine.SellOrder sellOrder in this.sellOrders.sellOrders)
				{
					global::ItemDefinition itemDefinition3 = global::ItemManager.FindItemDefinition(sellOrder.itemToSellID);
					global::Item item4 = item;
					item4.text = item4.text + itemDefinition3.displayName.translated + "\n";
				}
				item.MarkDirty();
			}
		}
	}

	// Token: 0x17000386 RID: 902
	// (get) Token: 0x060031B3 RID: 12723 RVA: 0x0013EE44 File Offset: 0x0013D044
	public uint[] GetContentCRCs
	{
		get
		{
			return null;
		}
	}

	// Token: 0x060031B4 RID: 12724 RVA: 0x0013EE48 File Offset: 0x0013D048
	public void ClearContent()
	{
		if (this is global::NPCVendingMachine)
		{
			return;
		}
		this.shopName = "A Shop";
		this.nameLastEditedBy = 0UL;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.UpdateMapMarker(false);
	}

	// Token: 0x17000387 RID: 903
	// (get) Token: 0x060031B5 RID: 12725 RVA: 0x0013EE74 File Offset: 0x0013D074
	public global::UGCType ContentType
	{
		get
		{
			return global::UGCType.VendingMachine;
		}
	}

	// Token: 0x17000388 RID: 904
	// (get) Token: 0x060031B6 RID: 12726 RVA: 0x0013EE78 File Offset: 0x0013D078
	public List<ulong> EditingHistory
	{
		get
		{
			return new List<ulong>
			{
				this.nameLastEditedBy
			};
		}
	}

	// Token: 0x17000389 RID: 905
	// (get) Token: 0x060031B7 RID: 12727 RVA: 0x0013EE8C File Offset: 0x0013D08C
	public global::BaseNetworkable UgcEntity
	{
		get
		{
			if (!(this is global::NPCVendingMachine))
			{
				return this;
			}
			return null;
		}
	}

	// Token: 0x1700038A RID: 906
	// (get) Token: 0x060031B8 RID: 12728 RVA: 0x0013EE9C File Offset: 0x0013D09C
	public string ContentString
	{
		get
		{
			return this.shopName;
		}
	}

	// Token: 0x060031B9 RID: 12729 RVA: 0x0013EEA4 File Offset: 0x0013D0A4
	protected virtual bool CanShop(global::BasePlayer bp)
	{
		return true;
	}

	// Token: 0x1700038B RID: 907
	// (get) Token: 0x060031BA RID: 12730 RVA: 0x0013EEA8 File Offset: 0x0013D0A8
	public virtual EraRestriction CurrentEraRestriction
	{
		get
		{
			return EraRestriction.Vending | EraRestriction.Loot | EraRestriction.Craft;
		}
	}

	// Token: 0x060031BB RID: 12731 RVA: 0x0013EEAC File Offset: 0x0013D0AC
	protected virtual bool CanRotate()
	{
		return !base.HasAttachedStorageMonitor() && !base.HasAttachedStorageAdaptor();
	}

	// Token: 0x060031BC RID: 12732 RVA: 0x0013EEC4 File Offset: 0x0013D0C4
	public bool IsBroadcasting()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved4);
	}

	// Token: 0x060031BD RID: 12733 RVA: 0x0013EED4 File Offset: 0x0013D0D4
	public bool IsInventoryEmpty()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x060031BE RID: 12734 RVA: 0x0013EEE4 File Offset: 0x0013D0E4
	public bool IsVending()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved2);
	}

	// Token: 0x060031BF RID: 12735 RVA: 0x0013EEF4 File Offset: 0x0013D0F4
	public bool PlayerBehind(global::BasePlayer player)
	{
		return Vector3.Dot(base.transform.forward, (player.transform.position - base.transform.position).normalized) <= -0.7f;
	}

	// Token: 0x060031C0 RID: 12736 RVA: 0x0013EF40 File Offset: 0x0013D140
	public bool PlayerInfront(global::BasePlayer player)
	{
		return Vector3.Dot(base.transform.forward, (player.transform.position - base.transform.position).normalized) >= 0.7f;
	}

	// Token: 0x060031C1 RID: 12737 RVA: 0x0013EF8C File Offset: 0x0013D18C
	public virtual bool CanPlayerAdmin(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanAdministerVending", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.PlayerBehind(player) && base.OccupiedCheck(player);
	}

	// Token: 0x060031C2 RID: 12738 RVA: 0x0013EFC8 File Offset: 0x0013D1C8
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x060031C3 RID: 12739 RVA: 0x0013EFCC File Offset: 0x0013D1CC
	public virtual string GetTranslationToken()
	{
		return "";
	}

	// Token: 0x1700038C RID: 908
	// (get) Token: 0x060031C4 RID: 12740 RVA: 0x0013EFD4 File Offset: 0x0013D1D4
	public virtual bool ShouldRecordStats
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060031C5 RID: 12741 RVA: 0x0013EFD8 File Offset: 0x0013D1D8
	public bool CanSellOrBuyItem(int itemToSellID, int currencyID)
	{
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(itemToSellID);
		return global::ItemManager.FindItemDefinition(currencyID).IsAllowed(this.CurrentEraRestriction) && itemDefinition.IsAllowed(this.CurrentEraRestriction);
	}

	// Token: 0x060031C6 RID: 12742 RVA: 0x0013F010 File Offset: 0x0013D210
	[ServerVar(Help = "Wipe the backend stats data on all vending machines. Slow operation.")]
	public static void ClearAllVendingHistory()
	{
		foreach (global::VendingMachine vendingMachine in UnityEngine.Object.FindObjectsByType<global::VendingMachine>(FindObjectsSortMode.None))
		{
			if (!vendingMachine.isClient)
			{
				vendingMachine.ClearPurchaseHistory();
			}
		}
	}

	// Token: 0x060031C7 RID: 12743 RVA: 0x0013F044 File Offset: 0x0013D244
	[ServerVar(Help = "Wipe the backend customer stats data on all vending machines. Slow operation.")]
	public static void ClearAllVendingCustomerHistory()
	{
		foreach (global::VendingMachine vendingMachine in UnityEngine.Object.FindObjectsByType<global::VendingMachine>(FindObjectsSortMode.None))
		{
			if (!vendingMachine.isClient)
			{
				vendingMachine.ClearCustomerHistory();
			}
		}
	}

	// Token: 0x060031C8 RID: 12744 RVA: 0x0013F078 File Offset: 0x0013D278
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	public void SV_RequestLongTermData(global::BaseEntity.RPCMessage msg)
	{
		int seconds = 86400;
		VendingMachineLongTermStats vendingMachineLongTermStats = Facepunch.Pool.Get<VendingMachineLongTermStats>();
		vendingMachineLongTermStats.numberOfPurchases = this.purchaseHistory.Count;
		vendingMachineLongTermStats.bestSalesHour = this.GetPeakSaleHourTimestamp(seconds);
		vendingMachineLongTermStats.uniqueCustomers = this.GetUniqueCustomers();
		vendingMachineLongTermStats.repeatCustomers = this.GetRepeatCustomers();
		vendingMachineLongTermStats.bestCustomer = this.GetBestCustomer();
		base.ClientRPC(global::RpcTarget.NetworkGroup("CL_ReceiveLongTermData"), vendingMachineLongTermStats);
		vendingMachineLongTermStats.Dispose();
	}

	// Token: 0x060031C9 RID: 12745 RVA: 0x0013F0EC File Offset: 0x0013D2EC
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	public void SV_RequestPurchaseData(global::BaseEntity.RPCMessage msg)
	{
		global::VendingMachine.HistoryCategory historyCategory = (global::VendingMachine.HistoryCategory)msg.read.Int32();
		int minutes = msg.read.Int32();
		VendingMachinePurchaseHistoryMessage proto = this.GetProto(historyCategory, minutes);
		base.ClientRPC(global::RpcTarget.NetworkGroup("CL_ReceivePurchaseData"), (int)historyCategory, proto);
		proto.Dispose();
	}

	// Token: 0x060031CA RID: 12746 RVA: 0x0013F134 File Offset: 0x0013D334
	public void AddPurchaseHistory(int itemId, int amount, int priceId, int price, bool itemIsBp, bool priceIsBp)
	{
		if (this.purchaseHistory.Count > global::VendingMachine.max_history)
		{
			this.purchaseHistory.RemoveAt(0);
		}
		this.purchaseHistory.Add(new global::VendingMachine.PurchaseDetails
		{
			itemId = itemId,
			amount = amount,
			priceId = priceId,
			price = price,
			timestamp = Epoch.Current,
			itemIsBp = itemIsBp,
			priceIsBp = priceIsBp
		});
	}

	// Token: 0x060031CB RID: 12747 RVA: 0x0013F1A8 File Offset: 0x0013D3A8
	public void RegisterCustomer(ulong userId)
	{
		if (this.uniqueCustomers.ContainsKey(userId))
		{
			Dictionary<ulong, int> dictionary = this.uniqueCustomers;
			int num = dictionary[userId];
			dictionary[userId] = num + 1;
			return;
		}
		this.uniqueCustomers.Add(userId, 1);
	}

	// Token: 0x060031CC RID: 12748 RVA: 0x0013F1EC File Offset: 0x0013D3EC
	public void RemovePurchaseHistory(int index)
	{
		this.purchaseHistory.RemoveAt(index);
	}

	// Token: 0x060031CD RID: 12749 RVA: 0x0013F1FC File Offset: 0x0013D3FC
	public void ClearPurchaseHistory()
	{
		this.purchaseHistory.Clear();
	}

	// Token: 0x060031CE RID: 12750 RVA: 0x0013F20C File Offset: 0x0013D40C
	public void ClearCustomerHistory()
	{
		this.uniqueCustomers.Clear();
	}

	// Token: 0x060031CF RID: 12751 RVA: 0x0013F21C File Offset: 0x0013D41C
	private VendingMachinePurchaseHistoryMessage GetProto(global::VendingMachine.HistoryCategory category, int minutes)
	{
		if (minutes == 0)
		{
			minutes = 999999;
		}
		VendingMachinePurchaseHistoryMessage vendingMachinePurchaseHistoryMessage = Facepunch.Pool.Get<VendingMachinePurchaseHistoryMessage>();
		if (category == global::VendingMachine.HistoryCategory.History)
		{
			vendingMachinePurchaseHistoryMessage.transactions = this.GetEntriesProto(this.GetRecentPurchases(minutes * 60));
		}
		else if (category == global::VendingMachine.HistoryCategory.BestSold)
		{
			vendingMachinePurchaseHistoryMessage.smallTransactions = this.GetEntriesProtoSmall(this.GetBestSoldItems(minutes * 60));
		}
		else if (category == global::VendingMachine.HistoryCategory.MostRevenue)
		{
			vendingMachinePurchaseHistoryMessage.smallTransactions = this.GetEntriesProtoSmall(this.GetMostRevenueGeneratingItems(minutes * 60));
		}
		return vendingMachinePurchaseHistoryMessage;
	}

	// Token: 0x060031D0 RID: 12752 RVA: 0x0013F28C File Offset: 0x0013D48C
	private List<VendingMachinePurchaseHistoryEntryMessage> GetEntriesProto(List<global::VendingMachine.PurchaseDetails> details)
	{
		List<VendingMachinePurchaseHistoryEntryMessage> list = Facepunch.Pool.Get<List<VendingMachinePurchaseHistoryEntryMessage>>();
		foreach (global::VendingMachine.PurchaseDetails details2 in details)
		{
			list.Add(this.GetEntryProto(details2));
		}
		return list;
	}

	// Token: 0x060031D1 RID: 12753 RVA: 0x0013F2E8 File Offset: 0x0013D4E8
	private List<global::VendingMachine.PurchaseDetails> GetListFromProto(List<VendingMachinePurchaseHistoryEntryMessage> details)
	{
		List<global::VendingMachine.PurchaseDetails> list = new List<global::VendingMachine.PurchaseDetails>();
		foreach (VendingMachinePurchaseHistoryEntryMessage vendingMachinePurchaseHistoryEntryMessage in details)
		{
			list.Add(new global::VendingMachine.PurchaseDetails
			{
				itemId = vendingMachinePurchaseHistoryEntryMessage.itemID,
				amount = vendingMachinePurchaseHistoryEntryMessage.amount,
				priceId = vendingMachinePurchaseHistoryEntryMessage.priceID,
				price = vendingMachinePurchaseHistoryEntryMessage.price,
				timestamp = vendingMachinePurchaseHistoryEntryMessage.dateTime,
				itemIsBp = vendingMachinePurchaseHistoryEntryMessage.itemIsBp,
				priceIsBp = vendingMachinePurchaseHistoryEntryMessage.priceIsBp
			});
		}
		return list;
	}

	// Token: 0x060031D2 RID: 12754 RVA: 0x0013F398 File Offset: 0x0013D598
	private List<VendingMachinePurchaseHistoryEntrySmallMessage> GetEntriesProtoSmall(List<global::VendingMachine.PurchaseDetails> details)
	{
		List<VendingMachinePurchaseHistoryEntrySmallMessage> list = Facepunch.Pool.Get<List<VendingMachinePurchaseHistoryEntrySmallMessage>>();
		foreach (global::VendingMachine.PurchaseDetails details2 in details)
		{
			list.Add(this.GetEntryProtoSmall(details2));
		}
		return list;
	}

	// Token: 0x060031D3 RID: 12755 RVA: 0x0013F3F4 File Offset: 0x0013D5F4
	private VendingMachinePurchaseHistoryEntryMessage GetEntryProto(global::VendingMachine.PurchaseDetails details)
	{
		VendingMachinePurchaseHistoryEntryMessage vendingMachinePurchaseHistoryEntryMessage = Facepunch.Pool.Get<VendingMachinePurchaseHistoryEntryMessage>();
		vendingMachinePurchaseHistoryEntryMessage.itemID = details.itemId;
		vendingMachinePurchaseHistoryEntryMessage.amount = details.amount;
		vendingMachinePurchaseHistoryEntryMessage.priceID = details.priceId;
		vendingMachinePurchaseHistoryEntryMessage.price = details.price;
		vendingMachinePurchaseHistoryEntryMessage.dateTime = details.timestamp;
		vendingMachinePurchaseHistoryEntryMessage.priceIsBp = details.priceIsBp;
		vendingMachinePurchaseHistoryEntryMessage.itemIsBp = details.itemIsBp;
		return vendingMachinePurchaseHistoryEntryMessage;
	}

	// Token: 0x060031D4 RID: 12756 RVA: 0x0013F45C File Offset: 0x0013D65C
	private VendingMachinePurchaseHistoryEntrySmallMessage GetEntryProtoSmall(global::VendingMachine.PurchaseDetails details)
	{
		VendingMachinePurchaseHistoryEntrySmallMessage vendingMachinePurchaseHistoryEntrySmallMessage = Facepunch.Pool.Get<VendingMachinePurchaseHistoryEntrySmallMessage>();
		vendingMachinePurchaseHistoryEntrySmallMessage.itemID = details.itemId;
		vendingMachinePurchaseHistoryEntrySmallMessage.amount = details.amount;
		vendingMachinePurchaseHistoryEntrySmallMessage.priceID = details.priceId;
		vendingMachinePurchaseHistoryEntrySmallMessage.price = details.price;
		vendingMachinePurchaseHistoryEntrySmallMessage.priceIsBp = details.priceIsBp;
		vendingMachinePurchaseHistoryEntrySmallMessage.itemIsBp = details.itemIsBp;
		return vendingMachinePurchaseHistoryEntrySmallMessage;
	}

	// Token: 0x060031D5 RID: 12757 RVA: 0x0013F4B8 File Offset: 0x0013D6B8
	public List<global::VendingMachine.PurchaseDetails> GetRecentPurchases(int seconds)
	{
		int currentTime = Epoch.Current;
		return (from p in this.purchaseHistory
		where currentTime - p.timestamp <= seconds
		orderby p.timestamp descending
		select p).Take(global::VendingMachine.max_returned).ToList<global::VendingMachine.PurchaseDetails>();
	}

	// Token: 0x060031D6 RID: 12758 RVA: 0x0013F528 File Offset: 0x0013D728
	public List<global::VendingMachine.PurchaseDetails> GetBestSoldItems(int seconds)
	{
		int currentTime = Epoch.Current;
		return (from p in (from p in (from p in this.purchaseHistory
		where currentTime - p.timestamp <= seconds
		orderby p.timestamp descending
		select p).Take(global::VendingMachine.max_processed)
		group p by new
		{
			p.itemId,
			p.itemIsBp,
			p.priceIsBp
		}).Select(delegate(@group)
		{
			global::VendingMachine.PurchaseDetails purchaseDetails = new global::VendingMachine.PurchaseDetails();
			purchaseDetails.itemId = @group.Key.itemId;
			purchaseDetails.amount = @group.Sum((global::VendingMachine.PurchaseDetails p) => p.amount);
			purchaseDetails.priceId = 0;
			purchaseDetails.price = 0;
			purchaseDetails.timestamp = 0;
			purchaseDetails.itemIsBp = @group.Key.itemIsBp;
			purchaseDetails.priceIsBp = @group.Key.priceIsBp;
			return purchaseDetails;
		})
		orderby p.amount descending
		select p).Take(global::VendingMachine.max_returned).ToList<global::VendingMachine.PurchaseDetails>();
	}

	// Token: 0x060031D7 RID: 12759 RVA: 0x0013F610 File Offset: 0x0013D810
	public List<global::VendingMachine.PurchaseDetails> GetMostRevenueGeneratingItems(int seconds)
	{
		int currentTime = Epoch.Current;
		return (from p in (from p in (from p in this.purchaseHistory
		where currentTime - p.timestamp <= seconds
		orderby p.timestamp descending
		select p).Take(global::VendingMachine.max_processed)
		group p by new
		{
			p.itemId,
			p.priceId,
			p.itemIsBp,
			p.priceIsBp
		}).Select(delegate(@group)
		{
			global::VendingMachine.PurchaseDetails purchaseDetails = new global::VendingMachine.PurchaseDetails();
			purchaseDetails.itemId = @group.Key.itemId;
			purchaseDetails.amount = @group.Sum((global::VendingMachine.PurchaseDetails p) => p.amount);
			purchaseDetails.priceId = @group.Key.priceId;
			purchaseDetails.price = @group.Sum((global::VendingMachine.PurchaseDetails p) => p.price);
			purchaseDetails.timestamp = 0;
			purchaseDetails.itemIsBp = @group.Key.itemIsBp;
			purchaseDetails.priceIsBp = @group.Key.priceIsBp;
			return purchaseDetails;
		})
		orderby p.price descending
		select p).Take(global::VendingMachine.max_returned).ToList<global::VendingMachine.PurchaseDetails>();
	}

	// Token: 0x060031D8 RID: 12760 RVA: 0x0013F6F8 File Offset: 0x0013D8F8
	public long GetPeakSaleHourTimestamp(int seconds)
	{
		int currentTime = Epoch.Current;
		var <>f__AnonymousType = (from p in (from p in this.purchaseHistory
		where currentTime - p.timestamp <= seconds
		orderby p.timestamp descending
		select p).Take(global::VendingMachine.max_processed)
		group p by p.timestamp into @group
		select new
		{
			Timestamp = @group.Key,
			TotalSales = @group.Sum((global::VendingMachine.PurchaseDetails p) => p.amount)
		} into s
		orderby s.TotalSales descending
		select s).FirstOrDefault();
		return (long)(((<>f__AnonymousType != null) ? new int?(<>f__AnonymousType.Timestamp) : null) ?? -1);
	}

	// Token: 0x060031D9 RID: 12761 RVA: 0x0013F804 File Offset: 0x0013DA04
	public int GetUniqueCustomers()
	{
		return this.uniqueCustomers.Count;
	}

	// Token: 0x060031DA RID: 12762 RVA: 0x0013F814 File Offset: 0x0013DA14
	public int GetRepeatCustomers()
	{
		return this.uniqueCustomers.Count((KeyValuePair<ulong, int> c) => c.Value > 1);
	}

	// Token: 0x060031DB RID: 12763 RVA: 0x0013F840 File Offset: 0x0013DA40
	public int GetBestCustomer()
	{
		if (this.uniqueCustomers.Count == 0)
		{
			return 0;
		}
		return this.uniqueCustomers.Values.Max();
	}

	// Token: 0x04001CC4 RID: 7364
	[Header("VendingMachine")]
	public static readonly Translate.Phrase WaitForVendingMessage = new Translate.Phrase("vendingmachine.wait", "Please wait...");

	// Token: 0x04001CC5 RID: 7365
	public global::GameObjectRef adminMenuPrefab;

	// Token: 0x04001CC6 RID: 7366
	public string customerPanel = "";

	// Token: 0x04001CC7 RID: 7367
	public ProtoBuf.VendingMachine.SellOrderContainer sellOrders;

	// Token: 0x04001CC8 RID: 7368
	public global::SoundPlayer buySound;

	// Token: 0x04001CC9 RID: 7369
	public string shopName = "A Shop";

	// Token: 0x04001CCA RID: 7370
	public int maxCurrencyVolume = 1;

	// Token: 0x04001CCB RID: 7371
	public Vector3 localDropPosition = Vector3.zero;

	// Token: 0x04001CCC RID: 7372
	public global::GameObjectRef mapMarkerPrefab;

	// Token: 0x04001CCD RID: 7373
	public bool IsLocalized;

	// Token: 0x04001CCE RID: 7374
	[Range(0f, 1f)]
	public float PoweredFoodSpoilageRateMultiplier = 0.1f;

	// Token: 0x04001CCF RID: 7375
	public int PowerConsumption = 5;

	// Token: 0x04001CD0 RID: 7376
	public bool IsInDeepSeaCached;

	// Token: 0x04001CD1 RID: 7377
	[Header("Drone Prediction")]
	public global::DeliveryDroneConfig predictionConfig;

	// Token: 0x04001CD2 RID: 7378
	private Action fullUpdateCached;

	// Token: 0x04001CD3 RID: 7379
	private ulong nameLastEditedBy;

	// Token: 0x04001CD4 RID: 7380
	private bool droneAccessible;

	// Token: 0x04001CD5 RID: 7381
	protected global::BasePlayer vend_Player;

	// Token: 0x04001CD6 RID: 7382
	private int vend_sellOrderID;

	// Token: 0x04001CD7 RID: 7383
	private int vend_numberOfTransactions;

	// Token: 0x04001CD8 RID: 7384
	public bool transactionActive;

	// Token: 0x04001CD9 RID: 7385
	private global::VendingMachineMapMarker myMarker;

	// Token: 0x04001CDA RID: 7386
	private bool industrialItemIncoming;

	// Token: 0x04001CDB RID: 7387
	private static readonly Translate.Phrase NotAdministratingError = new Translate.Phrase("error.notadministrating", "Cannot move item: Not administrating!");

	// Token: 0x04001CDC RID: 7388
	public static readonly Translate.Phrase TooManySellOrders = new Translate.Phrase("error_toomanysellorders", "Too many sell orders");

	// Token: 0x04001CDD RID: 7389
	[ServerVar]
	public static int max_returned = 100;

	// Token: 0x04001CDE RID: 7390
	[ServerVar]
	public static int max_processed = 10000;

	// Token: 0x04001CDF RID: 7391
	[ServerVar]
	public static int max_history = 10000;

	// Token: 0x04001CE0 RID: 7392
	private List<global::VendingMachine.PurchaseDetails> purchaseHistory = new List<global::VendingMachine.PurchaseDetails>();

	// Token: 0x04001CE1 RID: 7393
	private Dictionary<ulong, int> uniqueCustomers = new Dictionary<ulong, int>();

	// Token: 0x02000302 RID: 770
	public static class VendingMachineFlags
	{
		// Token: 0x04001CE2 RID: 7394
		public const global::BaseEntity.Flags EmptyInv = global::BaseEntity.Flags.Reserved1;

		// Token: 0x04001CE3 RID: 7395
		public const global::BaseEntity.Flags IsVending = global::BaseEntity.Flags.Reserved2;

		// Token: 0x04001CE4 RID: 7396
		public const global::BaseEntity.Flags Broadcasting = global::BaseEntity.Flags.Reserved4;

		// Token: 0x04001CE5 RID: 7397
		public const global::BaseEntity.Flags OutOfStock = global::BaseEntity.Flags.Reserved5;

		// Token: 0x04001CE6 RID: 7398
		public const global::BaseEntity.Flags NoDirectAccess = global::BaseEntity.Flags.Reserved6;
	}

	// Token: 0x02000303 RID: 771
	private enum HistoryCategory
	{
		// Token: 0x04001CE8 RID: 7400
		History,
		// Token: 0x04001CE9 RID: 7401
		BestSold,
		// Token: 0x04001CEA RID: 7402
		MostRevenue
	}

	// Token: 0x02000304 RID: 772
	[Serializable]
	public class PurchaseDetails
	{
		// Token: 0x04001CEB RID: 7403
		public int itemId;

		// Token: 0x04001CEC RID: 7404
		public int amount;

		// Token: 0x04001CED RID: 7405
		public int priceId;

		// Token: 0x04001CEE RID: 7406
		public int price;

		// Token: 0x04001CEF RID: 7407
		public int timestamp;

		// Token: 0x04001CF0 RID: 7408
		public bool itemIsBp;

		// Token: 0x04001CF1 RID: 7409
		public bool priceIsBp;
	}
}
