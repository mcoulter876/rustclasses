using System;
using System.Collections.Generic;
using Rust.UI;
using UnityEngine;

// Token: 0x02001142 RID: 4418
public class RepairBenchPanel : global::LootPanel
{
	// Token: 0x0400628F RID: 25231
	public RustText infoText;

	// Token: 0x04006290 RID: 25232
	public GameObject repairButton;

	// Token: 0x04006291 RID: 25233
	public GameObject skinLinkButton;

	// Token: 0x04006292 RID: 25234
	public Color gotColor;

	// Token: 0x04006293 RID: 25235
	public Color notGotColor;

	// Token: 0x04006294 RID: 25236
	public Color skinColour;

	// Token: 0x04006295 RID: 25237
	public Translate.Phrase phraseEmpty;

	// Token: 0x04006296 RID: 25238
	public Translate.Phrase phraseNotRepairable;

	// Token: 0x04006297 RID: 25239
	public Translate.Phrase phraseRepairNotNeeded;

	// Token: 0x04006298 RID: 25240
	public Translate.Phrase phraseNoBlueprint;

	// Token: 0x04006299 RID: 25241
	public GameObject skinsPanel;

	// Token: 0x0400629A RID: 25242
	public GameObject changeSkinDialog;

	// Token: 0x0400629B RID: 25243
	public global::IconSkinPicker picker;

	// Token: 0x0400629C RID: 25244
	public GameObject costIconsParent;

	// Token: 0x0400629D RID: 25245
	public List<global::VirtualItemIcon> costIcons;
}
