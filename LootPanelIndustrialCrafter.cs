using System;
using Rust.UI;
using UnityEngine;

// Token: 0x0200112A RID: 4394
public class LootPanelIndustrialCrafter : global::LootPanel
{
	// Token: 0x040061F3 RID: 25075
	public GameObject CraftingRoot;

	// Token: 0x040061F4 RID: 25076
	public RustSlider ProgressSlider;

	// Token: 0x040061F5 RID: 25077
	public Transform Spinner;

	// Token: 0x040061F6 RID: 25078
	public float SpinSpeed = 90f;

	// Token: 0x040061F7 RID: 25079
	public GameObject WorkbenchLevelRoot;
}
