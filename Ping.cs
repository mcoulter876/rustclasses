using System;
using Facepunch.Ping;

namespace ConVar
{
	// Token: 0x020017A6 RID: 6054
	[ConsoleSystem.Factory("ping")]
	public class Ping : ConsoleSystem
	{
		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x06008C36 RID: 35894 RVA: 0x00321320 File Offset: 0x0031F520
		// (set) Token: 0x06008C37 RID: 35895 RVA: 0x00321328 File Offset: 0x0031F528
		[ServerVar]
		[ClientVar]
		public static int ping_samples
		{
			get
			{
				return PingEstimater.numSamples;
			}
			set
			{
				PingEstimater.numSamples = value;
			}
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x06008C38 RID: 35896 RVA: 0x00321330 File Offset: 0x0031F530
		// (set) Token: 0x06008C39 RID: 35897 RVA: 0x00321338 File Offset: 0x0031F538
		[ClientVar]
		[ServerVar]
		public static bool ping_parallel
		{
			get
			{
				return PingEstimater.parallel;
			}
			set
			{
				PingEstimater.parallel = value;
			}
		}

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x06008C3A RID: 35898 RVA: 0x00321340 File Offset: 0x0031F540
		// (set) Token: 0x06008C3B RID: 35899 RVA: 0x00321348 File Offset: 0x0031F548
		[ServerVar]
		[ClientVar]
		public static int ping_refresh_interval
		{
			get
			{
				return PingEstimater.refreshIntervalMinutes;
			}
			set
			{
				PingEstimater.refreshIntervalMinutes = value;
			}
		}

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06008C3C RID: 35900 RVA: 0x00321350 File Offset: 0x0031F550
		// (set) Token: 0x06008C3D RID: 35901 RVA: 0x00321358 File Offset: 0x0031F558
		[ClientVar]
		[ServerVar]
		public static bool auto_refresh_region
		{
			get
			{
				return PingEstimater.AutoRefresh;
			}
			set
			{
				PingEstimater.AutoRefresh = value;
			}
		}

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06008C3E RID: 35902 RVA: 0x00321360 File Offset: 0x0031F560
		// (set) Token: 0x06008C3F RID: 35903 RVA: 0x00321368 File Offset: 0x0031F568
		[ClientVar]
		[ServerVar]
		public static bool ping_estimate_logging
		{
			get
			{
				return PingEstimater.logging;
			}
			set
			{
				PingEstimater.logging = value;
			}
		}

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06008C40 RID: 35904 RVA: 0x00321370 File Offset: 0x0031F570
		// (set) Token: 0x06008C41 RID: 35905 RVA: 0x00321378 File Offset: 0x0031F578
		[ServerVar]
		[ClientVar]
		public static bool ping_estimation
		{
			get
			{
				return PingEstimater.enabled;
			}
			set
			{
				PingEstimater.enabled = value;
			}
		}
	}
}
