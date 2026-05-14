using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001122 RID: 4386
public class LootPanel : MonoBehaviour
{
	// Token: 0x040061D5 RID: 25045
	public Text Title;

	// Token: 0x040061D6 RID: 25046
	public RustText TitleText;

	// Token: 0x040061D7 RID: 25047
	public bool hideInvalidIcons;

	// Token: 0x040061D8 RID: 25048
	[Tooltip("Only needed if hideInvalidIcons is true")]
	public CanvasGroup canvasGroup;

	// Token: 0x040061D9 RID: 25049
	public global::SortingControls sortingControls;

	// Token: 0x02001123 RID: 4387
	public interface IHasLootPanel
	{
		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06006BEC RID: 27628
		Translate.Phrase LootPanelTitle { get; }
	}
}
