using System;
using UnityEngine;

// Token: 0x02000D91 RID: 3473
public class RandomDynamicPrefab : MonoBehaviour, IClientComponent, global::ILOD
{
	// Token: 0x04004FCF RID: 20431
	public uint Seed;

	// Token: 0x04004FD0 RID: 20432
	public float Distance = 100f;

	// Token: 0x04004FD1 RID: 20433
	public float Probability = 0.5f;

	// Token: 0x04004FD2 RID: 20434
	public string ResourceFolder = string.Empty;
}
