using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001028 RID: 4136
public class EmojiGallery : MonoBehaviour
{
	// Token: 0x04005B19 RID: 23321
	public global::GameObjectRef EmojiPrefab;

	// Token: 0x04005B1A RID: 23322
	public Transform Parent;

	// Token: 0x04005B1B RID: 23323
	public global::RustEmojiLibrary Library;

	// Token: 0x04005B1C RID: 23324
	public GameObject HighlightRoot;

	// Token: 0x04005B1D RID: 23325
	public RustText HighlightText;

	// Token: 0x04005B1E RID: 23326
	public global::EmojiController SkinIndicator;

	// Token: 0x04005B1F RID: 23327
	public global::EmojiController[] SkinToneGallery;

	// Token: 0x04005B20 RID: 23328
	public global::RustEmojiConfig SkinDemoConfig;

	// Token: 0x04005B21 RID: 23329
	public GameObject SkinPickerRoot;

	// Token: 0x04005B22 RID: 23330
	public global::TmProEmojiInputField TargetInputField;
}
