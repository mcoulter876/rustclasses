using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001957 RID: 6487
	public class UI_SteamInventory : UI_Page
	{
		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06009427 RID: 37927 RVA: 0x00349FB0 File Offset: 0x003481B0
		public static UI_SteamInventoryCrafting Crafting
		{
			get
			{
				UI_SteamInventory instance = UI_SteamInventory.Instance;
				if (instance == null)
				{
					return null;
				}
				return instance.crafting;
			}
		}

		// Token: 0x04008ED5 RID: 36565
		public static UI_SteamInventory Instance;

		// Token: 0x04008ED6 RID: 36566
		[SerializeField]
		private global::FlexVirtualScroll virtualScrollFlex;

		// Token: 0x04008ED7 RID: 36567
		[SerializeField]
		[Space]
		private UI_SteamInventoryCrafting crafting;

		// Token: 0x04008ED8 RID: 36568
		[SerializeField]
		private UI_SteamInventoryItem inventoryItemPrefab;

		// Token: 0x04008ED9 RID: 36569
		[SerializeField]
		private RectTransform inventoryItemParent;

		// Token: 0x04008EDA RID: 36570
		[Space]
		public GameObject loadingOverlay;

		// Token: 0x04008EDB RID: 36571
		[SerializeField]
		private UI_StoreTakeover takeovers;

		// Token: 0x04008EDC RID: 36572
		[SerializeField]
		private RustButton refreshButton;

		// Token: 0x04008EDD RID: 36573
		[SerializeField]
		private RustInput searchBar;
	}
}
