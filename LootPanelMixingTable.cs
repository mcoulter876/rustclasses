using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200112C RID: 4396
public class LootPanelMixingTable : global::LootPanel, global::IInventoryChanged
{
	// Token: 0x040061F9 RID: 25081
	public GameObject controlsOn;

	// Token: 0x040061FA RID: 25082
	public GameObject controlsOff;

	// Token: 0x040061FB RID: 25083
	public Button StartMixingButton;

	// Token: 0x040061FC RID: 25084
	public global::InfoBar ProgressBar;

	// Token: 0x040061FD RID: 25085
	public global::GameObjectRef recipeItemPrefab;

	// Token: 0x040061FE RID: 25086
	public RectTransform recipeContentRect;

	// Token: 0x040061FF RID: 25087
	public ScrollRect ScrollView;

	// Token: 0x04006200 RID: 25088
	public static readonly Translate.Phrase MixingPhrase = new Translate.Phrase("mixingtable.mixing", "Mixing... {0} seconds remaining");

	// Token: 0x04006201 RID: 25089
	public static readonly Translate.Phrase CookingPhrase = new Translate.Phrase("cookingworkbench.cooking", "Cooking... {0} seconds remaining");
}
