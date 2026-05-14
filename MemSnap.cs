using System;
using System.IO;
using Unity.Profiling.Memory;

namespace ConVar
{
	// Token: 0x02001795 RID: 6037
	[ConsoleSystem.Factory("memsnap")]
	public class MemSnap : ConsoleSystem
	{
		// Token: 0x06008BF2 RID: 35826 RVA: 0x003200F0 File Offset: 0x0031E2F0
		private static string NeedProfileFolder()
		{
			string path = "profile";
			if (!Directory.Exists(path))
			{
				return Directory.CreateDirectory(path).FullName;
			}
			return new DirectoryInfo(path).FullName;
		}

		// Token: 0x06008BF3 RID: 35827 RVA: 0x00320124 File Offset: 0x0031E324
		[ClientVar]
		[ServerVar]
		public static void managed(ConsoleSystem.Arg arg)
		{
			MemoryProfiler.TakeSnapshot(MemSnap.NeedProfileFolder() + "/memdump-" + DateTime.Now.ToString("MM-dd-yyyy-h-mm-ss") + ".snap", null, CaptureFlags.ManagedObjects);
		}

		// Token: 0x06008BF4 RID: 35828 RVA: 0x00320160 File Offset: 0x0031E360
		[ClientVar]
		[ServerVar]
		public static void native(ConsoleSystem.Arg arg)
		{
			MemoryProfiler.TakeSnapshot(MemSnap.NeedProfileFolder() + "/memdump-" + DateTime.Now.ToString("MM-dd-yyyy-h-mm-ss") + ".snap", null, CaptureFlags.NativeObjects);
		}

		// Token: 0x06008BF5 RID: 35829 RVA: 0x0032019C File Offset: 0x0031E39C
		[ServerVar]
		[ClientVar]
		public static void full(ConsoleSystem.Arg arg)
		{
			MemoryProfiler.TakeSnapshot(MemSnap.NeedProfileFolder() + "/memdump-" + DateTime.Now.ToString("MM-dd-yyyy-h-mm-ss") + ".snap", null, CaptureFlags.ManagedObjects | CaptureFlags.NativeObjects | CaptureFlags.NativeAllocations | CaptureFlags.NativeAllocationSites | CaptureFlags.NativeStackTraces);
		}
	}
}
