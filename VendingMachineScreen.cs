using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200039A RID: 922
public class VendingMachineScreen : MonoBehaviour, global::INotifyLOD, IClientComponent
{
	// Token: 0x04002069 RID: 8297
	public RawImage largeIcon;

	// Token: 0x0400206A RID: 8298
	public RawImage blueprintIcon;

	// Token: 0x0400206B RID: 8299
	public Text mainText;

	// Token: 0x0400206C RID: 8300
	public Text lowerText;

	// Token: 0x0400206D RID: 8301
	public Text centerText;

	// Token: 0x0400206E RID: 8302
	public RawImage smallIcon;

	// Token: 0x0400206F RID: 8303
	public global::VendingMachine vendingMachine;

	// Token: 0x04002070 RID: 8304
	public Sprite outOfStockSprite;

	// Token: 0x04002071 RID: 8305
	public Renderer fadeoutMesh;

	// Token: 0x04002072 RID: 8306
	public CanvasGroup screenCanvas;

	// Token: 0x04002073 RID: 8307
	public Renderer light1;

	// Token: 0x04002074 RID: 8308
	public Renderer light2;

	// Token: 0x04002075 RID: 8309
	public bool isUpdatedWithNotifySystem;

	// Token: 0x0200039B RID: 923
	public enum vmScreenState
	{
		// Token: 0x04002077 RID: 8311
		ItemScroll,
		// Token: 0x04002078 RID: 8312
		Vending,
		// Token: 0x04002079 RID: 8313
		Message,
		// Token: 0x0400207A RID: 8314
		ShopName,
		// Token: 0x0400207B RID: 8315
		OutOfStock
	}
}
