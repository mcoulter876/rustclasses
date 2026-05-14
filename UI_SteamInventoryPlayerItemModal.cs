using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001956 RID: 6486
	public class UI_SteamInventoryPlayerItemModal : UI_SteamInventoryItemBaseModal
	{
		// Token: 0x04008ECC RID: 36556
		[SerializeField]
		[Header("Breakdown")]
		private GameObject breakdownGroup;

		// Token: 0x04008ECD RID: 36557
		[SerializeField]
		private GameObject notScrappableGroup;

		// Token: 0x04008ECE RID: 36558
		[SerializeField]
		protected UI_SteamInventoryCraftingModal.MaterialGroup woodGroup;

		// Token: 0x04008ECF RID: 36559
		[SerializeField]
		protected UI_SteamInventoryCraftingModal.MaterialGroup metalGroup;

		// Token: 0x04008ED0 RID: 36560
		[SerializeField]
		protected UI_SteamInventoryCraftingModal.MaterialGroup clothGroup;

		// Token: 0x04008ED1 RID: 36561
		[SerializeField]
		[Header("Breakdown Controls")]
		private GameObject breakdownButtonGroup;

		// Token: 0x04008ED2 RID: 36562
		[SerializeField]
		private GameObject cantBreakdownButtonGroup;

		// Token: 0x04008ED3 RID: 36563
		[SerializeField]
		private GameObject deleteButtonGroup;

		// Token: 0x04008ED4 RID: 36564
		[SerializeField]
		private RustText cantBreakdownReasonText;
	}
}
