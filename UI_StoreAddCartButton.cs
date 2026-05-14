using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001984 RID: 6532
	public class UI_StoreAddCartButton : ListComponent<UI_StoreAddCartButton>
	{
		// Token: 0x04008FD0 RID: 36816
		[SerializeField]
		private StyleAsset notInCartStyle;

		// Token: 0x04008FD1 RID: 36817
		[SerializeField]
		private StyleAsset inCartStyle;

		// Token: 0x04008FD2 RID: 36818
		[SerializeField]
		private RustButton button;

		// Token: 0x04008FD3 RID: 36819
		[SerializeField]
		private RustText priceText;

		// Token: 0x04008FD4 RID: 36820
		[SerializeField]
		private GameObject discountTag;

		// Token: 0x04008FD5 RID: 36821
		[SerializeField]
		private RustText discountText;

		// Token: 0x04008FD6 RID: 36822
		[SerializeField]
		[Space]
		private Animator animator;

		// Token: 0x04008FD7 RID: 36823
		[SerializeField]
		private UI_StoreCartButtonAnimation animationSequence;

		// Token: 0x04008FD8 RID: 36824
		[SerializeField]
		[Space]
		private Rust.UI.SteamInventoryItem autoInitItem;
	}
}
