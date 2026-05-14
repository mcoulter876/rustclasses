using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010E4 RID: 4324
public class SelectedContact : SingletonComponent<global::SelectedContact>
{
	// Token: 0x04006059 RID: 24665
	public RustText nameText;

	// Token: 0x0400605A RID: 24666
	public RustText seenText;

	// Token: 0x0400605B RID: 24667
	public RawImage mugshotImage;

	// Token: 0x0400605C RID: 24668
	public Texture2D unknownMugshot;

	// Token: 0x0400605D RID: 24669
	public InputField noteInput;

	// Token: 0x0400605E RID: 24670
	public GameObject[] relationshipTypeTags;

	// Token: 0x0400605F RID: 24671
	public Translate.Phrase lastSeenPrefix;

	// Token: 0x04006060 RID: 24672
	public Translate.Phrase nowPhrase;

	// Token: 0x04006061 RID: 24673
	public Translate.Phrase agoSuffix;

	// Token: 0x04006062 RID: 24674
	public RustButton FriendlyButton;

	// Token: 0x04006063 RID: 24675
	public RustButton SeenButton;

	// Token: 0x04006064 RID: 24676
	public RustButton EnemyButton;

	// Token: 0x04006065 RID: 24677
	public RustButton chatMute;
}
