using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI
{
	// Token: 0x02001910 RID: 6416
	public class SteamInventoryCrafting : MonoBehaviour
	{
		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x060093C9 RID: 37833 RVA: 0x00349444 File Offset: 0x00347644
		// (set) Token: 0x060093CA RID: 37834 RVA: 0x0034944C File Offset: 0x0034764C
		public IPlayerItemDefinition ResultItem { get; private set; }

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x060093CB RID: 37835 RVA: 0x00349458 File Offset: 0x00347658
		// (set) Token: 0x060093CC RID: 37836 RVA: 0x00349460 File Offset: 0x00347660
		public Coroutine MarketCoroutine { get; private set; }

		// Token: 0x04008D37 RID: 36151
		public GameObject Container;

		// Token: 0x04008D38 RID: 36152
		public ToggleGroup ToggleGroup;

		// Token: 0x04008D39 RID: 36153
		public Button ConvertToItem;

		// Token: 0x04008D3A RID: 36154
		public Button DeleteButton;

		// Token: 0x04008D3B RID: 36155
		public TextMeshProUGUI WoodAmount;

		// Token: 0x04008D3C RID: 36156
		public TextMeshProUGUI ClothAmount;

		// Token: 0x04008D3D RID: 36157
		public TextMeshProUGUI MetalAmount;

		// Token: 0x04008D3E RID: 36158
		public TextMeshProUGUI InfoText;

		// Token: 0x04008D41 RID: 36161
		public SteamInventoryCrateOpen CraftModal;

		// Token: 0x04008D42 RID: 36162
		public GameObject CraftingContainer;

		// Token: 0x04008D43 RID: 36163
		public GameObject CraftingButton;

		// Token: 0x04008D44 RID: 36164
		public SteamInventoryNewItem NewItemModal;
	}
}
