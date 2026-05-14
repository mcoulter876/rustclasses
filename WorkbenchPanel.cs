using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200115C RID: 4444
public class WorkbenchPanel : global::LootPanel, global::IInventoryChanged
{
	// Token: 0x04006343 RID: 25411
	public GameObject openTechTreeButton;

	// Token: 0x04006344 RID: 25412
	public Text timerText;

	// Token: 0x04006345 RID: 25413
	public Text costText;

	// Token: 0x04006346 RID: 25414
	public GameObject expermentCostParent;

	// Token: 0x04006347 RID: 25415
	public GameObject controlsParent;

	// Token: 0x04006348 RID: 25416
	public GameObject allUnlockedNotification;

	// Token: 0x04006349 RID: 25417
	public GameObject informationParent;

	// Token: 0x0400634A RID: 25418
	public GameObject cycleIcon;

	// Token: 0x0400634B RID: 25419
	public global::GameObjectRef techTreeDialog;
}
