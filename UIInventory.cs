using System;
using Rust.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001150 RID: 4432
public class UIInventory : SingletonComponent<global::UIInventory>
{
	// Token: 0x040062EE RID: 25326
	public TextMeshProUGUI PlayerName;

	// Token: 0x040062EF RID: 25327
	public static bool isOpen;

	// Token: 0x040062F0 RID: 25328
	public static float LastOpened;

	// Token: 0x040062F1 RID: 25329
	public VerticalLayoutGroup rightContents;

	// Token: 0x040062F2 RID: 25330
	public GameObject QuickCraft;

	// Token: 0x040062F3 RID: 25331
	public Transform InventoryIconContainer;

	// Token: 0x040062F4 RID: 25332
	public RustButton ChangelogPanelButton;

	// Token: 0x040062F5 RID: 25333
	public global::ContactsPanel contactsPanel;

	// Token: 0x040062F6 RID: 25334
	public GameObject backpackSlot;

	// Token: 0x040062F7 RID: 25335
	public global::UnderwearSkinPicker underwearSkinPicker;
}
