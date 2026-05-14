using System;
using ConVar;
using UnityEngine;

// Token: 0x0200136F RID: 4975
[ExecuteInEditMode]
[RequireComponent(typeof(Light))]
public class NGSS_Directional : MonoBehaviour
{
	// Token: 0x06007233 RID: 29235 RVA: 0x00284E74 File Offset: 0x00283074
	private void Update()
	{
		bool globalSettings = ConVar.Graphics.shadowquality >= 2;
		this.SetGlobalSettings(globalSettings);
	}

	// Token: 0x06007234 RID: 29236 RVA: 0x00284E94 File Offset: 0x00283094
	private void SetGlobalSettings(bool enabled)
	{
		if (enabled)
		{
			Shader.SetGlobalFloat("NGSS_PCSS_GLOBAL_SOFTNESS", this.PCSS_GLOBAL_SOFTNESS);
			Shader.SetGlobalFloat("NGSS_PCSS_FILTER_DIR_MIN", (this.PCSS_FILTER_DIR_MIN > this.PCSS_FILTER_DIR_MAX) ? this.PCSS_FILTER_DIR_MAX : this.PCSS_FILTER_DIR_MIN);
			Shader.SetGlobalFloat("NGSS_PCSS_FILTER_DIR_MAX", (this.PCSS_FILTER_DIR_MAX < this.PCSS_FILTER_DIR_MIN) ? this.PCSS_FILTER_DIR_MIN : this.PCSS_FILTER_DIR_MAX);
			Shader.SetGlobalFloat("NGSS_POISSON_SAMPLING_NOISE_DIR", this.BANDING_NOISE_AMOUNT);
		}
	}

	// Token: 0x04006BAF RID: 27567
	[Tooltip("Overall softness for both PCF and PCSS shadows.\nRecommended value: 0.01.")]
	[Range(0f, 0.02f)]
	public float PCSS_GLOBAL_SOFTNESS = 0.01f;

	// Token: 0x04006BB0 RID: 27568
	[Tooltip("PCSS softness when shadows is close to caster.\nRecommended value: 0.05.")]
	[Range(0f, 1f)]
	public float PCSS_FILTER_DIR_MIN = 0.05f;

	// Token: 0x04006BB1 RID: 27569
	[Tooltip("PCSS softness when shadows is far from caster.\nRecommended value: 0.25.\nIf too high can lead to visible artifacts when early bailout is enabled.")]
	[Range(0f, 0.5f)]
	public float PCSS_FILTER_DIR_MAX = 0.25f;

	// Token: 0x04006BB2 RID: 27570
	[Tooltip("Amount of banding or noise. Example: 0.0 gives 100 % Banding and 10.0 gives 100 % Noise.")]
	[Range(0f, 10f)]
	public float BANDING_NOISE_AMOUNT = 1f;

	// Token: 0x04006BB3 RID: 27571
	[Tooltip("Recommended values: Mobile = 16, Consoles = 25, Desktop Low = 32, Desktop High = 64")]
	public global::NGSS_Directional.SAMPLER_COUNT SAMPLERS_COUNT;

	// Token: 0x02001370 RID: 4976
	public enum SAMPLER_COUNT
	{
		// Token: 0x04006BB5 RID: 27573
		SAMPLERS_16,
		// Token: 0x04006BB6 RID: 27574
		SAMPLERS_25,
		// Token: 0x04006BB7 RID: 27575
		SAMPLERS_32,
		// Token: 0x04006BB8 RID: 27576
		SAMPLERS_64
	}
}
