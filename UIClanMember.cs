using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001042 RID: 4162
public class UIClanMember : global::BaseMonoBehaviour, global::IUIPlayerRefreshCallback
{
	// Token: 0x04005BC1 RID: 23489
	public static Translate.Phrase OnlinePhrase = new Translate.Phrase("clan.member.online", "Online");

	// Token: 0x04005BC2 RID: 23490
	public Image Highlight;

	// Token: 0x04005BC3 RID: 23491
	public Color HighlightColor;

	// Token: 0x04005BC4 RID: 23492
	public Color SelectedColor;

	// Token: 0x04005BC5 RID: 23493
	public RawImage Avatar;

	// Token: 0x04005BC6 RID: 23494
	public RustText Name;

	// Token: 0x04005BC7 RID: 23495
	public RustText Rank;

	// Token: 0x04005BC8 RID: 23496
	public RustText LastSeen;
}
