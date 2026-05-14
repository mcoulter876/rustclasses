using System;
using System.Collections.Generic;
using System.Linq;
using Rust;
using UnityEngine;

// Token: 0x02000A68 RID: 2664
public class Climate : SingletonComponent<global::Climate>
{
	// Token: 0x17000683 RID: 1667
	// (get) Token: 0x060053EE RID: 21486 RVA: 0x001E0784 File Offset: 0x001DE984
	// (set) Token: 0x060053EF RID: 21487 RVA: 0x001E078C File Offset: 0x001DE98C
	public float WeatherStateBlend { get; set; }

	// Token: 0x17000684 RID: 1668
	// (get) Token: 0x060053F0 RID: 21488 RVA: 0x001E0798 File Offset: 0x001DE998
	// (set) Token: 0x060053F1 RID: 21489 RVA: 0x001E07A0 File Offset: 0x001DE9A0
	public uint WeatherSeedPrevious { get; set; }

	// Token: 0x17000685 RID: 1669
	// (get) Token: 0x060053F2 RID: 21490 RVA: 0x001E07AC File Offset: 0x001DE9AC
	// (set) Token: 0x060053F3 RID: 21491 RVA: 0x001E07B4 File Offset: 0x001DE9B4
	public uint WeatherSeedTarget { get; set; }

	// Token: 0x17000686 RID: 1670
	// (get) Token: 0x060053F4 RID: 21492 RVA: 0x001E07C0 File Offset: 0x001DE9C0
	// (set) Token: 0x060053F5 RID: 21493 RVA: 0x001E07C8 File Offset: 0x001DE9C8
	public uint WeatherSeedNext { get; set; }

	// Token: 0x17000687 RID: 1671
	// (get) Token: 0x060053F6 RID: 21494 RVA: 0x001E07D4 File Offset: 0x001DE9D4
	// (set) Token: 0x060053F7 RID: 21495 RVA: 0x001E07DC File Offset: 0x001DE9DC
	public global::WeatherPreset WeatherStatePrevious { get; set; }

	// Token: 0x17000688 RID: 1672
	// (get) Token: 0x060053F8 RID: 21496 RVA: 0x001E07E8 File Offset: 0x001DE9E8
	// (set) Token: 0x060053F9 RID: 21497 RVA: 0x001E07F0 File Offset: 0x001DE9F0
	public global::WeatherPreset WeatherStateTarget { get; set; }

	// Token: 0x17000689 RID: 1673
	// (get) Token: 0x060053FA RID: 21498 RVA: 0x001E07FC File Offset: 0x001DE9FC
	// (set) Token: 0x060053FB RID: 21499 RVA: 0x001E0804 File Offset: 0x001DEA04
	public global::WeatherPreset WeatherStateNext { get; set; }

	// Token: 0x1700068A RID: 1674
	// (get) Token: 0x060053FC RID: 21500 RVA: 0x001E0810 File Offset: 0x001DEA10
	// (set) Token: 0x060053FD RID: 21501 RVA: 0x001E0818 File Offset: 0x001DEA18
	public global::WeatherPreset DeepSeaWeatherState { get; private set; }

	// Token: 0x1700068B RID: 1675
	// (get) Token: 0x060053FE RID: 21502 RVA: 0x001E0824 File Offset: 0x001DEA24
	// (set) Token: 0x060053FF RID: 21503 RVA: 0x001E082C File Offset: 0x001DEA2C
	public global::WeatherPreset WeatherState { get; set; }

	// Token: 0x1700068C RID: 1676
	// (get) Token: 0x06005400 RID: 21504 RVA: 0x001E0838 File Offset: 0x001DEA38
	// (set) Token: 0x06005401 RID: 21505 RVA: 0x001E0840 File Offset: 0x001DEA40
	public global::WeatherPreset WeatherClampsMin { get; private set; }

	// Token: 0x1700068D RID: 1677
	// (get) Token: 0x06005402 RID: 21506 RVA: 0x001E084C File Offset: 0x001DEA4C
	// (set) Token: 0x06005403 RID: 21507 RVA: 0x001E0854 File Offset: 0x001DEA54
	public global::WeatherPreset WeatherClampsMax { get; private set; }

