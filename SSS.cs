using System;

namespace ConVar
{
	// Token: 0x020017C2 RID: 6082
	[ConsoleSystem.Factory("SSS")]
	public class SSS : ConsoleSystem
	{
		// Token: 0x040087B2 RID: 34738
		[ClientVar(Saved = true)]
		public static bool enabled = true;

		// Token: 0x040087B3 RID: 34739
		[ClientVar(Saved = true)]
		public static int quality = 0;

		// Token: 0x040087B4 RID: 34740
		[ClientVar(Saved = true)]
		public static bool halfres = true;

		// Token: 0x040087B5 RID: 34741
		[ClientVar(Saved = true)]
		public static float scale = 1f;
	}
}
