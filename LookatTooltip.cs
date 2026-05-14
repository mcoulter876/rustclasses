using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001176 RID: 4470
public class LookatTooltip : MonoBehaviour
{
	// Token: 0x040063EE RID: 25582
	public static bool Enabled = true;

	// Token: 0x040063EF RID: 25583
	[NonSerialized]
	public global::BaseEntity currentlyLookingAt;

	// Token: 0x040063F0 RID: 25584
	public RustText textLabel;

	// Token: 0x040063F1 RID: 25585
	public RustText moreOptionsLabel;

	// Token: 0x040063F2 RID: 25586
	public Image icon;

	// Token: 0x040063F3 RID: 25587
	public Translate.Phrase moreOptionsDefaultPhrase;

	// Token: 0x040063F4 RID: 25588
	public CanvasGroup canvasGroup;

	// Token: 0x040063F5 RID: 25589
	public CanvasGroup infoGroup;

	// Token: 0x040063F6 RID: 25590
	public CanvasGroup minimiseGroup;

	// Token: 0x040063F7 RID: 25591
	[ClientVar(Saved = true, Help = "Changes the interaction crosshair visuals (0 = default, 1 = no texts, 2 = no texts and no icon)")]
	public static int crosshairMode = 0;
}
