using System;
using System.Runtime.InteropServices;

// Token: 0x020006B2 RID: 1714
public static class WindowsAffinityShim
{
	// Token: 0x06004202 RID: 16898
	[DllImport("kernel32.dll")]
	public static extern bool SetProcessAffinityMask(IntPtr process, IntPtr mask);

	// Token: 0x06004203 RID: 16899
	[DllImport("kernel32.dll")]
	public static extern bool SetPriorityClass(IntPtr process, uint mask);
}
