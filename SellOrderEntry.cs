using System;
using UnityEngine;

// Token: 0x02000394 RID: 916
public class SellOrderEntry : MonoBehaviour, global::IInventoryChanged
{
	// Token: 0x0400202E RID: 8238
	public global::VirtualItemIcon MerchandiseIcon;

	// Token: 0x0400202F RID: 8239
	public global::VirtualItemIcon CurrencyIcon;

	// Token: 0x04002030 RID: 8240
	private global::ItemDefinition merchandiseInfo;

	// Token: 0x04002031 RID: 8241
	private global::ItemDefinition currencyInfo;

	// Token: 0x04002032 RID: 8242
	public GameObject buyButton;

	// Token: 0x04002033 RID: 8243
	public GameObject cantaffordNotification;

	// Token: 0x04002034 RID: 8244
	public GameObject outOfStockNotification;

	// Token: 0x04002035 RID: 8245
	private global::IVendingMachineInterface vendingPanel;

	// Token: 0x04002036 RID: 8246
	public global::UIIntegerEntry intEntry;

	// Token: 0x04002037 RID: 8247
	public global::VendingPriceMultiplierWidget priceMultiplier;

	// Token: 0x04002038 RID: 8248
	public global::VendingPriceMultiplierWidget receivedCurrencyMultiplier;
}
