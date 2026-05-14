using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010B1 RID: 4273
public class CustomGestureWidget : MonoBehaviour, IClientComponent
{
	// Token: 0x04005EE6 RID: 24294
	public global::PieShape Shape;

	// Token: 0x04005EE7 RID: 24295
	public Image GestureIcon;

	// Token: 0x04005EE8 RID: 24296
	public Color HighlightedColor = Color.red;

	// Token: 0x04005EE9 RID: 24297
	public Color NeutralColor = Color.white;
}
