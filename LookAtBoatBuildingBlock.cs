using System;
using Rust.UI;
using UnityEngine;

// Token: 0x0200116D RID: 4461
public class LookAtBoatBuildingBlock : FacepunchBehaviour
{
	// Token: 0x04006397 RID: 25495
	public Canvas Canvas;

	// Token: 0x04006398 RID: 25496
	public CanvasGroup Group;

	// Token: 0x04006399 RID: 25497
	public RustText TextBlockCount;

	// Token: 0x0400639A RID: 25498
	public RustText TextDeployableCount;

	// Token: 0x0400639B RID: 25499
	public RustText TextMass;

	// Token: 0x0400639C RID: 25500
	public RustText TextPower;

	// Token: 0x0400639D RID: 25501
	public RustText TextPowerToMass;

	// Token: 0x0400639E RID: 25502
	public RustText TextHealth;

	// Token: 0x0400639F RID: 25503
	public RustText TextHelp;

	// Token: 0x040063A0 RID: 25504
	public Transform BlockCountParent;

	// Token: 0x040063A1 RID: 25505
	public Transform DeployableCountParent;

	// Token: 0x040063A2 RID: 25506
	public Transform RequiredItemsParent;

	// Token: 0x040063A3 RID: 25507
	public Transform PrefabRequiredItemIcon;

	// Token: 0x040063A4 RID: 25508
	public Transform HelpParent;

	// Token: 0x040063A5 RID: 25509
	private static readonly Translate.Phrase missingPrefixPhrase = new Translate.Phrase("boatbuilding.missing_prefix", "Missing: {0}");
}
