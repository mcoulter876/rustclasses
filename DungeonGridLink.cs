using System;
using UnityEngine;

// Token: 0x02000D88 RID: 3464
public class DungeonGridLink : MonoBehaviour
{
	// Token: 0x0600608E RID: 24718 RVA: 0x00224120 File Offset: 0x00222320
	protected void Start()
	{
		if (global::TerrainMeta.Path == null)
		{
			return;
		}
		global::DungeonGridInfo dungeonGridInfo = global::TerrainMeta.Path.FindClosest<global::DungeonGridInfo>(global::TerrainMeta.Path.DungeonGridEntrances, base.transform.position);
		if (dungeonGridInfo == null)
		{
			return;
		}
		dungeonGridInfo.Links.Add(base.gameObject);
	}

	// Token: 0x04004FB0 RID: 20400
	public Transform UpSocket;

	// Token: 0x04004FB1 RID: 20401
	public Transform DownSocket;

	// Token: 0x04004FB2 RID: 20402
	public global::DungeonGridLinkType UpType;

	// Token: 0x04004FB3 RID: 20403
	public global::DungeonGridLinkType DownType;

	// Token: 0x04004FB4 RID: 20404
	public int Priority;

	// Token: 0x04004FB5 RID: 20405
	public int Rotation;
}
