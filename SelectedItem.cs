using System;
using System.Collections.Generic;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001145 RID: 4421
public class SelectedItem : SingletonComponent<global::SelectedItem>, global::IInventoryChanged
{
	// Token: 0x040062B5 RID: 25269
	public static readonly Translate.Phrase DropTitle = new Translate.Phrase("drop", "Drop");

	// Token: 0x040062B6 RID: 25270
	public static readonly Translate.Phrase DropDesc = new Translate.Phrase("drop_desc", "");

	// Token: 0x040062B7 RID: 25271
	public Image icon;

	// Token: 0x040062B8 RID: 25272
	public Image iconSplitter;

	// Token: 0x040062B9 RID: 25273
	public RustText title;

	// Token: 0x040062BA RID: 25274
	public RustText description;

	// Token: 0x040062BB RID: 25275
	public GameObject splitPanel;

	// Token: 0x040062BC RID: 25276
	public GameObject itemProtection;

	// Token: 0x040062BD RID: 25277
	public GameObject OwnershipContainer;

	// Token: 0x040062BE RID: 25278
	public global::ItemOwnershipPanel OwnershipItem;

	// Token: 0x040062BF RID: 25279
	private List<global::ItemOwnershipPanel> ownershipPanels = new List<global::ItemOwnershipPanel>();

	// Token: 0x040062C0 RID: 25280
	public GameObject menuOption;

	// Token: 0x040062C1 RID: 25281
	public GameObject optionsParent;

	// Token: 0x040062C2 RID: 25282
	public GameObject innerPanelContainer;
}
