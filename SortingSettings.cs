using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001149 RID: 4425
public class SortingSettings : MonoBehaviour, IClientComponent
{
	// Token: 0x040062CB RID: 25291
	public global::LootPanel Panel;

	// Token: 0x040062CC RID: 25292
	public RustToggle EnabledToggle;

	// Token: 0x040062CD RID: 25293
	public RustText LanguageLabel;

	// Token: 0x040062CE RID: 25294
	public RustText ModeLabel;

	// Token: 0x040062CF RID: 25295
	public RustToggle ReverseToggle;

	// Token: 0x040062D0 RID: 25296
	public RustToggle StackToggle;

	// Token: 0x040062D1 RID: 25297
	public GameObject CustomRoot;

	// Token: 0x040062D2 RID: 25298
	public global::GameObjectRef SortingIcon;

	// Token: 0x040062D3 RID: 25299
	public Transform SortingParent;

	// Token: 0x040062D4 RID: 25300
	public GameObject LanguageRoot;

	// Token: 0x040062D5 RID: 25301
	public Option[] SortOptions;

	// Token: 0x040062D6 RID: 25302
	public GameObject BackgroundBlocker;
}
