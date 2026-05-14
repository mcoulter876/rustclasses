using System;
using UnityEngine;

namespace Rust.UI.MainMenu.Workshop
{
	// Token: 0x020019A3 RID: 6563
	public class UI_WorkshopItemList : MonoBehaviour
	{
		// Token: 0x040090BF RID: 37055
		[SerializeField]
		private RustButton previousPageButton;

		// Token: 0x040090C0 RID: 37056
		[SerializeField]
		private RustButton nextPageButton;

		// Token: 0x040090C1 RID: 37057
		[SerializeField]
		private UI_WorkshopItemButton itemPrefab;

		// Token: 0x040090C2 RID: 37058
		[SerializeField]
		private UI_WorkshopItemButton myItemPrefab;

		// Token: 0x040090C3 RID: 37059
		[SerializeField]
		private Transform itemsParent;

		// Token: 0x040090C4 RID: 37060
		[SerializeField]
		private RustText pageInfoText;

		// Token: 0x040090C5 RID: 37061
		[SerializeField]
		private Dropdown itemTypeSelector;
	}
}
