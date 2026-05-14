using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010B9 RID: 4281
public class ContactsPanel : SingletonComponent<global::ContactsPanel>
{
	// Token: 0x04005F1E RID: 24350
	public RectTransform alliesBucket;

	// Token: 0x04005F1F RID: 24351
	public RectTransform seenBucket;

	// Token: 0x04005F20 RID: 24352
	public RectTransform enemiesBucket;

	// Token: 0x04005F21 RID: 24353
	public RectTransform contentsBucket;

	// Token: 0x04005F22 RID: 24354
	public global::ContactsEntry contactEntryPrefab;

	// Token: 0x04005F23 RID: 24355
	public RawImage mugshotTest;

	// Token: 0x04005F24 RID: 24356
	public RawImage fullBodyTest;

	// Token: 0x04005F25 RID: 24357
	public RustButton[] filterButtons;

	// Token: 0x04005F26 RID: 24358
	public global::RelationshipManager.RelationshipType selectedRelationshipType = global::RelationshipManager.RelationshipType.Friend;

	// Token: 0x04005F27 RID: 24359
	public RustButton lastSeenToggle;

	// Token: 0x04005F28 RID: 24360
	public Translate.Phrase sortingByLastSeenPhrase;

	// Token: 0x04005F29 RID: 24361
	public Translate.Phrase sortingByFirstSeen;

	// Token: 0x04005F2A RID: 24362
	public RustText sortText;

	// Token: 0x020010BA RID: 4282
	public enum SortMode
	{
		// Token: 0x04005F2C RID: 24364
		None,
		// Token: 0x04005F2D RID: 24365
		RecentlySeen
	}
}
