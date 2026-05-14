using System;
using UnityEngine;

// Token: 0x02000F20 RID: 3872
[ExecuteInEditMode]
public class VolumeClouds : SingletonComponent<global::VolumeClouds>
{
	// Token: 0x170007F2 RID: 2034
	// (get) Token: 0x0600663B RID: 26171 RVA: 0x0024C1CC File Offset: 0x0024A3CC
	public bool CloudsShouldBeEnabled
	{
		get
		{
			return this.QualityLevel != global::VolumeClouds.Quality.Off && base.enabled;
		}
	}

	// Token: 0x170007F3 RID: 2035
	// (get) Token: 0x0600663C RID: 26172 RVA: 0x0024C1E0 File Offset: 0x0024A3E0
	public bool CloudsEnabled
	{
		get
		{
			return this._cloudsEnabled;
		}
	}

	// Token: 0x0600663D RID: 26173 RVA: 0x0024C1E8 File Offset: 0x0024A3E8
	private void FetchShaderPropertyIDs()
	{
		char[] array = new char[]
		{
			'A',
			'B',
			'C',
			'D'
		};
		this.PID_InstabilityParams = new int[4, 3];
		this.PID_CoverageBaseParams = new int[4, 3];
		this.PID_CoverageDetailParams = new int[4, 3];
		this.PID_CoverageDetailWParams = new int[4, 2];
		this.PID_RadialLayerParams = new int[3, 2];
		this.PID_CurlNoiseParams = new int[4, 1];
		for (int i = 0; i < 4; i++)
		{
			this.PID_InstabilityParams[i, 0] = Shader.PropertyToID(string.Format("_InstabilityParams{0}0", array[i]));
			this.PID_InstabilityParams[i, 1] = Shader.PropertyToID(string.Format("_InstabilityParams{0}1", array[i]));
			this.PID_InstabilityParams[i, 2] = Shader.PropertyToID(string.Format("_InstabilityParams{0}2", array[i]));
			this.PID_CoverageBaseParams[i, 0] = Shader.PropertyToID(string.Format("_CoverageBaseParams{0}0", array[i]));
			this.PID_CoverageBaseParams[i, 1] = Shader.PropertyToID(string.Format("_CoverageBaseParams{0}1", array[i]));
			this.PID_CoverageBaseParams[i, 2] = Shader.PropertyToID(string.Format("_CoverageBaseParams{0}2", array[i]));
			this.PID_CoverageDetailParams[i, 0] = Shader.PropertyToID(string.Format("_CoverageDetailParams{0}0", array[i]));
			this.PID_CoverageDetailParams[i, 1] = Shader.PropertyToID(string.Format("_CoverageDetailParams{0}1", array[i]));
			this.PID_CoverageDetailParams[i, 2] = Shader.PropertyToID(string.Format("_CoverageDetailParams{0}2", array[i]));
			this.PID_CoverageDetailWParams[i, 0] = Shader.PropertyToID(string.Format("_CoverageDetailWParams{0}0", array[i]));
			this.PID_CoverageDetailWParams[i, 1] = Shader.PropertyToID(string.Format("_CoverageDetailWParams{0}1", array[i]));
			this.PID_CurlNoiseParams[i, 0] = Shader.PropertyToID(string.Format("_CurlParams{0}0", array[i]));
		}
		for (int j = 0; j < 3; j++)
		{
			this.PID_RadialLayerParams[j, 0] = Shader.PropertyToID(string.Format("_RadialLayerParams{0}0", array[j]));
			this.PID_RadialLayerParams[j, 1] = Shader.PropertyToID(string.Format("_RadialLayerParams{0}1", array[j]));
		}
	}

	// Token: 0x040055BE RID: 21950
	public bool UseRandomOffsets = true;

	// Token: 0x040055BF RID: 21951
	public global::VolumeCloudsConfig DefaultConfig;

	// Token: 0x040055C0 RID: 21952
	public global::VolumeCloudsCirrusConfig DefaultCirrusConfig;

	// Token: 0x040055C1 RID: 21953
	[Header("Shaders/Materials")]
	public ComputeShader MarchShader;

	// Token: 0x040055C2 RID: 21954
	public ComputeShader UpscaleShader;

	// Token: 0x040055C3 RID: 21955
	public ComputeShader ShadowMapShader;

	// Token: 0x040055C4 RID: 21956
	public ComputeShader AmbientShader;

	// Token: 0x040055C5 RID: 21957
	public global::VolumeClouds.Quality QualityLevel = global::VolumeClouds.Quality.High;

