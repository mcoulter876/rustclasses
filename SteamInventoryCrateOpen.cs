using System;
using TMPro;
using UnityEngine;

namespace Rust.UI
{
	// Token: 0x02001911 RID: 6417
	public class SteamInventoryCrateOpen : MonoBehaviour
	{
		// Token: 0x04008D45 RID: 36165
		public TextMeshProUGUI Name;

		// Token: 0x04008D46 RID: 36166
		public TextMeshProUGUI Requirements;

		// Token: 0x04008D47 RID: 36167
		public TextMeshProUGUI Label;

		// Token: 0x04008D48 RID: 36168
		public HttpImage IconImage;

		// Token: 0x04008D49 RID: 36169
		public GameObject ErrorPanel;

		// Token: 0x04008D4A RID: 36170
		public TextMeshProUGUI ErrorText;

		// Token: 0x04008D4B RID: 36171
		public GameObject CraftButton;

		// Token: 0x04008D4C RID: 36172
		public GameObject ProgressPanel;

		// Token: 0x04008D4D RID: 36173
		public SteamInventoryNewItem NewItemModal;
	}
}
