using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020003DA RID: 986
public class EggHuntNote : MonoBehaviour, IClientComponent
{
	// Token: 0x040021DF RID: 8671
	public Canvas canvas;

	// Token: 0x040021E0 RID: 8672
	public CanvasGroup mainGroup;

	// Token: 0x040021E1 RID: 8673
	public CanvasGroup timerGroup;

	// Token: 0x040021E2 RID: 8674
	public RustText timerText;

	// Token: 0x040021E3 RID: 8675
	public static readonly Translate.Phrase startsInPhrase = new Translate.Phrase("egghunt.start", "Starts in: {0}");
}
