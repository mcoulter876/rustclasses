using System;
using UnityEngine;

// Token: 0x02000842 RID: 2114
public class IslandBillboard : global::BaseEntity
{
	// Token: 0x06004917 RID: 18711 RVA: 0x001AC660 File Offset: 0x001AA860
	public override void ServerInit()
	{
		base.ServerInit();
		global::DeepSeaManager.ServerBillboards.Add(this);
	}

	// Token: 0x06004918 RID: 18712 RVA: 0x001AC674 File Offset: 0x001AA874
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::DeepSeaManager.ServerBillboards.Remove(this);
	}

	// Token: 0x0400354C RID: 13644
	public Transform BillboardRoot;

	// Token: 0x0400354D RID: 13645
	public Transform Billboard;

	// Token: 0x0400354E RID: 13646
	public Renderer BillboardRenderer;

	// Token: 0x0400354F RID: 13647
	public Material[] randomMats;

	// Token: 0x04003550 RID: 13648
	public bool randomScale;

	// Token: 0x04003551 RID: 13649
	public float minMaxScale = 0.25f;

	// Token: 0x04003552 RID: 13650
	public bool mainIsland;
}
