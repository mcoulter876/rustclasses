using System;
using UnityEngine;

// Token: 0x02000F24 RID: 3876
[CreateAssetMenu(menuName = "Rust/Volume Clouds/Cloud Config")]
public class VolumeCloudsConfig : ScriptableObject
{
	// Token: 0x170007F4 RID: 2036
	// (get) Token: 0x06006647 RID: 26183 RVA: 0x0024CC84 File Offset: 0x0024AE84
	// (set) Token: 0x06006648 RID: 26184 RVA: 0x0024CC8C File Offset: 0x0024AE8C
	public float EvalSunColorScale { get; set; }

	// Token: 0x170007F5 RID: 2037
	// (get) Token: 0x06006649 RID: 26185 RVA: 0x0024CC98 File Offset: 0x0024AE98
	// (set) Token: 0x0600664A RID: 26186 RVA: 0x0024CCA0 File Offset: 0x0024AEA0
	public float EvalMoonColorScale { get; set; }

	// Token: 0x170007F6 RID: 2038
	// (get) Token: 0x0600664B RID: 26187 RVA: 0x0024CCAC File Offset: 0x0024AEAC
	// (set) Token: 0x0600664C RID: 26188 RVA: 0x0024CCB4 File Offset: 0x0024AEB4
	public float EvalAmbientColorScale { get; set; }

	// Token: 0x0600664D RID: 26189 RVA: 0x0024CCC0 File Offset: 0x0024AEC0
	public void CopyWeatherGen(global::VolumeCloudsConfig copy)
	{
		this.WeatherLayer.CopyFrom(copy.WeatherLayer);
	}

	// Token: 0x0600664E RID: 26190 RVA: 0x0024CCD4 File Offset: 0x0024AED4
	public void CopyFrom(global::VolumeCloudsConfig copy)
	{
		this.CopyWeatherGen(copy);
		this.Billows = copy.Billows;
		this.BillowsGamma = copy.BillowsGamma;
		this.BillowsFrequencyCurve = copy.BillowsFrequencyCurve;
		this.Wisps = copy.Wisps;
		this.WispsGamma = copy.WispsGamma;
		this.WispsFrequencyCurve = copy.WispsFrequencyCurve;
		this.DetailTypeDensityCurve = copy.DetailTypeDensityCurve;
		this.DetailTypeHeightTransition = copy.DetailTypeHeightTransition;
		this.CurlNoiseScale = copy.CurlNoiseScale;
		this.CurlNoiseStrength = copy.CurlNoiseStrength;
		this.DensityScale = copy.DensityScale;
		this.DensityCurve = copy.DensityCurve;
		this.WispsDensitySoftening = copy.WispsDensitySoftening;
		this.SunEccentricity1 = copy.SunEccentricity1;
		this.SunEccentricity2 = copy.SunEccentricity2;
		this.AmbientScatteringFalloff = copy.AmbientScatteringFalloff;
		this.Absorption = copy.Absorption;
		this.SunColorScale.SetKeys(copy.SunColorScale.colorKeys, copy.SunColorScale.alphaKeys);
		this.AmbientColorScale.SetKeys(copy.AmbientColorScale.colorKeys, copy.AmbientColorScale.alphaKeys);
		this.AmbientSaturation = copy.AmbientSaturation;
		this.CoverageScale = copy.CoverageScale;
		this.MSIntensity = copy.MSIntensity;
		this.MSAbsorption = copy.MSAbsorption;
		this.MSDepthFalloff = copy.MSDepthFalloff;
		this.MSMinDepth = copy.MSMinDepth;
		this.CloudTypeTop = copy.CloudTypeTop;
		this.CloudTypeBottom = copy.CloudTypeBottom;
		this.MoonColorScale.SetKeys(copy.MoonColorScale.colorKeys, copy.MoonColorScale.alphaKeys);
		this.MoonEccentricity1 = copy.MoonEccentricity1;
		this.MoonEccentricity2 = copy.MoonEccentricity2;
		this.MoonSaturation = copy.MoonSaturation;
		this.VerticalProfileTopEnd = copy.VerticalProfileTopEnd;
		this.VerticalProfileTopStart = copy.VerticalProfileTopStart;
		this.VerticalProfileBottomStart = copy.VerticalProfileBottomStart;
		this.VerticalProfileBottomEnd = copy.VerticalProfileBottomEnd;
		this.DirectScatterBrightness = copy.DirectScatterBrightness;
		this.DirectScatterContrast = copy.DirectScatterContrast;
		this.AmbientScatterBrightness = copy.AmbientScatterBrightness;
		this.AmbientScatterContrast = copy.AmbientScatterContrast;
		this.WindShear = copy.WindShear;
		this.WindVector = copy.WindVector;
		this.ShadowDensityScale = copy.ShadowDensityScale;
		this.AtmosphereShadowDensityScale = copy.AtmosphereShadowDensityScale;
		this.HazeDensity = copy.HazeDensity;
		this.HazeHeightFalloff = copy.HazeHeightFalloff;
		this.HorizonBuffer = copy.HorizonBuffer;
		this.EvalSunColorScale = copy.EvalSunColorScale;
		this.EvalMoonColorScale = copy.EvalMoonColorScale;
		this.EvalAmbientColorScale = copy.EvalAmbientColorScale;
	}

