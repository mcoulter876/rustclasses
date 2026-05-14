using System;
using Facepunch.Flexbox;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000395 RID: 917
public class FeedEntry : FacepunchBehaviour
{
	// Token: 0x04002039 RID: 8249
	[Header("References")]
	public FlexElement Element;

	// Token: 0x0400203A RID: 8250
	[SerializeField]
	private FlexTransition transition;

	// Token: 0x0400203B RID: 8251
	public RectTransform TimeElement;

	// Token: 0x0400203C RID: 8252
	[Header("Text")]
	public RustText IndexText;

	// Token: 0x0400203D RID: 8253
	public RustText SoldText;

	// Token: 0x0400203E RID: 8254
	public RustText EarnedText;

	// Token: 0x0400203F RID: 8255
	[Header("Icons")]
	public Image IndexBacking;

	// Token: 0x04002040 RID: 8256
	public global::VirtualItemIcon SoldIcon;

	// Token: 0x04002041 RID: 8257
	public global::VirtualItemIcon EarnedIcon;

	// Token: 0x04002042 RID: 8258
	[Header("Tooltips")]
	public global::Tooltip SoldIconTooltip;

	// Token: 0x04002043 RID: 8259
	public global::Tooltip EarnedIconTooltip;

	// Token: 0x04002044 RID: 8260
	public global::Tooltip TimeTooltip;
}
