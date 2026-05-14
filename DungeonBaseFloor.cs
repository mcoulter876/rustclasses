using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D7B RID: 3451
[Serializable]
public class DungeonBaseFloor
{
	// Token: 0x06006073 RID: 24691 RVA: 0x00223BCC File Offset: 0x00221DCC
	public float Distance(Vector3 position)
	{
		return Mathf.Abs(this.Links[0].transform.position.y - position.y);
	}

	// Token: 0x06006074 RID: 24692 RVA: 0x00223BF8 File Offset: 0x00221DF8
	public float SignedDistance(Vector3 position)
	{
		return this.Links[0].transform.position.y - position.y;
	}

	// Token: 0x04004F7B RID: 20347
	public List<global::DungeonBaseLink> Links = new List<global::DungeonBaseLink>();
}
