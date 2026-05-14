using System;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001770 RID: 6000
	[ConsoleSystem.Factory("env")]
	public class Env : ConsoleSystem
	{
		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06008AD1 RID: 35537 RVA: 0x0031A430 File Offset: 0x00318630
		// (set) Token: 0x06008AD0 RID: 35536 RVA: 0x0031A408 File Offset: 0x00318608
		[ServerVar]
		public static bool progresstime
		{
			get
			{
				return !(TOD_Sky.Instance == null) && TOD_Sky.Instance.Components.Time.ProgressTime;
			}
			set
			{
				if (TOD_Sky.Instance == null)
				{
					return;
				}
				TOD_Sky.Instance.Components.Time.ProgressTime = value;
			}
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06008AD3 RID: 35539 RVA: 0x0031A478 File Offset: 0x00318678
		// (set) Token: 0x06008AD2 RID: 35538 RVA: 0x0031A458 File Offset: 0x00318658
		[ServerVar(ShowInAdminUI = true)]
		public static float time
		{
			get
			{
				if (TOD_Sky.Instance == null)
				{
					return 0f;
				}
				return TOD_Sky.Instance.Cycle.Hour;
			}
			set
			{
				if (TOD_Sky.Instance == null)
				{
					return;
				}
				TOD_Sky.Instance.Cycle.Hour = value;
			}
		}

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06008AD5 RID: 35541 RVA: 0x0031A4BC File Offset: 0x003186BC
		// (set) Token: 0x06008AD4 RID: 35540 RVA: 0x0031A49C File Offset: 0x0031869C
		[ServerVar]
		public static int day
		{
			get
			{
				if (TOD_Sky.Instance == null)
				{
					return 0;
				}
				return TOD_Sky.Instance.Cycle.Day;
			}
			set
			{
				if (TOD_Sky.Instance == null)
				{
					return;
				}
				TOD_Sky.Instance.Cycle.Day = value;
			}
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06008AD7 RID: 35543 RVA: 0x0031A4FC File Offset: 0x003186FC
		// (set) Token: 0x06008AD6 RID: 35542 RVA: 0x0031A4DC File Offset: 0x003186DC
		[ServerVar]
		public static int month
		{
			get
			{
				if (TOD_Sky.Instance == null)
				{
					return 0;
				}
				return TOD_Sky.Instance.Cycle.Month;
			}
			set
			{
				if (TOD_Sky.Instance == null)
				{
					return;
				}
				TOD_Sky.Instance.Cycle.Month = value;
			}
		}

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06008AD9 RID: 35545 RVA: 0x0031A53C File Offset: 0x0031873C
		// (set) Token: 0x06008AD8 RID: 35544 RVA: 0x0031A51C File Offset: 0x0031871C
		[ServerVar]
		public static int year
		{
			get
			{
				if (TOD_Sky.Instance == null)
				{
					return 0;
				}
				return TOD_Sky.Instance.Cycle.Year;
			}
			set
			{
				if (TOD_Sky.Instance == null)
				{
					return;
				}
				TOD_Sky.Instance.Cycle.Year = value;
			}
		}

		// Token: 0x06008ADA RID: 35546 RVA: 0x0031A55C File Offset: 0x0031875C
		[ServerVar]
		public static void addtime(ConsoleSystem.Arg arg)
		{
			if (TOD_Sky.Instance == null)
			{
				return;
			}
			DateTime dateTime = TOD_Sky.Instance.Cycle.DateTime.AddTicks(arg.GetTicks(0, 0L));
			TOD_Sky.Instance.Cycle.DateTime = dateTime;
		}

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06008ADB RID: 35547 RVA: 0x0031A5A8 File Offset: 0x003187A8
		// (set) Token: 0x06008ADC RID: 35548 RVA: 0x0031A5B0 File Offset: 0x003187B0
		[ReplicatedVar(Default = "0")]
		public static float oceanlevel
		{
			get
			{
				return global::WaterSystem.OceanLevel;
			}
			set
			{
				global::WaterSystem.OceanLevel = value;
			}
		}

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06008ADD RID: 35549 RVA: 0x0031A5B8 File Offset: 0x003187B8
		// (set) Token: 0x06008ADE RID: 35550 RVA: 0x0031A5C0 File Offset: 0x003187C0
		[ReplicatedVar(Default = "7")]
		public static float nightlight_distance
		{
			get
			{
				return Env.nightlight_distance_internal;
			}
			set
			{
				value = Mathf.Clamp(value, 0f, 25f);
				Env.nightlight_distance_internal = value;
			}
		}

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06008ADF RID: 35551 RVA: 0x0031A5DC File Offset: 0x003187DC
		// (set) Token: 0x06008AE0 RID: 35552 RVA: 0x0031A5E4 File Offset: 0x003187E4
		[ReplicatedVar(Default = "0.65")]
		public static float nightlight_fadefraction
		{
			get
			{
				return Env.nightlight_fadefraction_internal;
			}
			set
			{
				Env.nightlight_fadefraction_internal = value;
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06008AE1 RID: 35553 RVA: 0x0031A5EC File Offset: 0x003187EC
		// (set) Token: 0x06008AE2 RID: 35554 RVA: 0x0031A5F4 File Offset: 0x003187F4
		[ReplicatedVar(Default = "0.022")]
		public static float nightlight_brightness
		{
			get
			{
				return Env.nightlight_brightness_internal;
			}
			set
			{
				value = Mathf.Clamp(value, 0f, 0.2f);
				Env.nightlight_brightness_internal = value;
			}
		}

		// Token: 0x04008598 RID: 34200
		[ClientVar(Default = "1")]
		public static bool nightlight_enabled = true;

		// Token: 0x04008599 RID: 34201
		[ReplicatedVar(Default = "0")]
		public static bool redMoon = false;

		// Token: 0x0400859A RID: 34202
		[ClientVar(Default = "0", Help = "Toggles nightlight screen effect when using debug camera")]
		public static bool nightlight_debugcamera_enabled = true;

		// Token: 0x0400859B RID: 34203
		private static float nightlight_distance_internal = 7f;

		// Token: 0x0400859C RID: 34204
		private static float nightlight_fadefraction_internal = 0.65f;

		// Token: 0x0400859D RID: 34205
		private static float nightlight_brightness_internal = 0.022f;
	}
}
