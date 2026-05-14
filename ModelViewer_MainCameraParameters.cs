using System;
using UnityEngine;

namespace ModelViewer
{
	// Token: 0x02001658 RID: 5720
	[Serializable]
	public class ModelViewer_MainCameraParameters
	{
		// Token: 0x04007A81 RID: 31361
		[Header("Control")]
		public float orbitSpeed = 4f;

		// Token: 0x04007A82 RID: 31362
		public float mouseZoomSpeed = 1.2f;

		// Token: 0x04007A83 RID: 31363
		public float scrollZoomSpeed = 0.1f;

		// Token: 0x04007A84 RID: 31364
		public float panSpeed = 0.1f;

		// Token: 0x04007A85 RID: 31365
		public float moveSpeed = 0.05f;

		// Token: 0x04007A86 RID: 31366
		public float followLag;

		// Token: 0x04007A87 RID: 31367
		[Header("Lens")]
		[Header("                ")]
		[Range(0.01f, 360f)]
		public float fieldOfView = 15f;

		// Token: 0x04007A88 RID: 31368
		public float nearPlane = 0.05f;

		// Token: 0x04007A89 RID: 31369
		public float farPlane = 2500f;

		// Token: 0x04007A8A RID: 31370
		public ModelViewer_MainCameraParameters.OverlayType overlayType;

		// Token: 0x04007A8B RID: 31371
		[Range(0.01f, 100f)]
		public float Aspect = 4f;

		// Token: 0x04007A8C RID: 31372
		[Range(0.01f, 100f)]
		public float Ratio = 3f;

		// Token: 0x04007A8D RID: 31373
		[Header("                ")]
		[Header("Focus")]
		public bool depthOfField;

		// Token: 0x04007A8E RID: 31374
		public float focalLength = 3f;

		// Token: 0x04007A8F RID: 31375
		public float focalSize = 0.1f;

		// Token: 0x04007A90 RID: 31376
		public float apeture = 80f;

		// Token: 0x04007A91 RID: 31377
		public float maxBlurSize = 7f;

		// Token: 0x04007A92 RID: 31378
		public bool debugMode;

		// Token: 0x04007A93 RID: 31379
		[Header("                ")]
		[Range(0f, 360f)]
		[Header("Motion Blur")]
		public float shutterAngle;

		// Token: 0x04007A94 RID: 31380
		[Range(-100f, 100f)]
		[Header("Distortion")]
		[Header("                ")]
		public float barrelAndPincushion;

		// Token: 0x04007A95 RID: 31381
		[Range(0f, 1f)]
		public float chromaticAbberation;

		// Token: 0x04007A96 RID: 31382
		[Header("                ")]
		[Header("Post Effects")]
		public ModelViewer_MainCameraParameters.TonemappingMode ToneMapping = ModelViewer_MainCameraParameters.TonemappingMode.Neutral;

		// Token: 0x04007A97 RID: 31383
		public float Exposure = 2.34f;

		// Token: 0x04007A98 RID: 31384
		[Range(-100f, 100f)]
		public float Contrast;

		// Token: 0x04007A99 RID: 31385
		[Range(-100f, 100f)]
		public float Saturation;

		// Token: 0x04007A9A RID: 31386
		[Header("Sharpen")]
		[Header("                ")]
		public float Strength;

		// Token: 0x04007A9B RID: 31387
		public float limit;

		// Token: 0x04007A9C RID: 31388
		[Header("                ")]
		[Header("God Rays")]
		public bool GodRays = true;

		// Token: 0x04007A9D RID: 31389
		[Header("                ")]
		[Header("Bloom")]
		public float Brightness = 0.15f;

		// Token: 0x04007A9E RID: 31390
		public float Threshold = 1f;

		// Token: 0x04007A9F RID: 31391
		[Range(0f, 1f)]
		public float SoftKnee = 0.5f;

		// Token: 0x04007AA0 RID: 31392
		public float Clamp;

		// Token: 0x04007AA1 RID: 31393
		[Range(0f, 10f)]
		public float Diffusion = 8f;

		// Token: 0x04007AA2 RID: 31394
		[Range(0f, 1f)]
		public float AnamorphicRatio = 0.55f;

		// Token: 0x04007AA3 RID: 31395
		public Color Color = Color.white;

		// Token: 0x04007AA4 RID: 31396
		[Header("                ")]
		[Header("Vignette")]
		public float Darkness;

		// Token: 0x04007AA5 RID: 31397
		public float Sharpness;

		// Token: 0x04007AA6 RID: 31398
		[Header("Grain")]
		[Header("                ")]
		public bool Coloured = true;

		// Token: 0x04007AA7 RID: 31399
		[Range(0f, 1f)]
		public float Intensity;

		// Token: 0x04007AA8 RID: 31400
		[Range(0.3f, 3f)]
		public float Size = 1f;

		// Token: 0x04007AA9 RID: 31401
		[Range(0f, 1f)]
		public float luminanceContribution = 0.8f;

		// Token: 0x02001659 RID: 5721
		public enum OverlayType
		{
			// Token: 0x04007AAB RID: 31403
			None,
			// Token: 0x04007AAC RID: 31404
			RuleOfThirds,
			// Token: 0x04007AAD RID: 31405
			GoldenRatio,
			// Token: 0x04007AAE RID: 31406
			CrossHair,
			// Token: 0x04007AAF RID: 31407
			AspectRatio,
			// Token: 0x04007AB0 RID: 31408
			SafeFrames
		}

		// Token: 0x0200165A RID: 5722
		public enum TonemappingMode
		{
			// Token: 0x04007AB2 RID: 31410
			None,
			// Token: 0x04007AB3 RID: 31411
			Neutral,
			// Token: 0x04007AB4 RID: 31412
			ACES
		}
	}
}
