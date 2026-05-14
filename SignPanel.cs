using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200040A RID: 1034
public class SignPanel : MonoBehaviour, global::IImageReceiver, global::IItemPanel
{
	// Token: 0x040022E0 RID: 8928
	public RawImage Image;

	// Token: 0x040022E1 RID: 8929
	public RectTransform ImageContainer;

	// Token: 0x040022E2 RID: 8930
	public RustText DisabledSignsMessage;
}
