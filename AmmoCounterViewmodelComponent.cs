using System;
using UnityEngine;

// Token: 0x020012F3 RID: 4851
public class AmmoCounterViewmodelComponent : MonoBehaviour, global::IViewmodelComponent, global::IAnimationEventReceiver
{
	// Token: 0x0400695C RID: 26972
	private static MaterialPropertyBlock materialPropertyBlock;

	// Token: 0x0400695D RID: 26973
	private static readonly int colorProperty = Shader.PropertyToID("_Color");

	// Token: 0x0400695E RID: 26974
	public global::DigitController AmmoCountLeft;

	// Token: 0x0400695F RID: 26975
	public global::DigitController AmmoCountRight;

	// Token: 0x04006960 RID: 26976
	public MeshRenderer BurstOn;

	// Token: 0x04006961 RID: 26977
	public MeshRenderer LowAmmoOn;

	// Token: 0x04006962 RID: 26978
	public Light DisplayLight;

	// Token: 0x04006963 RID: 26979
	public LeanTweenType deployFadeInEaseType;

	// Token: 0x04006964 RID: 26980
	[Min(0f)]
	public float deployFadeInDuration = 0.5f;

	// Token: 0x04006965 RID: 26981
	[Min(0f)]
	[Tooltip("If ammo is less than or equal to this, then display the low ammo indicator.")]
	public int lowAmmoAmount;

	// Token: 0x04006966 RID: 26982
	[Tooltip("Recommend to use an \"In\" function here rather than \"In Out\" as the fade-in animation gets reversed upon starting a fade-out (effectively turning the In function into an Out)")]
	public LeanTweenType lowAmmoIndicatorFadeEaseType;

	// Token: 0x04006967 RID: 26983
	[Min(0f)]
	[Tooltip("How long a fade takes. Total fade in+out duration will be this *2")]
	public float lowAmmoIndicatorFadeDuration = 0.5f;

	// Token: 0x04006968 RID: 26984
	[Min(0f)]
	public float lightOnIntensity = 0.125f;
}
