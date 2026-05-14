using System;
using UnityEngine;

// Token: 0x02000BD6 RID: 3030
public class LegacyWeatherState
{
	// Token: 0x060059B7 RID: 22967 RVA: 0x001FD83C File Offset: 0x001FBA3C
	public LegacyWeatherState(global::WeatherPreset preset)
	{
		this.preset = preset;
	}

	// Token: 0x170006FB RID: 1787
	// (get) Token: 0x060059B8 RID: 22968 RVA: 0x001FD84C File Offset: 0x001FBA4C
	// (set) Token: 0x060059B9 RID: 22969 RVA: 0x001FD85C File Offset: 0x001FBA5C
	public float Wind
	{
		get
		{
			return this.preset.Wind;
		}
		set
		{
			this.preset.Wind = value;
		}
	}

	// Token: 0x170006FC RID: 1788
	// (get) Token: 0x060059BA RID: 22970 RVA: 0x001FD86C File Offset: 0x001FBA6C
	// (set) Token: 0x060059BB RID: 22971 RVA: 0x001FD87C File Offset: 0x001FBA7C
	public float Rain
	{
		get
		{
			return this.preset.Rain;
		}
		set
		{
			this.preset.Rain = value;
		}
	}

	// Token: 0x170006FD RID: 1789
	// (get) Token: 0x060059BC RID: 22972 RVA: 0x001FD88C File Offset: 0x001FBA8C
	// (set) Token: 0x060059BD RID: 22973 RVA: 0x001FD8A0 File Offset: 0x001FBAA0
	public float Clouds
	{
		get
		{
			return this.preset.Clouds.Coverage;
		}
		set
		{
			this.preset.Clouds.Opacity = Mathf.Sign(value);
			this.preset.Clouds.Coverage = value;
		}
	}

	// Token: 0x170006FE RID: 1790
	// (get) Token: 0x060059BE RID: 22974 RVA: 0x001FD8CC File Offset: 0x001FBACC
	// (set) Token: 0x060059BF RID: 22975 RVA: 0x001FD8E0 File Offset: 0x001FBAE0
	public float Fog
	{
		get
		{
			return this.preset.Atmosphere.Fogginess;
		}
		set
		{
			this.preset.Atmosphere.Fogginess = value;
		}
	}

	// Token: 0x04004799 RID: 18329
	private global::WeatherPreset preset;
}
