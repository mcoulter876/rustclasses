using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02000BE8 RID: 3048
public class RockPaperScissorsDialog : SingletonComponent<global::RockPaperScissorsDialog>
{
	// Token: 0x040047F7 RID: 18423
	public Canvas Canvas;

	// Token: 0x040047F8 RID: 18424
	public RustText[] InputTexts;

	// Token: 0x040047F9 RID: 18425
	public RustSlider TimerBar;

	// Token: 0x040047FA RID: 18426
	public GameObject ActiveRoot;

	// Token: 0x040047FB RID: 18427
	public GameObject[] MadeSelection;
}
