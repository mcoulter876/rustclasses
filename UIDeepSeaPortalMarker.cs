using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020010D5 RID: 4309
public class UIDeepSeaPortalMarker : MonoBehaviour, IClientComponent
{
	// Token: 0x04005FF7 RID: 24567
	public RectTransform movingParentRect;

	// Token: 0x04005FF8 RID: 24568
	public RectTransform viewportRect;

	// Token: 0x04005FF9 RID: 24569
	public RectTransform iconRect;

	// Token: 0x04005FFA RID: 24570
	public RectTransform textRect;

	// Token: 0x04005FFB RID: 24571
	public Vector2 missionMarkerOffset;

	// Token: 0x04005FFC RID: 24572
	public RustText timerText;
}
