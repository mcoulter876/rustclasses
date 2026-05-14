using System;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017CB RID: 6091
	[ConsoleSystem.Factory("time")]
	public class Time : ConsoleSystem
	{
		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06008D79 RID: 36217 RVA: 0x0032768C File Offset: 0x0032588C
		// (set) Token: 0x06008D7A RID: 36218 RVA: 0x003276A0 File Offset: 0x003258A0
		[ServerVar(Help = "Desired physics ticks per second on the server")]
		public static int sv_steps
		{
			get
			{
				return Mathf.RoundToInt(1f / Time.fixedDeltaTime);
			}
			set
			{
				value = Mathf.Clamp(value, 16, 64);
				int sv_maxstepsperframe = Time.sv_maxstepsperframe;
				Time.fixedDeltaTime = 1f / (float)value;
				Time.sv_maxstepsperframe = sv_maxstepsperframe;
			}
		}

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06008D7B RID: 36219 RVA: 0x003276C8 File Offset: 0x003258C8
		// (set) Token: 0x06008D7C RID: 36220 RVA: 0x003276DC File Offset: 0x003258DC
		[ServerVar(Help = "The maximum amount physics ticks per frame on the server. If things are taking too long, time slows down")]
		public static int sv_maxstepsperframe
		{
			get
			{
				return Mathf.RoundToInt(Time.maximumDeltaTime / Time.fixedDeltaTime);
			}
			set
			{
				value = Mathf.Clamp(value, 2, 10);
				Time.maximumDeltaTime = (float)value * Time.fixedDeltaTime;
			}
		}

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x06008D7D RID: 36221 RVA: 0x003276F8 File Offset: 0x003258F8
		// (set) Token: 0x06008D7E RID: 36222 RVA: 0x00327700 File Offset: 0x00325900
		[Help("The time scale")]
		[ServerVar]
		public static float timescale
		{
			get
			{
				return Time.timeScale;
			}
			set
			{
				Time.timeScale = value;
			}
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06008D7F RID: 36223 RVA: 0x00327708 File Offset: 0x00325908
		// (set) Token: 0x06008D80 RID: 36224 RVA: 0x00327710 File Offset: 0x00325910
		[Help("Time scale which only affects mission timers")]
		[ReplicatedVar]
		public static float missiontimerscale
		{
			get
			{
				return Time._missiontimerscale;
			}
			set
			{
				Time._missiontimerscale = ((value < 0f) ? 0f : value);
			}
		}

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06008D81 RID: 36225 RVA: 0x00327728 File Offset: 0x00325928
		// (set) Token: 0x06008D82 RID: 36226 RVA: 0x00327730 File Offset: 0x00325930
		[ReplicatedVar(Help = "Desired physics ticks per second on clients", Default = "32")]
		public static int cl_steps
		{
			get
			{
				return Time._cl_steps;
			}
			set
			{
				value = Mathf.Clamp(value, 32, 64);
				Time._cl_steps = value;
				Time.cl_maxstepsperframe = Time._cl_maxstepsperframe;
			}
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06008D83 RID: 36227 RVA: 0x00327750 File Offset: 0x00325950
		// (set) Token: 0x06008D84 RID: 36228 RVA: 0x00327758 File Offset: 0x00325958
		[ReplicatedVar(Help = "The maximum amount physics ticks per frame on clients. If things are taking too long, time slows down", Default = "2")]
		public static int cl_maxstepsperframe
		{
			get
			{
				return Time._cl_maxstepsperframe;
			}
			set
			{
				value = Mathf.Clamp(value, 2, 10);
				Time._cl_maxstepsperframe = value;
			}
		}

		// Token: 0x040087C6 RID: 34758
		public const int SERVER_DEFAULT_TICKS = 16;

		// Token: 0x040087C7 RID: 34759
		public const int CLIENT_DEFAULT_TICKS = 32;

		// Token: 0x040087C8 RID: 34760
		public const string CLIENT_DEFAULT_TICKS_STR = "32";

		// Token: 0x040087C9 RID: 34761
		[ServerVar]
		[Help("Pause time while loading")]
		public static bool pausewhileloading = true;

		// Token: 0x040087CA RID: 34762
		private static float _missiontimerscale = 1f;

		// Token: 0x040087CB RID: 34763
		private static int _cl_steps = 32;

		// Token: 0x040087CC RID: 34764
		private static int _cl_maxstepsperframe = 2;
	}
}
