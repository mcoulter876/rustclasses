using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x020008C0 RID: 2240
public class VendingMachineMapMarker : global::MapMarker
{
	// Token: 0x06004BA2 RID: 19362 RVA: 0x001B9518 File Offset: 0x001B7718
	public void SetVendingMachine(global::VendingMachine vm, string shopName)
	{
		vm == null;
		this.server_vendingMachine = vm;
		this.markerShopName = shopName;
		if (!base.IsInvoking(new Action(this.TryUpdatePosition)))
		{
			base.InvokeRandomized(new Action(this.TryUpdatePosition), 30f, 30f, 10f);
		}
	}

	// Token: 0x06004BA3 RID: 19363 RVA: 0x001B9570 File Offset: 0x001B7770
	public void TryUpdatePosition()
	{
		if (this.server_vendingMachine != null && this.server_vendingMachine.GetParentEntity() != null)
		{
			base.transform.position = this.server_vendingMachine.transform.position;
			try
			{
				this.syncPosition = true;
				base.NetworkPositionTick();
			}
			finally
			{
				this.syncPosition = false;
			}
		}
	}

	// Token: 0x06004BA4 RID: 19364 RVA: 0x001B95E0 File Offset: 0x001B77E0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.vendingMachine = Pool.Get<ProtoBuf.VendingMachine>();
		info.msg.vendingMachine.shopName = this.markerShopName;
		if (this.server_vendingMachine != null)
		{
			global::NPCVendingMachine npcvendingMachine = this.server_vendingMachine as global::NPCVendingMachine;
			if (npcvendingMachine != null && npcvendingMachine.IsLocalized)
			{
				info.msg.vendingMachine.translationToken = npcvendingMachine.GetTranslationToken();
			}
			info.msg.vendingMachine.networkID = this.server_vendingMachine.net.ID;
			info.msg.vendingMachine.droneAccessible = this.server_vendingMachine.IsDroneAccessible();
			info.msg.vendingMachine.sellOrderContainer = this.server_vendingMachine.sellOrders.Copy();
			info.msg.vendingMachine.sellOrderContainer.sellOrders.RemoveAll(delegate(ProtoBuf.VendingMachine.SellOrder x)
			{
				global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(x.itemToSellID);
				return !global::ItemManager.FindItemDefinition(x.currencyID).IsAllowed(this.server_vendingMachine.CurrentEraRestriction) || !itemDefinition.IsAllowed(this.server_vendingMachine.CurrentEraRestriction);
			});
		}
	}

	// Token: 0x06004BA5 RID: 19365 RVA: 0x001B96DC File Offset: 0x001B78DC
	public override AppMarker GetAppMarkerData()
	{
		AppMarker appMarkerData = base.GetAppMarkerData();
		appMarkerData.name = (this.markerShopName ?? "");
		appMarkerData.outOfStock = !base.HasFlag(global::BaseEntity.Flags.Busy);
		if (this.server_vendingMachine != null)
		{
			appMarkerData.sellOrders = Pool.Get<List<AppMarker.SellOrder>>();
			foreach (ProtoBuf.VendingMachine.SellOrder sellOrder in this.server_vendingMachine.sellOrders.sellOrders)
			{
				if (this.server_vendingMachine.CanSellOrBuyItem(sellOrder.itemToSellID, sellOrder.currencyID))
				{
					AppMarker.SellOrder sellOrder2 = Pool.Get<AppMarker.SellOrder>();
					sellOrder2.itemId = sellOrder.itemToSellID;
					sellOrder2.quantity = sellOrder.itemToSellAmount;
					sellOrder2.currencyId = sellOrder.currencyID;
					sellOrder2.costPerItem = sellOrder.currencyAmountPerItem;
					sellOrder2.amountInStock = sellOrder.inStock;
					sellOrder2.itemIsBlueprint = sellOrder.itemToSellIsBP;
					sellOrder2.currencyIsBlueprint = sellOrder.currencyIsBP;
					sellOrder2.itemCondition = sellOrder.itemCondition;
					sellOrder2.itemConditionMax = sellOrder.itemConditionMax;
					sellOrder2.priceMultiplier = sellOrder.priceMultiplier;
					appMarkerData.sellOrders.Add(sellOrder2);
				}
			}
		}
		return appMarkerData;
	}

	// Token: 0x0400384A RID: 14410
	public string markerShopName;

	// Token: 0x0400384B RID: 14411
	public global::VendingMachine server_vendingMachine;

	// Token: 0x0400384C RID: 14412
	public ProtoBuf.VendingMachine client_vendingMachine;

	// Token: 0x0400384D RID: 14413
	[NonSerialized]
	public NetworkableId client_vendingMachineNetworkID;

	// Token: 0x0400384E RID: 14414
	public global::GameObjectRef clusterMarkerObj;

	// Token: 0x0400384F RID: 14415
	private global::UIMapVendingMachineMarker myUIMarker;

	// Token: 0x04003850 RID: 14416
	private RectTransform markerTransform;
}
