using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010FF RID: 4351
public class UIBlueprints : ListComponent<global::UIBlueprints>
{
	// Token: 0x04006119 RID: 24857
	public global::GameObjectRef buttonPrefab;

	// Token: 0x0400611A RID: 24858
	public ScrollRect scrollRect;

	// Token: 0x0400611B RID: 24859
	public CanvasGroup ScrollRectCanvasGroup;

	// Token: 0x0400611C RID: 24860
	public TMP_InputField searchField;

	// Token: 0x0400611D RID: 24861
	public GameObject searchFieldPlaceholder;

	// Token: 0x0400611E RID: 24862
	public GameObject listAvailable;

	// Token: 0x0400611F RID: 24863
	public GameObject listLocked;

	// Token: 0x04006120 RID: 24864
	public GameObject Categories;

	// Token: 0x04006121 RID: 24865
	public VerticalLayoutGroup CategoryVerticalLayoutGroup;

	// Token: 0x04006122 RID: 24866
	public global::BlueprintCategoryButton FavouriteCategoryButton;
}
