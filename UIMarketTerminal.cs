using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020003F0 RID: 1008
public class UIMarketTerminal : global::UIDialog, global::IVendingMachineInterface
{
	// Token: 0x0400223E RID: 8766
	public static readonly Translate.Phrase PendingDeliveryPluralPhrase = new Translate.Phrase("market.pending_delivery.plural", "Waiting for {n} deliveries...");

	// Token: 0x0400223F RID: 8767
	public static readonly Translate.Phrase PendingDeliverySingularPhrase = new Translate.Phrase("market.pending_delivery.singular", "Waiting for delivery...");

	// Token: 0x04002240 RID: 8768
	public Canvas canvas;

	// Token: 0x04002241 RID: 8769
	public global::MapView mapView;

	// Token: 0x04002242 RID: 8770
	public RectTransform shopDetailsPanel;

	// Token: 0x04002243 RID: 8771
	public float shopDetailsMargin = 16f;

	// Token: 0x04002244 RID: 8772
	public float easeDuration = 0.2f;

	// Token: 0x04002245 RID: 8773
	public LeanTweenType easeType = LeanTweenType.linear;

	// Token: 0x04002246 RID: 8774
	public global::TmProEmojiRedirector shopName;

	// Token: 0x04002247 RID: 8775
	public GameObject shopOrderingPanel;

	// Token: 0x04002248 RID: 8776
	public RectTransform sellOrderContainer;

	// Token: 0x04002249 RID: 8777
	public global::GameObjectRef sellOrderPrefab;

	// Token: 0x0400224A RID: 8778
	public global::VirtualItemIcon deliveryFeeIcon;

	// Token: 0x0400224B RID: 8779
	public GameObject deliveryFeeCantAffordIndicator;

	// Token: 0x0400224C RID: 8780
	public GameObject inventoryFullIndicator;

	// Token: 0x0400224D RID: 8781
	public GameObject notEligiblePanel;

	// Token: 0x0400224E RID: 8782
	public GameObject pendingDeliveryPanel;

	// Token: 0x0400224F RID: 8783
	public RustText pendingDeliveryLabel;

	// Token: 0x04002250 RID: 8784
	public RectTransform itemNoticesContainer;

	// Token: 0x04002251 RID: 8785
	public global::GameObjectRef itemRemovedPrefab;

	// Token: 0x04002252 RID: 8786
	public global::GameObjectRef itemPendingPrefab;

	// Token: 0x04002253 RID: 8787
	public global::GameObjectRef itemAddedPrefab;

	// Token: 0x04002254 RID: 8788
	public CanvasGroup gettingStartedTip;

	// Token: 0x04002255 RID: 8789
	public global::SoundDefinition buyItemSoundDef;

	// Token: 0x04002256 RID: 8790
	public global::SoundDefinition buttonPressSoundDef;
}
