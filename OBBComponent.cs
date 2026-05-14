using System;
using UnityEngine;

// Token: 0x020007E9 RID: 2025
public class OBBComponent : MonoBehaviour
{
	// Token: 0x060047BC RID: 18364 RVA: 0x001A7B10 File Offset: 0x001A5D10
	public OBB GetObb()
	{
		return new OBB(base.transform, this.Bounds);
	}

	// Token: 0x04003443 RID: 13379
	public Bounds Bounds;
}
