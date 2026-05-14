using System;
using UnityEngine;

// Token: 0x02001029 RID: 4137
[CreateAssetMenu(menuName = "Rust/Emoji Config")]
public class RustEmojiConfig : ScriptableObject
{
	// Token: 0x04005B23 RID: 23331
	public bool Hide;

	// Token: 0x04005B24 RID: 23332
	public global::RustEmojiLibrary.EmojiSource Source;
}
