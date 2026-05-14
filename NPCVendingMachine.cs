using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using ConVar;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Safety;
using UnityEngine;

// Token: 0x0200038D RID: 909
public class NPCVendingMachine : global::VendingMachine
{
	// Token: 0x170003C2 RID: 962
	// (get) Token: 0x06003560 RID: 13664 RVA: 0x00153344 File Offset: 0x00151544
	public override EraRestriction CurrentEraRestriction
	{
		get
		{
			return EraRestriction.Vending;
		}
	}

	// Token: 0x06003561 RID: 13665 RVA: 0x00153348 File Offset: 0x00151548
	public byte GetBPState(bool sellItemAsBP, bool currencyItemAsBP)
	{
		byte result = 0;
		if (sellItemAsBP)
		{
			result = 1;
		}
		if (currencyItemAsBP)
		{
			result = 2;
		}
		if (sellItemAsBP && currencyItemAsBP)
		{
			result = 3;
		}
		return result;
	}

	// Token: 0x06003562 RID: 13666 RVA: 0x0015336C File Offset: 0x0015156C
	public override void TakeCurrencyItem(global::Item takenCurrencyItem)
	{
		if (Interface.CallHook("OnTakeCurrencyItem", this, takenCurrencyItem) != null)
		{
			return;
		}
		takenCurrencyItem.MoveToContainer(base.inventory, -1, true, false, null, true);
		takenCurrencyItem.RemoveFromContainer();
		takenCurrencyItem.Remove(0f);
	}

	// Token: 0x06003563 RID: 13667 RVA: 0x001533A4 File Offset: 0x001515A4
	public override void GiveSoldItem(global::Item soldItem, global::BasePlayer buyer)
	{
		if (Interface.CallHook("OnNpcGiveSoldItem", this, soldItem, buyer) != null)
		{
			return;
		}
		soldItem.SetItemOwnership(buyer, global::ItemOwnershipPhrases.VendorSale);
		base.GiveSoldItem(soldItem, buyer);
	}