	// Token: 0x0600664F RID: 26191 RVA: 0x0024CF74 File Offset: 0x0024B174
	public void Lerp(global::VolumeCloudsConfig a, global::VolumeCloudsConfig b, float t)
	{
		this.Billows = Mathf.Lerp(a.Billows, b.Billows, t);
		this.BillowsGamma = Mathf.Lerp(a.BillowsGamma, b.BillowsGamma, t);
		this.BillowsFrequencyCurve = Mathf.Lerp(a.BillowsFrequencyCurve, b.BillowsFrequencyCurve, t);
		this.Wisps = Mathf.Lerp(a.Wisps, b.Wisps, t);
		this.WispsGamma = Mathf.Lerp(a.WispsGamma, b.WispsGamma, t);
		this.WispsFrequencyCurve = Mathf.Lerp(a.WispsFrequencyCurve, b.WispsFrequencyCurve, t);
		this.DetailTypeDensityCurve = Mathf.Lerp(a.DetailTypeDensityCurve, b.DetailTypeDensityCurve, t);
		this.DetailTypeHeightTransition = Mathf.Lerp(a.DetailTypeHeightTransition, b.DetailTypeHeightTransition, t);
		this.CurlNoiseScale = Mathf.Lerp(a.CurlNoiseScale, b.CurlNoiseScale, t);
		this.CurlNoiseStrength = Mathf.Lerp(a.CurlNoiseStrength, b.CurlNoiseStrength, t);
		this.DensityScale = Mathf.Lerp(a.DensityScale, b.DensityScale, t);
		this.DensityCurve = Mathf.Lerp(a.DensityCurve, b.DensityCurve, t);
		this.WispsDensitySoftening = Mathf.Lerp(a.WispsDensitySoftening, b.WispsDensitySoftening, t);
		this.MSIntensity = Mathf.Lerp(a.MSIntensity, b.MSIntensity, t);
		this.MSAbsorption = Mathf.Lerp(a.MSAbsorption, b.MSAbsorption, t);
		this.MSDepthFalloff = Mathf.Lerp(a.MSDepthFalloff, b.MSDepthFalloff, t);
		this.MSMinDepth = Mathf.Lerp(a.MSMinDepth, b.MSMinDepth, t);
		this.SunEccentricity1 = Mathf.Lerp(a.SunEccentricity1, b.SunEccentricity1, t);
		this.SunEccentricity2 = Mathf.Lerp(a.SunEccentricity2, b.SunEccentricity2, t);
		this.EvalAmbientColorScale = Mathf.Lerp(a.EvalAmbientColorScale, b.EvalAmbientColorScale, t);
		this.EvalSunColorScale = Mathf.Lerp(a.EvalSunColorScale, b.EvalSunColorScale, t);
		this.EvalMoonColorScale = Mathf.Lerp(a.EvalMoonColorScale, b.EvalMoonColorScale, t);
		this.AmbientSaturation = Mathf.Lerp(a.AmbientSaturation, b.AmbientSaturation, t);
		this.AmbientScatteringFalloff = Mathf.Lerp(a.AmbientScatteringFalloff, b.AmbientScatteringFalloff, t);
		this.Absorption = Mathf.Lerp(a.Absorption, b.Absorption, t);
		this.CoverageScale = Mathf.Lerp(a.CoverageScale, b.CoverageScale, t);
		this.CloudTypeTop = Mathf.Lerp(a.CloudTypeTop, b.CloudTypeTop, t);
		this.CloudTypeBottom = Mathf.Lerp(a.CloudTypeBottom, b.CloudTypeBottom, t);
		this.MoonEccentricity1 = Mathf.Lerp(a.MoonEccentricity1, b.MoonEccentricity1, t);
		this.MoonEccentricity2 = Mathf.Lerp(a.MoonEccentricity2, b.MoonEccentricity2, t);
		this.MoonSaturation = Mathf.Lerp(a.MoonSaturation, b.MoonSaturation, t);
		this.DirectScatterBrightness = Mathf.Lerp(a.DirectScatterBrightness, b.DirectScatterBrightness, t);
		this.DirectScatterContrast = Mathf.Lerp(a.DirectScatterContrast, b.DirectScatterContrast, t);
		this.AmbientScatterBrightness = Mathf.Lerp(a.AmbientScatterBrightness, b.AmbientScatterBrightness, t);
		this.AmbientScatterContrast = Mathf.Lerp(a.AmbientScatterContrast, b.AmbientScatterContrast, t);
		this.VerticalProfileTopStart = Mathf.Lerp(a.VerticalProfileTopStart, b.VerticalProfileTopStart, t);
		this.VerticalProfileTopEnd = Mathf.Lerp(a.VerticalProfileTopEnd, b.VerticalProfileTopEnd, t);
		this.VerticalProfileBottomStart = Mathf.Lerp(a.VerticalProfileBottomStart, b.VerticalProfileBottomStart, t);
		this.VerticalProfileBottomEnd = Mathf.Lerp(a.VerticalProfileBottomEnd, b.VerticalProfileBottomEnd, t);
		this.WindShear = Mathf.Lerp(a.WindShear, b.WindShear, t);
		this.WindVector = Vector2.Lerp(a.WindVector, b.WindVector, t);
		this.ShadowDensityScale = Mathf.Lerp(a.ShadowDensityScale, b.ShadowDensityScale, t);
		this.AtmosphereShadowDensityScale = Mathf.Lerp(a.AtmosphereShadowDensityScale, b.AtmosphereShadowDensityScale, t);
		this.HazeDensity = Mathf.Lerp(a.HazeDensity, b.HazeDensity, t);
		this.HazeHeightFalloff = Mathf.Lerp(a.HazeHeightFalloff, b.HazeHeightFalloff, t);
		this.HorizonBuffer = Mathf.Lerp(a.HorizonBuffer, b.HorizonBuffer, t);
	}

