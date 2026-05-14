using System;
using UnityEngine;

// Token: 0x02000BDB RID: 3035
[Serializable]
public class PegConfig
{
	// Token: 0x060059C4 RID: 22980 RVA: 0x001FD934 File Offset: 0x001FBB34
	public void Init(global::PegConfig.PegType t, Vector3 localRot, Vector3 localOffset)
	{
		this.Type = t;
		this.VerticalMountLocalRotation = localRot;
		this.VerticalMountLocalOffset = localOffset;
	}

	// Token: 0x040047A1 RID: 18337
	public global::PegConfig.PegType Type;

	// Token: 0x040047A2 RID: 18338
	public Vector3 VerticalMountLocalRotation;

	// Token: 0x040047A3 RID: 18339
	public Vector3 VerticalMountLocalOffset;

	// Token: 0x02000BDC RID: 3036
	public enum PegType
	{
		// Token: 0x040047A5 RID: 18341
		Small,
		// Token: 0x040047A6 RID: 18342
		Large
	}
}
