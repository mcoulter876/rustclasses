using System;
using System.Linq;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017C3 RID: 6083
	[ConsoleSystem.Factory("stability")]
	public class Stability : ConsoleSystem
	{
		// Token: 0x06008D65 RID: 36197 RVA: 0x00327168 File Offset: 0x00325368
		[ServerVar]
		public static void refresh_stability(ConsoleSystem.Arg args)
		{
			global::StabilityEntity[] array = global::BaseNetworkable.serverEntities.OfType<global::StabilityEntity>().ToArray<global::StabilityEntity>();
			Debug.Log("Refreshing stability on " + array.Length.ToString() + " entities...");
			for (int i = 0; i < array.Length; i++)
			{
				array[i].UpdateStability(0);
			}
		}

		// Token: 0x040087B6 RID: 34742
		[ServerVar]
		public static int verbose = 0;

		// Token: 0x040087B7 RID: 34743
		[ServerVar]
		public static int strikes = 10;

		// Token: 0x040087B8 RID: 34744
		[ServerVar]
		public static float collapse = 0.05f;

		// Token: 0x040087B9 RID: 34745
		[ServerVar]
		public static float accuracy = 0.001f;

		// Token: 0x040087BA RID: 34746
		[ServerVar]
		public static float stabilityqueue = 9f;

		// Token: 0x040087BB RID: 34747
		[ServerVar]
		public static float surroundingsqueue = 3f;

		// Token: 0x040087BC RID: 34748
		public static bool support_highest_stability = false;

		// Token: 0x040087BD RID: 34749
		[ServerVar]
		public static bool log_stability_death = false;

		// Token: 0x040087BE RID: 34750
		[ServerVar]
		public static bool log_ground_missing_death = false;

		// Token: 0x040087BF RID: 34751
		[ServerVar]
		public static bool log_stability_updates = false;
	}
}
