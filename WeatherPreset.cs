using System;
using System.Text;
using Facepunch.Extend;
using UnityEngine;

// Token: 0x02000BD4 RID: 3028
[CreateAssetMenu(menuName = "Rust/WeatherPreset")]
public class WeatherPreset : ScriptableObject
{
	// Token: 0x060059A2 RID: 22946 RVA: 0x001FB850 File Offset: 0x001F9A50
	public void Apply(TOD_Sky sky)
	{
		sky.Atmosphere.RayleighMultiplier = this.Atmosphere.RayleighMultiplier;
		sky.Atmosphere.MieMultiplier = this.Atmosphere.MieMultiplier;
		sky.Atmosphere.Brightness = this.Atmosphere.Brightness;
		sky.Atmosphere.Contrast = this.Atmosphere.Contrast;
		sky.Atmosphere.Directionality = this.Atmosphere.Directionality;
		sky.Atmosphere.Fogginess = this.Atmosphere.Fogginess;
		sky.Atmosphere.NightContrast = this.Atmosphere.NightContrast;
		sky.Atmosphere.NightBrightness = this.Atmosphere.NightBrightness;
		sky.Clouds.Size = this.Clouds.Size;
		sky.Clouds.Opacity = this.Clouds.Opacity;
		sky.Clouds.Coverage = this.Clouds.Coverage;
		sky.Clouds.Sharpness = this.Clouds.Sharpness;
		sky.Clouds.Coloring = this.Clouds.Coloring;
		sky.Clouds.Attenuation = this.Clouds.Attenuation;
		sky.Clouds.Saturation = this.Clouds.Saturation;
		sky.Clouds.Scattering = this.Clouds.Scattering;
		sky.Clouds.Brightness = this.Clouds.Brightness;
	}

	// Token: 0x060059A3 RID: 22947 RVA: 0x001FB9D4 File Offset: 0x001F9BD4
	public void Copy(TOD_Sky sky)
	{
		this.Atmosphere.RayleighMultiplier = sky.Atmosphere.RayleighMultiplier;
		this.Atmosphere.MieMultiplier = sky.Atmosphere.MieMultiplier;
		this.Atmosphere.Brightness = sky.Atmosphere.Brightness;
		this.Atmosphere.Contrast = sky.Atmosphere.Contrast;
		this.Atmosphere.Directionality = sky.Atmosphere.Directionality;
		this.Atmosphere.Fogginess = sky.Atmosphere.Fogginess;
		this.Atmosphere.NightBrightness = sky.Atmosphere.NightBrightness;
		this.Atmosphere.NightContrast = sky.Atmosphere.NightContrast;
		this.Clouds.Size = sky.Clouds.Size;
		this.Clouds.Opacity = sky.Clouds.Opacity;
		this.Clouds.Coverage = sky.Clouds.Coverage;
		this.Clouds.Sharpness = sky.Clouds.Sharpness;
		this.Clouds.Coloring = sky.Clouds.Coloring;
		this.Clouds.Attenuation = sky.Clouds.Attenuation;
		this.Clouds.Saturation = sky.Clouds.Saturation;
		this.Clouds.Scattering = sky.Clouds.Scattering;
		this.Clouds.Brightness = sky.Clouds.Brightness;
	}

	// Token: 0x060059A4 RID: 22948 RVA: 0x001FBB58 File Offset: 0x001F9D58
	public void Reset()
	{
		this.Wind = -1f;
		this.Rain = -1f;
		this.Thunder = -1f;
		this.Rainbow = -1f;
		this.Atmosphere = new TOD_AtmosphereParameters();
		this.Atmosphere.RayleighMultiplier = -1f;
		this.Atmosphere.MieMultiplier = -1f;
		this.Atmosphere.Brightness = -1f;
		this.Atmosphere.Contrast = -1f;
		this.Atmosphere.Directionality = -1f;
		this.Atmosphere.Fogginess = -1f;
		this.Atmosphere.NightContrast = -1f;
		this.Atmosphere.NightBrightness = -1f;
		this.Clouds = new TOD_CloudParameters();
		this.Clouds.Size = -1f;
		this.Clouds.Opacity = -1f;
		this.Clouds.Coverage = -1f;
		this.Clouds.Sharpness = -1f;
		this.Clouds.Coloring = -1f;
		this.Clouds.Attenuation = -1f;
		this.Clouds.Saturation = -1f;
		this.Clouds.Scattering = -1f;
		this.Clouds.Brightness = -1f;
		this.AmbientLightMultiplier = -1f;
		this.DirectionalLightMultiplier = -1f;
		this.ReflectionMultiplier = -1f;
		this.SunMeshBrightnessMultiplier = -1f;
		this.MoonMeshBrightnessMultiplier = -1f;
		this.FogMultiplier = -1f;
		this.OceanScale = -1f;
		this.VolumeCloudsSunColorScale = -1f;
		this.VolumeCloudsMoonColorScale = -1f;
		this.VolumeCloudsSkyOcclusion = -1f;
		this.VolumeCloudsAtmosphericHaze = -1f;
		this.BiomeFogDistanceCurve = -1f;
		this.BiomeFogAmbientSaturationMult = -1f;
		this.AtmosphereFogHeightFalloff = -1f;
		this.AtmosphereFogRampStartDistance = -1f;
		this.AtmosphereFogRampEndDistance = -1f;
		this.AridFogMults.Reset();
		this.TemperateFogMults.Reset();
		this.TundraFogMults.Reset();
		this.ArcticFogMults.Reset();
		this.JungleFogMults.Reset();
		this.OverrideCloudConfig = -1;
	}

