using System;

namespace ConVar
{
	// Token: 0x020017D0 RID: 6096
	[ConsoleSystem.Factory("water")]
	public class Water : ConsoleSystem
	{
		// Token: 0x040087E3 RID: 34787
		[ClientVar(Saved = true)]
		public static int quality = 1;

		// Token: 0x040087E4 RID: 34788
		public static int MaxQuality = 2;

		// Token: 0x040087E5 RID: 34789
		public static int MinQuality = 0;

		// Token: 0x040087E6 RID: 34790
		[ClientVar(Saved = true)]
		public static int reflections = 1;

		// Token: 0x040087E7 RID: 34791
		public static int MaxReflections = 2;

		// Token: 0x040087E8 RID: 34792
		public static int MinReflections = 0;

		// Token: 0x040087E9 RID: 34793
		[ClientVar(ClientAdmin = true, Default = "0")]
		public static bool scaled_time = false;
	}
}
