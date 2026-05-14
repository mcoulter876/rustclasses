using System;
using UnityEngine;

namespace Facepunch.Rust
{
	// Token: 0x02001649 RID: 5705
	public class TickLogging
	{
		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06007FC3 RID: 32707 RVA: 0x002D0FD4 File Offset: 0x002CF1D4
		// (set) Token: 0x06007FC4 RID: 32708 RVA: 0x002D0FDC File Offset: 0x002CF1DC
		[Help("time (in seconds) before the tick uploader is disposed and recreated")]
		[ServerVar]
		public static int tick_uploader_lifetime
		{
			get
			{
				return TickLogging.tickUploaderInterval;
			}
			set
			{
				TickLogging.tickUploaderInterval = value;
				TimeSpan uploadInterval = TimeSpan.FromSeconds((double)TickLogging.tickUploaderInterval);
				TickLogging.TickTable.UploadInterval = uploadInterval;
			}
		}

		// Token: 0x06007FC5 RID: 32709 RVA: 0x002D1008 File Offset: 0x002CF208
		private static string GetTickTableName()
		{
			BuildInfo buildInfo = BuildInfo.Current;
			bool flag = (buildInfo.Scm.Branch != null && buildInfo.Scm.Branch == "experimental/release") || buildInfo.Scm.Branch == "release";
			bool isEditor = Application.isEditor;
			string str = (flag && !isEditor) ? "release" : (isEditor ? "editor" : "staging");
			return "player_ticks_" + str;
		}

		// Token: 0x06007FC6 RID: 32710 RVA: 0x002D1084 File Offset: 0x002CF284
		public static void RegisterForAnalytics(AnalyticsManager manager)
		{
			manager.AddTable(TickLogging.TickTable, manager.AzureBulkUploader);
		}

		// Token: 0x04007A03 RID: 31235
		private static int tickUploaderInterval = 60;

		// Token: 0x04007A04 RID: 31236
		public static AzureAnalyticsUploader tickUploader;

		// Token: 0x04007A05 RID: 31237
		public static AnalyticsTable TickTable = new AnalyticsTable(TickLogging.GetTickTableName(), TimeSpan.FromSeconds((double)TickLogging.tick_uploader_lifetime), AnalyticsDocumentMode.CSV, false);
	}
}
