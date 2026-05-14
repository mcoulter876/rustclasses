using System;

namespace ConVar
{
	// Token: 0x0200179E RID: 6046
	[ConsoleSystem.Factory("npc")]
	public class NPC_ConVars : ConsoleSystem
	{
		// Token: 0x04008642 RID: 34370
		[ReplicatedVar]
		public static bool vendor_minicopter_enabled = true;

		// Token: 0x04008643 RID: 34371
		[ReplicatedVar]
		public static bool vendor_attack_heli_enabled = true;

		// Token: 0x04008644 RID: 34372
		[ReplicatedVar]
		public static bool vendor_scrap_heli_enabled = true;

		// Token: 0x04008645 RID: 34373
		[ReplicatedVar]
		public static bool vendor_hab_enabled = true;

		// Token: 0x04008646 RID: 34374
		[ReplicatedVar]
		public static bool vendor_rowboat_enabled = true;

		// Token: 0x04008647 RID: 34375
		[ReplicatedVar]
		public static bool vendor_rhib_enabled = true;

		// Token: 0x04008648 RID: 34376
		[ReplicatedVar]
		public static bool vendor_sub_solo_enabled = true;

		// Token: 0x04008649 RID: 34377
		[ReplicatedVar]
		public static bool vendor_sub_duo_enabled = true;
	}
}
