using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020012F0 RID: 4848
[ConsoleSystem.Factory("log")]
public class RustLog : ConsoleSystem
{
	// Token: 0x060070FF RID: 28927 RVA: 0x0027F9F0 File Offset: 0x0027DBF0
	[ClientVar]
	[ServerVar]
	public static void Level(ConsoleSystem.Arg args)
	{
		if (args.Args.Length == 0 || args.Args.Length > 2)
		{
			return;
		}
		string @string = args.GetString(0, "");
		if (string.IsNullOrEmpty(@string))
		{
			return;
		}
		int i = 0;
		while (i < global::RustLog.names.Length)
		{
			string b = global::RustLog.names[i];
			if (!(@string != b))
			{
				if (args.Args.Length == 2)
				{
					global::RustLog.Levels[i] = args.GetInt(1, global::RustLog.Levels[i]);
					return;
				}
				Debug.Log(global::RustLog.GetLevel((global::RustLog.EntryType)i));
				return;
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06007100 RID: 28928 RVA: 0x0027FA80 File Offset: 0x0027DC80
	public static int GetLevel(global::RustLog.EntryType type)
	{
		return global::RustLog.Levels[(int)type];
	}

	// Token: 0x06007101 RID: 28929 RVA: 0x0027FA8C File Offset: 0x0027DC8C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Log(global::RustLog.EntryType type, int level, GameObject gameObject, string msg)
	{
		if (global::RustLog.GetLevel(type) < level)
		{
			return;
		}
		global::RustLog.LogImpl(type, msg, gameObject);
	}

	// Token: 0x06007102 RID: 28930 RVA: 0x0027FAA0 File Offset: 0x0027DCA0
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Log<T1>(global::RustLog.EntryType type, int level, GameObject gameObject, string msgFormat, T1 arg1)
	{
		if (global::RustLog.GetLevel(type) < level)
		{
			return;
		}
		string msg = string.Format(msgFormat, arg1);
		global::RustLog.LogImpl(type, msg, gameObject);
	}

	// Token: 0x06007103 RID: 28931 RVA: 0x0027FAD0 File Offset: 0x0027DCD0
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Log<T1, T2>(global::RustLog.EntryType type, int level, GameObject gameObject, string msgFormat, T1 arg1, T2 arg2)
	{
		if (global::RustLog.GetLevel(type) < level)
		{
			return;
		}
		string msg = string.Format(msgFormat, arg1, arg2);
		global::RustLog.LogImpl(type, msg, gameObject);
	}

	// Token: 0x06007104 RID: 28932 RVA: 0x0027FB04 File Offset: 0x0027DD04
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Log<T1, T2, T3>(global::RustLog.EntryType type, int level, GameObject gameObject, string msgFormat, T1 arg1, T2 arg2, T3 arg3)
	{
		if (global::RustLog.GetLevel(type) < level)
		{
			return;
		}
		string msg = string.Format(msgFormat, arg1, arg2, arg3);
		global::RustLog.LogImpl(type, msg, gameObject);
	}

	// Token: 0x06007105 RID: 28933 RVA: 0x0027FB40 File Offset: 0x0027DD40
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Log<T1, T2, T3, T4>(global::RustLog.EntryType type, int level, GameObject gameObject, string msgFormat, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
	{
		if (global::RustLog.GetLevel(type) < level)
		{
			return;
		}
		string msg = string.Format(msgFormat, new object[]
		{
			arg1,
			arg2,
			arg3,
			arg4
		});
		global::RustLog.LogImpl(type, msg, gameObject);
	}

	// Token: 0x06007106 RID: 28934 RVA: 0x0027FB94 File Offset: 0x0027DD94
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Log<T1, T2, T3, T4, T5>(global::RustLog.EntryType type, int level, GameObject gameObject, string msgFormat, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
	{
		if (global::RustLog.GetLevel(type) < level)
		{
			return;
		}
		string msg = string.Format(msgFormat, new object[]
		{
			arg1,
			arg2,
			arg3,
			arg4,
			arg5
		});
		global::RustLog.LogImpl(type, msg, gameObject);
	}

	// Token: 0x06007107 RID: 28935 RVA: 0x0027FBF4 File Offset: 0x0027DDF4
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void LogImpl(global::RustLog.EntryType type, string msg, GameObject gameObject)
	{
		Debug.Log(string.Format("<color=white>[{0}]</color> {1}", type, msg), gameObject);
	}

	// Token: 0x0400694F RID: 26959
	private static readonly string[] names = Enum.GetNames(typeof(global::RustLog.EntryType));

	// Token: 0x04006950 RID: 26960
	public static readonly int[] Levels = new int[global::RustLog.names.Length];

	// Token: 0x020012F1 RID: 4849
	public enum EntryType
	{
		// Token: 0x04006952 RID: 26962
		General,
		// Token: 0x04006953 RID: 26963
		Network,
		// Token: 0x04006954 RID: 26964
		Hierarchy,
		// Token: 0x04006955 RID: 26965
		Serialization,
		// Token: 0x04006956 RID: 26966
		Combat,
		// Token: 0x04006957 RID: 26967
		Item,
		// Token: 0x04006958 RID: 26968
		Audio
	}
}
