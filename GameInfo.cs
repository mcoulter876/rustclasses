using System;
using ConVar;
using UnityEngine;

namespace Rust
{
	// Token: 0x020017E2 RID: 6114
	internal static class GameInfo
	{
		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06008E5A RID: 36442 RVA: 0x00329DE8 File Offset: 0x00327FE8
		internal static bool IsOfficialServer
		{
			get
			{
				return Application.isEditor || ConVar.Server.official;
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06008E5B RID: 36443 RVA: 0x00329DF8 File Offset: 0x00327FF8
		internal static bool HasAchievements
		{
			get
			{
				return GameInfo.IsOfficialServer;
			}
		}
	}
}
