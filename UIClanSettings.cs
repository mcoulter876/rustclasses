using System;
using Rust.UI;
using UnityEngine;

// Token: 0x0200104E RID: 4174
public class UIClanSettings : global::BaseMonoBehaviour
{
	// Token: 0x04005C43 RID: 23619
	public static readonly Translate.Phrase SetLogoFailure = new global::TokenisedPhrase("clan.set_logo.fail", "Failed to update the clan logo.");

	// Token: 0x04005C44 RID: 23620
	public static readonly Translate.Phrase SetColorFailure = new global::TokenisedPhrase("clan.set_color.fail", "Failed to update the clan banner color.");

	// Token: 0x04005C45 RID: 23621
	public global::UIClans UiClans;

	// Token: 0x04005C46 RID: 23622
	[Header("Logo Editing")]
	public RustButton EditLogoButton;

	// Token: 0x04005C47 RID: 23623
	public global::GameObjectRef ChangeSignDialog;

	// Token: 0x04005C48 RID: 23624
	public global::MeshPaintableSource[] PaintableSources;

	// Token: 0x04005C49 RID: 23625
	[Header("Banner Colors")]
	public RectTransform ColorsContainer;
}
