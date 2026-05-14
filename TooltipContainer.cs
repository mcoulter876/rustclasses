using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020011FA RID: 4602
public class TooltipContainer : MonoBehaviour
{
	// Token: 0x0400669F RID: 26271
	public Transform ScaleRoot;

	// Token: 0x040066A0 RID: 26272
	public RustText TooltipText;

	// Token: 0x040066A1 RID: 26273
	public RectTransform OverrideLayoutRoot;

	// Token: 0x020011FB RID: 4603
	public enum PositionMode
	{
		// Token: 0x040066A3 RID: 26275
		Auto,
		// Token: 0x040066A4 RID: 26276
		Top,
		// Token: 0x040066A5 RID: 26277
		Bottom,
		// Token: 0x040066A6 RID: 26278
		Left,
		// Token: 0x040066A7 RID: 26279
		Right,
		// Token: 0x040066A8 RID: 26280
		TopLeft
	}
}
