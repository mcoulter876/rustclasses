using System;
using Rust.UI;
using UnityEngine;

// Token: 0x0200117A RID: 4474
public class UI_DemoItem : RustButton
{
	// Token: 0x0400640B RID: 25611
	[HideInInspector]
	public global::UI_DemosMenuWindow demos;

	// Token: 0x0400640C RID: 25612
	public int itemId;

	// Token: 0x0400640D RID: 25613
	public RustText nameText;

	// Token: 0x0400640E RID: 25614
	public RustText dateText;

	// Token: 0x0400640F RID: 25615
	public RustText lengthText;
}