	// Token: 0x060059A5 RID: 22949 RVA: 0x001FBDA8 File Offset: 0x001F9FA8
	public void Set(global::WeatherPreset other)
	{
		this.Wind = other.Wind;
		this.Rain = other.Rain;
		this.Thunder = other.Thunder;
		this.Rainbow = other.Rainbow;
		this.Atmosphere.RayleighMultiplier = other.Atmosphere.RayleighMultiplier;
		this.Atmosphere.MieMultiplier = other.Atmosphere.MieMultiplier;
		this.Atmosphere.Brightness = other.Atmosphere.Brightness;
		this.Atmosphere.Contrast = other.Atmosphere.Contrast;
		this.Atmosphere.Directionality = other.Atmosphere.Directionality;
		this.Atmosphere.Fogginess = other.Atmosphere.Fogginess;
		this.Atmosphere.NightContrast = other.Atmosphere.NightContrast;
		this.Atmosphere.NightBrightness = other.Atmosphere.NightBrightness;
		this.Clouds.Size = other.Clouds.Size;
		this.Clouds.Opacity = other.Clouds.Opacity;
		this.Clouds.Coverage = other.Clouds.Coverage;
		this.Clouds.Sharpness = other.Clouds.Sharpness;
		this.Clouds.Coloring = other.Clouds.Coloring;
		this.Clouds.Attenuation = other.Clouds.Attenuation;
		this.Clouds.Saturation = other.Clouds.Saturation;
		this.Clouds.Scattering = other.Clouds.Scattering;
		this.Clouds.Brightness = other.Clouds.Brightness;
		this.AmbientLightMultiplier = other.AmbientLightMultiplier;
		this.DirectionalLightMultiplier = other.DirectionalLightMultiplier;
		this.ReflectionMultiplier = other.ReflectionMultiplier;
		this.SunMeshBrightnessMultiplier = other.SunMeshBrightnessMultiplier;
		this.MoonMeshBrightnessMultiplier = other.MoonMeshBrightnessMultiplier;
		this.FogMultiplier = other.FogMultiplier;
		this.BiomeFogDistanceCurve = other.BiomeFogDistanceCurve;
		this.BiomeFogAmbientSaturationMult = other.BiomeFogAmbientSaturationMult;
		this.AtmosphereFogHeightFalloff = other.AtmosphereFogHeightFalloff;
		this.AtmosphereFogRampStartDistance = other.AtmosphereFogRampStartDistance;
		this.AtmosphereFogRampEndDistance = other.AtmosphereFogRampEndDistance;
		this.OceanScale = other.OceanScale;
		this.VolumeCloudsAtmosphericHaze = other.VolumeCloudsAtmosphericHaze;
		this.VolumeCloudsSunColorScale = other.VolumeCloudsSunColorScale;
		this.VolumeCloudsSkyOcclusion = other.VolumeCloudsSkyOcclusion;
		this.VolumeCloudsMoonColorScale = other.VolumeCloudsMoonColorScale;
		this.AridFogMults = other.AridFogMults;
		this.TemperateFogMults = other.TemperateFogMults;
		this.TundraFogMults = other.TundraFogMults;
		this.ArcticFogMults = other.ArcticFogMults;
		this.OverrideCloudConfig = other.OverrideCloudConfig;
	}

	// Token: 0x060059A6 RID: 22950 RVA: 0x001FC058 File Offset: 0x001FA258
	public void SetVolumeCloudsConfigs(global::WeatherPreset other)
	{
		if (other.VolumeCloudsConfigs == null)
		{
			this.VolumeCloudsConfigs = null;
			this.OverrideCloudConfig = -1;
			return;
		}
		this.VolumeCloudsConfigs = new global::VolumeCloudsConfig[other.VolumeCloudsConfigs.Length];
		for (int i = 0; i < other.VolumeCloudsConfigs.Length; i++)
		{
			this.VolumeCloudsConfigs[i] = other.VolumeCloudsConfigs[i];
		}
		if (this.VolumeCloudsConfigs.Length != 0)
		{
			this.OverrideCloudConfig = SingletonComponent<global::Climate>.Instance.AllCloudConfigs.FindIndex(this.VolumeCloudsConfigs[0], null);
			return;
		}
		this.OverrideCloudConfig = -1;
	}

