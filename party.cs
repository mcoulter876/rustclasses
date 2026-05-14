using System;

namespace ConVar
{
	// Token: 0x020017A0 RID: 6048
	public static class party
	{
		// Token: 0x0400864A RID: 34378
		[ServerVar]
		public static int maxpartyspawnattempts = 50;

		// Token: 0x0400864B RID: 34379
		[ServerVar]
		public static int maxpartyspawndistance = 100;

		// Token: 0x0400864C RID: 34380
		[ServerVar]
		public static bool nearbypartyspawns = true;
	}
}
