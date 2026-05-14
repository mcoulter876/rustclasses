using System;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001732 RID: 5938
	[ConsoleSystem.Factory("audio")]
	public class Audio : ConsoleSystem
	{
		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06008967 RID: 35175 RVA: 0x00311200 File Offset: 0x0030F400
		// (set) Token: 0x06008968 RID: 35176 RVA: 0x00311208 File Offset: 0x0030F408
		[ClientVar(Help = "Volume", Saved = true)]
		public static int speakers
		{
			get
			{
				return (int)UnityEngine.AudioSettings.speakerMode;
			}
			set
			{
				value = Mathf.Clamp(value, 2, 7);
			}
		}

		// Token: 0x06008969 RID: 35177 RVA: 0x00311214 File Offset: 0x0030F414
		[ClientVar]
		public static void printSounds(ConsoleSystem.Arg arg)
		{
		}

		// Token: 0x0600896A RID: 35178 RVA: 0x00311218 File Offset: 0x0030F418
		[ClientVar(ClientAdmin = true, Help = "print active engine sound info")]
		public static void printEngineSounds(ConsoleSystem.Arg arg)
		{
		}

		// Token: 0x04008472 RID: 33906
		[ClientVar(Help = "Volume", Saved = true)]
		public static float master = 1f;

		// Token: 0x04008473 RID: 33907
		[ClientVar(Help = "Volume", Saved = true)]
		public static float musicvolume = 1f;

		// Token: 0x04008474 RID: 33908
		[ClientVar(Help = "Volume", Saved = true)]
		public static float musicvolumemenu = 1f;

		// Token: 0x04008475 RID: 33909
		[ClientVar(Help = "Volume", Saved = true)]
		public static float game = 1f;

		// Token: 0x04008476 RID: 33910
		[ClientVar(Help = "Volume", Saved = true)]
		public static float ui = 1f;

		// Token: 0x04008477 RID: 33911
		[ClientVar(Help = "Volume", Saved = true)]
		public static float voices = 1f;

		// Token: 0x04008478 RID: 33912
		[ClientVar(Help = "Volume", Saved = true)]
		public static float instruments = 1f;

		// Token: 0x04008479 RID: 33913
		[ClientVar(Help = "Volume", Saved = true)]
		public static float voiceProps = 1f;

		// Token: 0x0400847A RID: 33914
		[ClientVar(Help = "Volume", Saved = true)]
		public static float eventAudio = 1f;

		// Token: 0x0400847B RID: 33915
		[ClientVar(Help = "Ambience System")]
		public static bool ambience = true;

		// Token: 0x0400847C RID: 33916
		[ClientVar(Help = "Max ms per frame to spend updating sounds")]
		public static float framebudget = 0.3f;

		// Token: 0x0400847D RID: 33917
		[ClientVar]
		public static float minupdatefraction = 0.1f;

		// Token: 0x0400847E RID: 33918
		[ClientVar(Help = "Use more advanced sound occlusion", Saved = true)]
		public static bool advancedocclusion = false;

		// Token: 0x0400847F RID: 33919
		[ClientVar(Help = "Use higher quality sound fades on some sounds")]
		public static bool hqsoundfade = false;

		// Token: 0x04008480 RID: 33920
		[ClientVar(Saved = false)]
		public static bool debugVoiceLimiting = false;

		// Token: 0x04008481 RID: 33921
		[ClientVar]
		public static bool enableSoundPooling = false;
	}
}