	// Token: 0x04005640 RID: 22080
	public global::VolumeCloudsWeatherLayerConfig WeatherLayer = new global::VolumeCloudsWeatherLayerConfig();

	// Token: 0x04005641 RID: 22081
	[Range(0f, 1f)]
	[Header("Detail")]
	public float Billows = 1f;

	// Token: 0x04005642 RID: 22082
	[Range(0f, 3f)]
	public float BillowsGamma = 2f;

	// Token: 0x04005643 RID: 22083
	[Range(0f, 2f)]
	public float BillowsFrequencyCurve = 0.45f;

	// Token: 0x04005644 RID: 22084
	[Range(0f, 1f)]
	public float Wisps = 1f;

	// Token: 0x04005645 RID: 22085
	[Range(0f, 3f)]
	public float WispsGamma = 2f;

	// Token: 0x04005646 RID: 22086
	[Range(0f, 2f)]
	public float WispsFrequencyCurve = 1f;

	// Token: 0x04005647 RID: 22087
	[Range(0f, 2f)]
	public float DetailTypeDensityCurve = 0.25f;

	// Token: 0x04005648 RID: 22088
	[Range(0.001f, 1f)]
	public float DetailTypeHeightTransition = 0.3f;

	// Token: 0x04005649 RID: 22089
	[Range(0f, 2f)]
	public float CurlNoiseScale = 0.2f;

	// Token: 0x0400564A RID: 22090
	public float CurlNoiseStrength = 50f;

	// Token: 0x0400564B RID: 22091
	[Range(0f, 1f)]
	[Header("Density")]
	public float DensityScale = 0.05f;

	// Token: 0x0400564C RID: 22092
	[Range(0f, 1f)]
	public float DensityCurve = 0.4f;

