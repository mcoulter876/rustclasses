using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02000398 RID: 920
public class VendingPriceMultiplierWidget : MonoBehaviour
{
	// Token: 0x0400205F RID: 8287
	public GameObject SurchargeRoot;

	// Token: 0x04002060 RID: 8288
	public RustText SurchargeText;

	// Token: 0x04002061 RID: 8289
	public GameObject DiscountRoot;

	// Token: 0x04002062 RID: 8290
	public RustText DiscountText;

	// Token: 0x04002063 RID: 8291
	public global::Tooltip SurchargeTooltip;

	// Token: 0x04002064 RID: 8292
	public global::Tooltip DiscountTooltip;

	// Token: 0x04002065 RID: 8293
	public GameObject RegularTooltip;

	// Token: 0x04002066 RID: 8294
	public GameObject AlwaysOnTopTooltip;

	// Token: 0x04002067 RID: 8295
	public bool Invert;
}
