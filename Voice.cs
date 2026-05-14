using System;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017CF RID: 6095
	[ConsoleSystem.Factory("voice")]
	public class Voice : ConsoleSystem
	{
		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06008D9A RID: 36250 RVA: 0x00327E2C File Offset: 0x0032602C
		// (set) Token: 0x06008D9B RID: 36251 RVA: 0x00327E34 File Offset: 0x00326034
		[ReplicatedVar]
		public static float voiceRangeBoostAmount
		{
			get
			{
				return Voice._voiceRangeBoostAmount;
			}
			set
			{
				Voice._voiceRangeBoostAmount = Mathf.Clamp(value, 0f, 200f);
			}
		}

		// Token: 0x06008D9C RID: 36252 RVA: 0x00327E4C File Offset: 0x0032604C
		[ServerVar(Help = "Enabled/disables voice range boost for a player eg. ToggleVoiceRangeBoost sam 1")]
		public static void ToggleVoiceRangeBoost(ConsoleSystem.Arg arg)
		{
			global::BasePlayer player = arg.GetPlayer(0);
			if (player == null)
			{
				arg.ReplyWith("Invalid player: " + arg.GetString(0, ""));
				return;
			}
			bool @bool = arg.GetBool(1, false);
			player.SetPlayerFlag(global::BasePlayer.PlayerFlags.VoiceRangeBoost, @bool);
			arg.ReplyWith(string.Format("Set {0} volume boost to {1}", player.displayName, @bool));
		}

		// Token: 0x040087E1 RID: 34785
		[ClientVar(Saved = true)]
		public static bool loopback = false;

		// Token: 0x040087E2 RID: 34786
		private static float _voiceRangeBoostAmount = 50f;
	}
}
