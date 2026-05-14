using System;
using System.Runtime.InteropServices;

namespace Rust
{
	// Token: 0x020017DC RID: 6108
	public static class Numlock
	{
		// Token: 0x06008E3A RID: 36410
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern short GetKeyState(int keyCode);

		// Token: 0x06008E3B RID: 36411
		[DllImport("user32.dll")]
		private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06008E3C RID: 36412 RVA: 0x00329A6C File Offset: 0x00327C6C
		public static bool IsOn
		{
			get
			{
				return ((ushort)Numlock.GetKeyState(144) & ushort.MaxValue) > 0;
			}
		}

		// Token: 0x06008E3D RID: 36413 RVA: 0x00329A84 File Offset: 0x00327C84
		public static void TurnOn()
		{
			if (!Numlock.IsOn)
			{
				Numlock.keybd_event(144, 69, 1U, 0);
				Numlock.keybd_event(144, 69, 3U, 0);
			}
		}

		// Token: 0x040087FF RID: 34815
		private const byte VK_NUMLOCK = 144;

		// Token: 0x04008800 RID: 34816
		private const uint KEYEVENTF_EXTENDEDKEY = 1U;

		// Token: 0x04008801 RID: 34817
		private const int KEYEVENTF_KEYUP = 2;

		// Token: 0x04008802 RID: 34818
		private const int KEYEVENTF_KEYDOWN = 0;
	}
}
