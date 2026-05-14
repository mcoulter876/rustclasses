using System;
using Rust.UI;
using UnityEngine;

// Token: 0x0200106B RID: 4203
public class DemoShotListWidget : SingletonComponent<global::DemoShotListWidget>
{
	// Token: 0x04005CAF RID: 23727
	public global::GameObjectRef ShotListEntry;

	// Token: 0x04005CB0 RID: 23728
	public global::GameObjectRef FolderEntry;

	// Token: 0x04005CB1 RID: 23729
	public Transform ShotListParent;

	// Token: 0x04005CB2 RID: 23730
	public RustInput FolderNameInput;

	// Token: 0x04005CB3 RID: 23731
	public GameObject ShotsRoot;

	// Token: 0x04005CB4 RID: 23732
	public GameObject NoShotsRoot;

	// Token: 0x04005CB5 RID: 23733
	public GameObject TopUpArrow;

	// Token: 0x04005CB6 RID: 23734
	public GameObject TopDownArrow;

	// Token: 0x04005CB7 RID: 23735
	public Canvas DragCanvas;
}
