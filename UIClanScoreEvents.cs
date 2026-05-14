using System;
using UnityEngine;

// Token: 0x0200104C RID: 4172
public class UIClanScoreEvents : global::BaseMonoBehaviour
{
	// Token: 0x04005C30 RID: 23600
	public static readonly Translate.Phrase RefreshFailure = new global::TokenisedPhrase("clan.refresh_score_events.fail", "Failed to load the clan score event log from the server.");

	// Token: 0x04005C31 RID: 23601
	public global::UIClans UiClans;

	// Token: 0x04005C32 RID: 23602
	public RectTransform EntryList;

	// Token: 0x04005C33 RID: 23603
	public global::GameObjectRef EntryPrefab;
}
