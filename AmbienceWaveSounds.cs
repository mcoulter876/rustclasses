using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000563 RID: 1379
public class AmbienceWaveSounds : SingletonComponent<global::AmbienceWaveSounds>, IClientComponent
{
	// Token: 0x0400292B RID: 10539
	public int emitterCount = 3;

	// Token: 0x0400292C RID: 10540
	public float emitterDistance = 10f;

	// Token: 0x0400292D RID: 10541
	public List<global::AmbienceWaveSounds.WaveLayer> waveLayers = new List<global::AmbienceWaveSounds.WaveLayer>();

	// Token: 0x02000564 RID: 1380
	[Serializable]
	public class WaveLayer
	{
		// Token: 0x0400292E RID: 10542
		public global::SoundDefinition soundDefinition;

		// Token: 0x0400292F RID: 10543
		public AnimationCurve oceanScaleGainCurve;
	}
}