	// Token: 0x040055C6 RID: 21958
	private bool _cloudsEnabled;

	// Token: 0x040055C7 RID: 21959
	[Header("Textures")]
	public Texture CurlNoise;

	// Token: 0x040055C8 RID: 21960
	public Texture DetailNoise;

	// Token: 0x040055C9 RID: 21961
	public Texture BlueNoise;

	// Token: 0x040055CA RID: 21962
	public float WeatherTextureScale = 0.15f;

	// Token: 0x040055CB RID: 21963
	public float CirrusWeatherTextureScale = 0.15f;

	// Token: 0x040055CC RID: 21964
	public float DetailNoiseScale = 1.3f;

	// Token: 0x040055CD RID: 21965
	public float MipDistance = 25000f;

	// Token: 0x040055CE RID: 21966
	public float GroundRadius = 60000f;

	// Token: 0x040055CF RID: 21967
	public bool SunColorApplyContrast;

	// Token: 0x040055D0 RID: 21968
	public bool SunColorApplyFogginess;

	// Token: 0x040055D1 RID: 21969
	private static readonly int PID_DetailNoise = Shader.PropertyToID("_DetailNoise");

	// Token: 0x040055D2 RID: 21970
	private static readonly int PID_DetailScale = Shader.PropertyToID("_DetailScale");

	// Token: 0x040055D3 RID: 21971
	private static readonly int PID_Billows = Shader.PropertyToID("_Billows");

	// Token: 0x040055D4 RID: 21972
	private static readonly int PID_BillowsGamma = Shader.PropertyToID("_BillowsGamma");

	// Token: 0x040055D5 RID: 21973
	private static readonly int PID_BillowsFrequencyCurve = Shader.PropertyToID("_BillowsFrequencyCurve");

	// Token: 0x040055D6 RID: 21974
	private static readonly int PID_Wisps = Shader.PropertyToID("_Wisps");

	// Token: 0x040055D7 RID: 21975
	private static readonly int PID_WispsGamma = Shader.PropertyToID("_WispsGamma");

	// Token: 0x040055D8 RID: 21976
	private static readonly int PID_WispsFrequencyCurve = Shader.PropertyToID("_WispsFrequencyCurve");

	// Token: 0x040055D9 RID: 21977
	private static readonly int PID_DetailTypeDensityCurve = Shader.PropertyToID("_DetailTypeDensityCurve");

	// Token: 0x040055DA RID: 21978
	private static readonly int PID_DetailTypeHeightTransition = Shader.PropertyToID("_DetailTypeHeightTransition");

	// Token: 0x040055DB RID: 21979
	private static readonly int PID_WeatherMap = Shader.PropertyToID("_VolumeCloudsWeatherMap");

	// Token: 0x040055DC RID: 21980
	private static readonly int PID_WeatherScale = Shader.PropertyToID("_VolumeCloudsWeatherMapScale");

	// Token: 0x040055DD RID: 21981
	private static readonly int PID_Wind = Shader.PropertyToID("_VolumeCloudsWindVector");

	// Token: 0x040055DE RID: 21982
	private static readonly int PID_Coverage = Shader.PropertyToID("_Coverage");

	// Token: 0x040055DF RID: 21983
	private static readonly int PID_DensityScale = Shader.PropertyToID("_DensityScale");

	// Token: 0x040055E0 RID: 21984
	private static readonly int PID_DensityCurve = Shader.PropertyToID("_DensityCurve");

	// Token: 0x040055E1 RID: 21985
	private static readonly int PID_WispsDensitySoftening = Shader.PropertyToID("_WispsDensitySoftening");

	// Token: 0x040055E2 RID: 21986
	private static readonly int PID_MSIntensity = Shader.PropertyToID("_MSIntensity");

	// Token: 0x040055E3 RID: 21987
	private static readonly int PID_MSAbsorption = Shader.PropertyToID("_MSAbsorption");

	// Token: 0x040055E4 RID: 21988
	private static readonly int PID_MSMinDepth = Shader.PropertyToID("_MSMinDepth");

	// Token: 0x040055E5 RID: 21989
	private static readonly int PID_MSDepthFalloff = Shader.PropertyToID("_MSDepthFalloff");

	// Token: 0x040055E6 RID: 21990
	private static readonly int PID_Eccentricity = Shader.PropertyToID("_Eccentricity");

	// Token: 0x040055E7 RID: 21991
	private static readonly int PID_AmbientScatteringFalloff = Shader.PropertyToID("_AmbientScatteringFalloff");

