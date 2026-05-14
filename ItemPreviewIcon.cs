using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200111A RID: 4378
public class ItemPreviewIcon : global::BaseMonoBehaviour, global::IInventoryChanged, global::IItemAmountChanged, global::IItemIconChanged
{
	// Token: 0x040061B8 RID: 25016
	public global::ItemContainerSource containerSource;

	// Token: 0x040061B9 RID: 25017
	[Range(0f, 64f)]
	public int slot;

	// Token: 0x040061BA RID: 25018
	public bool setSlotFromSiblingIndex = true;

	// Token: 0x040061BB RID: 25019
	public CanvasGroup iconContents;

	// Token: 0x040061BC RID: 25020
	public Image iconImage;

	// Token: 0x040061BD RID: 25021
	public Text amountText;

	// Token: 0x040061BE RID: 25022
	[NonSerialized]
	public global::Item item;
}
