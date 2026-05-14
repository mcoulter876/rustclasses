using System;
using UnityEngine;

// Token: 0x02000D90 RID: 3472
public class RandomDynamicObject : MonoBehaviour, IClientComponent, global::ILOD
{
	// Token: 0x04004FCB RID: 20427
	public uint Seed;

	// Token: 0x04004FCC RID: 20428
	public float Distance = 100f;

	// Token: 0x04004FCD RID: 20429
	public float Probability = 0.5f;

	// Token: 0x04004FCE RID: 20430
	public GameObject[] Candidates;
}
