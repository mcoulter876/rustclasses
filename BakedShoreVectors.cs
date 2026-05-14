using System;
using UnityEngine;

// Token: 0x0200082F RID: 2095
public class BakedShoreVectors : global::PrefabAttribute
{
	// Token: 0x060048DB RID: 18651 RVA: 0x001ABC70 File Offset: 0x001A9E70
	protected override Type GetIndexedType()
	{
		return typeof(global::BakedShoreVectors);
	}

	// Token: 0x04003512 RID: 13586
	public global::ShoreVectorData ShoreVectorData;

	// Token: 0x04003513 RID: 13587
	[Header("Only enable this for monuments")]
	public bool OnlyBakeShoreVectors;

	// Token: 0x04003514 RID: 13588
	public float ShoreDistanceLimit = -1f;
}
