using System;
using Facepunch.Flexbox;
using Rust.UI;
using TMPro;
using UnityEngine;

// Token: 0x0200003F RID: 63
public class UI_SearchBar : MonoBehaviour
{
	// Token: 0x17000045 RID: 69
	// (get) Token: 0x060000F4 RID: 244 RVA: 0x000054F4 File Offset: 0x000036F4
	public TMP_InputField InputField
	{
		get
		{
			return this.rustInput.InputField;
		}
	}

	// Token: 0x040000B4 RID: 180
	public RustInput rustInput;

	// Token: 0x040000B5 RID: 181
	[Space]
	public RustButton cancelButton;

	// Token: 0x040000B6 RID: 182
	public GameObject defaultIcon;

	// Token: 0x040000B7 RID: 183
	[Space]
	public FlexTransition transition;

	// Token: 0x040000B8 RID: 184
	public global::UIEscapeCapture escapeCapture;
}
