using System;
using UnityEngine;

// Token: 0x02000B03 RID: 2819
public class ParticleSystemLOD : global::LODComponentParticleSystem
{
	// Token: 0x0400440B RID: 17419
	[Horizontal(1, 0)]
	public global::ParticleSystemLOD.State[] States;

	// Token: 0x02000B04 RID: 2820
	[Serializable]
	public class State
	{
		// Token: 0x0400440C RID: 17420
		public float distance;

		// Token: 0x0400440D RID: 17421
		[Range(0f, 1f)]
		public float emission;
	}
}
