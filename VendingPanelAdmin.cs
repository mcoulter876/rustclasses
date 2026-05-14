using System;
using TMPro;
using UnityEngine;

// Token: 0x02000396 RID: 918
public class VendingPanelAdmin : global::UIDialog
{
	// Token: 0x04002045 RID: 8261
	public global::GameObjectRef statsPanelRef;

	// Token: 0x04002046 RID: 8262
	public global::AddSellOrderManager sellOrderManager;

	// Token: 0x04002047 RID: 8263
	public global::EmojiGallery emojiGallery;

	// Token: 0x04002048 RID: 8264
	public GameObject sellOrderAdminContainer;

	// Token: 0x04002049 RID: 8265
	public GameObject sellOrderAdminPrefab;

	// Token: 0x0400204A RID: 8266
	public TMP_InputField storeNameInputField;

	// Token: 0x0400204B RID: 8267
	[Header("Drone Prediction")]
	public global::DeliveryDroneConfig predictionConfig;

	// Token: 0x0400204C RID: 8268
	public GameObject droneAccessible;

	// Token: 0x0400204D RID: 8269
	public GameObject droneInaccessible;
}
