using System;
using Facepunch.Flexbox;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001987 RID: 6535
	public class UI_StoreCartButtonAnimation : global::BaseMonoBehaviour
	{
		// Token: 0x04008FE9 RID: 36841
		[SerializeField]
		private CanvasGroup loading;

		// Token: 0x04008FEA RID: 36842
		[SerializeField]
		private GameObject addToCartGroup;

		// Token: 0x04008FEB RID: 36843
		[Space]
		[SerializeField]
		private FlexElement inCartGroup;

		// Token: 0x04008FEC RID: 36844
		[SerializeField]
		private FlexElement inCartTextParent;

		// Token: 0x04008FED RID: 36845
		[SerializeField]
		private RustFlexText inCartText;

		// Token: 0x04008FEE RID: 36846
		[SerializeField]
		private FlexGraphicTransform inCartIcon;
	}
}
