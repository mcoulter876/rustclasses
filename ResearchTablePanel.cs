using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001143 RID: 4419
public class ResearchTablePanel : global::LootPanel
{
	// Token: 0x0400629E RID: 25246
	public Button researchButton;

	// Token: 0x0400629F RID: 25247
	public RustText timerText;

	// Token: 0x040062A0 RID: 25248
	public GameObject itemDescNoItem;

	// Token: 0x040062A1 RID: 25249
	public GameObject itemDescTooBroken;

	// Token: 0x040062A2 RID: 25250
	public GameObject itemDescNotResearchable;

	// Token: 0x040062A3 RID: 25251
	public GameObject itemDescTooMany;

	// Token: 0x040062A4 RID: 25252
	public GameObject itemTakeBlueprint;

	// Token: 0x040062A5 RID: 25253
	public GameObject itemDescAlreadyResearched;

	// Token: 0x040062A6 RID: 25254
	public GameObject itemDescDefaultBlueprint;

	// Token: 0x040062A7 RID: 25255
	public GameObject itemDescDlcNotOwned;

	// Token: 0x040062A8 RID: 25256
	public RustText researchCostText;

	// Token: 0x040062A9 RID: 25257
	public RustText dlcNotOwnedText;

	// Token: 0x040062AA RID: 25258
	public global::ItemIcon scrapIcon;

	// Token: 0x040062AB RID: 25259
	[NonSerialized]
	public bool wasResearching;

	// Token: 0x040062AC RID: 25260
	public GameObject[] workbenchReqs;
}
