using System;
using Rust.Workshop;
using UnityEngine;
using UnityEngine.Rendering;

namespace ConVar
{
	// Token: 0x0200177E RID: 6014
	[ConsoleSystem.Factory("graphics")]
	public class Graphics : ConsoleSystem
	{
		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06008B66 RID: 35686 RVA: 0x0031CE8C File Offset: 0x0031B08C
		// (set) Token: 0x06008B67 RID: 35687 RVA: 0x0031CE94 File Offset: 0x0031B094
		[ClientVar(Help = "Represents the number of vertical syncs that should pass between each frame. An integer in the range of 0-4. ", Saved = true)]
		public static int vsync
		{
			get
			{
				return QualitySettings.vSyncCount;
			}
			set
			{
				QualitySettings.vSyncCount = Mathf.Clamp(value, 0, 4);
			}
		}

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06008B68 RID: 35688 RVA: 0x0031CEA4 File Offset: 0x0031B0A4
		// (set) Token: 0x06008B69 RID: 35689 RVA: 0x0031CEAC File Offset: 0x0031B0AC
		[ClientVar(Saved = true)]
		public static int shadowquality
		{
			get
			{
				return Graphics._shadowquality;
			}
			set
			{
				Graphics._shadowquality = Mathf.Clamp(value, 0, 3);
				Graphics.shadowmode = Graphics._shadowquality + 1;
				bool flag = SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLCore;
				KeywordUtil.EnsureKeywordState("SHADOW_QUALITY_HIGH", !flag && Graphics._shadowquality == 2);
				KeywordUtil.EnsureKeywordState("SHADOW_QUALITY_VERYHIGH", !flag && Graphics._shadowquality == 3);
				KeywordUtil.EnsureKeywordState("FORWARD_SHADOWS_MEDIUM", Graphics._shadowquality == 1);
				KeywordUtil.EnsureKeywordState("FORWARD_SHADOWS_HIGH", Graphics._shadowquality >= 2);
			}
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06008B6A RID: 35690 RVA: 0x0031CF34 File Offset: 0x0031B134
		// (set) Token: 0x06008B6B RID: 35691 RVA: 0x0031CF40 File Offset: 0x0031B140
		[ClientVar(Saved = true)]
		public static float fov
		{
			get
			{
				return Graphics._fov;
			}
			set
			{
				Graphics._fov = Mathf.Clamp(value, 70f, 90f);
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06008B6C RID: 35692 RVA: 0x0031CF5C File Offset: 0x0031B15C
		// (set) Token: 0x06008B6D RID: 35693 RVA: 0x0031CF64 File Offset: 0x0031B164
		[ClientVar(Help = "Global multiplier for the LOD's switching distance. A larger value leads to a longer view distance before a lower resolution LOD is picked.", Saved = true)]
		public static float lodBias
		{
			get
			{
				return QualitySettings.lodBias;
			}
			set
			{
				QualitySettings.lodBias = Mathf.Clamp(value, 0.5f, 5f);
			}
		}

		// Token: 0x06008B6E RID: 35694 RVA: 0x0031CF7C File Offset: 0x0031B17C
		[ClientVar(ClientAdmin = true)]
		public static void dof_focus_target(ConsoleSystem.Arg arg)
		{
		}

		// Token: 0x06008B6F RID: 35695 RVA: 0x0031CF80 File Offset: 0x0031B180
		[ClientVar]
		public static void dof_nudge(ConsoleSystem.Arg arg)
		{
			float @float = arg.GetFloat(0, 0f);
			Graphics.dof_focus_dist += @float;
			if (Graphics.dof_focus_dist < 0f)
			{
				Graphics.dof_focus_dist = 0f;
			}
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06008B70 RID: 35696 RVA: 0x0031CFBC File Offset: 0x0031B1BC
		// (set) Token: 0x06008B71 RID: 35697 RVA: 0x0031D030 File Offset: 0x0031B230
		[ClientVar(Saved = true)]
		public static int shaderlod
		{
			get
			{
				int globalMaximumLOD = Shader.globalMaximumLOD;
				if (globalMaximumLOD >= 100 && globalMaximumLOD <= 199)
				{
					return 1;
				}
				if (globalMaximumLOD >= 200 && globalMaximumLOD <= 299)
				{
					return 2;
				}
				if (globalMaximumLOD >= 300 && globalMaximumLOD <= 399)
				{
					return 3;
				}
				if (globalMaximumLOD >= 400 && globalMaximumLOD <= 499)
				{
					return 4;
				}
				if (globalMaximumLOD >= 500 && globalMaximumLOD <= 599)
				{
					return 5;
				}
				return 6;
			}
			set
			{
				switch (Mathf.Clamp(value, 1, 6))
				{
				case 1:
					Shader.globalMaximumLOD = 100;
					return;
				case 2:
					Shader.globalMaximumLOD = 200;
					return;
				case 3:
					Shader.globalMaximumLOD = 300;
					return;
				case 4:
					Shader.globalMaximumLOD = 400;
					return;
				case 5:
					Shader.globalMaximumLOD = 500;
					return;
				case 6:
					Shader.globalMaximumLOD = 600;
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06008B72 RID: 35698 RVA: 0x0031D0A8 File Offset: 0x0031B2A8
		// (set) Token: 0x06008B73 RID: 35699 RVA: 0x0031D0B0 File Offset: 0x0031B2B0
		[ClientVar(Saved = true)]
		public static float uiscale
		{
			get
			{
				return Graphics._uiscale;
			}
			set
			{
				Graphics._uiscale = Mathf.Clamp(value, 0.5f, 1f);
			}
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06008B74 RID: 35700 RVA: 0x0031D0C8 File Offset: 0x0031B2C8
		// (set) Token: 0x06008B75 RID: 35701 RVA: 0x0031D0D0 File Offset: 0x0031B2D0
		[ClientVar(Saved = true)]
		public static int af
		{
			get
			{
				return Graphics._anisotropic;
			}
			set
			{
				value = Mathf.Clamp(value, 1, 16);
				Texture.SetGlobalAnisotropicFilteringLimits(1, value);
				if (value <= 1)
				{
					Texture.anisotropicFiltering = AnisotropicFiltering.Disable;
				}
				if (value > 1)
				{
					Texture.anisotropicFiltering = AnisotropicFiltering.Enable;
				}
				Graphics._anisotropic = value;
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06008B76 RID: 35702 RVA: 0x0031D100 File Offset: 0x0031B300
		// (set) Token: 0x06008B77 RID: 35703 RVA: 0x0031D108 File Offset: 0x0031B308
		[ClientVar(Saved = true)]
		public static int parallax
		{
			get
			{
				return Graphics._parallax;
			}
			set
			{
				if (value != 1)
				{
					if (value != 2)
					{
						Shader.DisableKeyword("TERRAIN_PARALLAX_OFFSET");
						Shader.DisableKeyword("TERRAIN_PARALLAX_OCCLUSION");
					}
					else
					{
						Shader.DisableKeyword("TERRAIN_PARALLAX_OFFSET");
						Shader.EnableKeyword("TERRAIN_PARALLAX_OCCLUSION");
					}
				}
				else
				{
					Shader.EnableKeyword("TERRAIN_PARALLAX_OFFSET");
					Shader.DisableKeyword("TERRAIN_PARALLAX_OCCLUSION");
				}
				Graphics._parallax = value;
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06008B78 RID: 35704 RVA: 0x0031D164 File Offset: 0x0031B364
		// (set) Token: 0x06008B79 RID: 35705 RVA: 0x0031D16C File Offset: 0x0031B36C
		[ClientVar(ClientAdmin = true)]
		public static bool itemskins
		{
			get
			{
				return Rust.Workshop.WorkshopSkin.AllowApply;
			}
			set
			{
				Rust.Workshop.WorkshopSkin.AllowApply = value;
			}
		}

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06008B7A RID: 35706 RVA: 0x0031D174 File Offset: 0x0031B374
		// (set) Token: 0x06008B7B RID: 35707 RVA: 0x0031D17C File Offset: 0x0031B37C
		[ClientVar]
		public static bool itemskinunload
		{
			get
			{
				return Rust.Workshop.WorkshopSkin.AllowUnload;
			}
			set
			{
				Rust.Workshop.WorkshopSkin.AllowUnload = value;
			}
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06008B7C RID: 35708 RVA: 0x0031D184 File Offset: 0x0031B384
		// (set) Token: 0x06008B7D RID: 35709 RVA: 0x0031D18C File Offset: 0x0031B38C
		[ClientVar(ClientAdmin = true)]
		public static float itemskintimeout
		{
			get
			{
				return Rust.Workshop.WorkshopSkin.DownloadTimeout;
			}
			set
			{
				Rust.Workshop.WorkshopSkin.DownloadTimeout = value;
			}
		}

		// Token: 0x040085D3 RID: 34259
		[ClientVar]
		public static bool detailed_postprocessing_profiling = false;

		// Token: 0x040085D4 RID: 34260
		[ClientVar(Saved = true)]
		public static int shadowmode = 2;

		// Token: 0x040085D5 RID: 34261
		[ClientVar(Saved = true)]
		public static int shadowlights = 1;

		// Token: 0x040085D6 RID: 34262
		private static int _shadowquality = 1;

		// Token: 0x040085D7 RID: 34263
		[ClientVar(Saved = true)]
		public static bool grassshadows = false;

		// Token: 0x040085D8 RID: 34264
		[ClientVar(Saved = true)]
		public static bool contactshadows = false;

		// Token: 0x040085D9 RID: 34265
		[ClientVar(Saved = true)]
		public static float drawdistance = 2500f;

		// Token: 0x040085DA RID: 34266
		private static global::EncryptedValue<float> _fov = 75f;

		// Token: 0x040085DB RID: 34267
		[ClientVar]
		public static bool hud = true;

		// Token: 0x040085DC RID: 34268
		[ClientVar(Saved = true)]
		public static bool chat = true;

		// Token: 0x040085DD RID: 34269
		[ClientVar(Saved = true)]
		public static bool branding = true;

		// Token: 0x040085DE RID: 34270
		[ClientVar(Saved = true)]
		public static int compass = 1;

		// Token: 0x040085DF RID: 34271
		[ClientVar(Saved = true)]
		public static bool dof = false;

		// Token: 0x040085E0 RID: 34272
		[ClientVar(Saved = true)]
		public static float dof_aper = 12f;

		// Token: 0x040085E1 RID: 34273
		[ClientVar(Saved = true)]
		public static float dof_blur = 1f;

		// Token: 0x040085E2 RID: 34274
		[ClientVar(Saved = true, Help = "0 = auto 1 = manual 2 = dynamic based on target")]
		public static int dof_mode = 0;

		// Token: 0x040085E3 RID: 34275
		[ClientVar(Saved = true, Help = "distance from camera to focus on")]
		public static float dof_focus_dist = 10f;

		// Token: 0x040085E4 RID: 34276
		[ClientVar(Saved = true)]
		public static float dof_focus_time = 0.2f;

		// Token: 0x040085E5 RID: 34277
		[ClientVar(Saved = true, ClientAdmin = true)]
		public static float dof_squeeze = 0f;

		// Token: 0x040085E6 RID: 34278
		[ClientVar(Saved = true, ClientAdmin = true)]
		public static float dof_barrel = 0f;

		// Token: 0x040085E7 RID: 34279
		[ClientVar(Saved = true, ClientAdmin = true)]
		public static bool dof_debug = false;

		// Token: 0x040085E8 RID: 34280
		[ClientVar(Saved = true, Help = "Goes from 0 - 3, higher = more dof samples but slower perf")]
		public static int dof_kernel_count = 0;

		// Token: 0x040085E9 RID: 34281
		public static global::BaseEntity dof_focus_target_entity = null;

		// Token: 0x040085EA RID: 34282
		[ClientVar(Saved = true, Help = "Whether to scale vm models with fov")]
		public static bool vm_fov_scale = true;

		// Token: 0x040085EB RID: 34283
		[ClientVar(Saved = true, Help = "FLips viewmodels horizontally (for left handed players)")]
		public static bool vm_horizontal_flip = false;

		// Token: 0x040085EC RID: 34284
		private static float _uiscale = 1f;

		// Token: 0x040085ED RID: 34285
		private static int _anisotropic = 1;

		// Token: 0x040085EE RID: 34286
		private static int _parallax = 0;
	}
}
