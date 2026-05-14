using System;

namespace ConVar
{
	// Token: 0x02001781 RID: 6017
	[ConsoleSystem.Factory("halloween")]
	public class Halloween : ConsoleSystem
	{
		// Token: 0x040085F3 RID: 34291
		[ServerVar]
		public static bool enabled = false;

		// Token: 0x040085F4 RID: 34292
		[ServerVar(Help = "Population active on the server, per square km")]
		public static float murdererpopulation = 0f;

		// Token: 0x040085F5 RID: 34293
		[ServerVar(Help = "Population active on the server, per square km")]
		public static float scarecrowpopulation = 0f;

		// Token: 0x040085F6 RID: 34294
		[ServerVar(Help = "Scarecrows can throw beancans (Default: true).")]
		public static bool scarecrows_throw_beancans = true;

		// Token: 0x040085F7 RID: 34295
		[ServerVar(Help = "The delay globally on a server between each time a scarecrow throws a beancan (Default: 8 seconds).")]
		public static float scarecrow_throw_beancan_global_delay = 8f;

		// Token: 0x040085F8 RID: 34296
		[ServerVar(Help = "Modified damage from beancan explosion vs players (Default: 0.1).")]
		public static float scarecrow_beancan_vs_player_dmg_modifier = 0.1f;

		// Token: 0x040085F9 RID: 34297
		[ServerVar(Help = "Modifier to how much damage scarecrows take to the body. (Default: 0.25)")]
		public static float scarecrow_body_dmg_modifier = 0.25f;

		// Token: 0x040085FA RID: 34298
		[ServerVar(Help = "Stopping distance for destinations set while chasing a target (Default: 0.5)")]
		public static float scarecrow_chase_stopping_distance = 0.5f;
	}
}