	// Token: 0x1700068E RID: 1678
	// (get) Token: 0x06005404 RID: 21508 RVA: 0x001E0860 File Offset: 0x001DEA60
	// (set) Token: 0x06005405 RID: 21509 RVA: 0x001E0868 File Offset: 0x001DEA68
	public global::WeatherPreset WeatherOverrides { get; set; }

	// Token: 0x1700068F RID: 1679
	// (get) Token: 0x06005406 RID: 21510 RVA: 0x001E0874 File Offset: 0x001DEA74
	// (set) Token: 0x06005407 RID: 21511 RVA: 0x001E087C File Offset: 0x001DEA7C
	public global::LegacyWeatherState Overrides { get; set; }

	// Token: 0x06005408 RID: 21512 RVA: 0x001E0888 File Offset: 0x001DEA88
	protected override void Awake()
	{
		base.Awake();
		this.WeatherState = (ScriptableObject.CreateInstance(typeof(global::WeatherPreset)) as global::WeatherPreset);
		this.WeatherClampsMin = (ScriptableObject.CreateInstance(typeof(global::WeatherPreset)) as global::WeatherPreset);
		this.WeatherClampsMax = (ScriptableObject.CreateInstance(typeof(global::WeatherPreset)) as global::WeatherPreset);
		this.WeatherOverrides = (ScriptableObject.CreateInstance(typeof(global::WeatherPreset)) as global::WeatherPreset);
		this.WeatherState = (ScriptableObject.CreateInstance(typeof(global::WeatherPreset)) as global::WeatherPreset);
		this.DeepSeaWeatherState = (ScriptableObject.CreateInstance(typeof(global::WeatherPreset)) as global::WeatherPreset);
		this.WeatherState.Reset();
		this.DeepSeaWeatherState.Reset();
		this.WeatherClampsMin.Reset();
		this.WeatherClampsMax.Reset();
		this.WeatherOverrides.Reset();
		this.Overrides = new global::LegacyWeatherState(this.WeatherOverrides);
	}

