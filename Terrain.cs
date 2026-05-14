using System;

namespace ConVar
{
	// Token: 0x020017C9 RID: 6089
	[ConsoleSystem.Factory("terrain")]
	public class Terrain : ConsoleSystem
	{
		// Token: 0x040087C5 RID: 34757
		[ClientVar(Saved = true)]
		public static float quality = 100f;
	}
}