	// Token: 0x040055E8 RID: 21992
	private static readonly int PID_ScatterBrightnessContrast = Shader.PropertyToID("_ScatterBrightnessContrast");

	// Token: 0x040055E9 RID: 21993
	private static readonly int PID_Absorption = Shader.PropertyToID("_Absorption");

	// Token: 0x040055EA RID: 21994
	private static readonly int PID_CloudTypeTop = Shader.PropertyToID("_CloudTypeTop");

	// Token: 0x040055EB RID: 21995
	private static readonly int PID_CloudTypeBottom = Shader.PropertyToID("_CloudTypeBottom");

	// Token: 0x040055EC RID: 21996
	private static readonly int PID_MipDistance = Shader.PropertyToID("_MipDistance");

	// Token: 0x040055ED RID: 21997
	private static readonly int PID_BlueNoise = Shader.PropertyToID("_BlueNoise");

	// Token: 0x040055EE RID: 21998
	private static readonly int PID_CirrusOpaqueness = Shader.PropertyToID("_CirrusOpaqueness");

	// Token: 0x040055EF RID: 21999
	private static readonly int PID_CirrusAbsorption = Shader.PropertyToID("_CirrusAbsorption");

	// Token: 0x040055F0 RID: 22000
	private static readonly int PID_CirrusEccentricity = Shader.PropertyToID("_CirrusEccentricity");

	// Token: 0x040055F1 RID: 22001
	private static readonly int PID_CirrusWeatherMap = Shader.PropertyToID("_CirrusWeatherMap");

	// Token: 0x040055F2 RID: 22002
	private static readonly int PID_CirrusWeatherMapScale = Shader.PropertyToID("_CirrusWeatherMapScale");

	// Token: 0x040055F3 RID: 22003
	private static readonly int PID_OutputTexture = Shader.PropertyToID("_OutputImage");

	// Token: 0x040055F4 RID: 22004
	private static readonly int PID_OutputImageSize = Shader.PropertyToID("_OutputImageSize");

	// Token: 0x040055F5 RID: 22005
	private static readonly int PID_CamPos = Shader.PropertyToID("_CamPos");

	// Token: 0x040055F6 RID: 22006
	private static readonly int PID_VolumeCloudTex = Shader.PropertyToID("_VolumeCloudTex");

	// Token: 0x040055F7 RID: 22007
	private static readonly int PID_VolumeCloudReflTex = Shader.PropertyToID("_VolumeCloudReflTex");

	// Token: 0x040055F8 RID: 22008
	private static readonly int PID_CloudTexSize = Shader.PropertyToID("_CloudTexSize");

	// Token: 0x040055F9 RID: 22009
	private static readonly int PID_FrameCount = Shader.PropertyToID("_FrameCount");

	// Token: 0x040055FA RID: 22010
	private static readonly int PID_CamProjInv = Shader.PropertyToID("_CamProjInv");

	// Token: 0x040055FB RID: 22011
	private static readonly int PID_StepCount = Shader.PropertyToID("_StepCount");

	// Token: 0x040055FC RID: 22012
	private static readonly int PID_StepCountLow = Shader.PropertyToID("_StepCountLow");

	// Token: 0x040055FD RID: 22013
	private static readonly int PID_VerticalProfileTopOffset = Shader.PropertyToID("_VerticalProfileTopOffset");

	// Token: 0x040055FE RID: 22014
	private static readonly int PID_VerticalProfileTopScale = Shader.PropertyToID("_VerticalProfileTopScale");

	// Token: 0x040055FF RID: 22015
	private static readonly int PID_VerticalProfileBottomOffset = Shader.PropertyToID("_VerticalProfileBottomOffset");

	// Token: 0x04005600 RID: 22016
	private static readonly int PID_VerticalProfileBottomScale = Shader.PropertyToID("_VerticalProfileBottomScale");

	// Token: 0x04005601 RID: 22017
	private static readonly int PID_WeatherScrollOffset = Shader.PropertyToID("_VolumeCloudsWeatherScrollOffset");

	// Token: 0x04005602 RID: 22018
	private static readonly int PID_BlueNoiseOffset = Shader.PropertyToID("_BlueNoiseOffset");

	// Token: 0x04005603 RID: 22019
	private static readonly int PID_RenderType = Shader.PropertyToID("_RenderType");

	// Token: 0x04005604 RID: 22020
	private static readonly int PID_NumRadialLayers = Shader.PropertyToID("_NumRadialLayers");

	// Token: 0x04005605 RID: 22021
	private static readonly int PID_LerpT = Shader.PropertyToID("_LerpT");

