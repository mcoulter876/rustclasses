using System;
using Rust.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001024 RID: 4132
public class ChatEntry : MonoBehaviour
{
	// Token: 0x04005B09 RID: 23305
	public TextMeshProUGUI text;

	// Token: 0x04005B0A RID: 23306
	public RawImage avatar;

	// Token: 0x04005B0B RID: 23307
	public HttpImage httpAvatar;

	// Token: 0x04005B0C RID: 23308
	public CanvasGroup canvasGroup;

	// Token: 0x04005B0D RID: 23309
	public Translate.Phrase LocalPhrase = new Translate.Phrase("local", "local");

	// Token: 0x04005B0E RID: 23310
	public Translate.Phrase CardsPhrase = new Translate.Phrase("cards", "cards");

	// Token: 0x04005B0F RID: 23311
	public Translate.Phrase TeamPhrase = new Translate.Phrase("team", "team");

	// Token: 0x04005B10 RID: 23312
	public global::TmProEmojiRedirector EmojiRedirector;

	// Token: 0x04005B11 RID: 23313
	public Translate.Phrase ClanPhrase = new Translate.Phrase("clan", "clan");
}
