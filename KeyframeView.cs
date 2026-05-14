using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200106E RID: 4206
public class KeyframeView : MonoBehaviour
{
	// Token: 0x04005CD5 RID: 23765
	public ScrollRect Scroller;

	// Token: 0x04005CD6 RID: 23766
	public global::GameObjectRef KeyframePrefab;

	// Token: 0x04005CD7 RID: 23767
	public RectTransform KeyframeRoot;

	// Token: 0x04005CD8 RID: 23768
	public Transform CurrentPositionIndicator;

	// Token: 0x04005CD9 RID: 23769
	public bool LockScrollToCurrentPosition;

	// Token: 0x04005CDA RID: 23770
	public RustText TrackName;
}
