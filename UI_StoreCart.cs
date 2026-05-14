using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001976 RID: 6518
	public class UI_StoreCart : UI_Window
	{
		// Token: 0x04008F96 RID: 36758
		public static readonly Translate.Phrase CartEmptyPhrase = new Translate.Phrase("store.cart", "Cart");

		// Token: 0x04008F97 RID: 36759
		public static readonly Translate.Phrase CartPhrase = new Translate.Phrase("store.cart.items", "Cart ({0})");

		// Token: 0x04008F98 RID: 36760
		[Space]
		[SerializeField]
		private StyleAsset emptyStyle;

		// Token: 0x04008F99 RID: 36761
		[SerializeField]
		private StyleAsset notEmptySyle;

		// Token: 0x04008F9A RID: 36762
		[SerializeField]
		private RustButton cartButton;

		// Token: 0x04008F9B RID: 36763
		[SerializeField]
		private Canvas cartButtonCanvas;

		// Token: 0x04008F9C RID: 36764
		[SerializeField]
		private RustText cartButtonText;

		// Token: 0x04008F9D RID: 36765
		[SerializeField]
		private RustText itemCountText;

		// Token: 0x04008F9E RID: 36766
		[SerializeField]
		private RustText totalValueText;

		// Token: 0x04008F9F RID: 36767
		[SerializeField]
		[Space]
		private RectTransform itemParent;

		// Token: 0x04008FA0 RID: 36768
		[SerializeField]
		private GameObject cartItemPrefab;

		// Token: 0x04008FA1 RID: 36769
		[SerializeField]
		private RustButton checkoutButton;

		// Token: 0x04008FA2 RID: 36770
		[SerializeField]
		private GameObject emptyGroup;

		// Token: 0x04008FA3 RID: 36771
		[SerializeField]
		private GameObject footer;
	}
}
