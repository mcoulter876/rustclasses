using System;
using UnityEngine;

// Token: 0x02000D9E RID: 3486
[Serializable]
public class PowerLineWireConnectionDef
{
	// Token: 0x060060BD RID: 24765 RVA: 0x0022509C File Offset: 0x0022329C
	public PowerLineWireConnectionDef()
	{
	}

	// Token: 0x060060BE RID: 24766 RVA: 0x002250C8 File Offset: 0x002232C8
	public PowerLineWireConnectionDef(global::PowerLineWireConnectionDef src)
	{
		this.inOffset = src.inOffset;
		this.outOffset = src.outOffset;
		this.radius = src.radius;
	}

	// Token: 0x04004FF2 RID: 20466
	public Vector3 inOffset = Vector3.zero;

	// Token: 0x04004FF3 RID: 20467
	public Vector3 outOffset = Vector3.zero;

	// Token: 0x04004FF4 RID: 20468
	public float radius = 0.01f;

	// Token: 0x04004FF5 RID: 20469
	public bool hidden;
}
