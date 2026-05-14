using System;
using UnityEngine;

// Token: 0x020012E6 RID: 4838
[Serializable]
public struct LayerSelect
{
	// Token: 0x060070DE RID: 28894 RVA: 0x0027F6E0 File Offset: 0x0027D8E0
	public LayerSelect(int layer)
	{
		this.layer = layer;
	}

	// Token: 0x060070DF RID: 28895 RVA: 0x0027F6EC File Offset: 0x0027D8EC
	public static implicit operator int(global::LayerSelect layer)
	{
		return layer.layer;
	}

	// Token: 0x060070E0 RID: 28896 RVA: 0x0027F6F4 File Offset: 0x0027D8F4
	public static implicit operator global::LayerSelect(int layer)
	{
		return new global::LayerSelect(layer);
	}

	// Token: 0x170008C3 RID: 2243
	// (get) Token: 0x060070E1 RID: 28897 RVA: 0x0027F6FC File Offset: 0x0027D8FC
	public int Mask
	{
		get
		{
			return 1 << this.layer;
		}
	}

	// Token: 0x170008C4 RID: 2244
	// (get) Token: 0x060070E2 RID: 28898 RVA: 0x0027F70C File Offset: 0x0027D90C
	public string Name
	{
		get
		{
			return LayerMask.LayerToName(this.layer);
		}
	}

	// Token: 0x04006944 RID: 26948
	[SerializeField]
	private int layer;
}
