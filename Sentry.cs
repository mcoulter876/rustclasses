using System;

namespace ConVar
{
	// Token: 0x020017B9 RID: 6073
	[ConsoleSystem.Factory("sentry")]
	public class Sentry : ConsoleSystem
	{
		// Token: 0x040086B7 RID: 34487
		[ServerVar(Help = "target everyone regardless of authorization")]
		public static bool targetall = false;

		// Token: 0x040086B8 RID: 34488
		[ServerVar(Help = "how long until something is considered hostile after it attacked")]
		public static float hostileduration = 120f;

		// Token: 0x040086B9 RID: 34489
		[ReplicatedVar(Help = "radius to check for other turrets")]
		public static float interferenceradius = 40f;

		// Token: 0x040086BA RID: 34490
		[ReplicatedVar(Help = "max interference from other turrets")]
		public static int maxinterference = 12;

		// Token: 0x040086BB RID: 34491
		[ServerVar(Help = "Prevents auto turrets getting added more than once to the IO queue")]
		public static bool debugPreventDuplicates = true;

		// Token: 0x040086BC RID: 34492
		[ServerVar(Help = "How quickly can a turret acquire a potential target. Less is faster, but perf taxing")]
		public static float scantimer = 1f;
	}
}
