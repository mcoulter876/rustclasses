using System;

namespace ConVar
{
	// Token: 0x020017CC RID: 6092
	[ConsoleSystem.Factory("tree")]
	public class Tree : ConsoleSystem
	{
		// Token: 0x040087CD RID: 34765
		[ServerVar]
		public static bool global_broadcast;

		// Token: 0x040087CE RID: 34766
		[ServerVar]
		public static bool simplified_collider;
	}
}