	// Token: 0x04005606 RID: 22022
	private static readonly int PID_LerpSourceImage = Shader.PropertyToID("_LerpSourceImage");

	// Token: 0x04005607 RID: 22023
	private static readonly int PID_LerpTargetImage = Shader.PropertyToID("_LerpTargetImage");

	// Token: 0x04005608 RID: 22024
	private static readonly int PID_DepthBuffer = Shader.PropertyToID("_CloudDepthBuffer");

	// Token: 0x04005609 RID: 22025
	private static readonly int PID_CamInvViewMatrix = Shader.PropertyToID("_CamInvViewMatrix");

	// Token: 0x0400560A RID: 22026
	private static readonly int PID_PrevImage = Shader.PropertyToID("_PrevOutputImage");

	// Token: 0x0400560B RID: 22027
	private static readonly int PID_LowResBuffer = Shader.PropertyToID("_LowResBuffer");

	// Token: 0x0400560C RID: 22028
	private static readonly int PID_SizeDivisor = Shader.PropertyToID("_SizeDivisor");

	// Token: 0x0400560D RID: 22029
	private static readonly int PID_ReprojectionMatrix = Shader.PropertyToID("_ReprojectionMatrix");

	// Token: 0x0400560E RID: 22030
	private static readonly int PID_FirstFrame = Shader.PropertyToID("_FirstFrame");

	// Token: 0x0400560F RID: 22031
	private static readonly int PID_CurrBlockOffsetX = Shader.PropertyToID("_CurrBlockOffsetX");

	// Token: 0x04005610 RID: 22032
	private static readonly int PID_CurrBlockOffsetY = Shader.PropertyToID("_CurrBlockOffsetY");

	// Token: 0x04005611 RID: 22033
	private static readonly int PID_ShadowInvViewProjMatrix = Shader.PropertyToID("_ShadowInvViewProjMatrix");

	// Token: 0x04005612 RID: 22034
	private static readonly int PID_CloudShadowViewProj = Shader.PropertyToID("_CloudShadowViewProj");

	// Token: 0x04005613 RID: 22035
	private static readonly int PID_CloudShadowMap = Shader.PropertyToID("_CloudShadowMap");

	// Token: 0x04005614 RID: 22036
	private static readonly int PID_CloudShadowNearFar = Shader.PropertyToID("_CloudShadowNearFar");

	// Token: 0x04005615 RID: 22037
	private static readonly int PID_SunColorScale = Shader.PropertyToID("_VolumeCloudsSunColorScale");

	// Token: 0x04005616 RID: 22038
	private static readonly int PID_MoonColorScale = Shader.PropertyToID("_VolumeCloudsMoonColorScale");

	// Token: 0x04005617 RID: 22039
	private static readonly int PID_AmbientColorScale = Shader.PropertyToID("_VolumeCloudsAmbientColorScale");

	// Token: 0x04005618 RID: 22040
	private static readonly int PID_AmbientSaturation = Shader.PropertyToID("_VolumeCloudsAmbientSaturation");

	// Token: 0x04005619 RID: 22041
	private static readonly int PID_MoonSaturation = Shader.PropertyToID("_VolumeCloudsMoonSaturation");

	// Token: 0x0400561A RID: 22042
	private static readonly int PID_VolumeCloudsGroundRadius = Shader.PropertyToID("_VolumeCloudsGroundRadius");

	// Token: 0x0400561B RID: 22043
	private static readonly int PID_CloudAmbientLight = Shader.PropertyToID("_CloudAmbientLight");

	// Token: 0x0400561C RID: 22044
	private static readonly int PID_WindShear = Shader.PropertyToID("_WindShear");

	// Token: 0x0400561D RID: 22045
	private static readonly int PID_ShadowDensityScale = Shader.PropertyToID("_VolumeCloudsShadowDensityScale");

	// Token: 0x0400561E RID: 22046
	private static readonly int PID_AtmosphereShadowDensityScale = Shader.PropertyToID("_VolumeCloudsAtmosphereShadowDensityScale");

	// Token: 0x0400561F RID: 22047
	private static readonly int PID_CloudHazeDensity = Shader.PropertyToID("_CloudHazeDensity");

	// Token: 0x04005620 RID: 22048
	private static readonly int PID_CloudHazeHeightFalloff = Shader.PropertyToID("_CloudHazeHeightFalloff");

	// Token: 0x04005621 RID: 22049
	private static readonly int PID_CloudHazeRampStartDistance = Shader.PropertyToID("_CloudHazeRampStartDistance");

