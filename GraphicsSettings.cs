using System;
using System.Linq;
using UnityEngine;

namespace ConVar
{
	// Token: 0x0200177F RID: 6015
	[ConsoleSystem.Factory("graphicssettings")]
	public class GraphicsSettings : ConsoleSystem
	{
		// Token: 0x06008B80 RID: 35712 RVA: 0x0031D27C File Offset: 0x0031B47C
		public static void SetMandatoryDefaults()
		{
			QualitySettings.useLegacyDetailDistribution = true;
			QualitySettings.terrainQualityOverrides = TerrainQualityOverrides.None;
			QualitySettings.shadowNearPlaneOffset = 2f;
			QualitySettings.shadowCascade2Split = 0.1f;
			QualitySettings.shadowCascade4Split = new Vector3(0.01f, 0.03f, 0.1f);
			QualitySettings.asyncUploadTimeSlice = 2;
			QualitySettings.asyncUploadBufferSize = 4;
			QualitySettings.asyncUploadPersistentBuffer = true;
			QualitySettings.maximumLODLevel = 0;
			QualitySettings.enableLODCrossFade = true;
			QualitySettings.skinWeights = SkinWeights.FourBones;
			QualitySettings.resolutionScalingFixedDPIFactor = 1f;
			QualitySettings.shadows = ShadowQuality.All;
			QualitySettings.shadowProjection = ShadowProjection.StableFit;
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06008B81 RID: 35713 RVA: 0x0031D2FC File Offset: 0x0031B4FC
		// (set) Token: 0x06008B82 RID: 35714 RVA: 0x0031D304 File Offset: 0x0031B504
		[ClientVar(Help = "The maximum number of pixel lights that should affect any object.", Saved = true)]
		public static int pixelLightCount
		{
			get
			{
				return QualitySettings.pixelLightCount;
			}
			set
			{
				QualitySettings.pixelLightCount = Mathf.Clamp(value, 0, 8);
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06008B83 RID: 35715 RVA: 0x0031D314 File Offset: 0x0031B514
		// (set) Token: 0x06008B84 RID: 35716 RVA: 0x0031D31C File Offset: 0x0031B51C
		[ClientVar(Help = "Indicates how many of the highest-resolution mips of each texture Unity does not upload at the given quality level.", Saved = true)]
		public static int globalTextureMipmapLimit
		{
			get
			{
				return QualitySettings.globalTextureMipmapLimit;
			}
			set
			{
				value = Mathf.Clamp(value, 0, 3);
				bool flag = QualitySettings.globalTextureMipmapLimit != value;
				QualitySettings.globalTextureMipmapLimit = value;
				if (flag && SingletonComponent<global::FoliageGrid>.Instance != null)
				{
					SingletonComponent<global::FoliageGrid>.Instance.OnGlobalTextureMipmapLimitChange();
				}
			}
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06008B85 RID: 35717 RVA: 0x0031D354 File Offset: 0x0031B554
		// (set) Token: 0x06008B86 RID: 35718 RVA: 0x0031D35C File Offset: 0x0031B55C
		[ClientVar(Help = "Global anisotropic filtering mode. 0-2. Disabled, enabled per-texture, force-enabled for all textures.", Saved = true)]
		public static int anisotropicFiltering
		{
			get
			{
				return (int)QualitySettings.anisotropicFiltering;
			}
			set
			{
				QualitySettings.anisotropicFiltering = (AnisotropicFiltering)Mathf.Clamp(value, 0, 2);
			}
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06008B87 RID: 35719 RVA: 0x0031D36C File Offset: 0x0031B56C
		// (set) Token: 0x06008B88 RID: 35720 RVA: 0x0031D374 File Offset: 0x0031B574
		[ClientVar(Help = "Should soft blending be used for particles?", Saved = true)]
		public static bool softParticles
		{
			get
			{
				return QualitySettings.softParticles;
			}
			set
			{
				QualitySettings.softParticles = value;
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06008B89 RID: 35721 RVA: 0x0031D37C File Offset: 0x0031B57C
		// (set) Token: 0x06008B8A RID: 35722 RVA: 0x0031D384 File Offset: 0x0031B584
		[ClientVar(Help = "Budget for how many ray casts can be performed per frame for approximate collision testing.", Saved = true)]
		public static int particleRaycastBudget
		{
			get
			{
				return QualitySettings.particleRaycastBudget;
			}
			set
			{
				QualitySettings.particleRaycastBudget = value;
			}
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06008B8B RID: 35723 RVA: 0x0031D38C File Offset: 0x0031B58C
		// (set) Token: 0x06008B8C RID: 35724 RVA: 0x0031D394 File Offset: 0x0031B594
		[ClientVar(Help = "If enabled, billboards will face towards camera position rather than camera orientation.", Saved = true)]
		public static bool billboardsFaceCameraPosition
		{
			get
			{
				return QualitySettings.billboardsFaceCameraPosition;
			}
			set
			{
				QualitySettings.billboardsFaceCameraPosition = value;
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06008B8D RID: 35725 RVA: 0x0031D39C File Offset: 0x0031B59C
		// (set) Token: 0x06008B8E RID: 35726 RVA: 0x0031D3A4 File Offset: 0x0031B5A4
		[ClientVar(Help = "The rendering mode of Shadowmask. 0 = Shadowmask 1 = Distance Shadowmask", Saved = true)]
		public static int shadowmaskMode
		{
			get
			{
				return (int)QualitySettings.shadowmaskMode;
			}
			set
			{
				QualitySettings.shadowmaskMode = (ShadowmaskMode)Mathf.Clamp(value, 0, 1);
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06008B8F RID: 35727 RVA: 0x0031D3B4 File Offset: 0x0031B5B4
		// (set) Token: 0x06008B90 RID: 35728 RVA: 0x0031D3BC File Offset: 0x0031B5BC
		[ClientVar(Help = "The default resolution of shadow maps. 0 = Low, 1 = Medium, 2 = High, 3 = Very High", Saved = true)]
		public static int shadowResolution
		{
			get
			{
				return (int)QualitySettings.shadowResolution;
			}
			set
			{
				QualitySettings.shadowResolution = (ShadowResolution)Mathf.Clamp(value, 0, 3);
			}
		}

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06008B91 RID: 35729 RVA: 0x0031D3CC File Offset: 0x0031B5CC
		// (set) Token: 0x06008B92 RID: 35730 RVA: 0x0031D3D4 File Offset: 0x0031B5D4
		[ClientVar(Help = "Shadow drawing distance percentage", Saved = true)]
		public static float shadowDistancePercent
		{
			get
			{
				return GraphicsSettings._shadowDistancePercent;
			}
			set
			{
				GraphicsSettings._shadowDistancePercent = Mathf.Clamp(value, 0f, 100f);
				GraphicsSettings.EnforceShadowDistanceBounds();
			}
		}

		// Token: 0x06008B93 RID: 35731 RVA: 0x0031D3F0 File Offset: 0x0031B5F0
		private static void EnforceShadowDistanceBounds()
		{
			float num = GraphicsSettings._shadowDistancePercent / 100f;
			float shadowDistance;
			if (QualitySettings.shadowCascades == 1)
			{
				shadowDistance = 100f;
			}
			else if (QualitySettings.shadowCascades == 2)
			{
				shadowDistance = 100f + 500f * num;
			}
			else
			{
				shadowDistance = 100f + 900f * num;
			}
			QualitySettings.shadowDistance = shadowDistance;
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06008B94 RID: 35732 RVA: 0x0031D448 File Offset: 0x0031B648
		// (set) Token: 0x06008B95 RID: 35733 RVA: 0x0031D450 File Offset: 0x0031B650
		[ClientVar(Help = "Number of cascades to use for directional light shadows. 1 = None, 2 = Two, 4 = Four", Saved = true)]
		public static int shadowCascades
		{
			get
			{
				return QualitySettings.shadowCascades;
			}
			set
			{
				QualitySettings.shadowCascades = GraphicsSettings.ForceOption(value, 2, new int[]
				{
					2,
					4
				});
				GraphicsSettings.EnforceShadowDistanceBounds();
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06008B96 RID: 35734 RVA: 0x0031D474 File Offset: 0x0031B674
		// (set) Token: 0x06008B97 RID: 35735 RVA: 0x0031D47C File Offset: 0x0031B67C
		[ClientVar(Help = "Enables or disables LOD Cross Fade.", Saved = true)]
		public static bool enableLODCrossFade
		{
			get
			{
				return QualitySettings.enableLODCrossFade;
			}
			set
			{
				QualitySettings.enableLODCrossFade = value;
			}
		}

		// Token: 0x06008B98 RID: 35736 RVA: 0x0031D484 File Offset: 0x0031B684
		private static int ForceOption(int value, int defaultValue, params int[] options)
		{
			if (options == null || options.Length == 0 || !options.Contains(value))
			{
				return defaultValue;
			}
			return value;
		}

		// Token: 0x040085EF RID: 34287
		private const float MinShadowDistance = 100f;

		// Token: 0x040085F0 RID: 34288
		private const float MaxShadowDistance2Split = 600f;

		// Token: 0x040085F1 RID: 34289
		private const float MaxShadowDistance4Split = 1000f;

		// Token: 0x040085F2 RID: 34290
		private static float _shadowDistancePercent = 100f;
	}
}
