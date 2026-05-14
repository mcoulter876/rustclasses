using System;

namespace ConVar
{
	// Token: 0x02001798 RID: 6040
	[ConsoleSystem.Factory("net")]
	public class Net : ConsoleSystem
	{
		// Token: 0x0400861D RID: 34333
		[ServerVar]
		public static bool visdebug = false;

		// Token: 0x0400861E RID: 34334
		[ClientVar]
		public static bool debug = false;

		// Token: 0x0400861F RID: 34335
		[ServerVar]
		public static int visibilityRadiusFarOverride = -1;

		// Token: 0x04008620 RID: 34336
		[ServerVar]
		public static int visibilityRadiusNearOverride = -1;

		// Token: 0x04008621 RID: 34337
		[ServerVar(Name = "global_networked_bases")]
		public static bool globalNetworkedBases = true;

		// Token: 0x04008622 RID: 34338
		[ServerVar(Help = "Toggle printing time taken to send all global entities to client when they connect")]
		public static bool global_network_debug = false;

		// Token: 0x04008623 RID: 34339
		[ServerVar(Help = "Toggle checking network group bounds whenever an entity changes its network group")]
		public static bool network_group_debug = false;

		// Token: 0x04008624 RID: 34340
		[ServerVar(Help = "(default) true = only broadcast to clients with global networking enabled, false = broadcast to every client regardless")]
		public static bool limit_global_update_broadcast = true;
	}
}
