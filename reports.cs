using System;
using Facepunch;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017B8 RID: 6072
	[ConsoleSystem.Factory("reports")]
	public class reports : ConsoleSystem
	{
		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x06008CC6 RID: 36038 RVA: 0x0032403C File Offset: 0x0032223C
		// (set) Token: 0x06008CC7 RID: 36039 RVA: 0x00324044 File Offset: 0x00322244
		[ServerVar(Default = "600")]
		[ClientVar(Default = "600")]
		public static int ExceptionReportMaxLength
		{
			get
			{
				return ExceptionReporter.ReportMessageMaxLength;
			}
			set
			{
				ExceptionReporter.ReportMessageMaxLength = Mathf.Max(value, 250);
			}
		}
	}
}
