using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010FC RID: 4348
public class CraftingQueue : SingletonComponent<global::CraftingQueue>
{
	// Token: 0x04006100 RID: 24832
	public GameObject queueContainer;

	// Token: 0x04006101 RID: 24833
	public GameObject queueItemPrefab;

	// Token: 0x04006102 RID: 24834
	private ScrollRect scrollRect;
}
