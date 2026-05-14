using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.UI
{
	// Token: 0x02001914 RID: 6420
	public class SteamInventoryManager : SingletonComponent<SteamInventoryManager>
	{
		// Token: 0x04008D50 RID: 36176
		public GameObject inventoryItemPrefab;

		// Token: 0x04008D51 RID: 36177
		public GameObject inventoryCanvas;

		// Token: 0x04008D52 RID: 36178
		public GameObject missingItems;

		// Token: 0x04008D53 RID: 36179
		public SteamInventoryCrafting CraftControl;

		// Token: 0x04008D54 RID: 36180
		public List<GameObject> items;

		// Token: 0x04008D55 RID: 36181
		public GameObject LoadingOverlay;
	}
}
