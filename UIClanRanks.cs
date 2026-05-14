using System;
using UnityEngine;

// Token: 0x0200104A RID: 4170
public class UIClanRanks : global::BaseMonoBehaviour
{
	// Token: 0x04005C02 RID: 23554
	public global::UIClans UiClans;

	// Token: 0x04005C03 RID: 23555
	public RectTransform RankContainer;

	// Token: 0x04005C04 RID: 23556
	public global::GameObjectRef RankPrefab;

	// Token: 0x04005C05 RID: 23557
	public global::UIClanRankCreator RankCreator;

	// Token: 0x04005C06 RID: 23558
	[Header("Sections")]
	public RectTransform RankListing;

	// Token: 0x04005C07 RID: 23559
	public global::UIClanRankEditor RankEditor;
}
