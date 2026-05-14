using System;
using TMPro;
using UnityEngine;

// Token: 0x020010F8 RID: 4344
public class BlueprintCategoryButton : MonoBehaviour, global::IInventoryChanged
{
	// Token: 0x040060EC RID: 24812
	public TextMeshProUGUI amountLabel;

	// Token: 0x040060ED RID: 24813
	public global::ItemCategory Category;

	// Token: 0x040060EE RID: 24814
	public bool AlwaysShow;

	// Token: 0x040060EF RID: 24815
	public bool ShowItemCount = true;

	// Token: 0x040060F0 RID: 24816
	public GameObject BackgroundHighlight;

	// Token: 0x040060F1 RID: 24817
	public global::SoundDefinition clickSound;

	// Token: 0x040060F2 RID: 24818
	public global::SoundDefinition hoverSound;

	// Token: 0x040060F3 RID: 24819
	public global::PingWidget tutorialHighlight;
}
