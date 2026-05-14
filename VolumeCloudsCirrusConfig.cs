using System;
using UnityEngine;

// Token: 0x02000F23 RID: 3875
[CreateAssetMenu(menuName = "Rust/Volume Clouds/Cirrus Config")]
public class VolumeCloudsCirrusConfig : ScriptableObject
{
	// Token: 0x06006643 RID: 26179 RVA: 0x0024CB40 File Offset: 0x0024AD40
	public void CopyWeatherGen(global::VolumeCloudsCirrusConfig copy)
	{
		this.WeatherLayer.CopyFrom(copy.WeatherLayer);
	}

	// Token: 0x06006644 RID: 26180 RVA: 0x0024CB54 File Offset: 0x0024AD54
	public void CopyFrom(global::VolumeCloudsCirrusConfig copy)
	{
		this.CopyWeatherGen(copy);
		this.Opaqueness = copy.Opaqueness;
		this.Absorption = copy.Absorption;
		this.Eccentricity = copy.Eccentricity;
		this.CloudTextureGamma = copy.CloudTextureGamma;
		this.CloudTextureScale = copy.CloudTextureScale;
	}

	// Token: 0x06006645 RID: 26181 RVA: 0x0024CBA4 File Offset: 0x0024ADA4
	public void Lerp(global::VolumeCloudsCirrusConfig a, global::VolumeCloudsCirrusConfig b, float t)
	{
		this.Opaqueness = Mathf.Lerp(a.Opaqueness, b.Opaqueness, t);
		this.Absorption = Mathf.Lerp(a.Absorption, b.Absorption, t);
		this.Eccentricity = Mathf.Lerp(a.Eccentricity, b.Eccentricity, t);
		this.CloudTextureGamma = Mathf.Lerp(a.CloudTextureGamma, b.CloudTextureGamma, t);
		this.CloudTextureScale = Mathf.Lerp(a.CloudTextureScale, b.CloudTextureScale, t);
	}

	// Token: 0x0400563A RID: 22074
	public global::VolumeCloudsWeatherLayerConfig WeatherLayer = new global::VolumeCloudsWeatherLayerConfig();

	// Token: 0x0400563B RID: 22075
	public float Opaqueness = 1f;

	// Token: 0x0400563C RID: 22076
	public float Absorption = 0.2f;

	// Token: 0x0400563D RID: 22077
	public float Eccentricity = 0.3f;

	// Token: 0x0400563E RID: 22078
	public float CloudTextureGamma = 1f;

	// Token: 0x0400563F RID: 22079
	public float CloudTextureScale = 1f;
}
