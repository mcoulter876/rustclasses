using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011D0 RID: 4560
public class PingWidget : MonoBehaviour
{
	// Token: 0x040065D6 RID: 26070
	public RectTransform MoveTransform;

	// Token: 0x040065D7 RID: 26071
	public RectTransform ScaleTransform;

	// Token: 0x040065D8 RID: 26072
	public Image InnerImage;

	// Token: 0x040065D9 RID: 26073
	public Image OuterImage;

	// Token: 0x040065DA RID: 26074
	public GameObject TeamLeaderRoot;

	// Token: 0x040065DB RID: 26075
	public GameObject CancelHoverRoot;

	// Token: 0x040065DC RID: 26076
	public global::SoundDefinition PingDeploySoundHostile;

	// Token: 0x040065DD RID: 26077
	public global::SoundDefinition PingDeploySoundGoTo;

	// Token: 0x040065DE RID: 26078
	public global::SoundDefinition PingDeploySoundDollar;

	// Token: 0x040065DF RID: 26079
	public global::SoundDefinition PingDeploySoundLoot;

	// Token: 0x040065E0 RID: 26080
	public global::SoundDefinition PingDeploySoundNode;

	// Token: 0x040065E1 RID: 26081
	public global::SoundDefinition PingDeploySoundGun;

	// Token: 0x040065E2 RID: 26082
	public CanvasGroup FadeCanvas;
}
