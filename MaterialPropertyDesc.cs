using System;
using UnityEngine;

// Token: 0x02000F0A RID: 3850
public struct MaterialPropertyDesc
{
	// Token: 0x06006609 RID: 26121 RVA: 0x0024AD40 File Offset: 0x00248F40
	public MaterialPropertyDesc(string name, Type type)
	{
		this.nameID = Shader.PropertyToID(name);
		this.type = type;
	}

	// Token: 0x04005562 RID: 21858
	public int nameID;

	// Token: 0x04005563 RID: 21859
	public Type type;
}
