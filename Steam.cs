using System;

namespace ConVar
{
	// Token: 0x020017C4 RID: 6084
	public class Steam
	{
		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x06008D68 RID: 36200 RVA: 0x00327220 File Offset: 0x00325420
		// (set) Token: 0x06008D69 RID: 36201 RVA: 0x00327228 File Offset: 0x00325428
		[ReplicatedVar(Saved = true, ShowInAdminUI = true)]
		public static bool server_allow_steam_nicknames { get; set; } = true;
	}
}
