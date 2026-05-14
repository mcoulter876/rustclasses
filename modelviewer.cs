using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

namespace ModelViewer
{
	// Token: 0x0200165C RID: 5724
	public class modelviewer : MonoBehaviour, IEditorComponent
	{
		// Token: 0x04007AC0 RID: 31424
		public GameObject cameraTarget;

		// Token: 0x04007AC1 RID: 31425
		[Header("                ")]
		public ModelViewer_RenderParameters Render;

		// Token: 0x04007AC2 RID: 31426
		public ModelViewer_MainCameraParameters MainCamera;

		// Token: 0x04007AC3 RID: 31427
		public ModelViewer_SkyParameters Sky;

		// Token: 0x04007AC4 RID: 31428
		[Header("                ")]
		[Header("                ")]
		[Header("Junk to clean up:")]
		public GameObject ruleOfThirds;

		// Token: 0x04007AC5 RID: 31429
		public GameObject goldenRatio;

		// Token: 0x04007AC6 RID: 31430
		public GameObject crosshair;

		// Token: 0x04007AC7 RID: 31431
		public GameObject aspectRatio;

		// Token: 0x04007AC8 RID: 31432
		public GameObject safeFrames;

		// Token: 0x04007AC9 RID: 31433
		private GameObject enabledOverlay;

		// Token: 0x04007ACA RID: 31434
		public AspectRatioFitter aspectRatioFitter;

		// Token: 0x04007ACB RID: 31435
		public AspectRatioFitter safeFrameAspectRatioFigger;

		// Token: 0x04007ACC RID: 31436
		public RustText aspectRatioLabel;

		// Token: 0x04007ACD RID: 31437
		private Vector3 startpos = new Vector3(0f, 130f, 60f);

		// Token: 0x04007ACE RID: 31438
		public Camera maincamera;

		// Token: 0x04007ACF RID: 31439
		public GameObject modelHolder;

		// Token: 0x04007AD0 RID: 31440
		public Transform skyDome;

		// Token: 0x04007AD1 RID: 31441
		public float skyrotateSpeed;

		// Token: 0x04007AD2 RID: 31442
		public Light sunLight;

		// Token: 0x04007AD3 RID: 31443
		public global::NGSS_Directional sunLightSoftShadows;

		// Token: 0x04007AD4 RID: 31444
		private GameObject orbitVector;

		// Token: 0x04007AD5 RID: 31445
		private Quaternion orbt_rot_original;

		// Token: 0x04007AD6 RID: 31446
		private Vector3 orbt_xform_original;

		// Token: 0x04007AD7 RID: 31447
		private global::SEScreenSpaceShadows screenSpaceShadows;

		// Token: 0x04007AD8 RID: 31448
		private global::AmplifyOcclusionBase ambientOcclusion;

		// Token: 0x04007AD9 RID: 31449
		public ReflectionProbe[] reflectionProbes;

		// Token: 0x04007ADA RID: 31450
		private TOD_Sky todSky;

		// Token: 0x04007ADB RID: 31451
		private UnityEngine.Rendering.PostProcessing.PostProcessVolume[] colorGradingVolumes;

		// Token: 0x04007ADC RID: 31452
		public UnityEngine.Rendering.PostProcessing.PostProcessVolume basePostProcess;

		// Token: 0x04007ADD RID: 31453
		public UnityEngine.Rendering.PostProcessing.PostProcessVolume sharpenvignettePostProcess;

		// Token: 0x04007ADE RID: 31454
		public UnityEngine.Rendering.PostProcessing.PostProcessVolume colorGradingPostProcess;

		// Token: 0x04007ADF RID: 31455
		private UnityEngine.Rendering.PostProcessing.LensDistortion lensDistortion;

		// Token: 0x04007AE0 RID: 31456
		private UnityEngine.Rendering.PostProcessing.ChromaticAberration chromaticAbberation;

		// Token: 0x04007AE1 RID: 31457
		private global::SharpenAndVignette sharpenAndVignette;

		// Token: 0x04007AE2 RID: 31458
		private UnityEngine.Rendering.PostProcessing.Bloom bloom;

		// Token: 0x04007AE3 RID: 31459
		private UnityEngine.Rendering.PostProcessing.Grain grain;

		// Token: 0x04007AE4 RID: 31460
		private UnityEngine.Rendering.PostProcessing.ColorGrading colorGrading;

		// Token: 0x04007AE5 RID: 31461
		private global::GodRays godRays;

		// Token: 0x04007AE6 RID: 31462
		private UnityEngine.Rendering.PostProcessing.MotionBlur motionBlur;

		// Token: 0x04007AE7 RID: 31463
		public Vector3 skyRotation;

		// Token: 0x04007AE8 RID: 31464
		public Vector3 cameraPosition;

		// Token: 0x04007AE9 RID: 31465
		public Vector3 cameraRotation;

		// Token: 0x04007AEA RID: 31466
		public float cameraZoom;

		// Token: 0x04007AEB RID: 31467
		public Vector3 orbitVectorPosition;
	}
}
