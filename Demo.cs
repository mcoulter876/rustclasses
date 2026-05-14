using System;
using System.IO;
using Network;
using ProtoBuf;
using UnityEngine;

namespace ConVar
{
	// Token: 0x0200175F RID: 5983
	[ConsoleSystem.Factory("demo")]
	public class Demo : ConsoleSystem
	{
		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06008A7E RID: 35454 RVA: 0x0031906C File Offset: 0x0031726C
		// (set) Token: 0x06008A7F RID: 35455 RVA: 0x00319074 File Offset: 0x00317274
		[ServerVar(Name = "upload_demos", Saved = true)]
		public static bool UploadDemos
		{
			get
			{
				return DemoConVars.UploadDemos;
			}
			set
			{
				DemoConVars.UploadDemos = value;
			}
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06008A80 RID: 35456 RVA: 0x0031907C File Offset: 0x0031727C
		// (set) Token: 0x06008A81 RID: 35457 RVA: 0x00319084 File Offset: 0x00317284
		[ServerVar(Name = "upload_url", Saved = true)]
		public static string UploadUrl
		{
			get
			{
				return DemoConVars.UploadEndpoint;
			}
			set
			{
				DemoConVars.UploadEndpoint = value;
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06008A82 RID: 35458 RVA: 0x0031908C File Offset: 0x0031728C
		// (set) Token: 0x06008A83 RID: 35459 RVA: 0x00319094 File Offset: 0x00317294
		[ServerVar(Name = "full_server_demo", Saved = true)]
		public static bool ServerDemosEnabled
		{
			get
			{
				return DemoConVars.ServerDemosEnabled;
			}
			set
			{
				DemoConVars.EnableServerDemos(value);
			}
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06008A84 RID: 35460 RVA: 0x0031909C File Offset: 0x0031729C
		// (set) Token: 0x06008A85 RID: 35461 RVA: 0x003190A4 File Offset: 0x003172A4
		[ServerVar(Name = "server_flush_seconds", Saved = true)]
		public static int ServerDemoFlushInterval
		{
			get
			{
				return DemoConVars.ServerDemoFlushIntervalSeconds;
			}
			set
			{
				DemoConVars.ServerDemoFlushIntervalSeconds = Mathf.Clamp(value, 60, 1800);
			}
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06008A86 RID: 35462 RVA: 0x003190B8 File Offset: 0x003172B8
		// (set) Token: 0x06008A87 RID: 35463 RVA: 0x003190C0 File Offset: 0x003172C0
		[ServerVar(Name = "upload_bandwidth_limit_ratio")]
		public static float UploadBandwidthLimitRatio
		{
			get
			{
				return DemoConVars.BandwidthLimitRatio;
			}
			set
			{
				DemoConVars.BandwidthLimitRatio = value;
			}
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06008A88 RID: 35464 RVA: 0x003190C8 File Offset: 0x003172C8
		// (set) Token: 0x06008A89 RID: 35465 RVA: 0x003190D0 File Offset: 0x003172D0
		[ServerVar(Name = "server_demo_directory", Help = "Directory to save full server demos")]
		public static string ServerDemoDirectory
		{
			get
			{
				return DemoConVars.ServerDemoDirectory;
			}
			set
			{
				DemoConVars.ServerDemoDirectory = value;
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06008A8A RID: 35466 RVA: 0x003190D8 File Offset: 0x003172D8
		// (set) Token: 0x06008A8B RID: 35467 RVA: 0x003190E0 File Offset: 0x003172E0
		[ServerVar(Name = "delete_after_upload", Saved = true, Help = "Should the full server demos be deleted after they are uploaded")]
		public static bool DeleteDemoAfterUpload
		{
			get
			{
				return DemoConVars.DeleteDemoAfterUpload;
			}
			set
			{
				DemoConVars.DeleteDemoAfterUpload = value;
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06008A8C RID: 35468 RVA: 0x003190E8 File Offset: 0x003172E8
		// (set) Token: 0x06008A8D RID: 35469 RVA: 0x003190F0 File Offset: 0x003172F0
		[ServerVar(Name = "zip_demos", Saved = true, Help = "Should we be zipping the demos before we upload them")]
		public static bool ZipServerDemos
		{
			get
			{
				return DemoConVars.ZipServerDemos;
			}
			set
			{
				DemoConVars.ZipServerDemos = value;
			}
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06008A8E RID: 35470 RVA: 0x003190F8 File Offset: 0x003172F8
		// (set) Token: 0x06008A8F RID: 35471 RVA: 0x00319100 File Offset: 0x00317300
		[ServerVar(Name = "server_demo_disk_space_gb", Saved = true, Help = "How much disk space full server demos can take before we start to delete them")]
		public static int MaxDemoDiskSpaceGB
		{
			get
			{
				return DemoConVars.MaxDemoDiskSpaceGB;
			}
			set
			{
				DemoConVars.MaxDemoDiskSpaceGB = Mathf.Max(value, 0);
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06008A90 RID: 35472 RVA: 0x00319110 File Offset: 0x00317310
		// (set) Token: 0x06008A91 RID: 35473 RVA: 0x00319118 File Offset: 0x00317318
		[ServerVar(Name = "server_demo_cleanup_interval", Saved = true, Help = "How many minutes between cleaning up demos from the disk")]
		public static int DemoDiskCleanupIntervalMinutes
		{
			get
			{
				return DemoConVars.DiskCleanupIntervalMinutes;
			}
			set
			{
				DemoConVars.DiskCleanupIntervalMinutes = Mathf.Max(value, 1);
			}
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06008A92 RID: 35474 RVA: 0x00319128 File Offset: 0x00317328
		// (set) Token: 0x06008A93 RID: 35475 RVA: 0x00319130 File Offset: 0x00317330
		[ServerVar(Name = "max_upload_concurrency", Help = "Max parallel requests when uploading demos")]
		public static int DemoUploadConcurrency
		{
			get
			{
				return DemoConVars.MaxUploadConcurrency;
			}
			set
			{
				DemoConVars.MaxUploadConcurrency = Mathf.Max(value, 1);
			}
		}

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06008A94 RID: 35476 RVA: 0x00319140 File Offset: 0x00317340
		// (set) Token: 0x06008A95 RID: 35477 RVA: 0x00319148 File Offset: 0x00317348
		[ServerVar(Saved = true, Help = "Controls the behavior of recordlist, 0=whitelist, 1=blacklist")]
		public static int recordlistmode
		{
			get
			{
				return Demo._recordListModeValue;
			}
			set
			{
				Demo._recordListModeValue = Mathf.Clamp(value, 0, 1);
			}
		}

		// Token: 0x06008A96 RID: 35478 RVA: 0x00319158 File Offset: 0x00317358
		[ServerVar]
		public static string record(ConsoleSystem.Arg arg)
		{
			global::BasePlayer playerOrSleeper = arg.GetPlayerOrSleeper(0);
			if (!playerOrSleeper || playerOrSleeper.net == null || playerOrSleeper.net.connection == null)
			{
				return "Player not found";
			}
			if (playerOrSleeper.net.connection.IsRecording)
			{
				return "Player already recording a demo";
			}
			playerOrSleeper.StartDemoRecording();
			return null;
		}

		// Token: 0x06008A97 RID: 35479 RVA: 0x003191B0 File Offset: 0x003173B0
		[ServerVar]
		public static string stop(ConsoleSystem.Arg arg)
		{
			global::BasePlayer playerOrSleeper = arg.GetPlayerOrSleeper(0);
			if (!playerOrSleeper || playerOrSleeper.net == null || playerOrSleeper.net.connection == null)
			{
				return "Player not found";
			}
			if (!playerOrSleeper.net.connection.IsRecording)
			{
				return "Player not recording a demo";
			}
			playerOrSleeper.StopDemoRecording();
			return null;
		}

		// Token: 0x0400857F RID: 34175
		public static uint Version = 3U;

		// Token: 0x04008580 RID: 34176
		[ServerVar]
		public static float splitseconds = 3600f;

		// Token: 0x04008581 RID: 34177
		[ServerVar]
		public static float splitmegabytes = 200f;

		// Token: 0x04008582 RID: 34178
		[ServerVar(Saved = true)]
		public static string recordlist = "";

		// Token: 0x04008583 RID: 34179
		private static int _recordListModeValue = 0;

		// Token: 0x02001760 RID: 5984
		public class Header : DemoHeader, IDemoHeader
		{
			// Token: 0x17000C94 RID: 3220
			// (get) Token: 0x06008A9A RID: 35482 RVA: 0x0031923C File Offset: 0x0031743C
			// (set) Token: 0x06008A9B RID: 35483 RVA: 0x00319244 File Offset: 0x00317444
			long IDemoHeader.Length
			{
				get
				{
					return this.length;
				}
				set
				{
					this.length = value;
				}
			}

			// Token: 0x06008A9C RID: 35484 RVA: 0x00319250 File Offset: 0x00317450
			public void Write(BinaryWriter writer)
			{
				byte[] array = this.ToProtoBytes();
				writer.Write("RUST DEMO FORMAT");
				writer.Write(array.Length);
				writer.Write(array);
				writer.Write('\0');
			}
		}
	}
}
