using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001958 RID: 6488
	public class UI_SteamInventoryCrafting : MonoBehaviour
	{
		// Token: 0x04008EDE RID: 36574
		[SerializeField]
		private RustText clothAmountText;

		// Token: 0x04008EDF RID: 36575
		[SerializeField]
		private RustText woodAmountText;

		// Token: 0x04008EE0 RID: 36576
		[SerializeField]
		private RustText metalAmountText;

		// Token: 0x04008EE1 RID: 36577
		[Space]
		[SerializeField]
		private GameObject craftingLoading;

		// Token: 0x04008EE2 RID: 36578
		[SerializeField]
		private CanvasGroup craftingButtonParent;

		// Token: 0x04008EE3 RID: 36579
		[SerializeField]
		private GameObject craftingButtonPrefab;

		// Token: 0x04008EE4 RID: 36580
		[SerializeField]
		public UI_SteamInventoryNewItemModal newItemModal;

		// Token: 0x04008EE5 RID: 36581
		[SerializeField]
		private UI_SteamInventoryCraftingModal craftingModal;

		// Token: 0x04008EE6 RID: 36582
		[SerializeField]
		[Space]
		private UI_SteamInventoryPlayerItemModal bagOpeningModal;

		// Token: 0x04008EE7 RID: 36583
		[SerializeField]
		private UI_SteamInventoryPlayerItemModal playerItemModal;

		// Token: 0x04008EE8 RID: 36584
		[SerializeField]
		private UI_Popup deleteWarningPopup;

		// Token: 0x04008EE9 RID: 36585
		[SerializeField]
		private UI_Popup craftingWarningPopup;
	}
}
