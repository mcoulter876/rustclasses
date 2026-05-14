using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010F7 RID: 4343
public class BlueprintButton : MonoBehaviour, IClientComponent, global::IInventoryChanged
{
	// Token: 0x040060E3 RID: 24803
	public Image image;

	// Token: 0x040060E4 RID: 24804
	public Image imageFavourite;

	// Token: 0x040060E5 RID: 24805
	public Button button;

	// Token: 0x040060E6 RID: 24806
	public CanvasGroup group;

	// Token: 0x040060E7 RID: 24807
	public GameObject newNotification;

	// Token: 0x040060E8 RID: 24808
	public GameObject lockedOverlay;

	// Token: 0x040060E9 RID: 24809
	public global::Tooltip Tip;

	// Token: 0x040060EA RID: 24810
	public Image FavouriteIcon;

	// Token: 0x040060EB RID: 24811
	public global::PingWidget TutorialHighlight;
}
