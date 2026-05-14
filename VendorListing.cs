using System;
using Facepunch.Flexbox;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010E2 RID: 4322
public class VendorListing : FacepunchBehaviour
{
	// Token: 0x04006040 RID: 24640
	public Image panelBacking;

	// Token: 0x04006041 RID: 24641
	[Header("Text")]
	public RustText AvailableText;

	// Token: 0x04006042 RID: 24642
	public RustText CostText;

	// Token: 0x04006043 RID: 24643
	public RustText AvailableAmount;

	// Token: 0x04006044 RID: 24644
	public RustText CostAmount;

	// Token: 0x04006045 RID: 24645
	public RustText InStockAmount;

	// Token: 0x04006046 RID: 24646
	public RustText InStockText;

	// Token: 0x04006047 RID: 24647
	public global::VendingPriceMultiplierWidget PriceMultiplier;

	// Token: 0x04006048 RID: 24648
	public global::VendingPriceMultiplierWidget RecievedCurrencyMultiplier;

	// Token: 0x04006049 RID: 24649
	[Header("Icons")]
	public global::VirtualItemIcon AvaliableIcon;

	// Token: 0x0400604A RID: 24650
	public global::VirtualItemIcon CostIcon;

	// Token: 0x0400604B RID: 24651
	[Header("Tooltips")]
	public global::Tooltip avaliableIconTooltip;

	// Token: 0x0400604C RID: 24652
	public global::Tooltip costIconTooltip;

	// Token: 0x0400604D RID: 24653
	[SerializeField]
	private FlexTransition transition;

	// Token: 0x0400604E RID: 24654
	public static Translate.Phrase inStockPhrase = new Translate.Phrase("vendor_in_stock", "In Stock");

	// Token: 0x0400604F RID: 24655
	public static Translate.Phrase outOfStockPhrase = new Translate.Phrase("vendor_out_stock", "Sold Out");

	// Token: 0x04006050 RID: 24656
	public static Translate.Phrase attachmentsPhrase = new Translate.Phrase("vendor_attachments", "Attachments");

	// Token: 0x04006051 RID: 24657
	public static Translate.Phrase ammoPhrase = new Translate.Phrase("vendor_ammo", "Ammo");
}