	// Token: 0x06003564 RID: 13668 RVA: 0x001533CC File Offset: 0x001515CC
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (!this.BlockOrderRefreshOnLoad)
		{
			base.Invoke(new Action(this.InstallFromVendingOrders), 1f);
		}
	}

	// Token: 0x06003565 RID: 13669 RVA: 0x001533F4 File Offset: 0x001515F4
	public void ChangeRefillTime(float newRefillTime)
	{
		this.RefillTime = newRefillTime;
		if (base.IsInvoking(new Action(this.Refill)))
		{
			base.CancelInvoke(new Action(this.Refill));
		}
		base.InvokeRandomized(new Action(this.Refill), 1f, this.RefillTime, 0.1f);
	}

	// Token: 0x06003566 RID: 13670 RVA: 0x00153450 File Offset: 0x00151650
	public override void ServerInit()
	{
		base.ServerInit();
		this.skinID = 861142659UL;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		if (!this.BlockOrderRefreshOnLoad || !Rust.Application.isLoadingSave)
		{
			base.Invoke(new Action(this.InstallFromVendingOrders), 1f);
		}
		if (!base.IsInvoking(new Action(this.Refill)))
		{
			base.InvokeRandomized(new Action(this.Refill), 1f, this.RefillTime, 0.1f);
		}
		this.DynamicPricingServerInit();
		global::NPCVendingMachine.allNpcVendingMachines.TryAdd(this);
		base.UpdateDronePrediction(true);
		this.IsInDeepSeaCached = this.IsInsideDeepSea();
	}

	// Token: 0x170003C3 RID: 963
	// (get) Token: 0x06003567 RID: 13671 RVA: 0x001534F8 File Offset: 0x001516F8
	protected virtual bool BlockOrderRefreshOnLoad
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003568 RID: 13672 RVA: 0x001534FC File Offset: 0x001516FC
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::NPCVendingMachine.allNpcVendingMachines.Remove(this);
	}

	// Token: 0x06003569 RID: 13673 RVA: 0x00153510 File Offset: 0x00151710
	public virtual void InstallFromVendingOrders()
	{
		if (this.alternativeVendingOrders != null && this.alternativeVendingOrders.Length != 0)
		{
			foreach (global::NPCVendingOrder npcvendingOrder in this.alternativeVendingOrders)
			{
				if (npcvendingOrder.AllowedEras == null || npcvendingOrder.AllowedEras.Length == 0)
				{
					this.vendingOrders = npcvendingOrder;
					break;
				}
				Era[] allowedEras = npcvendingOrder.AllowedEras;
				for (int j = 0; j < allowedEras.Length; j++)
				{
					if (allowedEras[j] == ConVar.Server.Era)
					{
						this.vendingOrders = npcvendingOrder;
						break;
					}
				}
			}
		}
		if (this.vendingOrders == null)
		{
			Debug.LogError("No vending orders!");
			return;
		}
		int count = this.sellOrders.sellOrders.Count;
		this.ClearSellOrders();
		base.inventory.Clear();
		global::ItemManager.DoRemoves(false);
		if (this.numSlots == 0)
		{
			base.inventory.capacity = 128;
		}
		if (this.vendingOrders.orders.Length <= 7)
		{
			if (count == this.vendingOrders.orders.Length)
			{
				this.preserveSalesData = true;
			}
			try
			{
				foreach (global::NPCVendingOrder.Entry ent in this.vendingOrders.orders)
				{
					this.SmartAddItemForSale(ent);
				}
				return;
			}
			finally
			{
				this.preserveSalesData = false;
			}
		}
		List<global::NPCVendingOrder.Entry> list = Facepunch.Pool.Get<List<global::NPCVendingOrder.Entry>>();
		this.vendingOrders.GetRandomEntries(7, list);
		foreach (global::NPCVendingOrder.Entry ent2 in list)
		{
			this.SmartAddItemForSale(ent2);
		}
		Facepunch.Pool.FreeUnmanaged<global::NPCVendingOrder.Entry>(ref list);
	}

	// Token: 0x0600356A RID: 13674 RVA: 0x001536B4 File Offset: 0x001518B4
	private void SmartAddItemForSale(global::NPCVendingOrder.Entry ent)
	{
		int currencyPerTransaction = ent.currencyAmount;
		if (ent.randomDetails.useRandom)
		{
			currencyPerTransaction = ent.randomDetails.GetRandomPrice();
		}
		this.AddItemForSale(ent.sellItem.itemid, ent.sellItemAmount, ent.currencyItem.itemid, currencyPerTransaction, this.GetBPState(ent.sellItemAsBP, ent.currencyAsBP), ent.initialStock);
	}

	// Token: 0x0600356B RID: 13675 RVA: 0x0015371C File Offset: 0x0015191C
	public override void InstallDefaultSellOrders()
	{
		base.InstallDefaultSellOrders();
	}

	// Token: 0x0600356C RID: 13676 RVA: 0x00153724 File Offset: 0x00151924
	public void Refill()
	{
		if (this.vendingOrders == null || this.vendingOrders.orders == null)
		{
			return;
		}
		if (base.inventory == null)
		{
			return;
		}
		if (this.refillTimes == null)
		{
			this.refillTimes = new float[this.vendingOrders.orders.Length];
		}
		for (int i = 0; i < this.vendingOrders.orders.Length; i++)
		{
			global::NPCVendingOrder.Entry entry = this.vendingOrders.orders[i];
			if (UnityEngine.Time.realtimeSinceStartup > this.refillTimes[i])
			{
				int num;
				if (entry.sellItemAsBP)
				{
					num = Mathf.FloorToInt((float)(base.inventory.GetAmount(base.blueprintBaseDef.itemid, entry.sellItem.itemid, false) / entry.sellItemAmount));
				}
				else
				{
					num = Mathf.FloorToInt((float)(base.inventory.GetAmount(entry.sellItem.itemid, false) / entry.sellItemAmount));
				}
				int num2 = Mathf.Min(this.StartingStock - num, entry.refillAmount) * entry.sellItemAmount;
				if (num2 > 0)
				{
					this.transactionActive = true;
					global::Item item;
					if (entry.sellItemAsBP)
					{
						item = global::ItemManager.Create(base.blueprintBaseDef, num2, 0UL, true);
						item.blueprintTarget = entry.sellItem.itemid;
					}
					else
					{
						item = global::ItemManager.Create(entry.sellItem, num2, 0UL, true);
					}
					if (!item.MoveToContainer(base.inventory, -1, true, false, null, true))
					{
						item.Remove(0f);
					}
					this.transactionActive = false;
				}
				this.refillTimes[i] = UnityEngine.Time.realtimeSinceStartup + entry.refillDelay;
			}
		}
	}

	// Token: 0x0600356D RID: 13677 RVA: 0x001538BC File Offset: 0x00151ABC
	public void ClearSellOrders()
	{
		this.sellOrders.sellOrders.Clear();
	}

	// Token: 0x0600356E RID: 13678 RVA: 0x001538D0 File Offset: 0x00151AD0
	public void AddItemForSale(int itemID, int amountToSell, int currencyID, int currencyPerTransaction, byte bpState, int initialStockOverride)
	{
		base.AddSellOrder(itemID, amountToSell, currencyID, currencyPerTransaction, bpState);
		this.transactionActive = true;
		int num = this.StartingStock;
		if (initialStockOverride >= 0)
		{
			num = Mathf.Min(initialStockOverride, this.StartingStock);
		}
		if (bpState == 1 || bpState == 3)
		{
			for (int i = 0; i < num; i++)
			{
				global::Item item = global::ItemManager.CreateByItemID(base.blueprintBaseDef.itemid, 1, 0UL);
				item.blueprintTarget = itemID;
				base.inventory.Insert(item);
			}
		}
		else
		{
			base.inventory.AddItem(global::ItemManager.FindItemDefinition(itemID), amountToSell * num, 0UL, global::ItemContainer.LimitStack.Existing);
		}
		this.transactionActive = false;
		base.RefreshSellOrderStockLevel(null);
	}

	// Token: 0x0600356F RID: 13679 RVA: 0x00153970 File Offset: 0x00151B70
	public void RefreshStock()
	{
	}

	// Token: 0x06003570 RID: 13680 RVA: 0x00153974 File Offset: 0x00151B74
	protected override void RecordSaleAnalytics(global::Item itemSold, int orderId, int currencyUsed)
	{
		this.RecordSale(orderId, itemSold.amount, currencyUsed);
	}

	// Token: 0x06003571 RID: 13681 RVA: 0x00153984 File Offset: 0x00151B84
	public override string GetTranslationToken()
	{
		return this.Phrase.token;
	}

	// Token: 0x06003572 RID: 13682 RVA: 0x00153994 File Offset: 0x00151B94
	protected override bool CanRotate()
	{
		return false;
	}

	// Token: 0x06003573 RID: 13683 RVA: 0x00153998 File Offset: 0x00151B98
	public override bool CanPlayerAdmin(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanAdministerVending", player, this);
		return obj is bool && (bool)obj;
	}

	// Token: 0x170003C4 RID: 964
	// (get) Token: 0x06003574 RID: 13684 RVA: 0x001539C4 File Offset: 0x00151BC4
	public override bool ShouldRecordStats
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170003C5 RID: 965
	// (get) Token: 0x06003575 RID: 13685 RVA: 0x001539C8 File Offset: 0x00151BC8
	private static float ScaledByWipeUpdateFrequency
	{
		get
		{
			if (!global::NPCVendingMachine.hasCachedTags)
			{
				global::NPCVendingMachine.cachedBiWeekly = ConVar.Server.tags.Contains("biweekly", CompareOptions.IgnoreCase);
				global::NPCVendingMachine.cachedWeekly = ConVar.Server.tags.Contains("weekly", CompareOptions.IgnoreCase);
				global::NPCVendingMachine.hasCachedTags = true;
			}
			if (global::NPCVendingMachine.cachedBiWeekly)
			{
				return global::NPCVendingMachine.PriceUpdateFrequencyBiWeekly;
			}
			if (global::NPCVendingMachine.cachedWeekly)
			{
				return global::NPCVendingMachine.PriceUpdateFrequencyWeekly;
			}
			return global::NPCVendingMachine.PriceUpdateFrequencyDefault;
		}
	}

	// Token: 0x06003576 RID: 13686 RVA: 0x00153A2C File Offset: 0x00151C2C
	[ServerVar]
	public static void ResetFrequencyTags(ConsoleSystem.Arg arg)
	{
		global::NPCVendingMachine.hasCachedTags = false;
		arg.ReplyWith(string.Format("Reset frequency tags. Scaled frequency is now:{0} hours", global::NPCVendingMachine.ScaledByWipeUpdateFrequency));
	}

	// Token: 0x170003C6 RID: 966
	// (get) Token: 0x06003577 RID: 13687 RVA: 0x00153A50 File Offset: 0x00151C50
	public static float IntervalSeconds
	{
		get
		{
			return Mathf.Clamp(global::NPCVendingMachine.ScaledByWipeUpdateFrequency, 0.5f, 72f) * 60f * 60f;
		}
	}

	// Token: 0x06003578 RID: 13688 RVA: 0x00153A74 File Offset: 0x00151C74
	[ServerVar(Help = "Resets the state of all discounts and surcharges from NPC vending machines")]
	public static void resetDynamicPricing()
	{
		foreach (global::NPCVendingMachine npcvendingMachine in global::NPCVendingMachine.allNpcVendingMachines)
		{
			npcvendingMachine.ResetDynamicPricing();
		}
	}

	// Token: 0x06003579 RID: 13689 RVA: 0x00153AC4 File Offset: 0x00151CC4
	[ServerVar(Help = "Print out all current price changes on the server")]
	public static void printAllPriceChanges(ConsoleSystem.Arg arg)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (global::NPCVendingMachine npcvendingMachine in global::NPCVendingMachine.allNpcVendingMachines)
		{
			using (TextTable textTable = Facepunch.Pool.Get<TextTable>())
			{
				textTable.AddColumns(new string[]
				{
					"Item Name",
					"Original Price",
					"Discount/Surcharge",
					"Final Price",
					"Avg Sales/Interval",
					"Current Sales/Interval",
					"Total Sales",
					"Intervals"
				});
				int num = 0;
				int num2 = 0;
				foreach (ProtoBuf.VendingMachine.SellOrder sellOrder in npcvendingMachine.sellOrders.sellOrders)
				{
					if (sellOrder.priceMultiplier != 1f)
					{
						num++;
						global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(sellOrder.itemToSellID);
						int totalPriceForOrder = global::VendingMachine.GetTotalPriceForOrder(sellOrder);
						global::NPCVendingMachine.SalesData salesData = npcvendingMachine.allSalesData[num2];
						textTable.AddRow(new string[]
						{
							itemDefinition.shortname,
							sellOrder.currencyAmountPerItem.ToString(),
							string.Format("{0}%", Mathf.RoundToInt(sellOrder.priceMultiplier * 100f)),
							string.Format("{0}", totalPriceForOrder),
							salesData.GetAverageSalesPerInterval().ToString(),
							salesData.SoldThisInterval.ToString(),
							salesData.TotalSales.ToString(),
							salesData.TotalIntervals.ToString()
						});
					}
					num2++;
				}
				if (num > 0)
				{
					stringBuilder.AppendLine(npcvendingMachine.shopName);
					stringBuilder.AppendLine("==============");
					stringBuilder.AppendLine(textTable.ToString());
				}
			}
		}
		arg.ReplyWith(stringBuilder.ToString());
	}

	// Token: 0x0600357A RID: 13690 RVA: 0x00153D0C File Offset: 0x00151F0C
	[ServerVar(Help = "Simulates the provided number of hours passing in the vending machine system")]
	public static void addHours(ConsoleSystem.Arg arg)
	{
		float num = (float)arg.GetInt(0, 0) * 60f * 60f;
		foreach (global::NPCVendingMachine npcvendingMachine in global::NPCVendingMachine.allNpcVendingMachines)
		{
			npcvendingMachine.lastHourCheck += num;
			npcvendingMachine.HourCheck();
		}
	}

	// Token: 0x0600357B RID: 13691 RVA: 0x00153D8C File Offset: 0x00151F8C
	public void RecordSale(int index, int countReceived, int currencyUsed)
	{
		if (!this.CanApplyDynamicPricing)
		{
			return;
		}
		this.CheckSalesDataLength(false);
		global::NPCVendingMachine.SalesData salesData = this.allSalesData[index];
		salesData.RecordSale(salesData.IsForReceivedCurrency ? currencyUsed : countReceived);
	}

	// Token: 0x0600357C RID: 13692 RVA: 0x00153DB8 File Offset: 0x00151FB8
	private void CheckSalesDataLength(bool reset = false)
	{
		if (reset)
		{
			this.allSalesData = null;
		}
		int count = this.sellOrders.sellOrders.Count;
		if (this.allSalesData == null || this.allSalesData.Length != count)
		{
			this.allSalesData = new global::NPCVendingMachine.SalesData[count];
			for (int i = 0; i < count; i++)
			{
				bool flag = this.sellOrders.sellOrders[i].itemToSellID == global::NPCVendingMachine.ScrapItem.itemid;
				this.allSalesData[i] = new global::NPCVendingMachine.SalesData
				{
					IsForReceivedCurrency = flag,
					CurrentMultiplier = (flag ? global::NPCVendingMachine.MinimumPriceMultiplier : global::NPCVendingMachine.StartingPriceMultiplier)
				};
			}
		}
	}

	// Token: 0x170003C7 RID: 967
	// (get) Token: 0x0600357D RID: 13693 RVA: 0x00153E58 File Offset: 0x00152058
	public static global::ItemDefinition ScrapItem
	{
		get
		{
			if (global::NPCVendingMachine._scrapItem == null)
			{
				global::NPCVendingMachine._scrapItem = global::ItemManager.FindItemDefinition("scrap");
			}
			return global::NPCVendingMachine._scrapItem;
		}
	}

	// Token: 0x0600357E RID: 13694 RVA: 0x00153E7C File Offset: 0x0015207C
	protected override float GetDiscountForSlot(int sellOrderSlot, ProtoBuf.VendingMachine.SellOrder forOrder)
	{
		if (!this.CanApplyDynamicPricing)
		{
			return 1f;
		}
		if (!this.preserveSalesData)
		{
			this.CheckSalesDataLength(false);
		}
		if (sellOrderSlot < 0 || sellOrderSlot >= this.allSalesData.Length)
		{
			return 1f;
		}
		if (forOrder.currencyID != global::NPCVendingMachine.ScrapItem.itemid)
		{
			return 1f;
		}
		return this.allSalesData[sellOrderSlot].CurrentMultiplier;
	}

	// Token: 0x0600357F RID: 13695 RVA: 0x00153EE0 File Offset: 0x001520E0
	protected override float GetReceivedQuantityMultiplier(int sellOrderSlot, ProtoBuf.VendingMachine.SellOrder forOrder)
	{
		if (!this.CanApplyDynamicPricing)
		{
			return 1f;
		}
		if (!this.preserveSalesData)
		{
			this.CheckSalesDataLength(false);
		}
		if (sellOrderSlot < 0 || sellOrderSlot >= this.allSalesData.Length)
		{
			return 1f;
		}
		if (forOrder.itemToSellID != global::NPCVendingMachine.ScrapItem.itemid)
		{
			return 1f;
		}
		return this.allSalesData[sellOrderSlot].CurrentMultiplier;
	}

	// Token: 0x170003C8 RID: 968
	// (get) Token: 0x06003580 RID: 13696 RVA: 0x00153F44 File Offset: 0x00152144
	private bool CanApplyDynamicPricing
	{
		get
		{
			return !this.BypassDynamicPricing && global::NPCVendingMachine.DynamicPricingEnabled;
		}
	}

	// Token: 0x06003581 RID: 13697 RVA: 0x00153F58 File Offset: 0x00152158
	private void DynamicPricingServerInit()
	{
		this.timeToNextSalesUpdate = global::NPCVendingMachine.IntervalSeconds;
		this.lastHourCheck = 0f;
		if (global::DeepSeaManager.IsInsideDeepSea(this))
		{
			this.BypassDynamicPricing = true;
		}
		base.InvokeRandomized(new Action(this.HourCheck), 1f, 15f, 0.1f);
	}

	// Token: 0x06003582 RID: 13698 RVA: 0x00153FB0 File Offset: 0x001521B0
	private void ResetDynamicPricing()
	{
		this.CheckSalesDataLength(true);
		this.timeToNextSalesUpdate = global::NPCVendingMachine.IntervalSeconds;
		this.HourCheck();
	}

	// Token: 0x06003583 RID: 13699 RVA: 0x00153FCC File Offset: 0x001521CC
	private void HourCheck()
	{
		if (!this.CanApplyDynamicPricing)
		{
			return;
		}
		float num = this.lastHourCheck;
		this.lastHourCheck = 0f;
		this.timeToNextSalesUpdate -= num;
		while (this.timeToNextSalesUpdate < 0f)
		{
			this.timeToNextSalesUpdate += global::NPCVendingMachine.IntervalSeconds;
			if (this.allSalesData != null)
			{
				global::NPCVendingMachine.SalesData[] array = this.allSalesData;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].ProcessEndOfInterval();
				}
			}
			base.UpdateMapMarker(false);
			base.RefreshAndSendNetworkUpdate();
		}
	}

	// Token: 0x06003584 RID: 13700 RVA: 0x00154060 File Offset: 0x00152260
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (this.allSalesData != null && info.forDisk)
		{
			info.msg.vendingDynamicPricing = Facepunch.Pool.Get<VendingDynamicPricing>();
			info.msg.vendingDynamicPricing.allSalesData = Facepunch.Pool.Get<List<ProtoBuf.SalesData>>();
			info.msg.vendingDynamicPricing.timeToNextSalesUpdate = this.timeToNextSalesUpdate;
			foreach (global::NPCVendingMachine.SalesData salesData in this.allSalesData)
			{
				ProtoBuf.SalesData salesData2 = Facepunch.Pool.Get<ProtoBuf.SalesData>();
				salesData2.totalSales = salesData.TotalSales;
				salesData2.totalIntervals = salesData.TotalIntervals;
				salesData2.soldThisInterval = salesData.SoldThisInterval;
				salesData2.currentMultiplier = salesData.CurrentMultiplier;
				salesData2.isForReceivedQuantity = salesData.IsForReceivedCurrency;
				info.msg.vendingDynamicPricing.allSalesData.Add(salesData2);
			}
		}
	}

	// Token: 0x06003585 RID: 13701 RVA: 0x00154138 File Offset: 0x00152338
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		if (info.msg.vendingDynamicPricing != null)
		{
			this.allSalesData = new global::NPCVendingMachine.SalesData[info.msg.vendingDynamicPricing.allSalesData.Count];
			int num = 0;
			this.timeToNextSalesUpdate = info.msg.vendingDynamicPricing.timeToNextSalesUpdate;
			foreach (ProtoBuf.SalesData salesData in info.msg.vendingDynamicPricing.allSalesData)
			{
				global::NPCVendingMachine.SalesData salesData2 = new global::NPCVendingMachine.SalesData
				{
					TotalSales = salesData.totalSales,
					TotalIntervals = salesData.totalIntervals,
					SoldThisInterval = salesData.soldThisInterval,
					CurrentMultiplier = salesData.currentMultiplier,
					IsForReceivedCurrency = salesData.isForReceivedQuantity
				};
				this.allSalesData[num] = salesData2;
				num++;
			}
		}
		base.Load(info);
	}

	// Token: 0x04001FF9 RID: 8185
	public global::NPCVendingOrder vendingOrders;

	// Token: 0x04001FFA RID: 8186
	public Translate.Phrase Phrase;

	// Token: 0x04001FFB RID: 8187
	public global::NPCVendingOrder[] alternativeVendingOrders;

	// Token: 0x04001FFC RID: 8188
	public float RefillTime = 1f;

	// Token: 0x04001FFD RID: 8189
	public int StartingStock = 10;

	// Token: 0x04001FFE RID: 8190
	public bool BypassDynamicPricing;

	// Token: 0x04001FFF RID: 8191
	public const int MaxVendingEntries = 7;

	// Token: 0x04002000 RID: 8192
	public const int Capacity = 128;

	// Token: 0x04002001 RID: 8193
	private static ListHashSet<global::NPCVendingMachine> allNpcVendingMachines = new ListHashSet<global::NPCVendingMachine>();

	// Token: 0x04002002 RID: 8194
	private float[] refillTimes;

	// Token: 0x04002003 RID: 8195
	[ServerVar(Saved = true, Help = "Whether to run the the dynamic pricing system")]
	public static bool DynamicPricingEnabled = true;

	// Token: 0x04002004 RID: 8196
	[ServerVar(Saved = true, Help = "How many realtime hours are checked when looking for price increases. Max 72 (10 days), min 0.5 (half an hour)", ShowInAdminUI = true)]
	public static float PriceUpdateFrequencyDefault = 3f;

	// Token: 0x04002005 RID: 8197
	[ServerVar(Saved = true, Help = "How many realtime hours are checked when looking for price increases. Max 72 (10 days), min 0.5 (half an hour)", ShowInAdminUI = true)]
	public static float PriceUpdateFrequencyBiWeekly = 2f;

	// Token: 0x04002006 RID: 8198
	[ServerVar(Saved = true, Help = "How many realtime hours are checked when looking for price increases. Max 72 (10 days), min 0.5 (half an hour)", ShowInAdminUI = true)]
	public static float PriceUpdateFrequencyWeekly = 1f;

	// Token: 0x04002007 RID: 8199
	private static bool hasCachedTags = false;

	// Token: 0x04002008 RID: 8200
	private static bool cachedBiWeekly;

	// Token: 0x04002009 RID: 8201
	private static bool cachedWeekly;

	// Token: 0x0400200A RID: 8202
	[ServerVar(Saved = true, Help = "The maximum point that a price can increase to (2 = 200%)")]
	public static float MaximumPriceMultiplier = 2f;

	// Token: 0x0400200B RID: 8203
	[ServerVar(Saved = true, Help = "The Minimum point that the price can drop to (0.5 = 50% off)")]
	public static float MinimumPriceMultiplier = 0.5f;

	// Token: 0x0400200C RID: 8204
	[ServerVar(Saved = true, Help = "What discount surcharge should be applied to items when the server starts")]
	public static float StartingPriceMultiplier = 2f;

	// Token: 0x0400200D RID: 8205
	[ServerVar(Saved = true, Help = "How much to increase the price by if it is selling a lot (0.05 = 5%)")]
	public static float PriceIncreaseAmount = 0.1f;

	// Token: 0x0400200E RID: 8206
	[ServerVar(Saved = true, Help = "How much to decrease the price for if it is underselling (0.05 = 5%)")]
	public static float PriceDecreaseAmount = 0.05f;

	// Token: 0x0400200F RID: 8207
	private global::NPCVendingMachine.SalesData[] allSalesData;

	// Token: 0x04002010 RID: 8208
	private float timeToNextSalesUpdate;

	// Token: 0x04002011 RID: 8209
	private bool preserveSalesData;

	// Token: 0x04002012 RID: 8210
	private static global::ItemDefinition _scrapItem = null;

	// Token: 0x04002013 RID: 8211
	private TimeSince lastHourCheck;

	// Token: 0x0200038E RID: 910
	public class SalesData
	{
		// Token: 0x06003588 RID: 13704 RVA: 0x001542C4 File Offset: 0x001524C4
		public double GetAverageSalesPerInterval()
		{
			if (this.TotalSales == 0UL || this.TotalIntervals == 0UL)
			{
				return 0.0;
			}
			return this.TotalSales / this.TotalIntervals;
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x001542F4 File Offset: 0x001524F4
		public void RecordSale(int count)
		{
			this.SoldThisInterval += (ulong)((long)count);
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x00154308 File Offset: 0x00152508
		public void ProcessEndOfInterval()
		{
			double averageSalesPerInterval = this.GetAverageSalesPerInterval();
			bool flag = this.TotalIntervals == 0UL;
			this.TotalSales += this.SoldThisInterval;
			this.TotalIntervals += 1UL;
			this.SoldThisInterval = 0UL;
			float num;
			if (this.GetAverageSalesPerInterval() <= averageSalesPerInterval || flag)
			{
				num = -global::NPCVendingMachine.PriceDecreaseAmount;
			}
			else
			{
				num = global::NPCVendingMachine.PriceIncreaseAmount;
			}
			if (this.IsForReceivedCurrency)
			{
				this.CurrentMultiplier -= num;
			}
			else
			{
				this.CurrentMultiplier += num;
			}
			this.CurrentMultiplier = Mathf.Clamp(this.CurrentMultiplier, global::NPCVendingMachine.MinimumPriceMultiplier, global::NPCVendingMachine.MaximumPriceMultiplier);
		}

		// Token: 0x04002014 RID: 8212
		public ulong TotalSales;

		// Token: 0x04002015 RID: 8213
		public ulong TotalIntervals;

		// Token: 0x04002016 RID: 8214
		public ulong SoldThisInterval;

		// Token: 0x04002017 RID: 8215
		public float CurrentMultiplier;

		// Token: 0x04002018 RID: 8216
		public bool IsForReceivedCurrency;
	}
}
