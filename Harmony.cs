using System;

namespace ConVar
{
	// Token: 0x02001782 RID: 6018
	[ConsoleSystem.Factory("harmony")]
	public class Harmony : ConsoleSystem
	{
		// Token: 0x06008B9E RID: 35742 RVA: 0x0031D518 File Offset: 0x0031B718
		[ServerVar(Name = "load")]
		public static void Load(ConsoleSystem.Arg args)
		{
			HarmonyLoader.TryLoadMod(args.GetString(0, ""));
		}

		// Token: 0x06008B9F RID: 35743 RVA: 0x0031D52C File Offset: 0x0031B72C
		[ServerVar(Name = "unload")]
		public static void Unload(ConsoleSystem.Arg args)
		{
			HarmonyLoader.TryUnloadMod(args.GetString(0, ""));
		}
	}
}
