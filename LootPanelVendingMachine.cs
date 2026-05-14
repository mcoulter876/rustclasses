using System;
using UnityEngine;

// Token: 0x02000392 RID: 914
public class LootPanelVendingMachine : global::LootPanel, global::IVendingMachineInterface
{
	// Token: 0x0400202A RID: 8234
	public global::GameObjectRef sellOrderPrefab;

	// Token: 0x0400202B RID: 8235
	public GameObject sellOrderContainer;

	// Token: 0x0400202C RID: 8236
	public GameObject busyOverlayPrefab;

	// Token: 0x0400202D RID: 8237
	private GameObject busyOverlayInstance;
}
