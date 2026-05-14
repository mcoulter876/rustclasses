using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010CF RID: 4303
public class PointOfInterestMapMarker : MonoBehaviour
{
	// Token: 0x04005FCE RID: 24526
	public Image MapIcon;

	// Token: 0x04005FCF RID: 24527
	public Image MapIconOuter;

	// Token: 0x04005FD0 RID: 24528
	public GameObject LeaderRoot;

	// Token: 0x04005FD1 RID: 24529
	public GameObject EditPopup;

	// Token: 0x04005FD2 RID: 24530
	public global::Tooltip Tooltip;

	// Token: 0x04005FD3 RID: 24531
	public GameObject MarkerLabelRoot;

	// Token: 0x04005FD4 RID: 24532
	public RustText MarkerLabel;

	// Token: 0x04005FD5 RID: 24533
	public RustText NoMarkerLabel;

	// Token: 0x04005FD6 RID: 24534
	public RustInput MarkerLabelModify;

	// Token: 0x04005FD7 RID: 24535
	public global::MapMarkerIconSelector[] IconSelectors;

	// Token: 0x04005FD8 RID: 24536
	public global::MapMarkerIconSelector[] ColourSelectors;

	// Token: 0x04005FD9 RID: 24537
	public bool IsListWidget;

	// Token: 0x04005FDA RID: 24538
	public GameObject DeleteButton;
}
