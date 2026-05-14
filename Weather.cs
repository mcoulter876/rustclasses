using System;
using System.Globalization;
using System.Text;
using Facepunch;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017D1 RID: 6097
	[ConsoleSystem.Factory("weather")]
	public class Weather : ConsoleSystem
	{
		// Token: 0x06008DA1 RID: 36257 RVA: 0x00327F08 File Offset: 0x00326108
		[ClientVar]
		[ServerVar]
		public static void load(ConsoleSystem.Arg args)
		{
			if (!SingletonComponent<global::Climate>.Instance)
			{
				return;
			}
			string name = args.GetString(0, "");
			if (string.IsNullOrEmpty(name))
			{
				args.ReplyWith("Weather preset name invalid.");
				return;
			}
			global::WeatherPreset weatherPreset = Array.Find<global::WeatherPreset>(SingletonComponent<global::Climate>.Instance.WeatherPresets, (global::WeatherPreset x) => x.name.Contains(name, CompareOptions.IgnoreCase));
			if (weatherPreset == null)
			{
				args.ReplyWith("Weather preset not found: " + name);
				return;
			}
			SingletonComponent<global::Climate>.Instance.WeatherOverrides.Set(weatherPreset);
			SingletonComponent<global::Climate>.Instance.WeatherOverrides.SetVolumeCloudsConfigs(weatherPreset);
			if (args.IsServerside)
			{
				global::ServerMgr.SendReplicatedVars("weather.");
			}
		}

		// Token: 0x06008DA2 RID: 36258 RVA: 0x00327FC4 File Offset: 0x003261C4
		public static global::WeatherPreset GetWeatherPreset(string withName)
		{
			return Array.Find<global::WeatherPreset>(SingletonComponent<global::Climate>.Instance.WeatherPresets, (global::WeatherPreset x) => x.name.Contains(withName, CompareOptions.IgnoreCase));
		}

		// Token: 0x06008DA3 RID: 36259 RVA: 0x00327FFC File Offset: 0x003261FC
		[ClientVar]
		public static void debug_cloud_position(ConsoleSystem.Arg args)
		{
		}

		// Token: 0x06008DA4 RID: 36260 RVA: 0x00328000 File Offset: 0x00326200
		[ClientVar]
		[ServerVar]
		public static void load_cloud_config(ConsoleSystem.Arg args)
		{
			if (!SingletonComponent<global::Climate>.Instance)
			{
				return;
			}
			string name = args.GetString(0, "");
			if (string.IsNullOrEmpty(name))
			{
				return;
			}
			global::VolumeCloudsConfig volumeCloudsConfig = Array.Find<global::VolumeCloudsConfig>(SingletonComponent<global::Climate>.Instance.AllCloudConfigs, (global::VolumeCloudsConfig x) => x.name.Contains(name, CompareOptions.IgnoreCase));
			if (volumeCloudsConfig == null)
			{
				args.ReplyWith("Cloud config not found: " + name);
				return;
			}
			global::WeatherPreset weatherOverrides = SingletonComponent<global::Climate>.Instance.WeatherOverrides;
			weatherOverrides.VolumeCloudsConfigs = new global::VolumeCloudsConfig[]
			{
				volumeCloudsConfig
			};
			int overrideCloudConfig = Array.IndexOf<global::VolumeCloudsConfig>(SingletonComponent<global::Climate>.Instance.AllCloudConfigs, volumeCloudsConfig);
			weatherOverrides.OverrideCloudConfig = overrideCloudConfig;
			if (args.IsServerside)
			{
				global::ServerMgr.SendReplicatedVars("weather.");
			}
		}

		// Token: 0x06008DA5 RID: 36261 RVA: 0x003280C4 File Offset: 0x003262C4
		[ServerVar]
		[ClientVar]
		public static void list_cloud_configs(ConsoleSystem.Arg args)
		{
			if (!SingletonComponent<global::Climate>.Instance)
			{
				return;
			}
			global::VolumeCloudsConfig[] allCloudConfigs = SingletonComponent<global::Climate>.Instance.AllCloudConfigs;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (global::VolumeCloudsConfig volumeCloudsConfig in allCloudConfigs)
			{
				stringBuilder.AppendLine(volumeCloudsConfig.name);
			}
			args.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008DA6 RID: 36262 RVA: 0x0032811C File Offset: 0x0032631C
		[ClientVar]
		[ServerVar]
		public static void reset_cloud_config(ConsoleSystem.Arg args)
		{
			if (!SingletonComponent<global::Climate>.Instance)
			{
				return;
			}
			global::WeatherPreset weatherOverrides = SingletonComponent<global::Climate>.Instance.WeatherOverrides;
			weatherOverrides.VolumeCloudsConfigs = null;
			weatherOverrides.OverrideCloudConfig = -1;
			if (args.IsServerside)
			{
				global::ServerMgr.SendReplicatedVars("weather.");
			}
		}

		// Token: 0x06008DA7 RID: 36263 RVA: 0x00328154 File Offset: 0x00326354
		[ServerVar]
		[ClientVar]
		public static void reset(ConsoleSystem.Arg args)
		{
			if (!SingletonComponent<global::Climate>.Instance)
			{
				return;
			}
			SingletonComponent<global::Climate>.Instance.WeatherOverrides.Reset();
			SingletonComponent<global::Climate>.Instance.WeatherOverrides.VolumeCloudsConfigs = null;
			if (args.IsServerside)
			{
				global::ServerMgr.SendReplicatedVars("weather.");
			}
		}

		// Token: 0x06008DA8 RID: 36264 RVA: 0x00328194 File Offset: 0x00326394
		[ServerVar]
		[ClientVar]
		public static void report(ConsoleSystem.Arg args)
		{
			if (!SingletonComponent<global::Climate>.Instance)
			{
				return;
			}
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.AddColumn(SingletonComponent<global::Climate>.Instance.WeatherStatePrevious.name);
				textTable.AddColumn("|");
				textTable.AddColumn(SingletonComponent<global::Climate>.Instance.WeatherStateTarget.name);
				textTable.AddColumn("|");
				textTable.AddColumn(SingletonComponent<global::Climate>.Instance.WeatherStateNext.name);
				int num = Mathf.RoundToInt(SingletonComponent<global::Climate>.Instance.WeatherStateBlend * 100f);
				if (num < 100)
				{
					textTable.AddRow(new string[]
					{
						"fading out (" + (100 - num).ToString() + "%)",
						"|",
						"fading in (" + num.ToString() + "%)",
						"|",
						"up next"
					});
				}
				else
				{
					textTable.AddRow(new string[]
					{
						"previous",
						"|",
						"current",
						"|",
						"up next"
					});
				}
				args.ReplyWith(textTable.ToString() + Environment.NewLine + SingletonComponent<global::Climate>.Instance.WeatherState.ToString());
			}
		}

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06008DA9 RID: 36265 RVA: 0x00328304 File Offset: 0x00326504
		// (set) Token: 0x06008DAA RID: 36266 RVA: 0x00328328 File Offset: 0x00326528
		[ReplicatedVar(Default = "1")]
		public static float clear_chance
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return 1f;
				}
				return SingletonComponent<global::Climate>.Instance.Weather.ClearChance;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.Weather.ClearChance = Mathf.Clamp01(value);
			}
		}

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06008DAB RID: 36267 RVA: 0x0032834C File Offset: 0x0032654C
		// (set) Token: 0x06008DAC RID: 36268 RVA: 0x00328370 File Offset: 0x00326570
		[ReplicatedVar(Default = "0")]
		public static float dust_chance
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return 0f;
				}
				return SingletonComponent<global::Climate>.Instance.Weather.DustChance;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.Weather.DustChance = Mathf.Clamp01(value);
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06008DAD RID: 36269 RVA: 0x00328394 File Offset: 0x00326594
		// (set) Token: 0x06008DAE RID: 36270 RVA: 0x003283B8 File Offset: 0x003265B8
		[ReplicatedVar(Default = "0")]
		public static float fog_chance
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return 0f;
				}
				return SingletonComponent<global::Climate>.Instance.Weather.FogChance;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.Weather.FogChance = Mathf.Clamp01(value);
			}
		}

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06008DAF RID: 36271 RVA: 0x003283DC File Offset: 0x003265DC
		// (set) Token: 0x06008DB0 RID: 36272 RVA: 0x00328400 File Offset: 0x00326600
		[ReplicatedVar(Default = "0")]
		public static float overcast_chance
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return 0f;
				}
				return SingletonComponent<global::Climate>.Instance.Weather.OvercastChance;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.Weather.OvercastChance = Mathf.Clamp01(value);
			}
		}

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06008DB1 RID: 36273 RVA: 0x00328424 File Offset: 0x00326624
		// (set) Token: 0x06008DB2 RID: 36274 RVA: 0x00328448 File Offset: 0x00326648
		[ReplicatedVar(Default = "0")]
		public static float storm_chance
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return 0f;
				}
				return SingletonComponent<global::Climate>.Instance.Weather.StormChance;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.Weather.StormChance = Mathf.Clamp01(value);
			}
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06008DB3 RID: 36275 RVA: 0x0032846C File Offset: 0x0032666C
		// (set) Token: 0x06008DB4 RID: 36276 RVA: 0x00328490 File Offset: 0x00326690
		[ReplicatedVar(Default = "0")]
		public static float rain_chance
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return 0f;
				}
				return SingletonComponent<global::Climate>.Instance.Weather.RainChance;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.Weather.RainChance = Mathf.Clamp01(value);
			}
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06008DB5 RID: 36277 RVA: 0x003284B4 File Offset: 0x003266B4
		// (set) Token: 0x06008DB6 RID: 36278 RVA: 0x003284D8 File Offset: 0x003266D8
		[ReplicatedVar(Default = "-1")]
		public static float rain
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Rain;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Rain = value;
			}
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06008DB7 RID: 36279 RVA: 0x003284F8 File Offset: 0x003266F8
		// (set) Token: 0x06008DB8 RID: 36280 RVA: 0x0032851C File Offset: 0x0032671C
		[ReplicatedVar(Default = "-1")]
		public static float wind
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Wind;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Wind = value;
			}
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06008DB9 RID: 36281 RVA: 0x0032853C File Offset: 0x0032673C
		// (set) Token: 0x06008DBA RID: 36282 RVA: 0x00328560 File Offset: 0x00326760
		[ReplicatedVar(Default = "-1")]
		public static float thunder
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Thunder;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Thunder = value;
			}
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06008DBB RID: 36283 RVA: 0x00328580 File Offset: 0x00326780
		// (set) Token: 0x06008DBC RID: 36284 RVA: 0x003285A4 File Offset: 0x003267A4
		[ReplicatedVar(Default = "-1")]
		public static float rainbow
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Rainbow;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Rainbow = value;
			}
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06008DBD RID: 36285 RVA: 0x003285C4 File Offset: 0x003267C4
		// (set) Token: 0x06008DBE RID: 36286 RVA: 0x003285EC File Offset: 0x003267EC
		[ReplicatedVar(Default = "-1")]
		public static float fog
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Atmosphere.Fogginess;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Atmosphere.Fogginess = value;
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06008DBF RID: 36287 RVA: 0x00328610 File Offset: 0x00326810
		// (set) Token: 0x06008DC0 RID: 36288 RVA: 0x00328638 File Offset: 0x00326838
		[ReplicatedVar(Default = "-1")]
		public static float atmosphere_rayleigh
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Atmosphere.RayleighMultiplier;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Atmosphere.RayleighMultiplier = value;
			}
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06008DC1 RID: 36289 RVA: 0x0032865C File Offset: 0x0032685C
		// (set) Token: 0x06008DC2 RID: 36290 RVA: 0x00328684 File Offset: 0x00326884
		[ReplicatedVar(Default = "-1")]
		public static float atmosphere_mie
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Atmosphere.MieMultiplier;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Atmosphere.MieMultiplier = value;
			}
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06008DC3 RID: 36291 RVA: 0x003286A8 File Offset: 0x003268A8
		// (set) Token: 0x06008DC4 RID: 36292 RVA: 0x003286D0 File Offset: 0x003268D0
		[ReplicatedVar(Default = "-1")]
		public static float atmosphere_brightness
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Atmosphere.Brightness;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Atmosphere.Brightness = value;
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06008DC5 RID: 36293 RVA: 0x003286F4 File Offset: 0x003268F4
		// (set) Token: 0x06008DC6 RID: 36294 RVA: 0x0032871C File Offset: 0x0032691C
		[ReplicatedVar(Default = "-1")]
		public static float atmosphere_contrast
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Atmosphere.Contrast;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Atmosphere.Contrast = value;
			}
		}

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06008DC7 RID: 36295 RVA: 0x00328740 File Offset: 0x00326940
		// (set) Token: 0x06008DC8 RID: 36296 RVA: 0x00328768 File Offset: 0x00326968
		[ReplicatedVar(Default = "-1")]
		public static float atmosphere_directionality
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Atmosphere.Directionality;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Atmosphere.Directionality = value;
			}
		}

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06008DC9 RID: 36297 RVA: 0x0032878C File Offset: 0x0032698C
		// (set) Token: 0x06008DCA RID: 36298 RVA: 0x003287B4 File Offset: 0x003269B4
		[ReplicatedVar(Default = "-1")]
		public static float cloud_size
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Size;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Size = value;
			}
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06008DCB RID: 36299 RVA: 0x003287D8 File Offset: 0x003269D8
		// (set) Token: 0x06008DCC RID: 36300 RVA: 0x00328800 File Offset: 0x00326A00
		[ReplicatedVar(Default = "-1")]
		public static float cloud_opacity
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Opacity;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Opacity = value;
			}
		}

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06008DCD RID: 36301 RVA: 0x00328824 File Offset: 0x00326A24
		// (set) Token: 0x06008DCE RID: 36302 RVA: 0x0032884C File Offset: 0x00326A4C
		[ReplicatedVar(Default = "-1")]
		public static float cloud_coverage
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Coverage;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Coverage = value;
			}
		}

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06008DCF RID: 36303 RVA: 0x00328870 File Offset: 0x00326A70
		// (set) Token: 0x06008DD0 RID: 36304 RVA: 0x00328898 File Offset: 0x00326A98
		[ReplicatedVar(Default = "-1")]
		public static float cloud_sharpness
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Sharpness;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Sharpness = value;
			}
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06008DD1 RID: 36305 RVA: 0x003288BC File Offset: 0x00326ABC
		// (set) Token: 0x06008DD2 RID: 36306 RVA: 0x003288E4 File Offset: 0x00326AE4
		[ReplicatedVar(Default = "-1")]
		public static float cloud_coloring
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Coloring;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Coloring = value;
			}
		}

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06008DD3 RID: 36307 RVA: 0x00328908 File Offset: 0x00326B08
		// (set) Token: 0x06008DD4 RID: 36308 RVA: 0x00328930 File Offset: 0x00326B30
		[ReplicatedVar(Default = "-1")]
		public static float cloud_attenuation
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Attenuation;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Attenuation = value;
			}
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06008DD5 RID: 36309 RVA: 0x00328954 File Offset: 0x00326B54
		// (set) Token: 0x06008DD6 RID: 36310 RVA: 0x0032897C File Offset: 0x00326B7C
		[ReplicatedVar(Default = "-1")]
		public static float cloud_saturation
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Saturation;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Saturation = value;
			}
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06008DD7 RID: 36311 RVA: 0x003289A0 File Offset: 0x00326BA0
		// (set) Token: 0x06008DD8 RID: 36312 RVA: 0x003289C8 File Offset: 0x00326BC8
		[ReplicatedVar(Default = "-1")]
		public static float cloud_scattering
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Scattering;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Scattering = value;
			}
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06008DD9 RID: 36313 RVA: 0x003289EC File Offset: 0x00326BEC
		// (set) Token: 0x06008DDA RID: 36314 RVA: 0x00328A14 File Offset: 0x00326C14
		[ReplicatedVar(Default = "-1")]
		public static float cloud_brightness
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Brightness;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.Clouds.Brightness = value;
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06008DDB RID: 36315 RVA: 0x00328A38 File Offset: 0x00326C38
		// (set) Token: 0x06008DDC RID: 36316 RVA: 0x00328A5C File Offset: 0x00326C5C
		[ReplicatedVar(Default = "-1")]
		public static float ocean_scale
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.OceanScale;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.OceanScale = value;
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06008DDD RID: 36317 RVA: 0x00328A7C File Offset: 0x00326C7C
		// (set) Token: 0x06008DDE RID: 36318 RVA: 0x00328AA0 File Offset: 0x00326CA0
		[ReplicatedVar(Default = "-1")]
		public static float ambient_light_multiplier
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.AmbientLightMultiplier;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.AmbientLightMultiplier = value;
			}
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06008DDF RID: 36319 RVA: 0x00328AC0 File Offset: 0x00326CC0
		// (set) Token: 0x06008DE0 RID: 36320 RVA: 0x00328AE4 File Offset: 0x00326CE4
		[ReplicatedVar(Default = "-1")]
		public static float directional_light_multiplier
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.DirectionalLightMultiplier;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.DirectionalLightMultiplier = value;
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06008DE1 RID: 36321 RVA: 0x00328B04 File Offset: 0x00326D04
		// (set) Token: 0x06008DE2 RID: 36322 RVA: 0x00328B28 File Offset: 0x00326D28
		[ReplicatedVar(Default = "-1")]
		public static float reflection_multiplier
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.ReflectionMultiplier;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.ReflectionMultiplier = value;
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06008DE3 RID: 36323 RVA: 0x00328B48 File Offset: 0x00326D48
		// (set) Token: 0x06008DE4 RID: 36324 RVA: 0x00328B6C File Offset: 0x00326D6C
		[ReplicatedVar(Default = "-1")]
		public static float sun_mesh_brightness_multiplier
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.SunMeshBrightnessMultiplier;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.SunMeshBrightnessMultiplier = value;
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06008DE5 RID: 36325 RVA: 0x00328B8C File Offset: 0x00326D8C
		// (set) Token: 0x06008DE6 RID: 36326 RVA: 0x00328BB0 File Offset: 0x00326DB0
		[ReplicatedVar(Default = "-1")]
		public static float moon_mesh_brightness_multiplier
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.MoonMeshBrightnessMultiplier;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.MoonMeshBrightnessMultiplier = value;
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06008DE7 RID: 36327 RVA: 0x00328BD0 File Offset: 0x00326DD0
		// (set) Token: 0x06008DE8 RID: 36328 RVA: 0x00328BF4 File Offset: 0x00326DF4
		[ReplicatedVar(Default = "-1")]
		public static float fog_multiplier
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.FogMultiplier;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.FogMultiplier = value;
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06008DE9 RID: 36329 RVA: 0x00328C14 File Offset: 0x00326E14
		// (set) Token: 0x06008DEA RID: 36330 RVA: 0x00328C38 File Offset: 0x00326E38
		[ReplicatedVar(Default = "-1")]
		public static float biome_fog_distance_curve
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.BiomeFogDistanceCurve;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.BiomeFogDistanceCurve = value;
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06008DEB RID: 36331 RVA: 0x00328C58 File Offset: 0x00326E58
		// (set) Token: 0x06008DEC RID: 36332 RVA: 0x00328C7C File Offset: 0x00326E7C
		[ReplicatedVar(Default = "-1")]
		public static float biome_fog_ambient_saturation_mult
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.BiomeFogAmbientSaturationMult;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.BiomeFogAmbientSaturationMult = value;
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06008DED RID: 36333 RVA: 0x00328C9C File Offset: 0x00326E9C
		// (set) Token: 0x06008DEE RID: 36334 RVA: 0x00328CC0 File Offset: 0x00326EC0
		[ReplicatedVar(Default = "-1")]
		public static float atmosphere_fog_height_falloff
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.AtmosphereFogHeightFalloff;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.AtmosphereFogHeightFalloff = value;
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06008DEF RID: 36335 RVA: 0x00328CE0 File Offset: 0x00326EE0
		// (set) Token: 0x06008DF0 RID: 36336 RVA: 0x00328D04 File Offset: 0x00326F04
		[ReplicatedVar(Default = "-1")]
		public static float vclouds_sun_color_scale
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.VolumeCloudsSunColorScale;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.VolumeCloudsSunColorScale = value;
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06008DF1 RID: 36337 RVA: 0x00328D24 File Offset: 0x00326F24
		// (set) Token: 0x06008DF2 RID: 36338 RVA: 0x00328D48 File Offset: 0x00326F48
		[ReplicatedVar(Default = "-1")]
		public static float vclouds_moon_color_scale
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.VolumeCloudsMoonColorScale;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.VolumeCloudsMoonColorScale = value;
			}
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06008DF3 RID: 36339 RVA: 0x00328D68 File Offset: 0x00326F68
		// (set) Token: 0x06008DF4 RID: 36340 RVA: 0x00328D90 File Offset: 0x00326F90
		[ReplicatedVar(Default = "-1")]
		public static float arid_fog_ambient_intensity_mult
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.AridFogMults.AmbientIntensityMult;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.AridFogMults.AmbientIntensityMult = value;
			}
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06008DF5 RID: 36341 RVA: 0x00328DB4 File Offset: 0x00326FB4
		// (set) Token: 0x06008DF6 RID: 36342 RVA: 0x00328DDC File Offset: 0x00326FDC
		[ReplicatedVar(Default = "-1")]
		public static float arid_fog_light_boost_mult
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.AridFogMults.LightBoostMult;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.AridFogMults.LightBoostMult = value;
			}
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06008DF7 RID: 36343 RVA: 0x00328E00 File Offset: 0x00327000
		// (set) Token: 0x06008DF8 RID: 36344 RVA: 0x00328E28 File Offset: 0x00327028
		[ReplicatedVar(Default = "-1")]
		public static float arid_fog_ramp_start
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.AridFogMults.FogRampStartDist;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.AridFogMults.FogRampStartDist = value;
			}
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06008DF9 RID: 36345 RVA: 0x00328E4C File Offset: 0x0032704C
		// (set) Token: 0x06008DFA RID: 36346 RVA: 0x00328E74 File Offset: 0x00327074
		[ReplicatedVar(Default = "-1")]
		public static float arid_fog_ramp_end
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.AridFogMults.FogRampEndDist;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.AridFogMults.FogRampEndDist = value;
			}
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06008DFB RID: 36347 RVA: 0x00328E98 File Offset: 0x00327098
		// (set) Token: 0x06008DFC RID: 36348 RVA: 0x00328EC0 File Offset: 0x003270C0
		[ReplicatedVar(Default = "-1")]
		public static float temperate_fog_ambient_intensity_mult
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.TemperateFogMults.AmbientIntensityMult;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.TemperateFogMults.AmbientIntensityMult = value;
			}
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06008DFD RID: 36349 RVA: 0x00328EE4 File Offset: 0x003270E4
		// (set) Token: 0x06008DFE RID: 36350 RVA: 0x00328F0C File Offset: 0x0032710C
		[ReplicatedVar(Default = "-1")]
		public static float temperate_fog_light_boost_mult
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.TemperateFogMults.LightBoostMult;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.TemperateFogMults.LightBoostMult = value;
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06008DFF RID: 36351 RVA: 0x00328F30 File Offset: 0x00327130
		// (set) Token: 0x06008E00 RID: 36352 RVA: 0x00328F58 File Offset: 0x00327158
		[ReplicatedVar(Default = "-1")]
		public static float temperate_fog_ramp_start
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.TemperateFogMults.FogRampStartDist;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.TemperateFogMults.FogRampStartDist = value;
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06008E01 RID: 36353 RVA: 0x00328F7C File Offset: 0x0032717C
		// (set) Token: 0x06008E02 RID: 36354 RVA: 0x00328FA4 File Offset: 0x003271A4
		[ReplicatedVar(Default = "-1")]
		public static float temperate_fog_ramp_end
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.TemperateFogMults.FogRampEndDist;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.TemperateFogMults.FogRampEndDist = value;
			}
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06008E03 RID: 36355 RVA: 0x00328FC8 File Offset: 0x003271C8
		// (set) Token: 0x06008E04 RID: 36356 RVA: 0x00328FF0 File Offset: 0x003271F0
		[ReplicatedVar(Default = "-1")]
		public static float tundra_fog_ambient_intensity_mult
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.TundraFogMults.AmbientIntensityMult;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.TundraFogMults.AmbientIntensityMult = value;
			}
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06008E05 RID: 36357 RVA: 0x00329014 File Offset: 0x00327214
		// (set) Token: 0x06008E06 RID: 36358 RVA: 0x0032903C File Offset: 0x0032723C
		[ReplicatedVar(Default = "-1")]
		public static float tundra_fog_light_boost_mult
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.TundraFogMults.LightBoostMult;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.TundraFogMults.LightBoostMult = value;
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06008E07 RID: 36359 RVA: 0x00329060 File Offset: 0x00327260
		// (set) Token: 0x06008E08 RID: 36360 RVA: 0x00329088 File Offset: 0x00327288
		[ReplicatedVar(Default = "-1")]
		public static float tundra_fog_ramp_start
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.TundraFogMults.FogRampStartDist;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.TundraFogMults.FogRampStartDist = value;
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06008E09 RID: 36361 RVA: 0x003290AC File Offset: 0x003272AC
		// (set) Token: 0x06008E0A RID: 36362 RVA: 0x003290D4 File Offset: 0x003272D4
		[ReplicatedVar(Default = "-1")]
		public static float tundra_fog_ramp_end
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.TundraFogMults.FogRampEndDist;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.TundraFogMults.FogRampEndDist = value;
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06008E0B RID: 36363 RVA: 0x003290F8 File Offset: 0x003272F8
		// (set) Token: 0x06008E0C RID: 36364 RVA: 0x00329120 File Offset: 0x00327320
		[ReplicatedVar(Default = "-1")]
		public static float arctic_fog_ambient_intensity_mult
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.ArcticFogMults.AmbientIntensityMult;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.ArcticFogMults.AmbientIntensityMult = value;
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06008E0D RID: 36365 RVA: 0x00329144 File Offset: 0x00327344
		// (set) Token: 0x06008E0E RID: 36366 RVA: 0x0032916C File Offset: 0x0032736C
		[ReplicatedVar(Default = "-1")]
		public static float arctic_fog_light_boost_mult
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.ArcticFogMults.LightBoostMult;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.ArcticFogMults.LightBoostMult = value;
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06008E0F RID: 36367 RVA: 0x00329190 File Offset: 0x00327390
		// (set) Token: 0x06008E10 RID: 36368 RVA: 0x003291B8 File Offset: 0x003273B8
		[ReplicatedVar(Default = "-1")]
		public static float arctic_fog_ramp_start
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.ArcticFogMults.FogRampStartDist;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.ArcticFogMults.FogRampStartDist = value;
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06008E11 RID: 36369 RVA: 0x003291DC File Offset: 0x003273DC
		// (set) Token: 0x06008E12 RID: 36370 RVA: 0x00329204 File Offset: 0x00327404
		[ReplicatedVar(Default = "-1")]
		public static float arctic_fog_ramp_end
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.ArcticFogMults.FogRampEndDist;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.ArcticFogMults.FogRampEndDist = value;
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06008E13 RID: 36371 RVA: 0x00329228 File Offset: 0x00327428
		// (set) Token: 0x06008E14 RID: 36372 RVA: 0x00329250 File Offset: 0x00327450
		[ReplicatedVar(Default = "-1")]
		public static float jungle_fog_ambient_intensity_mult
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.JungleFogMults.AmbientIntensityMult;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.JungleFogMults.AmbientIntensityMult = value;
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06008E15 RID: 36373 RVA: 0x00329274 File Offset: 0x00327474
		// (set) Token: 0x06008E16 RID: 36374 RVA: 0x0032929C File Offset: 0x0032749C
		[ReplicatedVar(Default = "-1")]
		public static float jungle_fog_light_boost_mult
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.JungleFogMults.LightBoostMult;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.JungleFogMults.LightBoostMult = value;
			}
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06008E17 RID: 36375 RVA: 0x003292C0 File Offset: 0x003274C0
		// (set) Token: 0x06008E18 RID: 36376 RVA: 0x003292E8 File Offset: 0x003274E8
		[ReplicatedVar(Default = "-1")]
		public static float jungle_fog_ramp_start
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.JungleFogMults.FogRampStartDist;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.JungleFogMults.FogRampStartDist = value;
			}
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06008E19 RID: 36377 RVA: 0x0032930C File Offset: 0x0032750C
		// (set) Token: 0x06008E1A RID: 36378 RVA: 0x00329334 File Offset: 0x00327534
		[ReplicatedVar(Default = "-1")]
		public static float jungle_fog_ramp_end
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.JungleFogMults.FogRampEndDist;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.JungleFogMults.FogRampEndDist = value;
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06008E1B RID: 36379 RVA: 0x00329358 File Offset: 0x00327558
		// (set) Token: 0x06008E1C RID: 36380 RVA: 0x00329378 File Offset: 0x00327578
		[ReplicatedVar(Default = "-1")]
		public static int cloud_config
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.OverrideCloudConfig;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.OverrideCloudConfig = value;
				if (value < 0)
				{
					SingletonComponent<global::Climate>.Instance.WeatherOverrides.VolumeCloudsConfigs = null;
				}
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06008E1D RID: 36381 RVA: 0x003293AC File Offset: 0x003275AC
		// (set) Token: 0x06008E1E RID: 36382 RVA: 0x003293D0 File Offset: 0x003275D0
		[ReplicatedVar(Default = "-1")]
		public static float atmosphere_fog_ramp_start_distance
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.AtmosphereFogRampStartDistance;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.AtmosphereFogRampStartDistance = value;
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06008E1F RID: 36383 RVA: 0x003293F0 File Offset: 0x003275F0
		// (set) Token: 0x06008E20 RID: 36384 RVA: 0x00329414 File Offset: 0x00327614
		[ReplicatedVar(Default = "-1")]
		public static float atmosphere_fog_ramp_end_distance
		{
			get
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return -1f;
				}
				return SingletonComponent<global::Climate>.Instance.WeatherOverrides.AtmosphereFogRampEndDistance;
			}
			set
			{
				if (!SingletonComponent<global::Climate>.Instance)
				{
					return;
				}
				SingletonComponent<global::Climate>.Instance.WeatherOverrides.AtmosphereFogRampEndDistance = value;
			}
		}

		// Token: 0x040087EA RID: 34794
		[ServerVar]
		public static float wetness_rain = 0.4f;

		// Token: 0x040087EB RID: 34795
		[ServerVar]
		public static float wetness_snow = 0.2f;

		// Token: 0x040087EC RID: 34796
		[ReplicatedVar(Default = "-1")]
		public static float ocean_time = -1f;
	}
}
