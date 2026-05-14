using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02000A2B RID: 2603
public class IndustrialFilterDialog : global::UIDialog
{
	// Token: 0x040040AF RID: 16559
	public global::GameObjectRef ItemPrefab;

	// Token: 0x040040B0 RID: 16560
	public Transform ItemParent;

	// Token: 0x040040B1 RID: 16561
	public GameObject ItemSearchParent;

	// Token: 0x040040B2 RID: 16562
	public global::ItemSearchEntry ItemSearchEntryPrefab;

	// Token: 0x040040B3 RID: 16563
	public GameObject NoItemsPrompt;

	// Token: 0x040040B4 RID: 16564
	public Dropdown FilterModeDropdown;

	// Token: 0x040040B5 RID: 16565
	public GameObject[] FilterModeExplanations;

	// Token: 0x040040B6 RID: 16566
	public GameObject FilterModeBlocker;

	// Token: 0x040040B7 RID: 16567
	public RustText FilterCountText;

	// Token: 0x040040B8 RID: 16568
	public GameObject BufferRoot;

	// Token: 0x040040B9 RID: 16569
	public global::GameObjectRef BufferItemPrefab;

	// Token: 0x040040BA RID: 16570
	public Transform BufferTransform;

	// Token: 0x040040BB RID: 16571
	public RustButton PasteButton;

	// Token: 0x040040BC RID: 16572
	public GameObject[] RegularCopyPasteButtons;

	// Token: 0x040040BD RID: 16573
	public GameObject[] JsonCopyPasteButtons;

	// Token: 0x040040BE RID: 16574
	public bool closeWhenClicked;

	// Token: 0x040040BF RID: 16575
	public int count = 20;
}
