using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001951 RID: 6481
	public class UI_SteamInventoryCraftingModal : UI_SteamInventoryItemBaseModal
	{
		// Token: 0x04008EA7 RID: 36519
		[SerializeField]
		private UI_SteamInventoryCraftingModal.MaterialGroup woodGroup;

		// Token: 0x04008EA8 RID: 36520
		[SerializeField]
		private UI_SteamInventoryCraftingModal.MaterialGroup metalGroup;

		// Token: 0x04008EA9 RID: 36521
		[SerializeField]
		private UI_SteamInventoryCraftingModal.MaterialGroup clothGroup;

		// Token: 0x04008EAA RID: 36522
		[SerializeField]
		[Space]
		private GameObject craftOK;

		// Token: 0x04008EAB RID: 36523
		[SerializeField]
		private GameObject craftKO;

		// Token: 0x04008EAC RID: 36524
		[SerializeField]
		private UI_SteamInventoryNewItemModal newItemModal;

		// Token: 0x02001952 RID: 6482
		[Serializable]
		public struct MaterialGroup
		{
			// Token: 0x04008EAD RID: 36525
			public GameObject GameObject;

			// Token: 0x04008EAE RID: 36526
			public RustText CountText;

			// Token: 0x04008EAF RID: 36527
			public Image BackgroundImage;
		}
	}
}
