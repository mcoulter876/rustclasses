using System;
using UnityEngine;

// Token: 0x02000D99 RID: 3481
public class TerrainPathConnect : MonoBehaviour
{
	// Token: 0x060060B0 RID: 24752 RVA: 0x00224B74 File Offset: 0x00222D74
	public global::PathFinder.Point GetPathFinderPoint(int res)
	{
		return global::PathFinder.GetPoint(base.transform.position, res);
	}

	// Token: 0x04004FE9 RID: 20457
	public global::InfrastructureType Type;
}
