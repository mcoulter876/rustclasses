using System;
using UnityEngine;

// Token: 0x02000BCB RID: 3019
public abstract class WeatherEffect : global::BaseMonoBehaviour, IClientComponent
{
	// Token: 0x0400475F RID: 18271
	public ParticleSystem[] emitOnStart;

	// Token: 0x04004760 RID: 18272
	public ParticleSystem[] emitOnStop;

	// Token: 0x04004761 RID: 18273
	public ParticleSystem[] emitOnLoop;
}
