using System;
using UnityEngine;

// Token: 0x02001333 RID: 4915
[AddComponentMenu("")]
public class AmplifyOcclusionBase : MonoBehaviour
{
	// Token: 0x04006A5B RID: 27227
	[Header("Ambient Occlusion")]
	public global::AmplifyOcclusionBase.ApplicationMethod ApplyMethod;

	// Token: 0x04006A5C RID: 27228
	[Tooltip("Number of samples per pass.")]
	public global::AmplifyOcclusionBase.SampleCountLevel SampleCount = global::AmplifyOcclusionBase.SampleCountLevel.Medium;

	// Token: 0x04006A5D RID: 27229
	public global::AmplifyOcclusionBase.PerPixelNormalSource PerPixelNormals = global::AmplifyOcclusionBase.PerPixelNormalSource.Camera;

	// Token: 0x04006A5E RID: 27230
	[Range(0f, 1f)]
	[Tooltip("Final applied intensity of the occlusion effect.")]
	public float Intensity = 1f;

	// Token: 0x04006A5F RID: 27231
	public Color Tint = Color.black;

	// Token: 0x04006A60 RID: 27232
	[Range(0f, 32f)]
	[Tooltip("Radius spread of the occlusion.")]
	public float Radius = 2f;

	// Token: 0x04006A61 RID: 27233
	[Tooltip("Max sampling range in pixels.")]
	[Range(32f, 1024f)]
	[NonSerialized]
	public int PixelRadiusLimit = 512;

	// Token: 0x04006A62 RID: 27234
	[Tooltip("Occlusion contribution amount on relation to radius.")]
	[Range(0f, 2f)]
	[NonSerialized]
	public float RadiusIntensity = 1f;

	// Token: 0x04006A63 RID: 27235
	[Range(0f, 16f)]
	[Tooltip("Power exponent attenuation of the occlusion.")]
	public float PowerExponent = 1.8f;

	// Token: 0x04006A64 RID: 27236
	[Range(0f, 0.99f)]
	[Tooltip("Controls the initial occlusion contribution offset.")]
	public float Bias = 0.05f;

	// Token: 0x04006A65 RID: 27237
	[Range(0f, 1f)]
	[Tooltip("Controls the thickness occlusion contribution.")]
	public float Thickness = 1f;

	// Token: 0x04006A66 RID: 27238
	[Tooltip("Compute the Occlusion and Blur at half of the resolution.")]
	public bool Downsample = true;

	// Token: 0x04006A67 RID: 27239
	[Tooltip("Control parameters at faraway.")]
	[Header("Distance Fade")]
	public bool FadeEnabled;

	// Token: 0x04006A68 RID: 27240
	[Tooltip("Distance in Unity unities that start to fade.")]
	public float FadeStart = 100f;

	// Token: 0x04006A69 RID: 27241
	[Tooltip("Length distance to performe the transition.")]
	public float FadeLength = 50f;

	// Token: 0x04006A6A RID: 27242
	[Tooltip("Final Intensity parameter.")]
	[Range(0f, 1f)]
	public float FadeToIntensity;

	// Token: 0x04006A6B RID: 27243
	public Color FadeToTint = Color.black;

	// Token: 0x04006A6C RID: 27244
	[Tooltip("Final Radius parameter.")]
	[Range(0f, 32f)]
	public float FadeToRadius = 2f;

	// Token: 0x04006A6D RID: 27245
	[Tooltip("Final PowerExponent parameter.")]
	[Range(0f, 16f)]
	public float FadeToPowerExponent = 1.8f;

	// Token: 0x04006A6E RID: 27246
	[Range(0f, 1f)]
	[Tooltip("Final Thickness parameter.")]
	public float FadeToThickness = 1f;

	// Token: 0x04006A6F RID: 27247
	[Header("Bilateral Blur")]
	public bool BlurEnabled = true;

	// Token: 0x04006A70 RID: 27248
	[Range(1f, 4f)]
	[Tooltip("Radius in screen pixels.")]
	public int BlurRadius = 3;

	// Token: 0x04006A71 RID: 27249
	[Range(1f, 4f)]
	[Tooltip("Number of times that the Blur will repeat.")]
	public int BlurPasses = 1;

	// Token: 0x04006A72 RID: 27250
	[Tooltip("0 - Blured, 1 - Sharpened.")]
	[Range(0f, 20f)]
	public float BlurSharpness = 10f;

	// Token: 0x04006A73 RID: 27251
	[Tooltip("Accumulates the effect over the time.")]
	[Header("Temporal Filter")]
	public bool FilterEnabled = true;

	// Token: 0x04006A74 RID: 27252
	[Tooltip("Controls the accumulation decayment. 0 - Faster update, more flicker. 1 - Slow update (ghosting on moving objects), less flicker.")]
	[Range(0f, 1f)]
	public float FilterBlending = 0.5f;

	// Token: 0x04006A75 RID: 27253
	[Range(0f, 1f)]
	[Tooltip("Controls the discard sensibility based on the motion of the scene and objects. 0 - Discard less, reuse more (more ghost effect). 1 - Discard more, reuse less (less ghost effect).")]
	public float FilterResponse = 0.5f;

	// Token: 0x04006A76 RID: 27254
	[Tooltip("Enables directional variations.")]
	[NonSerialized]
	public bool TemporalDirections = true;

	// Token: 0x04006A77 RID: 27255
	[Tooltip("Enables offset variations.")]
	[NonSerialized]
	public bool TemporalOffsets = true;

	// Token: 0x04006A78 RID: 27256
	[Tooltip("Reduces ghosting effect near the objects's edges while moving.")]
	[NonSerialized]
	public bool TemporalDilation;

	// Token: 0x04006A79 RID: 27257
	[Tooltip("Uses the object movement information for calc new areas of occlusion.")]
	[NonSerialized]
	public bool UseMotionVectors = true;

	// Token: 0x02001334 RID: 4916
	public enum ApplicationMethod
	{
		// Token: 0x04006A7B RID: 27259
		PostEffect,
		// Token: 0x04006A7C RID: 27260
		Deferred,
		// Token: 0x04006A7D RID: 27261
		Debug
	}

	// Token: 0x02001335 RID: 4917
	public enum PerPixelNormalSource
	{
		// Token: 0x04006A7F RID: 27263
		None,
		// Token: 0x04006A80 RID: 27264
		Camera,
		// Token: 0x04006A81 RID: 27265
		GBuffer,
		// Token: 0x04006A82 RID: 27266
		GBufferOctaEncoded
	}

	// Token: 0x02001336 RID: 4918
	public enum SampleCountLevel
	{
		// Token: 0x04006A84 RID: 27268
		Low,
		// Token: 0x04006A85 RID: 27269
		Medium,
		// Token: 0x04006A86 RID: 27270
		High,
		// Token: 0x04006A87 RID: 27271
		VeryHigh
	}
}
