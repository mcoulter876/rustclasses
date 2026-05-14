using System;
using UnityEngine;

// Token: 0x02000649 RID: 1609
public class DecalRecycle : global::BasePrefab, IClientComponent, global::IEffectRecycle
{
	// Token: 0x04002D7D RID: 11645
	public float LifeTime = 60f;

	// Token: 0x04002D7E RID: 11646
	[Range(1f, 50f)]
	public int WarmedUpAmount = 1;
}
