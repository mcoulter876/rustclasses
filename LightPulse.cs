using System;
using UnityEngine;

// Token: 0x02000715 RID: 1813
public class LightPulse : MonoBehaviour, IClientComponent
{
	// Token: 0x040030C2 RID: 12482
	public Light TargetLight;

	// Token: 0x040030C3 RID: 12483
	public float PulseSpeed = 1f;

	// Token: 0x040030C4 RID: 12484
	public float Lifetime = 3f;

	// Token: 0x040030C5 RID: 12485
	public float MaxIntensity = 3f;

	// Token: 0x040030C6 RID: 12486
	public float FadeOutSpeed = 2f;
}