	// Token: 0x0400564D RID: 22093
	[Range(0f, 1f)]
	public float WispsDensitySoftening = 0.3f;

	// Token: 0x0400564E RID: 22094
	[Header("Multiple Scattering")]
	public float MSIntensity = 1f;

	// Token: 0x0400564F RID: 22095
	[Range(0f, 1f)]
	public float MSAbsorption = 0.5f;

	// Token: 0x04005650 RID: 22096
	[Range(0f, 2f)]
	public float MSDepthFalloff = 1f;

	// Token: 0x04005651 RID: 22097
	[Range(0f, 1f)]
	public float MSMinDepth = 0.01f;

	// Token: 0x04005652 RID: 22098
	[Header("Direct Scattering")]
	public Gradient SunColorScale;

	// Token: 0x04005653 RID: 22099
	[Range(-1f, 1f)]
	public float SunEccentricity1 = 0.6f;

	// Token: 0x04005654 RID: 22100
	[Range(-1f, 1f)]
	public float SunEccentricity2 = 0.2f;

	// Token: 0x04005655 RID: 22101
	public Gradient MoonColorScale;

	// Token: 0x04005656 RID: 22102
	[Range(-1f, 1f)]
	public float MoonEccentricity1 = 0.9f;

	// Token: 0x04005657 RID: 22103
	[Range(-1f, 1f)]
	public float MoonEccentricity2 = 0.2f;

	// Token: 0x04005658 RID: 22104
	[Range(0f, 2f)]
	public float MoonSaturation = 1f;

	// Token: 0x04005659 RID: 22105
	[Range(0f, 3f)]
	public float DirectScatterBrightness = 1f;

	// Token: 0x0400565A RID: 22106
	[Range(0f, 3f)]
	public float DirectScatterContrast = 1f;

	// Token: 0x0400565B RID: 22107
	[Range(0f, 2f)]
	public float Absorption = 1f;

	// Token: 0x0400565C RID: 22108
	[Header("Ambient Scattering")]
	public Gradient AmbientColorScale;

	// Token: 0x0400565D RID: 22109
	[Range(0f, 1f)]
	public float AmbientSaturation = 0.6f;

	// Token: 0x0400565E RID: 22110
	[Range(0f, 2f)]
	public float AmbientScatteringFalloff = 1f;

	// Token: 0x0400565F RID: 22111
	[Range(0f, 3f)]
	public float AmbientScatterBrightness = 1f;

	// Token: 0x04005660 RID: 22112
	[Range(0f, 3f)]
	public float AmbientScatterContrast = 1f;

	// Token: 0x04005661 RID: 22113
	[Header("Other")]
	[Range(0f, 1f)]
	public float CoverageScale = 1f;

	// Token: 0x04005662 RID: 22114
	[Range(0f, 1f)]
	public float CloudTypeTop = 1f;

	// Token: 0x04005663 RID: 22115
	[Range(0f, 1f)]
	public float CloudTypeBottom;

	// Token: 0x04005664 RID: 22116
	[Range(0f, 1f)]
	public float VerticalProfileTopEnd = 1f;

	// Token: 0x04005665 RID: 22117
	[Range(0f, 1f)]
	public float VerticalProfileTopStart;

	// Token: 0x04005666 RID: 22118
	[Range(0f, 1f)]
	public float VerticalProfileBottomStart = 1f;

	// Token: 0x04005667 RID: 22119
	[Range(0f, 1f)]
	public float VerticalProfileBottomEnd;

	// Token: 0x04005668 RID: 22120
	public float WindShear;

	// Token: 0x04005669 RID: 22121
	public Vector2 WindVector = new Vector2(0f, 1f);

	// Token: 0x0400566A RID: 22122
	[Range(0f, 1f)]
	public float ShadowDensityScale = 1f;

	// Token: 0x0400566B RID: 22123
	[Range(0f, 1f)]
	public float AtmosphereShadowDensityScale = 1f;

	// Token: 0x0400566C RID: 22124
	[Min(0f)]
	public float HazeDensity = 1f;

	// Token: 0x0400566D RID: 22125
	[Min(0f)]
	public float HazeHeightFalloff = 0.035f;

	// Token: 0x0400566E RID: 22126
	[Range(0f, 1f)]
	public float HorizonBuffer;
}