	// Token: 0x060059A7 RID: 22951 RVA: 0x001FC0E4 File Offset: 0x001FA2E4
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format("Wind {0}", this.Wind));
		stringBuilder.AppendLine(string.Format("Rain {0}", this.Rain));
		stringBuilder.AppendLine(string.Format("Thunder {0}", this.Thunder));
		stringBuilder.AppendLine(string.Format("Rainbow {0}", this.Rainbow));
		stringBuilder.AppendLine(string.Format("RayleighMultiplier {0}", this.Atmosphere.RayleighMultiplier));
		stringBuilder.AppendLine(string.Format("MieMultiplier {0}", this.Atmosphere.MieMultiplier));
		stringBuilder.AppendLine(string.Format("Brightness {0}", this.Atmosphere.Brightness));
		stringBuilder.AppendLine(string.Format("Contrast {0}", this.Atmosphere.Contrast));
		stringBuilder.AppendLine(string.Format("Directionality {0}", this.Atmosphere.Directionality));
		stringBuilder.AppendLine(string.Format("Fogginess {0}", this.Atmosphere.Fogginess));
		stringBuilder.AppendLine(string.Format("Night Brightness {0}", this.Atmosphere.NightBrightness));
		stringBuilder.AppendLine(string.Format("Night Contrast {0}", this.Atmosphere.NightContrast));
		stringBuilder.AppendLine(string.Format("Size {0}", this.Clouds.Size));
		stringBuilder.AppendLine(string.Format("Opacity {0}", this.Clouds.Opacity));
		stringBuilder.AppendLine(string.Format("Coverage {0}", this.Clouds.Coverage));
		stringBuilder.AppendLine(string.Format("Sharpness {0}", this.Clouds.Sharpness));
		stringBuilder.AppendLine(string.Format("Coloring {0}", this.Clouds.Coloring));
		stringBuilder.AppendLine(string.Format("Attenuation {0}", this.Clouds.Attenuation));
		stringBuilder.AppendLine(string.Format("Saturation {0}", this.Clouds.Saturation));
		stringBuilder.AppendLine(string.Format("Scattering {0}", this.Clouds.Scattering));
		stringBuilder.AppendLine(string.Format("Brightness {0}", this.Clouds.Brightness));
		stringBuilder.AppendLine(string.Format("AmbientLightMultiplier {0}", this.AmbientLightMultiplier));
		stringBuilder.AppendLine(string.Format("DirectionalLightMultiplier {0}", this.DirectionalLightMultiplier));
		stringBuilder.AppendLine(string.Format("ReflectionMultiplier {0}", this.ReflectionMultiplier));
		stringBuilder.AppendLine(string.Format("SunMeshBrightnessMultiplier {0}", this.SunMeshBrightnessMultiplier));
		stringBuilder.AppendLine(string.Format("MoonMeshBrightnessMultiplier {0}", this.MoonMeshBrightnessMultiplier));
		stringBuilder.AppendLine(string.Format("FogMultiplier {0}", this.FogMultiplier));
		stringBuilder.AppendLine(string.Format("BiomeFogDistanceCurve {0}", this.BiomeFogDistanceCurve));
		stringBuilder.AppendLine(string.Format("BiomeFogAmbientSaturationMult {0}", this.BiomeFogAmbientSaturationMult));
		stringBuilder.AppendLine(string.Format("AtmosphereFogHeightFalloff {0}", this.AtmosphereFogHeightFalloff));
		stringBuilder.AppendLine(string.Format("AtmosphereFogRampStartDistance {0}", this.AtmosphereFogRampStartDistance));
		stringBuilder.AppendLine(string.Format("AtmosphereFogRampEndDistance {0}", this.AtmosphereFogRampEndDistance));
		stringBuilder.AppendLine(string.Format("Ocean {0}", this.OceanScale));
		return stringBuilder.ToString();
	}

	// Token: 0x060059A8 RID: 22952 RVA: 0x001FC4EC File Offset: 0x001FA6EC
	public void Fade(global::WeatherPreset a, global::WeatherPreset b, float t)
	{
		this.Fade(ref this.Wind, a.Wind, b.Wind, t);
		this.Fade(ref this.Rain, a.Rain, b.Rain, t);
		this.Fade(ref this.Thunder, a.Thunder, b.Thunder, t);
		this.Fade(ref this.Rainbow, a.Rainbow, b.Rainbow, t);
		this.Fade(ref this.Atmosphere.RayleighMultiplier, a.Atmosphere.RayleighMultiplier, b.Atmosphere.RayleighMultiplier, t);
		this.Fade(ref this.Atmosphere.MieMultiplier, a.Atmosphere.MieMultiplier, b.Atmosphere.MieMultiplier, t);
		this.Fade(ref this.Atmosphere.Brightness, a.Atmosphere.Brightness, b.Atmosphere.Brightness, t);
		this.Fade(ref this.Atmosphere.Contrast, a.Atmosphere.Contrast, b.Atmosphere.Contrast, t);
		this.Fade(ref this.Atmosphere.Directionality, a.Atmosphere.Directionality, b.Atmosphere.Directionality, t);
		this.Fade(ref this.Atmosphere.Fogginess, a.Atmosphere.Fogginess, b.Atmosphere.Fogginess, t);
		this.Fade(ref this.Atmosphere.NightContrast, a.Atmosphere.NightContrast, b.Atmosphere.NightContrast, t);
		this.Fade(ref this.Atmosphere.NightBrightness, a.Atmosphere.NightBrightness, b.Atmosphere.NightBrightness, t);
		this.Fade(ref this.Clouds.Size, a.Clouds.Size, b.Clouds.Size, t);
		this.Fade(ref this.Clouds.Opacity, a.Clouds.Opacity, b.Clouds.Opacity, t);
		this.Fade(ref this.Clouds.Coverage, a.Clouds.Coverage, b.Clouds.Coverage, t);
		this.Fade(ref this.Clouds.Sharpness, a.Clouds.Sharpness, b.Clouds.Sharpness, t);
		this.Fade(ref this.Clouds.Coloring, a.Clouds.Coloring, b.Clouds.Coloring, t);
		this.Fade(ref this.Clouds.Attenuation, a.Clouds.Attenuation, b.Clouds.Attenuation, t);
		this.Fade(ref this.Clouds.Saturation, a.Clouds.Saturation, b.Clouds.Saturation, t);
		this.Fade(ref this.Clouds.Scattering, a.Clouds.Scattering, b.Clouds.Scattering, t);
		this.Fade(ref this.Clouds.Brightness, a.Clouds.Brightness, b.Clouds.Brightness, t);
		this.Fade(ref this.AmbientLightMultiplier, a.AmbientLightMultiplier, b.AmbientLightMultiplier, t);
		this.Fade(ref this.DirectionalLightMultiplier, a.DirectionalLightMultiplier, b.DirectionalLightMultiplier, t);
		this.Fade(ref this.ReflectionMultiplier, a.ReflectionMultiplier, b.ReflectionMultiplier, t);
		this.Fade(ref this.SunMeshBrightnessMultiplier, a.SunMeshBrightnessMultiplier, b.SunMeshBrightnessMultiplier, t);
		this.Fade(ref this.MoonMeshBrightnessMultiplier, a.MoonMeshBrightnessMultiplier, b.MoonMeshBrightnessMultiplier, t);
		this.Fade(ref this.FogMultiplier, a.FogMultiplier, b.FogMultiplier, t);
		this.Fade(ref this.BiomeFogDistanceCurve, a.BiomeFogDistanceCurve, b.BiomeFogDistanceCurve, t);
		this.Fade(ref this.BiomeFogAmbientSaturationMult, a.BiomeFogAmbientSaturationMult, b.BiomeFogAmbientSaturationMult, t);
		this.Fade(ref this.AtmosphereFogHeightFalloff, a.AtmosphereFogHeightFalloff, b.AtmosphereFogHeightFalloff, t);
		this.Fade(ref this.AtmosphereFogRampStartDistance, a.AtmosphereFogRampStartDistance, b.AtmosphereFogRampStartDistance, t);
		this.Fade(ref this.AtmosphereFogRampEndDistance, a.AtmosphereFogRampEndDistance, b.AtmosphereFogRampEndDistance, t);
		this.Fade(ref this.OceanScale, a.OceanScale, b.OceanScale, t);
		this.Fade(ref this.VolumeCloudsSunColorScale, a.VolumeCloudsSunColorScale, b.VolumeCloudsSunColorScale, t);
		this.Fade(ref this.VolumeCloudsMoonColorScale, a.VolumeCloudsMoonColorScale, b.VolumeCloudsMoonColorScale, t);
		this.Fade(ref this.VolumeCloudsSkyOcclusion, a.VolumeCloudsSkyOcclusion, b.VolumeCloudsSkyOcclusion, t);
		this.Fade(ref this.VolumeCloudsAtmosphericHaze, a.VolumeCloudsAtmosphericHaze, b.VolumeCloudsAtmosphericHaze, t);
		this.Fade(ref this.AridFogMults, a.AridFogMults, b.AridFogMults, t);
		this.Fade(ref this.TemperateFogMults, a.TemperateFogMults, b.TemperateFogMults, t);
		this.Fade(ref this.TundraFogMults, a.TundraFogMults, b.TundraFogMults, t);
		this.Fade(ref this.ArcticFogMults, a.ArcticFogMults, b.ArcticFogMults, t);
		this.Fade(ref this.JungleFogMults, a.JungleFogMults, b.JungleFogMults, t);
	}

	// Token: 0x060059A9 RID: 22953 RVA: 0x001FCA14 File Offset: 0x001FAC14
	public void Override(global::WeatherPreset other)
	{
		this.Override(ref this.Wind, other.Wind);
		this.Override(ref this.Rain, other.Rain);
		this.Override(ref this.Thunder, other.Thunder);
		this.Override(ref this.Rainbow, other.Rainbow);
		this.Override(ref this.Atmosphere.RayleighMultiplier, other.Atmosphere.RayleighMultiplier);
		this.Override(ref this.Atmosphere.MieMultiplier, other.Atmosphere.MieMultiplier);
		this.Override(ref this.Atmosphere.Brightness, other.Atmosphere.Brightness);
		this.Override(ref this.Atmosphere.Contrast, other.Atmosphere.Contrast);
		this.Override(ref this.Atmosphere.Directionality, other.Atmosphere.Directionality);
		this.Override(ref this.Atmosphere.Fogginess, other.Atmosphere.Fogginess);
		this.Override(ref this.Atmosphere.NightBrightness, other.Atmosphere.NightBrightness);
		this.Override(ref this.Atmosphere.NightContrast, other.Atmosphere.NightContrast);
		this.Override(ref this.Clouds.Size, other.Clouds.Size);
		this.Override(ref this.Clouds.Opacity, other.Clouds.Opacity);
		this.Override(ref this.Clouds.Coverage, other.Clouds.Coverage);
		this.Override(ref this.Clouds.Sharpness, other.Clouds.Sharpness);
		this.Override(ref this.Clouds.Coloring, other.Clouds.Coloring);
		this.Override(ref this.Clouds.Attenuation, other.Clouds.Attenuation);
		this.Override(ref this.Clouds.Saturation, other.Clouds.Saturation);
		this.Override(ref this.Clouds.Scattering, other.Clouds.Scattering);
		this.Override(ref this.Clouds.Brightness, other.Clouds.Brightness);
		this.Override(ref this.AmbientLightMultiplier, other.AmbientLightMultiplier);
		this.Override(ref this.DirectionalLightMultiplier, other.DirectionalLightMultiplier);
		this.Override(ref this.ReflectionMultiplier, other.ReflectionMultiplier);
		this.Override(ref this.SunMeshBrightnessMultiplier, other.SunMeshBrightnessMultiplier);
		this.Override(ref this.MoonMeshBrightnessMultiplier, other.MoonMeshBrightnessMultiplier);
		this.Override(ref this.FogMultiplier, other.FogMultiplier);
		this.Override(ref this.BiomeFogDistanceCurve, other.BiomeFogDistanceCurve);
		this.Override(ref this.BiomeFogAmbientSaturationMult, other.BiomeFogAmbientSaturationMult);
		this.Override(ref this.AtmosphereFogHeightFalloff, other.AtmosphereFogHeightFalloff);
		this.Override(ref this.AtmosphereFogRampStartDistance, other.AtmosphereFogRampStartDistance);
		this.Override(ref this.AtmosphereFogRampEndDistance, other.AtmosphereFogRampEndDistance);
		this.Override(ref this.OceanScale, other.OceanScale);
		this.Override(ref this.VolumeCloudsSunColorScale, other.VolumeCloudsSunColorScale);
		this.Override(ref this.VolumeCloudsMoonColorScale, other.VolumeCloudsMoonColorScale);
		this.Override(ref this.VolumeCloudsSkyOcclusion, other.VolumeCloudsSkyOcclusion);
		this.Override(ref this.VolumeCloudsAtmosphericHaze, other.VolumeCloudsAtmosphericHaze);
		this.Override(ref this.AridFogMults, other.AridFogMults);
		this.Override(ref this.TemperateFogMults, other.TemperateFogMults);
		this.Override(ref this.TundraFogMults, other.TundraFogMults);
		this.Override(ref this.ArcticFogMults, other.ArcticFogMults);
		this.Override(ref this.JungleFogMults, other.JungleFogMults);
		this.OverrideCloudConfig = other.OverrideCloudConfig;
	}

	// Token: 0x060059AA RID: 22954 RVA: 0x001FCDCC File Offset: 0x001FAFCC
	public void Max(global::WeatherPreset other)
	{
		this.Max(ref this.Wind, other.Wind);
		this.Max(ref this.Rain, other.Rain);
		this.Max(ref this.Thunder, other.Thunder);
		this.Max(ref this.Rainbow, other.Rainbow);
		this.Max(ref this.Atmosphere.RayleighMultiplier, other.Atmosphere.RayleighMultiplier);
		this.Max(ref this.Atmosphere.MieMultiplier, other.Atmosphere.MieMultiplier);
		this.Max(ref this.Atmosphere.Brightness, other.Atmosphere.Brightness);
		this.Max(ref this.Atmosphere.Contrast, other.Atmosphere.Contrast);
		this.Max(ref this.Atmosphere.Directionality, other.Atmosphere.Directionality);
		this.Max(ref this.Atmosphere.Fogginess, other.Atmosphere.Fogginess);
		this.Max(ref this.Atmosphere.NightContrast, other.Atmosphere.NightContrast);
		this.Max(ref this.Atmosphere.NightBrightness, other.Atmosphere.NightBrightness);
		this.Max(ref this.Clouds.Size, other.Clouds.Size);
		this.Max(ref this.Clouds.Opacity, other.Clouds.Opacity);
		this.Max(ref this.Clouds.Coverage, other.Clouds.Coverage);
		this.Max(ref this.Clouds.Sharpness, other.Clouds.Sharpness);
		this.Max(ref this.Clouds.Coloring, other.Clouds.Coloring);
		this.Max(ref this.Clouds.Attenuation, other.Clouds.Attenuation);
		this.Max(ref this.Clouds.Saturation, other.Clouds.Saturation);
		this.Max(ref this.Clouds.Scattering, other.Clouds.Scattering);
		this.Max(ref this.Clouds.Brightness, other.Clouds.Brightness);
		this.Max(ref this.AmbientLightMultiplier, other.AmbientLightMultiplier);
		this.Max(ref this.DirectionalLightMultiplier, other.DirectionalLightMultiplier);
		this.Max(ref this.ReflectionMultiplier, other.ReflectionMultiplier);
		this.Max(ref this.SunMeshBrightnessMultiplier, other.SunMeshBrightnessMultiplier);
		this.Max(ref this.MoonMeshBrightnessMultiplier, other.MoonMeshBrightnessMultiplier);
		this.Max(ref this.FogMultiplier, other.FogMultiplier);
		this.Max(ref this.BiomeFogDistanceCurve, other.BiomeFogDistanceCurve);
		this.Max(ref this.BiomeFogAmbientSaturationMult, other.BiomeFogAmbientSaturationMult);
		this.Max(ref this.AtmosphereFogHeightFalloff, other.AtmosphereFogHeightFalloff);
		this.Max(ref this.AtmosphereFogRampStartDistance, other.AtmosphereFogRampStartDistance);
		this.Max(ref this.AtmosphereFogRampEndDistance, other.AtmosphereFogRampEndDistance);
		this.Max(ref this.OceanScale, other.OceanScale);
		this.Max(ref this.VolumeCloudsSunColorScale, other.VolumeCloudsSunColorScale);
		this.Max(ref this.VolumeCloudsMoonColorScale, other.VolumeCloudsMoonColorScale);
		this.Max(ref this.VolumeCloudsSkyOcclusion, other.VolumeCloudsSkyOcclusion);
		this.Max(ref this.VolumeCloudsAtmosphericHaze, other.VolumeCloudsAtmosphericHaze);
		this.Max(ref this.AridFogMults, other.AridFogMults);
		this.Max(ref this.TemperateFogMults, other.TemperateFogMults);
		this.Max(ref this.TundraFogMults, other.TundraFogMults);
		this.Max(ref this.ArcticFogMults, other.ArcticFogMults);
		this.Max(ref this.JungleFogMults, other.JungleFogMults);
	}

	// Token: 0x060059AB RID: 22955 RVA: 0x001FD178 File Offset: 0x001FB378
	public void Min(global::WeatherPreset other)
	{
		this.Min(ref this.Wind, other.Wind);
		this.Min(ref this.Rain, other.Rain);
		this.Min(ref this.Thunder, other.Thunder);
		this.Min(ref this.Rainbow, other.Rainbow);
		this.Min(ref this.Atmosphere.RayleighMultiplier, other.Atmosphere.RayleighMultiplier);
		this.Min(ref this.Atmosphere.MieMultiplier, other.Atmosphere.MieMultiplier);
		this.Min(ref this.Atmosphere.Brightness, other.Atmosphere.Brightness);
		this.Min(ref this.Atmosphere.Contrast, other.Atmosphere.Contrast);
		this.Min(ref this.Atmosphere.Directionality, other.Atmosphere.Directionality);
		this.Min(ref this.Atmosphere.Fogginess, other.Atmosphere.Fogginess);
		this.Min(ref this.Atmosphere.NightContrast, other.Atmosphere.NightContrast);
		this.Min(ref this.Atmosphere.NightBrightness, other.Atmosphere.NightBrightness);
		this.Min(ref this.Clouds.Size, other.Clouds.Size);
		this.Min(ref this.Clouds.Opacity, other.Clouds.Opacity);
		this.Min(ref this.Clouds.Coverage, other.Clouds.Coverage);
		this.Min(ref this.Clouds.Sharpness, other.Clouds.Sharpness);
		this.Min(ref this.Clouds.Coloring, other.Clouds.Coloring);
		this.Min(ref this.Clouds.Attenuation, other.Clouds.Attenuation);
		this.Min(ref this.Clouds.Saturation, other.Clouds.Saturation);
		this.Min(ref this.Clouds.Scattering, other.Clouds.Scattering);
		this.Min(ref this.Clouds.Brightness, other.Clouds.Brightness);
		this.Min(ref this.AmbientLightMultiplier, other.AmbientLightMultiplier);
		this.Min(ref this.DirectionalLightMultiplier, other.DirectionalLightMultiplier);
		this.Min(ref this.ReflectionMultiplier, other.ReflectionMultiplier);
		this.Min(ref this.SunMeshBrightnessMultiplier, other.SunMeshBrightnessMultiplier);
		this.Min(ref this.MoonMeshBrightnessMultiplier, other.MoonMeshBrightnessMultiplier);
		this.Min(ref this.FogMultiplier, other.FogMultiplier);
		this.Min(ref this.BiomeFogDistanceCurve, other.BiomeFogDistanceCurve);
		this.Min(ref this.BiomeFogAmbientSaturationMult, other.BiomeFogAmbientSaturationMult);
		this.Min(ref this.AtmosphereFogHeightFalloff, other.AtmosphereFogHeightFalloff);
		this.Min(ref this.AtmosphereFogRampStartDistance, other.AtmosphereFogRampStartDistance);
		this.Min(ref this.AtmosphereFogRampEndDistance, other.AtmosphereFogRampEndDistance);
		this.Min(ref this.OceanScale, other.OceanScale);
		this.Min(ref this.VolumeCloudsSunColorScale, other.VolumeCloudsSunColorScale);
		this.Min(ref this.VolumeCloudsMoonColorScale, other.VolumeCloudsMoonColorScale);
		this.Min(ref this.VolumeCloudsSkyOcclusion, other.VolumeCloudsSkyOcclusion);
		this.Min(ref this.VolumeCloudsAtmosphericHaze, other.VolumeCloudsAtmosphericHaze);
		this.Min(ref this.AridFogMults, other.AridFogMults);
		this.Min(ref this.TemperateFogMults, other.TemperateFogMults);
		this.Min(ref this.TundraFogMults, other.TundraFogMults);
		this.Min(ref this.ArcticFogMults, other.ArcticFogMults);
		this.Min(ref this.JungleFogMults, other.JungleFogMults);
	}

	// Token: 0x060059AC RID: 22956 RVA: 0x001FD524 File Offset: 0x001FB724
	private void Fade(ref float x, float a, float b, float t)
	{
		x = Mathf.SmoothStep(a, b, t);
	}

	// Token: 0x060059AD RID: 22957 RVA: 0x001FD534 File Offset: 0x001FB734
	private void Override(ref float x, float other)
	{
		if (other >= 0f)
		{
			x = other;
		}
	}

	// Token: 0x060059AE RID: 22958 RVA: 0x001FD544 File Offset: 0x001FB744
	private void Max(ref float x, float other)
	{
		x = Mathf.Max(x, other);
	}

	// Token: 0x060059AF RID: 22959 RVA: 0x001FD550 File Offset: 0x001FB750
	private void Min(ref float x, float other)
	{
		if (other >= 0f)
		{
			x = Mathf.Min(x, other);
		}
	}

	// Token: 0x060059B0 RID: 22960 RVA: 0x001FD564 File Offset: 0x001FB764
	private void Fade(ref global::WeatherPreset.BiomeFogMults x, global::WeatherPreset.BiomeFogMults a, global::WeatherPreset.BiomeFogMults b, float t)
	{
		this.Fade(ref x.AmbientIntensityMult, a.AmbientIntensityMult, b.AmbientIntensityMult, t);
		this.Fade(ref x.LightBoostMult, a.LightBoostMult, b.LightBoostMult, t);
		this.Fade(ref x.FogRampStartDist, a.FogRampStartDist, b.FogRampStartDist, t);
		this.Fade(ref x.FogRampEndDist, a.FogRampEndDist, b.FogRampEndDist, t);
	}

	// Token: 0x060059B1 RID: 22961 RVA: 0x001FD5DC File Offset: 0x001FB7DC
	private void Override(ref global::WeatherPreset.BiomeFogMults x, global::WeatherPreset.BiomeFogMults other)
	{
		this.Override(ref x.AmbientIntensityMult, other.AmbientIntensityMult);
		this.Override(ref x.LightBoostMult, other.LightBoostMult);
		this.Override(ref x.FogRampStartDist, other.FogRampStartDist);
		this.Override(ref x.FogRampEndDist, other.FogRampEndDist);
	}

	// Token: 0x060059B2 RID: 22962 RVA: 0x001FD634 File Offset: 0x001FB834
	private void Max(ref global::WeatherPreset.BiomeFogMults x, global::WeatherPreset.BiomeFogMults other)
	{
		this.Max(ref x.AmbientIntensityMult, other.AmbientIntensityMult);
		this.Max(ref x.LightBoostMult, other.LightBoostMult);
		this.Max(ref x.FogRampStartDist, other.FogRampStartDist);
		this.Max(ref x.FogRampEndDist, other.FogRampEndDist);
	}

	// Token: 0x060059B3 RID: 22963 RVA: 0x001FD68C File Offset: 0x001FB88C
	private void Min(ref global::WeatherPreset.BiomeFogMults x, global::WeatherPreset.BiomeFogMults other)
	{
		this.Min(ref x.AmbientIntensityMult, other.AmbientIntensityMult);
		this.Min(ref x.LightBoostMult, other.LightBoostMult);
		this.Min(ref x.FogRampStartDist, other.FogRampStartDist);
		this.Min(ref x.FogRampEndDist, other.FogRampEndDist);
	}

	// Token: 0x04004775 RID: 18293
	public global::WeatherPresetType Type;

	// Token: 0x04004776 RID: 18294
	public float Wind;

	// Token: 0x04004777 RID: 18295
	public float Rain;

	// Token: 0x04004778 RID: 18296
	public float Thunder;

	// Token: 0x04004779 RID: 18297
	public float Rainbow;

	// Token: 0x0400477A RID: 18298
	public TOD_AtmosphereParameters Atmosphere;

	// Token: 0x0400477B RID: 18299
	public TOD_CloudParameters Clouds;

	// Token: 0x0400477C RID: 18300
	public float AmbientLightMultiplier = 1f;

	// Token: 0x0400477D RID: 18301
	public float DirectionalLightMultiplier = 1f;

	// Token: 0x0400477E RID: 18302
	public float ReflectionMultiplier = 1f;

	// Token: 0x0400477F RID: 18303
	public float SunMeshBrightnessMultiplier = 1f;

	// Token: 0x04004780 RID: 18304
	public float MoonMeshBrightnessMultiplier = 1f;

	// Token: 0x04004781 RID: 18305
	public float FogMultiplier = 5f;

	// Token: 0x04004782 RID: 18306
	public float BiomeFogDistanceCurve = 1f;

	// Token: 0x04004783 RID: 18307
	public float BiomeFogAmbientSaturationMult = 1f;

	// Token: 0x04004784 RID: 18308
	public float AtmosphereFogHeightFalloff;

	// Token: 0x04004785 RID: 18309
	public float AtmosphereFogRampStartDistance;

	// Token: 0x04004786 RID: 18310
	public float AtmosphereFogRampEndDistance = 0.0001f;

	// Token: 0x04004787 RID: 18311
	[Range(0f, 10f)]
	public float OceanScale;

	// Token: 0x04004788 RID: 18312
	public global::WeatherPreset.BiomeFogMults AridFogMults = global::WeatherPreset.BiomeFogMults.Default();

	// Token: 0x04004789 RID: 18313
	public global::WeatherPreset.BiomeFogMults TemperateFogMults = global::WeatherPreset.BiomeFogMults.Default();

	// Token: 0x0400478A RID: 18314
	public global::WeatherPreset.BiomeFogMults TundraFogMults = global::WeatherPreset.BiomeFogMults.Default();

	// Token: 0x0400478B RID: 18315
	public global::WeatherPreset.BiomeFogMults ArcticFogMults = global::WeatherPreset.BiomeFogMults.Default();

	// Token: 0x0400478C RID: 18316
	public global::WeatherPreset.BiomeFogMults JungleFogMults = global::WeatherPreset.BiomeFogMults.Default();

	// Token: 0x0400478D RID: 18317
	public global::VolumeCloudsConfig[] VolumeCloudsConfigs;

	// Token: 0x0400478E RID: 18318
	public global::VolumeCloudsCirrusConfig[] VolumeCloudsCirrusConfigs;

	// Token: 0x0400478F RID: 18319
	public global::VolumeCloudsRadialWeatherLayerConfig[] VolumeCloudsStormLayers;

	// Token: 0x04004790 RID: 18320
	public float VolumeCloudsSunColorScale = -1f;

	// Token: 0x04004791 RID: 18321
	public float VolumeCloudsMoonColorScale = -1f;

	// Token: 0x04004792 RID: 18322
	public float VolumeCloudsAtmosphericHaze = -1f;

	// Token: 0x04004793 RID: 18323
	public float VolumeCloudsSkyOcclusion = -1f;

	// Token: 0x04004794 RID: 18324
	public int OverrideCloudConfig = -1;

	// Token: 0x02000BD5 RID: 3029
	[Serializable]
	public struct BiomeFogMults
	{
		// Token: 0x060059B5 RID: 22965 RVA: 0x001FD7C4 File Offset: 0x001FB9C4
		public void Reset()
		{
			this.AmbientIntensityMult = -1f;
			this.LightBoostMult = -1f;
			this.FogRampStartDist = -1f;
			this.FogRampEndDist = -1f;
		}

		// Token: 0x060059B6 RID: 22966 RVA: 0x001FD7F4 File Offset: 0x001FB9F4
		public static global::WeatherPreset.BiomeFogMults Default()
		{
			return new global::WeatherPreset.BiomeFogMults
			{
				AmbientIntensityMult = 1f,
				LightBoostMult = 1f,
				FogRampStartDist = 0f,
				FogRampEndDist = 0.0001f
			};
		}

		// Token: 0x04004795 RID: 18325
		public float AmbientIntensityMult;

		// Token: 0x04004796 RID: 18326
		public float LightBoostMult;

		// Token: 0x04004797 RID: 18327
		public float FogRampStartDist;

		// Token: 0x04004798 RID: 18328
		public float FogRampEndDist;
	}
}
