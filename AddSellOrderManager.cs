using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200038F RID: 911
public class AddSellOrderManager : MonoBehaviour
{
	// Token: 0x04002019 RID: 8217
	public global::VirtualItemIcon sellItemIcon;

	// Token: 0x0400201A RID: 8218
	public global::VirtualItemIcon currencyItemIcon;

	// Token: 0x0400201B RID: 8219
	public GameObject itemSearchParent;

	// Token: 0x0400201C RID: 8220
	public global::ItemSearchEntry itemSearchEntryPrefab;

	// Token: 0x0400201D RID: 8221
	public InputField sellItemInput;

	// Token: 0x0400201E RID: 8222
	public InputField sellItemAmount;

	// Token: 0x0400201F RID: 8223
	public InputField currencyItemInput;

	// Token: 0x04002020 RID: 8224
	public InputField currencyItemAmount;

	// Token: 0x04002021 RID: 8225
	public global::VendingPanelAdmin adminPanel;
}
