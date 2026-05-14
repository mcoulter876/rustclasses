using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001074 RID: 4212
public class BlackjackScreenCardUI : FacepunchBehaviour
{
	// Token: 0x04005CFE RID: 23806
	[SerializeField]
	private CanvasGroup baseCanvas;

	// Token: 0x04005CFF RID: 23807
	[SerializeField]
	private CanvasGroup cardFront;

	// Token: 0x04005D00 RID: 23808
	[SerializeField]
	private CanvasGroup cardBack;

	// Token: 0x04005D01 RID: 23809
	[SerializeField]
	private Image image;

	// Token: 0x04005D02 RID: 23810
	[SerializeField]
	private RustText text;

	// Token: 0x04005D03 RID: 23811
	[SerializeField]
	private Sprite heartSprite;

	// Token: 0x04005D04 RID: 23812
	[SerializeField]
	private Sprite diamondSprite;

	// Token: 0x04005D05 RID: 23813
	[SerializeField]
	private Sprite spadeSprite;

	// Token: 0x04005D06 RID: 23814
	[SerializeField]
	private Sprite clubSprite;
}
