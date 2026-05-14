using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02000397 RID: 919
public class VendingPanelAdminStats : global::UIDialog
{
	// Token: 0x0400204E RID: 8270
	[Header("References")]
	public Transform Feed;

	// Token: 0x0400204F RID: 8271
	public global::TmProEmojiRedirector ShopName;

	// Token: 0x04002050 RID: 8272
	public Dropdown TimeDropdown;

	// Token: 0x04002051 RID: 8273
	public RustButton[] CategoryButtons;

	// Token: 0x04002052 RID: 8274
	public RustText TotalSalesLabel;

	// Token: 0x04002053 RID: 8275
	public RustText TotalSalesValue;

	// Token: 0x04002054 RID: 8276
	public RustText PeakSaleHourLabel;

	// Token: 0x04002055 RID: 8277
	public RustText PeakSaleHourValue;

	// Token: 0x04002056 RID: 8278
	public RustText UniqueCustomersLabel;

	// Token: 0x04002057 RID: 8279
	public RustText UniqueCustomersValue;

	// Token: 0x04002058 RID: 8280
	public RustText RepeatCustomersLabel;

	// Token: 0x04002059 RID: 8281
	public RustText RepeatCustomersValue;

	// Token: 0x0400205A RID: 8282
	public RustText BestCustomerLabel;

	// Token: 0x0400205B RID: 8283
	public RustText BestCustomerValue;

	// Token: 0x0400205C RID: 8284
	[Header("Prefabs")]
	public global::GameObjectRef FeedEntryPrefab;

	// Token: 0x0400205D RID: 8285
	public global::GameObjectRef SingleEntryPrefab;

	// Token: 0x0400205E RID: 8286
	public global::GameObjectRef EmptyFeedEntryPrefab;
}
