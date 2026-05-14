using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001070 RID: 4208
public class DemoRecorder : SingletonComponent<global::DemoRecorder>
{
	// Token: 0x04005CDC RID: 23772
	public RustInput nameInputField;

	// Token: 0x04005CDD RID: 23773
	public GameObject RecordingUnderlay;

	// Token: 0x04005CDE RID: 23774
	public GameObject Panel;

	// Token: 0x04005CDF RID: 23775
	public CanvasGroup CanvasGroup;

	// Token: 0x04005CE0 RID: 23776
	public global::UIConfirmationPopup confirmationPopup;

	// Token: 0x04005CE1 RID: 23777
	public RustButton autofillButton;

	// Token: 0x04005CE2 RID: 23778
	private bool autoFill;

	// Token: 0x04005CE3 RID: 23779
	public static readonly Translate.Phrase overwritePhrase = new Translate.Phrase("demo.overwrite", "You are about to overwrite a demo with the same name as {0} - proceed?");
}
