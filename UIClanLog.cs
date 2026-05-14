using System;
using UnityEngine;

// Token: 0x02001040 RID: 4160
public class UIClanLog : global::BaseMonoBehaviour
{
	// Token: 0x04005BAA RID: 23466
	public static readonly Translate.Phrase RefreshFailure = new global::TokenisedPhrase("clan.refresh_log.fail", "Failed to load the clan event log from the server.");

	// Token: 0x04005BAB RID: 23467
	public global::UIClans UiClans;

	// Token: 0x04005BAC RID: 23468
	public RectTransform EntryList;

	// Token: 0x04005BAD RID: 23469
	public global::GameObjectRef EntryPrefab;
}
