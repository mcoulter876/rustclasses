using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001098 RID: 4248
public class TechTreeSelectedNodeUI : MonoBehaviour
{
	// Token: 0x04005E49 RID: 24137
	public RustText selectedTitle;

	// Token: 0x04005E4A RID: 24138
	public RawImage selectedIcon;

	// Token: 0x04005E4B RID: 24139
	public RustText selectedDescription;

	// Token: 0x04005E4C RID: 24140
	public RustText costText;

	// Token: 0x04005E4D RID: 24141
	public RustText craftingCostText;

	// Token: 0x04005E4E RID: 24142
	public GameObject costObject;

	// Token: 0x04005E4F RID: 24143
	public GameObject cantAffordObject;

	// Token: 0x04005E50 RID: 24144
	public GameObject unlockedObject;

	// Token: 0x04005E51 RID: 24145
	public GameObject unlockButton;

	// Token: 0x04005E52 RID: 24146
	public GameObject noPathObject;

	// Token: 0x04005E53 RID: 24147
	public global::TechTreeDialog dialog;

	// Token: 0x04005E54 RID: 24148
	public Color ColorAfford;

	// Token: 0x04005E55 RID: 24149
	public Color ColorCantAfford;

	// Token: 0x04005E56 RID: 24150
	public GameObject totalRequiredRoot;

	// Token: 0x04005E57 RID: 24151
	public RustText totalRequiredText;

	// Token: 0x04005E58 RID: 24152
	public global::ItemInformationPanel[] informationPanels;

	// Token: 0x04005E59 RID: 24153
	public GameObject workbenchTaxRoot;

	// Token: 0x04005E5A RID: 24154
	public RustText workbenchTaxText;

	// Token: 0x04005E5B RID: 24155
	public global::Tooltip workbenchTaxTooltip;
}