	// Token: 0x06005409 RID: 21513 RVA: 0x001E0980 File Offset: 0x001DEB80
	protected override void OnDestroy()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		base.OnDestroy();
		if (this.WeatherState != null)
		{
			UnityEngine.Object.Destroy(this.WeatherState);
		}
		if (this.WeatherClampsMin != null)
		{
			UnityEngine.Object.Destroy(this.WeatherClampsMin);
		}
		if (this.WeatherClampsMax != null)
		{
			UnityEngine.Object.Destroy(this.WeatherClampsMax);
		}
		if (this.WeatherOverrides != null)
		{
			UnityEngine.Object.Destroy(this.WeatherOverrides);
		}
	}

	// Token: 0x0600540A RID: 21514 RVA: 0x001E0A00 File Offset: 0x001DEC00
	private void GetPresetVCloudConfigs(global::WeatherPreset preset, uint seed, out global::VolumeCloudsConfig cfg, out global::VolumeCloudsCirrusConfig cfgCirrus, out global::VolumeCloudsRadialWeatherLayerConfig cfgStorm)
	{
		if (preset.VolumeCloudsConfigs != null && preset.VolumeCloudsConfigs.Length != 0)
		{
			cfg = preset.VolumeCloudsConfigs[SeedRandom.Range(seed, 0, preset.VolumeCloudsConfigs.Length)];
		}
		else if (this.DefaultCloudConfigs.Length == 0)
		{
			Debug.LogError("Current weather profile has no cloud config, and default cloud config list is empty!  This shouldn't be so");
			cfg = null;
		}
		else
		{
			cfg = this.DefaultCloudConfigs[SeedRandom.Range(seed, 0, this.DefaultCloudConfigs.Length)];
		}
		if (preset.VolumeCloudsCirrusConfigs != null && preset.VolumeCloudsCirrusConfigs.Length != 0)
		{
			cfgCirrus = preset.VolumeCloudsCirrusConfigs[SeedRandom.Range(seed, 0, preset.VolumeCloudsCirrusConfigs.Length)];
		}
		else if (this.DefaultCirrusConfigs.Length == 0)
		{
			Debug.LogError("Current weather profile has no cirrus cloud config, and default cirrus cloud config list is empty!  This shouldn't be so");
			cfgCirrus = null;
		}
		else
		{
			cfgCirrus = this.DefaultCirrusConfigs[SeedRandom.Range(seed, 0, this.DefaultCirrusConfigs.Length)];
		}
		if (preset.VolumeCloudsStormLayers != null && preset.VolumeCloudsStormLayers.Length != 0)
		{
			cfgStorm = preset.VolumeCloudsStormLayers[SeedRandom.Range(seed, 0, preset.VolumeCloudsStormLayers.Length)];
			return;
		}
		cfgStorm = null;
	}

	// Token: 0x0600540B RID: 21515 RVA: 0x001E0AF8 File Offset: 0x001DECF8
	public void Update()
	{
		if (Rust.Application.isReceiving)
		{
			return;
		}
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (!TOD_Sky.Instance)
		{
			return;
		}
		TOD_Sky instance = TOD_Sky.Instance;
		long num = (long)((ulong)global::World.Seed + (ulong)instance.Cycle.Ticks);
		long num2 = 648000000000L;
		long num3 = 216000000000L;
		long num4 = num / num2;
		this.WeatherStateBlend = Mathf.InverseLerp(0f, (float)num3, (float)(num % num2));
		this.WeatherStatePrevious = this.GetWeatherPreset(this.WeatherSeedPrevious = this.GetSeedFromLong(num4));
		this.WeatherStateTarget = this.GetWeatherPreset(this.WeatherSeedTarget = this.GetSeedFromLong(num4 + 1L));
		this.WeatherStateNext = this.GetWeatherPreset(this.WeatherSeedNext = this.GetSeedFromLong(num4 + 2L));
		this.WeatherState.Fade(this.WeatherStatePrevious, this.WeatherStateTarget, this.WeatherStateBlend);
		this.WeatherState.Override(this.WeatherOverrides);
		global::DeepSeaManager serverInstance = global::PointEntity<global::DeepSeaManager>.ServerInstance;
		if (serverInstance != null)
		{
			float wipeWeatherLerp = serverInstance.GetWipeWeatherLerp();
			this.DeepSeaWeatherState.Fade(this.DeepSeaCalmWeather, this.DeepSeaWipeWeather, wipeWeatherLerp);
		}
	}

	// Token: 0x0600540C RID: 21516 RVA: 0x001E0C34 File Offset: 0x001DEE34
	private static bool Initialized()
	{
		return SingletonComponent<global::Climate>.Instance && SingletonComponent<global::Climate>.Instance.WeatherStatePrevious && SingletonComponent<global::Climate>.Instance.WeatherStateTarget && SingletonComponent<global::Climate>.Instance.WeatherStateNext && SingletonComponent<global::Climate>.Instance.WeatherState && SingletonComponent<global::Climate>.Instance.WeatherClampsMin && SingletonComponent<global::Climate>.Instance.WeatherOverrides;
	}

	// Token: 0x0600540D RID: 21517 RVA: 0x001E0CC4 File Offset: 0x001DEEC4
	public static float GetClouds(Vector3 position)
	{
		if (!global::Climate.Initialized())
		{
			return 0f;
		}
		return SingletonComponent<global::Climate>.Instance.WeatherState.Clouds.Coverage;
	}

	// Token: 0x0600540E RID: 21518 RVA: 0x001E0CE8 File Offset: 0x001DEEE8
	public static float GetFog(Vector3 position)
	{
		if (!global::Climate.Initialized())
		{
			return 0f;
		}
		return SingletonComponent<global::Climate>.Instance.WeatherState.Atmosphere.Fogginess;
	}

	// Token: 0x0600540F RID: 21519 RVA: 0x001E0D0C File Offset: 0x001DEF0C
	public static float GetWind(Vector3 position)
	{
		if (!global::Climate.Initialized())
		{
			return 0f;
		}
		return SingletonComponent<global::Climate>.Instance.WeatherState.Wind;
	}

	// Token: 0x06005410 RID: 21520 RVA: 0x001E0D2C File Offset: 0x001DEF2C
	public static float GetThunder(Vector3 position)
	{
		if (!global::Climate.Initialized())
		{
			return 0f;
		}
		if (global::DeepSeaManager.IsInsideDeepSea(position))
		{
			return SingletonComponent<global::Climate>.Instance.DeepSeaWeatherState.Thunder;
		}
		float thunder = SingletonComponent<global::Climate>.Instance.WeatherOverrides.Thunder;
		if (thunder >= 0f)
		{
			return thunder;
		}
		float thunder2 = SingletonComponent<global::Climate>.Instance.WeatherState.Thunder;
		float thunder3 = SingletonComponent<global::Climate>.Instance.WeatherStatePrevious.Thunder;
		float thunder4 = SingletonComponent<global::Climate>.Instance.WeatherStateTarget.Thunder;
		if (thunder3 > 0f && thunder2 > 0.5f * thunder3)
		{
			return thunder2;
		}
		if (thunder4 > 0f && thunder2 > 0.5f * thunder4)
		{
			return thunder2;
		}
		return 0f;
	}

	// Token: 0x06005411 RID: 21521 RVA: 0x001E0DD8 File Offset: 0x001DEFD8
	public static float GetRainbow(Vector3 position)
	{
		if (!global::Climate.Initialized())
		{
			return 0f;
		}
		TOD_Sky instance = TOD_Sky.Instance;
		if (!instance || !instance.IsDay || instance.LerpValue < 1f)
		{
			return 0f;
		}
		if (global::Climate.GetFog(position) > 0.25f)
		{
			return 0f;
		}
		float num = global::TerrainMeta.BiomeMap ? global::TerrainMeta.BiomeMap.GetBiome(position, 3) : 0f;
		if (num <= 0f)
		{
			return 0f;
		}
		float rainbow = SingletonComponent<global::Climate>.Instance.WeatherOverrides.Rainbow;
		if (rainbow >= 0f)
		{
			return rainbow * num;
		}
		if (SingletonComponent<global::Climate>.Instance.WeatherState.Rainbow <= 0f)
		{
			return 0f;
		}
		if (SingletonComponent<global::Climate>.Instance.WeatherStateTarget.Rainbow > 0f)
		{
			return 0f;
		}
		float rainbow2 = SingletonComponent<global::Climate>.Instance.WeatherStatePrevious.Rainbow;
		float num2 = SeedRandom.Value(SingletonComponent<global::Climate>.Instance.WeatherSeedPrevious);
		if (rainbow2 < num2)
		{
			return 0f;
		}
		return num;
	}

	// Token: 0x06005412 RID: 21522 RVA: 0x001E0EDC File Offset: 0x001DF0DC
	public static float GetAurora(Vector3 position)
	{
		if (!global::Climate.Initialized())
		{
			return 0f;
		}
		TOD_Sky instance = TOD_Sky.Instance;
		if (!instance || !instance.IsNight || instance.LerpValue > 0f)
		{
			return 0f;
		}
		if (global::Climate.GetClouds(position) > 0.1f)
		{
			return 0f;
		}
		if (global::Climate.GetFog(position) > 0.1f)
		{
			return 0f;
		}
		if (!global::TerrainMeta.BiomeMap)
		{
			return 0f;
		}
		return global::TerrainMeta.BiomeMap.GetBiome(position, 8);
	}

	// Token: 0x06005413 RID: 21523 RVA: 0x001E0F64 File Offset: 0x001DF164
	public static float GetRain(Vector3 position)
	{
		if (!global::Climate.Initialized())
		{
			return 0f;
		}
		if (global::DeepSeaManager.IsInsidePortal(position, global::DeepSeaPortal.PortalModeEnum.Entrance) || global::DeepSeaManager.IsInsidePortal(position, global::DeepSeaPortal.PortalModeEnum.Exit))
		{
			return SingletonComponent<global::Climate>.Instance.WeatherState.Rain;
		}
		float t = global::TerrainMeta.BiomeMap ? global::TerrainMeta.BiomeMap.GetBiome(position, 1) : 0f;
		float num = global::TerrainMeta.BiomeMap ? global::TerrainMeta.BiomeMap.GetBiome(position, 8) : 0f;
		return SingletonComponent<global::Climate>.Instance.WeatherState.Rain * Mathf.Lerp(1f, 0.5f, t) * (1f - num);
	}

	// Token: 0x06005414 RID: 21524 RVA: 0x001E1008 File Offset: 0x001DF208
	public static float GetSnow(Vector3 position)
	{
		if (!global::Climate.Initialized())
		{
			return 0f;
		}
		float num = global::TerrainMeta.BiomeMap ? global::TerrainMeta.BiomeMap.GetBiome(position, 8) : 0f;
		if (num != 0f && global::DeepSeaManager.IsInsidePortal(position, global::DeepSeaPortal.PortalModeEnum.Entrance))
		{
			return 0f;
		}
		return SingletonComponent<global::Climate>.Instance.WeatherState.Rain * num;
	}

	// Token: 0x06005415 RID: 21525 RVA: 0x001E106C File Offset: 0x001DF26C
	public static float GetTemperature(Vector3 position)
	{
		if (!global::Climate.Initialized())
		{
			return 15f;
		}
		TOD_Sky instance = TOD_Sky.Instance;
		if (!instance)
		{
			return 15f;
		}
		global::Climate.ClimateParameters climateParameters;
		global::Climate.ClimateParameters climateParameters2;
		float t = SingletonComponent<global::Climate>.Instance.FindBlendParameters(position, out climateParameters, out climateParameters2);
		if (climateParameters == null || climateParameters2 == null)
		{
			return 15f;
		}
		float hour = instance.Cycle.Hour;
		float a = climateParameters.Temperature.Evaluate(hour);
		float b = climateParameters2.Temperature.Evaluate(hour);
		return Mathf.Lerp(a, b, t);
	}

	// Token: 0x06005416 RID: 21526 RVA: 0x001E10E8 File Offset: 0x001DF2E8
	private uint GetSeedFromLong(long val)
	{
		uint result = (uint)((val % (long)((ulong)-1) + (long)((ulong)-1)) % (long)((ulong)-1));
		SeedRandom.Wanghash(ref result);
		SeedRandom.Wanghash(ref result);
		SeedRandom.Wanghash(ref result);
		return result;
	}

	// Token: 0x06005417 RID: 21527 RVA: 0x001E111C File Offset: 0x001DF31C
	private global::WeatherPreset GetWeatherPreset(uint seed)
	{
		float max = this.Weather.ClearChance + this.Weather.DustChance + this.Weather.FogChance + this.Weather.OvercastChance + this.Weather.StormChance + this.Weather.RainChance;
		float num = SeedRandom.Range(ref seed, 0f, max);
		if (num < this.Weather.RainChance)
		{
			return this.GetWeatherPreset(seed, global::WeatherPresetType.Rain);
		}
		if (num < this.Weather.RainChance + this.Weather.StormChance)
		{
			return this.GetWeatherPreset(seed, global::WeatherPresetType.Storm);
		}
		if (num < this.Weather.RainChance + this.Weather.StormChance + this.Weather.OvercastChance)
		{
			return this.GetWeatherPreset(seed, global::WeatherPresetType.Overcast);
		}
		if (num < this.Weather.RainChance + this.Weather.StormChance + this.Weather.OvercastChance + this.Weather.FogChance)
		{
			return this.GetWeatherPreset(seed, global::WeatherPresetType.Fog);
		}
		if (num < this.Weather.RainChance + this.Weather.StormChance + this.Weather.OvercastChance + this.Weather.FogChance + this.Weather.DustChance)
		{
			return this.GetWeatherPreset(seed, global::WeatherPresetType.Dust);
		}
		return this.GetWeatherPreset(seed, global::WeatherPresetType.Clear);
	}

	// Token: 0x06005418 RID: 21528 RVA: 0x001E1274 File Offset: 0x001DF474
	private global::WeatherPreset GetWeatherPreset(uint seed, global::WeatherPresetType type)
	{
		if (this.presetLookup == null)
		{
			this.presetLookup = new Dictionary<global::WeatherPresetType, global::WeatherPreset[]>();
		}
		global::WeatherPreset[] array;
		if (!this.presetLookup.TryGetValue(type, out array))
		{
			this.presetLookup.Add(type, array = this.CacheWeatherPresets(type));
		}
		return array.GetRandom(ref seed);
	}

	// Token: 0x06005419 RID: 21529 RVA: 0x001E12C4 File Offset: 0x001DF4C4
	public global::WeatherPreset[] CacheWeatherPresets(global::WeatherPresetType type)
	{
		return (from x in this.WeatherPresets
		where x.Type == type
		select x).ToArray<global::WeatherPreset>();
	}

	// Token: 0x0600541A RID: 21530 RVA: 0x001E12FC File Offset: 0x001DF4FC
	private float FindBlendParameters(Vector3 pos, out global::Climate.ClimateParameters src, out global::Climate.ClimateParameters dst)
	{
		if (global::DeepSeaManager.IsInsideDeepSea(pos))
		{
			src = this.DeepSea;
			dst = this.DeepSea;
			return 1f;
		}
		if (this.climateLookup == null)
		{
			this.climateLookup = new global::Climate.ClimateParameters[]
			{
				this.Arid,
				this.Temperate,
				this.Tundra,
				this.Arctic,
				this.Jungle
			};
		}
		if (global::TerrainMeta.BiomeMap == null)
		{
			src = this.Temperate;
			dst = this.Temperate;
			return 0.5f;
		}
		int biomeMaxType = global::TerrainMeta.BiomeMap.GetBiomeMaxType(pos, -1);
		int biomeMaxType2 = global::TerrainMeta.BiomeMap.GetBiomeMaxType(pos, ~biomeMaxType);
		src = this.climateLookup[TerrainBiome.TypeToIndex(biomeMaxType)];
		dst = this.climateLookup[TerrainBiome.TypeToIndex(biomeMaxType2)];
		return global::TerrainMeta.BiomeMap.GetBiome(pos, biomeMaxType2);
	}

	// Token: 0x04004196 RID: 16790
	private const float fadeAngle = 20f;

	// Token: 0x04004197 RID: 16791
	private const float defaultTemp = 15f;

	// Token: 0x04004198 RID: 16792
	private const int weatherDurationHours = 18;

	// Token: 0x04004199 RID: 16793
	private const int weatherFadeHours = 6;

	// Token: 0x0400419A RID: 16794
	public float BiomeFogShoreDistanceFalloff = -25f;

	// Token: 0x0400419B RID: 16795
	[Range(0f, 1f)]
	public float BlendingSpeed = 1f;

	// Token: 0x0400419C RID: 16796
	public float FogDarknessDistance = 200f;

	// Token: 0x0400419D RID: 16797
	public bool DebugLUTBlending;

	// Token: 0x0400419E RID: 16798
	public global::Climate.WeatherParameters Weather;

	// Token: 0x0400419F RID: 16799
	public global::WeatherPreset[] WeatherPresets;

	// Token: 0x040041A0 RID: 16800
	public global::WeatherPreset DeepSeaCalmWeather;

	// Token: 0x040041A1 RID: 16801
	public global::WeatherPreset DeepSeaWipeWeather;

	// Token: 0x040041A2 RID: 16802
	public global::WeatherPreset DeepSeaPortalWeather;

	// Token: 0x040041A3 RID: 16803
	public global::Climate.ClimateParameters Arid;

	// Token: 0x040041A4 RID: 16804
	public global::Climate.ClimateParameters Temperate;

	// Token: 0x040041A5 RID: 16805
	public global::Climate.ClimateParameters Tundra;

	// Token: 0x040041A6 RID: 16806
	public global::Climate.ClimateParameters Arctic;

	// Token: 0x040041A7 RID: 16807
	public global::Climate.ClimateParameters Jungle;

	// Token: 0x040041A8 RID: 16808
	public global::Climate.ClimateParameters DeepSea;

	// Token: 0x040041A9 RID: 16809
	public float UndergroundFogDensity;

	// Token: 0x040041AA RID: 16810
	public Color UndergroundFogColor = Color.black;

	// Token: 0x040041AB RID: 16811
	public global::VolumeCloudsConfig[] DefaultCloudConfigs;

	// Token: 0x040041AC RID: 16812
	public global::VolumeCloudsCirrusConfig[] DefaultCirrusConfigs;

	// Token: 0x040041AD RID: 16813
	public global::VolumeCloudsConfig[] AllCloudConfigs;

	// Token: 0x040041BB RID: 16827
	public Dictionary<global::WeatherPresetType, global::WeatherPreset[]> presetLookup;

	// Token: 0x040041BC RID: 16828
	private global::Climate.ClimateParameters[] climateLookup;

	// Token: 0x02000A69 RID: 2665
	[Serializable]
	public class ClimateParameters
	{
		// Token: 0x040041BD RID: 16829
		public AnimationCurve Temperature;

		// Token: 0x040041BE RID: 16830
		[Horizontal(4, -1)]
		public global::Climate.Float4 AerialDensity;

		// Token: 0x040041BF RID: 16831
		[Horizontal(4, -1)]
		public global::Climate.Float4 FogDensity;

		// Token: 0x040041C0 RID: 16832
		[Horizontal(4, -1)]
		public global::Climate.Color4 FogColorGrad;

		// Token: 0x040041C1 RID: 16833
		[Horizontal(4, -1)]
		public global::Climate.Float4 FogAmbientIntensity = global::Climate.Float4.One();

		// Token: 0x040041C2 RID: 16834
		[Range(0f, 1f)]
		[Horizontal(4, -1)]
		public global::Climate.Float4 FogAmbientSaturation = global::Climate.Float4.One();

		// Token: 0x040041C3 RID: 16835
		[Horizontal(4, -1)]
		public global::Climate.Float4 FogLightBoost = global::Climate.Float4.One();

		// Token: 0x040041C4 RID: 16836
		public float BiomeWeightExponent = 1f;

		// Token: 0x040041C5 RID: 16837
		public float FogHeightFalloff = 0.02f;
	}

	// Token: 0x02000A6A RID: 2666
	[Serializable]
	public class WeatherParameters
	{
		// Token: 0x040041C6 RID: 16838
		[Range(0f, 1f)]
		public float ClearChance = 1f;

		// Token: 0x040041C7 RID: 16839
		[Range(0f, 1f)]
		public float DustChance;

		// Token: 0x040041C8 RID: 16840
		[Range(0f, 1f)]
		public float FogChance;

		// Token: 0x040041C9 RID: 16841
		[Range(0f, 1f)]
		public float OvercastChance;

		// Token: 0x040041CA RID: 16842
		[Range(0f, 1f)]
		public float StormChance;

		// Token: 0x040041CB RID: 16843
		[Range(0f, 1f)]
		public float RainChance;
	}

	// Token: 0x02000A6B RID: 2667
	public class Value4<T>
	{
		// Token: 0x0600541E RID: 21534 RVA: 0x001E1458 File Offset: 0x001DF658
		public float FindBlendParameters(TOD_Sky sky, out T src, out T dst)
		{
			float num = Mathf.Abs(sky.SunriseTime - sky.Cycle.Hour);
			float num2 = Mathf.Abs(sky.SunsetTime - sky.Cycle.Hour);
			float num3 = (180f - sky.SunZenith) / 180f;
			float num4 = 0.11111111f;
			if (num < num2)
			{
				if (num3 < 0.5f)
				{
					src = this.Night;
					dst = this.Dawn;
					return Mathf.InverseLerp(0.5f - num4, 0.5f, num3);
				}
				src = this.Dawn;
				dst = this.Noon;
				return Mathf.InverseLerp(0.5f, 0.5f + num4, num3);
			}
			else
			{
				if (num3 > 0.5f)
				{
					src = this.Noon;
					dst = this.Dusk;
					return Mathf.InverseLerp(0.5f + num4, 0.5f, num3);
				}
				src = this.Dusk;
				dst = this.Night;
				return Mathf.InverseLerp(0.5f, 0.5f - num4, num3);
			}
		}

		// Token: 0x040041CC RID: 16844
		public T Dawn;

		// Token: 0x040041CD RID: 16845
		public T Noon;

		// Token: 0x040041CE RID: 16846
		public T Dusk;

		// Token: 0x040041CF RID: 16847
		public T Night;
	}

	// Token: 0x02000A6C RID: 2668
	[Serializable]
	public class Float4 : global::Climate.Value4<float>
	{
		// Token: 0x06005420 RID: 21536 RVA: 0x001E1574 File Offset: 0x001DF774
		public static global::Climate.Float4 One()
		{
			return new global::Climate.Float4
			{
				Dawn = 1f,
				Dusk = 1f,
				Noon = 1f,
				Night = 1f
			};
		}
	}

	// Token: 0x02000A6D RID: 2669
	[Serializable]
	public class Color4 : global::Climate.Value4<Color>
	{
	}

	// Token: 0x02000A6E RID: 2670
	[Serializable]
	public class Texture2D4 : global::Climate.Value4<Texture2D>
	{
	}
}
