using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace VLB
{
	// Token: 0x02001390 RID: 5008
	public static class Consts
	{
		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06007327 RID: 29479 RVA: 0x0028B120 File Offset: 0x00289320
		public static HideFlags ProceduralObjectsHideFlags
		{
			get
			{
				if (!Consts.ProceduralObjectsVisibleInEditor)
				{
					return HideFlags.HideAndDontSave;
				}
				return HideFlags.DontSaveInEditor | HideFlags.NotEditable | HideFlags.DontSaveInBuild | HideFlags.DontUnloadUnusedAsset;
			}
		}

		// Token: 0x06007328 RID: 29480 RVA: 0x0028B130 File Offset: 0x00289330
		// Note: this type is marked as 'beforefieldinit'.
		static Consts()
		{
			BlendMode[] array = new BlendMode[3];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F186F2262AE48F2AA4F90C9A6B35913B0F6B0B895423B6267252259BFD357D3B).FieldHandle);
			Consts.BlendingMode_SrcFactor = array;
			BlendMode[] array2 = new BlendMode[3];
			RuntimeHelpers.InitializeArray(array2, fieldof(<PrivateImplementationDetails>.0A0EC6D4742068B4D88C6145B8224EF1DC240C8A305CDFC50C3AAF9121E6875D).FieldHandle);
			Consts.BlendingMode_DstFactor = array2;
			bool[] array3 = new bool[3];
			array3[0] = true;
			array3[1] = true;
			Consts.BlendingMode_AlphaAsBlack = array3;
		}

		// Token: 0x04006CB7 RID: 27831
		private const string HelpUrlBase = "http://saladgamer.com/vlb-doc/";

		// Token: 0x04006CB8 RID: 27832
		public const string HelpUrlBeam = "http://saladgamer.com/vlb-doc/comp-lightbeam/";

		// Token: 0x04006CB9 RID: 27833
		public const string HelpUrlDustParticles = "http://saladgamer.com/vlb-doc/comp-dustparticles/";

		// Token: 0x04006CBA RID: 27834
		public const string HelpUrlDynamicOcclusion = "http://saladgamer.com/vlb-doc/comp-dynocclusion/";

		// Token: 0x04006CBB RID: 27835
		public const string HelpUrlTriggerZone = "http://saladgamer.com/vlb-doc/comp-triggerzone/";

		// Token: 0x04006CBC RID: 27836
		public const string HelpUrlConfig = "http://saladgamer.com/vlb-doc/config/";

		// Token: 0x04006CBD RID: 27837
		public static readonly bool ProceduralObjectsVisibleInEditor = true;

		// Token: 0x04006CBE RID: 27838
		public static readonly Color FlatColor = Color.white;

		// Token: 0x04006CBF RID: 27839
		public const ColorMode ColorModeDefault = ColorMode.Flat;

		// Token: 0x04006CC0 RID: 27840
		public const float Alpha = 1f;

		// Token: 0x04006CC1 RID: 27841
		public const float SpotAngleDefault = 35f;

		// Token: 0x04006CC2 RID: 27842
		public const float SpotAngleMin = 0.1f;

		// Token: 0x04006CC3 RID: 27843
		public const float SpotAngleMax = 179.9f;

		// Token: 0x04006CC4 RID: 27844
		public const float ConeRadiusStart = 0.1f;

		// Token: 0x04006CC5 RID: 27845
		public const MeshType GeomMeshType = MeshType.Shared;

		// Token: 0x04006CC6 RID: 27846
		public const int GeomSidesDefault = 18;

		// Token: 0x04006CC7 RID: 27847
		public const int GeomSidesMin = 3;

		// Token: 0x04006CC8 RID: 27848
		public const int GeomSidesMax = 256;

		// Token: 0x04006CC9 RID: 27849
		public const int GeomSegmentsDefault = 5;

		// Token: 0x04006CCA RID: 27850
		public const int GeomSegmentsMin = 0;

		// Token: 0x04006CCB RID: 27851
		public const int GeomSegmentsMax = 64;

		// Token: 0x04006CCC RID: 27852
		public const bool GeomCap = false;

		// Token: 0x04006CCD RID: 27853
		public const AttenuationEquation AttenuationEquationDefault = AttenuationEquation.Quadratic;

		// Token: 0x04006CCE RID: 27854
		public const float AttenuationCustomBlending = 0.5f;

		// Token: 0x04006CCF RID: 27855
		public const float FadeStart = 0f;

		// Token: 0x04006CD0 RID: 27856
		public const float FadeEnd = 3f;

		// Token: 0x04006CD1 RID: 27857
		public const float FadeMinThreshold = 0.01f;

		// Token: 0x04006CD2 RID: 27858
		public const float DepthBlendDistance = 2f;

		// Token: 0x04006CD3 RID: 27859
		public const float CameraClippingDistance = 0.5f;

		// Token: 0x04006CD4 RID: 27860
		public const float FresnelPowMaxValue = 10f;

		// Token: 0x04006CD5 RID: 27861
		public const float FresnelPow = 8f;

		// Token: 0x04006CD6 RID: 27862
		public const float GlareFrontal = 0.5f;

		// Token: 0x04006CD7 RID: 27863
		public const float GlareBehind = 0.5f;

		// Token: 0x04006CD8 RID: 27864
		public const float NoiseIntensityMin = 0f;

		// Token: 0x04006CD9 RID: 27865
		public const float NoiseIntensityMax = 1f;

		// Token: 0x04006CDA RID: 27866
		public const float NoiseIntensityDefault = 0.5f;

		// Token: 0x04006CDB RID: 27867
		public const float NoiseScaleMin = 0.01f;

		// Token: 0x04006CDC RID: 27868
		public const float NoiseScaleMax = 2f;

		// Token: 0x04006CDD RID: 27869
		public const float NoiseScaleDefault = 0.5f;

		// Token: 0x04006CDE RID: 27870
		public static readonly Vector3 NoiseVelocityDefault = new Vector3(0.07f, 0.18f, 0.05f);

		// Token: 0x04006CDF RID: 27871
		public const BlendingMode BlendingModeDefault = BlendingMode.Additive;

		// Token: 0x04006CE0 RID: 27872
		public static readonly BlendMode[] BlendingMode_SrcFactor;

		// Token: 0x04006CE1 RID: 27873
		public static readonly BlendMode[] BlendingMode_DstFactor;

		// Token: 0x04006CE2 RID: 27874
		public static readonly bool[] BlendingMode_AlphaAsBlack;

		// Token: 0x04006CE3 RID: 27875
		public const float DynOcclusionMinSurfaceRatioDefault = 0.5f;

		// Token: 0x04006CE4 RID: 27876
		public const float DynOcclusionMinSurfaceRatioMin = 50f;

		// Token: 0x04006CE5 RID: 27877
		public const float DynOcclusionMinSurfaceRatioMax = 100f;

		// Token: 0x04006CE6 RID: 27878
		public const float DynOcclusionMaxSurfaceDotDefault = 0.25f;

		// Token: 0x04006CE7 RID: 27879
		public const float DynOcclusionMaxSurfaceAngleMin = 45f;

		// Token: 0x04006CE8 RID: 27880
		public const float DynOcclusionMaxSurfaceAngleMax = 90f;

		// Token: 0x04006CE9 RID: 27881
		public const int ConfigGeometryLayerIDDefault = 1;

		// Token: 0x04006CEA RID: 27882
		public const string ConfigGeometryTagDefault = "Untagged";

		// Token: 0x04006CEB RID: 27883
		public const RenderQueue ConfigGeometryRenderQueueDefault = RenderQueue.Transparent;

		// Token: 0x04006CEC RID: 27884
		public const bool ConfigGeometryForceSinglePassDefault = false;

		// Token: 0x04006CED RID: 27885
		public const int ConfigNoise3DSizeDefault = 64;

		// Token: 0x04006CEE RID: 27886
		public const int ConfigSharedMeshSides = 24;

		// Token: 0x04006CEF RID: 27887
		public const int ConfigSharedMeshSegments = 5;
	}
}
