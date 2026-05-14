using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

namespace ModelViewer
{
	// Token: 0x02001655 RID: 5717
	[Serializable]
	public class ModelViewer_RenderParameters
	{
		// Token: 0x04007A49 RID: 31305
		[Header("Anti Aliasing")]
		public UnityEngine.Rendering.PostProcessing.PostProcessLayer.Antialiasing antialiasing = UnityEngine.Rendering.PostProcessing.PostProcessLayer.Antialiasing.TemporalAntialiasing;

		// Token: 0x04007A4A RID: 31306
		[Range(1f, 4f)]
		[Header("Shadows")]
		public int shadowCascades = 4;

		// Token: 0x04007A4B RID: 31307
		[Range(1f, 3f)]
		public int shadowLights = 3;

		// Token: 0x04007A4C RID: 31308
		[Range(1f, 4f)]
		public int shadowMode = 4;

		// Token: 0x04007A4D RID: 31309
		public float shadowDistance = 50f;

		// Token: 0x04007A4E RID: 31310
		[Range(0f, 3f)]
		public int shadowQuality = 3;

		// Token: 0x04007A4F RID: 31311
		[Range(0f, 0.02f)]
		public float shadowSoftness = 0.01f;

		// Token: 0x04007A50 RID: 31312
		[Range(0f, 2f)]
		public float sunShadowBias = 0.01f;

		// Token: 0x04007A51 RID: 31313
		[Header("                ")]
		[Header("Contact Shadows")]
		public bool enableContactShadows = true;

		// Token: 0x04007A52 RID: 31314
		[Range(0f, 1f)]
		public float blendStrength = 1f;

		// Token: 0x04007A53 RID: 31315
		[Range(0f, 1f)]
		public float accumulation = 0.9f;

		// Token: 0x04007A54 RID: 31316
		[Range(0.1f, 5f)]
		public float lengthFade = 0.7f;

		// Token: 0x04007A55 RID: 31317
		[Range(0.01f, 5f)]
		public float range = 0.7f;

		// Token: 0x04007A56 RID: 31318
		[Range(0f, 1f)]
		public float zThickness = 0.1f;

		// Token: 0x04007A57 RID: 31319
		[Range(2f, 92f)]
		public int samples = 32;

		// Token: 0x04007A58 RID: 31320
		[Range(0.5f, 4f)]
		public float nearSampleQuality = 1.5f;

		// Token: 0x04007A59 RID: 31321
		[Range(0f, 1f)]
		public float traceBias = 0.03f;

		// Token: 0x04007A5A RID: 31322
		[Header("Ambient Occlusion")]
		[Header("                ")]
		public bool enableAmbientOcclusion = true;

		// Token: 0x04007A5B RID: 31323
		public ModelViewer_RenderParameters.SampleCountLevel SampleCount = ModelViewer_RenderParameters.SampleCountLevel.Medium;

		// Token: 0x04007A5C RID: 31324
		public float Intensity = 1f;

		// Token: 0x04007A5D RID: 31325
		public Color Tint = Color.black;

		// Token: 0x04007A5E RID: 31326
		[Range(0f, 32f)]
		[Tooltip("Radius spread of the occlusion.")]
		public float Radius = 2f;

		// Token: 0x04007A5F RID: 31327
		[Range(0f, 16f)]
		[Tooltip("Power exponent attenuation of the occlusion.")]
		public float PowerExponent = 1.8f;

		// Token: 0x04007A60 RID: 31328
		[Range(0f, 0.99f)]
		[Tooltip("Controls the initial occlusion contribution offset.")]
		public float Bias = 0.05f;

		// Token: 0x04007A61 RID: 31329
		[Range(0f, 1f)]
		[Tooltip("Controls the thickness occlusion contribution.")]
		public float Thickness = 1f;

		// Token: 0x04007A62 RID: 31330
		[Tooltip("Compute the Occlusion and Blur at half of the resolution.")]
		public bool Downsample = true;

		// Token: 0x04007A63 RID: 31331
		[Tooltip("Control parameters at faraway.")]
		public bool FadeEnabled;

		// Token: 0x04007A64 RID: 31332
		[Tooltip("Distance in Unity unities that start to fade.")]
		public float FadeStart = 100f;

		// Token: 0x04007A65 RID: 31333
		[Tooltip("Length distance to performe the transition.")]
		public float FadeLength = 50f;

		// Token: 0x04007A66 RID: 31334
		[Tooltip("Final Intensity parameter.")]
		[Range(0f, 1f)]
		public float FadeToIntensity;

		// Token: 0x04007A67 RID: 31335
		public Color FadeToTint = Color.black;

		// Token: 0x04007A68 RID: 31336
		[Tooltip("Final Radius parameter.")]
		[Range(0f, 32f)]
		public float FadeToRadius = 2f;

		// Token: 0x04007A69 RID: 31337
		[Tooltip("Final PowerExponent parameter.")]
		[Range(0f, 16f)]
		public float FadeToPowerExponent = 1.8f;

		// Token: 0x04007A6A RID: 31338
		[Range(0f, 1f)]
		[Tooltip("Final Thickness parameter.")]
		public float FadeToThickness = 1f;

		// Token: 0x04007A6B RID: 31339
		[Header("                ")]
		[Header("Reflections")]
		public ReflectionProbeMode Type = ReflectionProbeMode.Realtime;

		// Token: 0x04007A6C RID: 31340
		public ReflectionProbeRefreshMode RefreshMode = ReflectionProbeRefreshMode.EveryFrame;

		// Token: 0x04007A6D RID: 31341
		public ReflectionProbeTimeSlicingMode TimeSlicing = ReflectionProbeTimeSlicingMode.IndividualFaces;

		// Token: 0x04007A6E RID: 31342
		public ModelViewer_RenderParameters.renderResolution resolution;

		// Token: 0x04007A6F RID: 31343
		public float reflectionShadowDistance = 100f;

		// Token: 0x04007A70 RID: 31344
		public LayerMask cullingMask;

		// Token: 0x04007A71 RID: 31345
		public float reflectionClippingPlaneNear = 0.1f;

		// Token: 0x04007A72 RID: 31346
		public float reflectionClippingPlaneFar = 100f;

		// Token: 0x02001656 RID: 5718
		public enum SampleCountLevel
		{
			// Token: 0x04007A74 RID: 31348
			Low,
			// Token: 0x04007A75 RID: 31349
			Medium,
			// Token: 0x04007A76 RID: 31350
			High,
			// Token: 0x04007A77 RID: 31351
			VeryHigh
		}

		// Token: 0x02001657 RID: 5719
		public enum renderResolution
		{
			// Token: 0x04007A79 RID: 31353
			_16,
			// Token: 0x04007A7A RID: 31354
			_32,
			// Token: 0x04007A7B RID: 31355
			_64,
			// Token: 0x04007A7C RID: 31356
			_128,
			// Token: 0x04007A7D RID: 31357
			_256,
			// Token: 0x04007A7E RID: 31358
			_512,
			// Token: 0x04007A7F RID: 31359
			_1024,
			// Token: 0x04007A80 RID: 31360
			_2048
		}
	}
}
