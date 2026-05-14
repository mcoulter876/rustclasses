using System;
using UnityEngine;

// Token: 0x02000D82 RID: 3458
public class DungeonConditionalModel : MonoBehaviour
{
	// Token: 0x06006080 RID: 24704 RVA: 0x00223E64 File Offset: 0x00222064
	private void Start()
	{
		foreach (Transform transform in base.transform.GetChildren())
		{
			transform.gameObject.SetActive(global::World.Config != null && !global::World.Config.BelowGroundRails);
		}
	}

	// Token: 0x04004F96 RID: 20374
	public global::MapLayer Layer;
}
