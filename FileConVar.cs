using System;

namespace ConVar
{
	// Token: 0x02001776 RID: 6006
	[ConsoleSystem.Factory("file")]
	public class FileConVar : ConsoleSystem
	{
		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06008AF9 RID: 35577 RVA: 0x0031AB78 File Offset: 0x00318D78
		// (set) Token: 0x06008AFA RID: 35578 RVA: 0x0031AB80 File Offset: 0x00318D80
		[ClientVar]
		public static bool debug
		{
			get
			{
				return FileSystem.LogDebug;
			}
			set
			{
				FileSystem.LogDebug = value;
			}
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06008AFB RID: 35579 RVA: 0x0031AB88 File Offset: 0x00318D88
		// (set) Token: 0x06008AFC RID: 35580 RVA: 0x0031AB90 File Offset: 0x00318D90
		[ClientVar]
		public static bool time
		{
			get
			{
				return FileSystem.LogTime;
			}
			set
			{
				FileSystem.LogTime = value;
			}
		}
	}
}
