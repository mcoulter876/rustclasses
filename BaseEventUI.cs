using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001002 RID: 4098
public class BaseEventUI : MonoBehaviour
{
	// Token: 0x04005ABF RID: 23231
	public RustText TextEventType;

	// Token: 0x04005AC0 RID: 23232
	public RustText TextOutput;

	// Token: 0x04005AC1 RID: 23233
	public RustButton ToggleInvert;

	// Token: 0x04005AC2 RID: 23234
	public Dropdown DropdownInputMemorySlot;

	// Token: 0x04005AC3 RID: 23235
	public Dropdown DropdownOutputMemorySlot;

	// Token: 0x04005AC4 RID: 23236
	public RustInput InputFloatValue;

	// Token: 0x04005AC5 RID: 23237
	public RustInput InputFloatValue2;

	// Token: 0x04005AC6 RID: 23238
	[HideInInspector]
	public global::AIEventType EventType;

	// Token: 0x04005AC7 RID: 23239
	[HideInInspector]
	public global::BaseStateUI Output;
}
