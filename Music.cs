using System;
using System.Text;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001797 RID: 6039
	[ConsoleSystem.Factory("music")]
	public class Music : ConsoleSystem
	{
		// Token: 0x06008BF8 RID: 35832 RVA: 0x003201E8 File Offset: 0x0031E3E8
		[ClientVar]
		public static void info(ConsoleSystem.Arg arg)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (SingletonComponent<global::MusicManager>.Instance == null)
			{
				stringBuilder.Append("No music manager was found");
			}
			else
			{
				stringBuilder.Append("Current music info: ");
				stringBuilder.AppendLine();
				StringBuilder stringBuilder2 = stringBuilder;
				string str = "  theme: ";
				global::MusicTheme currentTheme = SingletonComponent<global::MusicManager>.Instance.currentTheme;
				stringBuilder2.Append(str + ((currentTheme != null) ? currentTheme.ToString() : null));
				stringBuilder.AppendLine();
				stringBuilder.Append("  intensity: " + SingletonComponent<global::MusicManager>.Instance.intensity.ToString());
				stringBuilder.AppendLine();
				stringBuilder.Append("  next music: " + SingletonComponent<global::MusicManager>.Instance.nextMusic.ToString());
				stringBuilder.AppendLine();
				stringBuilder.Append("  current time: " + Time.time.ToString());
				stringBuilder.AppendLine();
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x0400861A RID: 34330
		[ClientVar]
		public static bool enabled = true;

		// Token: 0x0400861B RID: 34331
		[ClientVar]
		public static int songGapMin = 240;

		// Token: 0x0400861C RID: 34332
		[ClientVar]
		public static int songGapMax = 480;
	}
}