	// Token: 0x04005622 RID: 22050
	private static readonly int PID_CloudHazeRampEndDistance = Shader.PropertyToID("_CloudHazeRampEndDistance");

	// Token: 0x04005623 RID: 22051
	private static readonly int PID_TODLerpValue = Shader.PropertyToID("_TOD_LerpValue");

	// Token: 0x04005624 RID: 22052
	private static readonly int PID_HorizonBuffer = Shader.PropertyToID("_HorizonBuffer");

	// Token: 0x04005625 RID: 22053
	private static readonly int PID_ApplySunContrast = Shader.PropertyToID("_VCloudsSunContrast");

	// Token: 0x04005626 RID: 22054
	private static readonly int PID_ApplySunFogginess = Shader.PropertyToID("_VCloudsSunFogginess");

	// Token: 0x04005627 RID: 22055
	private static readonly int PID_DetailScrollOffset = Shader.PropertyToID("_DetailScrollOffset");

	// Token: 0x04005628 RID: 22056
	private static readonly int PID_LerpedWeatherTextureCopy = Shader.PropertyToID("_LerpedWeatherTextureCopy");

	// Token: 0x04005629 RID: 22057
	private int[,] PID_InstabilityParams;

	// Token: 0x0400562A RID: 22058
	private int[,] PID_CoverageBaseParams;

	// Token: 0x0400562B RID: 22059
	private int[,] PID_CoverageDetailParams;

	// Token: 0x0400562C RID: 22060
	private int[,] PID_CoverageDetailWParams;

	// Token: 0x0400562D RID: 22061
	private int[,] PID_RadialLayerParams;

	// Token: 0x0400562E RID: 22062
	private int[,] PID_CurlNoiseParams;

	// Token: 0x0400562F RID: 22063
	public ComputeShader WeatherGenShader;

	// Token: 0x02000F21 RID: 3873
	public struct NoiseOffsets
	{
		// Token: 0x06006640 RID: 26176 RVA: 0x0024C9FC File Offset: 0x0024ABFC
		public static global::VolumeClouds.NoiseOffsets Default(global::VolumeCloudsWeatherLayerConfig cfg)
		{
			global::VolumeClouds.NoiseOffsets result = default(global::VolumeClouds.NoiseOffsets);
			result.CoverageBase.x = cfg.CoverageBase.Offset.x;
			result.CoverageBase.y = cfg.CoverageBase.Offset.y;
			result.CoverageDetailPerlin.x = cfg.CoverageDetailPerlin.Offset.x;
			result.CoverageDetailPerlin.y = cfg.CoverageDetailPerlin.Offset.y;
			result.CoverageDetailWorley.x = cfg.CoverageDetailWorley.Offset.x;
			result.CoverageDetailWorley.y = cfg.CoverageDetailWorley.Offset.y;
			return result;
		}

		// Token: 0x06006641 RID: 26177 RVA: 0x0024CABC File Offset: 0x0024ACBC
		private static Vector2 RandVector(ref uint seed)
		{
			uint num = seed + 1U;
			seed = num;
			float x = SeedRandom.Range(num, -100f, 100f);
			num = seed + 1U;
			seed = num;
			float y = SeedRandom.Range(num, -100f, 100f);
			return new Vector2(x, y);
		}

		// Token: 0x06006642 RID: 26178 RVA: 0x0024CB00 File Offset: 0x0024AD00
		public static global::VolumeClouds.NoiseOffsets Random(uint seed)
		{
			return new global::VolumeClouds.NoiseOffsets
			{
				CoverageBase = global::VolumeClouds.NoiseOffsets.RandVector(ref seed),
				CoverageDetailPerlin = global::VolumeClouds.NoiseOffsets.RandVector(ref seed),
				CoverageDetailWorley = global::VolumeClouds.NoiseOffsets.RandVector(ref seed)
			};
		}

		// Token: 0x04005630 RID: 22064
		public Vector2 CoverageBase;

		// Token: 0x04005631 RID: 22065
		public Vector2 CoverageDetailPerlin;

		// Token: 0x04005632 RID: 22066
		public Vector2 CoverageDetailWorley;
	}

	// Token: 0x02000F22 RID: 3874
	public enum Quality
	{
		// Token: 0x04005634 RID: 22068
		Off,
		// Token: 0x04005635 RID: 22069
		Low,
		// Token: 0x04005636 RID: 22070
		Medium,
		// Token: 0x04005637 RID: 22071
		High,
		// Token: 0x04005638 RID: 22072
		Ultra,
		// Token: 0x04005639 RID: 22073
		COUNT
	}
}
