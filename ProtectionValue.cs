using System;
using Rust;
using TMPro;
using UnityEngine;

// Token: 0x0200113F RID: 4415
public class ProtectionValue : MonoBehaviour, global::IClothingChanged
{
	// Token: 0x0400627E RID: 25214
	public CanvasGroup group;

	// Token: 0x0400627F RID: 25215
	public TextMeshProUGUI text;

	// Token: 0x04006280 RID: 25216
	public Rust.DamageType damageType;

	// Token: 0x04006281 RID: 25217
	public bool selectedItem;

	// Token: 0x04006282 RID: 25218
	public bool displayBaseProtection;
}
