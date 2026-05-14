using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02000383 RID: 899
public abstract class IOConfig<T> : global::UIDialog
{
	// Token: 0x04001FD0 RID: 8144
	[Space]
	public RustInput input;

	// Token: 0x04001FD1 RID: 8145
	public float minValue;

	// Token: 0x04001FD2 RID: 8146
	public float maxValue = 100f;
}
