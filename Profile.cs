using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Facepunch;
using Facepunch.Extend;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017AB RID: 6059
	[ConsoleSystem.Factory("profile")]
	public class Profile : ConsoleSystem
	{
		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x06008C79 RID: 35961 RVA: 0x003232EC File Offset: 0x003214EC
		// (set) Token: 0x06008C7A RID: 35962 RVA: 0x003232F4 File Offset: 0x003214F4
		[ClientVar(ClientAdmin = true, Help = "Log how long entities take to spawn on the client, use 'minloggedspawntime' to filter low spawn times")]
		public static bool LogEntitySpawnTime { get; set; }

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06008C7B RID: 35963 RVA: 0x003232FC File Offset: 0x003214FC
		// (set) Token: 0x06008C7C RID: 35964 RVA: 0x00323304 File Offset: 0x00321504
		[ClientVar(ClientAdmin = true, Help = "Minimum spawn time before logging (in ms)")]
		public static int LogEntitySpawnTime_Min { get; set; }

		// Token: 0x06008C7D RID: 35965 RVA: 0x0032330C File Offset: 0x0032150C
		private static void NeedProfileFolder()
		{
			if (!Directory.Exists("profile"))
			{
				Directory.CreateDirectory("profile");
			}
		}

		// Token: 0x06008C7E RID: 35966 RVA: 0x00323328 File Offset: 0x00321528
		[ServerVar]
		[ClientVar]
		public static void start(ConsoleSystem.Arg arg)
		{
		}

		// Token: 0x06008C7F RID: 35967 RVA: 0x0032332C File Offset: 0x0032152C
		[ClientVar]
		[ServerVar]
		public static void stop(ConsoleSystem.Arg arg)
		{
		}

		// Token: 0x06008C80 RID: 35968 RVA: 0x00323330 File Offset: 0x00321530
		[ServerVar]
		[ClientVar]
		public static void flush_analytics(ConsoleSystem.Arg arg)
		{
		}

		// Token: 0x06008C81 RID: 35969 RVA: 0x00323334 File Offset: 0x00321534
		[ServerVar(Help = "profile.perfsnapshot [delay=15, int] [name='Profile', str, no extension, max 32chars] [frames=10, int, max 10] [debug=false, dumps a binary snapshot as well]\nWill produce a JSON perf snapshot of <frames> that can be viewed in Perfetto or similar tools")]
		public static void PerfSnapshot(ConsoleSystem.Arg arg)
		{
			if (!global::ServerProfiler.IsEnabled())
			{
				arg.ReplyWith("ServerProfiler is disabled");
				return;
			}
			if (!Profile.exportDone)
			{
				arg.ReplyWith("Already taking snapshot!");
				return;
			}
			int delay = arg.GetInt(0, 15);
			string name = arg.GetString(1, "Profile").Truncate(32, null);
			int frames = arg.GetInt(2, 4);
			bool generateBinary = arg.GetBool(3, false);
			if (delay == 0 || Profile.Quiet)
			{
				if (!Profile.Quiet)
				{
					Chat.Broadcast("Server taking a perf snapshot", "SERVER", "#eee", 0UL);
				}
				global::ServerProfiler.RecordNextFrames(frames, delegate(IList<global::ServerProfiler.Profile> profiles, global::ServerProfiler.MemoryState memState)
				{
					if (!Profile.Quiet)
					{
						Chat.Broadcast("Snapshot taken", "SERVER", "#eee", 0UL);
					}
					Task.Run(delegate()
					{
						if (generateBinary)
						{
							global::ProfileExporter.Binary.Export(name, profiles);
						}
						global::ProfileExporter.JSON.Export(name, profiles, memState);
						global::ServerProfiler.ReleaseResources();
						Profile.exportDone = true;
					});
				});
				arg.ReplyWith("ServerProfiler is recording a perf snapshot");
				return;
			}
			Chat.Broadcast(string.Format("Server will be taking a perf snapshot, expect stutters in {0} seconds", delay), "SERVER", "#eee", 0UL);
			Action<IList<global::ServerProfiler.Profile>, global::ServerProfiler.MemoryState> <>9__3;
			Profile.delayedTakeSnapshot = delegate()
			{
				delay--;
				if (delay > 10 && delay % 5 == 0)
				{
					Chat.Broadcast(string.Format("Server will be taking a perf snapshot, expect stutters in {0} seconds", delay), "SERVER", "#eee", 0UL);
				}
				else if (delay > 0 && delay <= 10)
				{
					Chat.Broadcast(string.Format("{0}...", delay), "SERVER", "#eee", 0UL);
				}
				if (delay == 0)
				{
					int frames = frames;
					Action<IList<global::ServerProfiler.Profile>, global::ServerProfiler.MemoryState> onDone;
					if ((onDone = <>9__3) == null)
					{
						onDone = (<>9__3 = delegate(IList<global::ServerProfiler.Profile> profiles, global::ServerProfiler.MemoryState memState)
						{
							Chat.Broadcast("Snapshot taken", "SERVER", "#eee", 0UL);
							Task.Run(delegate()
							{
								if (generateBinary)
								{
									global::ProfileExporter.Binary.Export(name, profiles);
								}
								global::ProfileExporter.JSON.Export(name, profiles, memState);
								global::ServerProfiler.ReleaseResources();
								Profile.exportDone = true;
							});
						});
					}
					global::ServerProfiler.RecordNextFrames(frames, onDone);
					InvokeHandler.CancelInvoke(SingletonComponent<InvokeHandler>.Instance, Profile.delayedTakeSnapshot);
					Profile.delayedTakeSnapshot = null;
				}
			};
			InvokeHandler.InvokeRepeating(SingletonComponent<InvokeHandler>.Instance, Profile.delayedTakeSnapshot, 0f, 1f);
			arg.ReplyWith("ServerProfiler will record a perf snapshot after a delay");
		}

		// Token: 0x06008C82 RID: 35970 RVA: 0x0032345C File Offset: 0x0032165C
		[ServerVar(Help = "profile.perfsnapshot_stream [name='Profile', str, no extension, max 32chars] [MainCap=32, int, max 256, buffer size for Main thread in Megabytes] [WorkerCap=8, int, max 256, buffer size for each Worker thread in Megabytes] [debug=false, dumps a binary snapshot as well]\nWill stream <mainCap>MB worth of data and generate a JSON snapshot that can be viewed in Perfetto or similar tools")]
		public static void PerfSnapshot_Stream(ConsoleSystem.Arg arg)
		{
			if (!global::ServerProfiler.IsEnabled())
			{
				arg.ReplyWith("ServerProfiler is disabled");
				return;
			}
			if (!Profile.exportDone)
			{
				arg.ReplyWith("Already taking snapshot!");
				return;
			}
			string name = arg.GetString(0, "Profile").Truncate(32, null);
			uint mainThreadCap = Math.Min(arg.GetUInt(1, 32U), 256U) * 1048576U;
			uint workerThreadCap = Math.Min(arg.GetUInt(2, 8U), 256U) * 1048576U;
			bool generateBinary = arg.GetBool(3, false);
			if (!Profile.Quiet)
			{
				Chat.Broadcast("Server taking a perf snapshot, there might be stutters", "SERVER", "#eee", 0UL);
			}
			global::ServerProfiler.RecordIntoBuffer(mainThreadCap, workerThreadCap, delegate(IList<global::ServerProfiler.Profile> profiles, global::ServerProfiler.MemoryState memState)
			{
				if (!Profile.Quiet)
				{
					Chat.Broadcast("Snapshot taken", "SERVER", "#eee", 0UL);
				}
				Task.Run(delegate()
				{
					if (generateBinary)
					{
						global::ProfileExporter.Binary.Export(name, profiles);
					}
					global::ProfileExporter.JSON.Export(name, profiles, memState);
					global::ServerProfiler.ReleaseResources();
					Profile.exportDone = true;
				});
			});
			arg.ReplyWith("ServerProfiler started recording a perf stream snapshot");
		}

		// Token: 0x06008C83 RID: 35971 RVA: 0x0032352C File Offset: 0x0032172C
		[ServerVar(Help = "Params: [Name = 'Allocs'] [maxStackDepth = 16].\nStarts tracking of allocs, dumping a [Name].json.gz record once conditions are met")]
		public static void WatchAllocs(ConsoleSystem.Arg arg)
		{
			if (!global::ServerProfiler.IsEnabled())
			{
				arg.ReplyWith("ServerProfiler is disabled");
				return;
			}
			if (global::ServerProfiler.IsRunning)
			{
				arg.ReplyWith("ServerProfiler is busy with a previous task");
				return;
			}
			global::ServerProfiler.Native.SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric.TotalAllocCount, Profile.notifyOnTotalAllocCount);
			global::ServerProfiler.Native.SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric.TotalMem, Profile.notifyOnTotalMemKB * 1024U);
			global::ServerProfiler.Native.SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric.MainAllocCount, Profile.notifyOnMainAllocCount);
			global::ServerProfiler.Native.SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric.MainMem, Profile.notifyOnMainMemKB * 1024U);
			global::ServerProfiler.Native.SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric.WorkerAllocCount, Profile.notifyOnWorkerAllocCount);
			global::ServerProfiler.Native.SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric.WorkerMem, Profile.notifyOnWorkerMemKB * 1024U);
			string name = arg.GetString(0, "Allocs");
			global::ServerProfiler.StartContinuousRecording((byte)arg.GetInt(1, 16), delegate(IList<global::ServerProfiler.Profile> profiles, global::ServerProfiler.MemoryState memState)
			{
				Task.Run(delegate()
				{
					if (global::ProfileExporter.JSON.Export(name, profiles, memState))
					{
						global::ServerProfiler.ResumeContinuousRecording();
						return;
					}
					Debug.Log("Stopping watching allocations due to export error");
					global::ServerProfiler.StopContinuousRecording();
				});
			});
			arg.ReplyWith("ServerProfiler started tracking allocations");
		}

		// Token: 0x06008C84 RID: 35972 RVA: 0x003235F4 File Offset: 0x003217F4
		[ServerVar(Help = "Stops tracking of allocations")]
		public static void StopWatchingAllocs(ConsoleSystem.Arg arg)
		{
			if (!global::ServerProfiler.IsEnabled())
			{
				arg.ReplyWith("ServerProfiler is disabled");
				return;
			}
			global::ServerProfiler.StopContinuousRecording();
			arg.ReplyWith("ServerProfiler stopped tracking allocations");
		}

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06008C85 RID: 35973 RVA: 0x0032361C File Offset: 0x0032181C
		// (set) Token: 0x06008C86 RID: 35974 RVA: 0x00323624 File Offset: 0x00321824
		[ServerVar]
		public static int NotifyOnTotalAllocCount
		{
			get
			{
				return (int)Profile.notifyOnTotalAllocCount;
			}
			set
			{
				if ((ulong)Profile.notifyOnTotalAllocCount != (ulong)((long)value))
				{
					Profile.notifyOnTotalAllocCount = (uint)value;
					global::ServerProfiler.Native.SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric.TotalAllocCount, Profile.notifyOnTotalAllocCount);
				}
			}
		}

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06008C87 RID: 35975 RVA: 0x00323644 File Offset: 0x00321844
		// (set) Token: 0x06008C88 RID: 35976 RVA: 0x0032364C File Offset: 0x0032184C
		[ServerVar]
		public static int NotifyOnTotalMemKB
		{
			get
			{
				return (int)Profile.notifyOnTotalMemKB;
			}
			set
			{
				if ((ulong)Profile.notifyOnTotalMemKB != (ulong)((long)value))
				{
					Profile.notifyOnTotalMemKB = (uint)value;
					global::ServerProfiler.Native.SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric.TotalMem, Profile.notifyOnTotalMemKB * 1024U);
				}
			}
		}

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06008C89 RID: 35977 RVA: 0x00323670 File Offset: 0x00321870
		// (set) Token: 0x06008C8A RID: 35978 RVA: 0x00323678 File Offset: 0x00321878
		[ServerVar]
		public static int NotifyOnMainAllocCount
		{
			get
			{
				return (int)Profile.notifyOnMainAllocCount;
			}
			set
			{
				if ((ulong)Profile.notifyOnMainAllocCount != (ulong)((long)value))
				{
					Profile.notifyOnMainAllocCount = (uint)value;
					global::ServerProfiler.Native.SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric.MainAllocCount, Profile.notifyOnMainAllocCount);
				}
			}
		}

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06008C8B RID: 35979 RVA: 0x00323698 File Offset: 0x00321898
		// (set) Token: 0x06008C8C RID: 35980 RVA: 0x003236A0 File Offset: 0x003218A0
		[ServerVar]
		public static int NotifyOnMainMemKB
		{
			get
			{
				return (int)Profile.notifyOnMainMemKB;
			}
			set
			{
				if ((ulong)Profile.notifyOnMainMemKB != (ulong)((long)value))
				{
					Profile.notifyOnMainMemKB = (uint)value;
					global::ServerProfiler.Native.SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric.MainMem, Profile.notifyOnMainMemKB * 1024U);
				}
			}
		}

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06008C8D RID: 35981 RVA: 0x003236C4 File Offset: 0x003218C4
		// (set) Token: 0x06008C8E RID: 35982 RVA: 0x003236CC File Offset: 0x003218CC
		[ServerVar]
		public static int NotifyOnWorkerAllocCount
		{
			get
			{
				return (int)Profile.notifyOnWorkerAllocCount;
			}
			set
			{
				if ((ulong)Profile.notifyOnWorkerAllocCount != (ulong)((long)value))
				{
					Profile.notifyOnWorkerAllocCount = (uint)value;
					global::ServerProfiler.Native.SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric.WorkerAllocCount, Profile.notifyOnWorkerAllocCount);
				}
			}
		}

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x06008C8F RID: 35983 RVA: 0x003236EC File Offset: 0x003218EC
		// (set) Token: 0x06008C90 RID: 35984 RVA: 0x003236F4 File Offset: 0x003218F4
		[ServerVar]
		public static int NotifyOnWorkerMemKB
		{
			get
			{
				return (int)Profile.notifyOnWorkerMemKB;
			}
			set
			{
				if ((ulong)Profile.notifyOnWorkerMemKB != (ulong)((long)value))
				{
					Profile.notifyOnWorkerMemKB = (uint)value;
					global::ServerProfiler.Native.SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric.WorkerMem, Profile.notifyOnWorkerMemKB * 1024U);
				}
			}
		}

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06008C91 RID: 35985 RVA: 0x00323718 File Offset: 0x00321918
		// (set) Token: 0x06008C92 RID: 35986 RVA: 0x00323720 File Offset: 0x00321920
		[ServerVar]
		public static bool ImmediateModeEnabled
		{
			get
			{
				return global::ServerProfiler.ImmediateModeEnabled;
			}
			set
			{
				global::ServerProfiler.ImmediateModeEnabled = value;
			}
		}

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x06008C93 RID: 35987 RVA: 0x00323728 File Offset: 0x00321928
		// (set) Token: 0x06008C94 RID: 35988 RVA: 0x00323730 File Offset: 0x00321930
		[ServerVar]
		public static int ExportIntervalS
		{
			get
			{
				return global::ServerProfiler.ExportIntervalS;
			}
			set
			{
				global::ServerProfiler.ExportIntervalS = value;
			}
		}

		// Token: 0x06008C95 RID: 35989 RVA: 0x00323738 File Offset: 0x00321938
		[ServerVar]
		public static void ResetExportInterval(ConsoleSystem.Arg arg)
		{
			global::ServerProfiler.ResetExportInterval();
			arg.ReplyWith("Done");
		}

		// Token: 0x06008C96 RID: 35990 RVA: 0x0032374C File Offset: 0x0032194C
		[ServerVar]
		public static void CountSyncMoveEntities(ConsoleSystem.Arg arg)
		{
			Profile.<>c__DisplayClass53_0 CS$<>8__locals1 = new Profile.<>c__DisplayClass53_0();
			StringBuilder stringBuilder = Pool.Get<StringBuilder>();
			CS$<>8__locals1.countPerPrefab = Pool.Get<Dictionary<uint, uint>>();
			if (SingletonComponent<InvokeHandler>.Instance != null)
			{
				SingletonComponent<InvokeHandler>.Instance.ForEach(new Action<InvokeAction>(CS$<>8__locals1.<CountSyncMoveEntities>g__Aggregate|0));
				stringBuilder.AppendLine("InvokeHandler");
				Profile.<CountSyncMoveEntities>g__Print|53_1(CS$<>8__locals1.countPerPrefab, stringBuilder);
				CS$<>8__locals1.countPerPrefab.Clear();
			}
			if (SingletonComponent<InvokeHandlerFixedTime>.Instance != null)
			{
				SingletonComponent<InvokeHandlerFixedTime>.Instance.ForEach(new Action<InvokeAction>(CS$<>8__locals1.<CountSyncMoveEntities>g__Aggregate|0));
				stringBuilder.AppendLine("\nInvokeHandlerFixedTime");
				Profile.<CountSyncMoveEntities>g__Print|53_1(CS$<>8__locals1.countPerPrefab, stringBuilder);
			}
			Pool.FreeUnmanaged<uint, uint>(ref CS$<>8__locals1.countPerPrefab);
			arg.ReplyWith(stringBuilder.ToString());
			Pool.FreeUnmanaged(ref stringBuilder);
		}

		// Token: 0x06008C99 RID: 35993 RVA: 0x00323854 File Offset: 0x00321A54
		[CompilerGenerated]
		internal static void <CountSyncMoveEntities>g__Print|53_1(Dictionary<uint, uint> counts, StringBuilder builder)
		{
			TextTable textTable = Pool.Get<TextTable>();
			textTable.ResizeColumns(2);
			textTable.AddColumn("Count");
			textTable.AddColumn("Prefab");
			textTable.ResizeRows(counts.Count);
			List<ValueTuple<uint, uint>> list = Pool.Get<List<ValueTuple<uint, uint>>>();
			foreach (KeyValuePair<uint, uint> keyValuePair in counts)
			{
				list.Add(new ValueTuple<uint, uint>(keyValuePair.Key, keyValuePair.Value));
			}
			list.Sort((ValueTuple<uint, uint> left, ValueTuple<uint, uint> right) => right.Item2.CompareTo(left.Item2));
			uint num = 0U;
			foreach (ValueTuple<uint, uint> valueTuple in list)
			{
				uint item = valueTuple.Item1;
				uint item2 = valueTuple.Item2;
				num += item2;
				textTable.AddValue(item2);
				textTable.AddValue(global::StringPool.Get(item));
			}
			Pool.FreeUnmanaged<ValueTuple<uint, uint>>(ref list);
			builder.Append(textTable.ToString());
			builder.AppendLine(string.Format("Total: {0}", num));
			Pool.Free<TextTable>(ref textTable);
		}

		// Token: 0x04008683 RID: 34435
		private static Action delayedTakeSnapshot;

		// Token: 0x04008684 RID: 34436
		private static bool exportDone = true;

		// Token: 0x04008685 RID: 34437
		[ServerVar(Saved = true, Help = "Controls whether perfsnapshot commands emit chat messages")]
		public static bool Quiet = false;

		// Token: 0x04008686 RID: 34438
		private const string PerfSnapshotHelp = "profile.perfsnapshot [delay=15, int] [name='Profile', str, no extension, max 32chars] [frames=10, int, max 10] [debug=false, dumps a binary snapshot as well]\nWill produce a JSON perf snapshot of <frames> that can be viewed in Perfetto or similar tools";

		// Token: 0x04008687 RID: 34439
		private const string PerfSnapshot_StreamHelp = "profile.perfsnapshot_stream [name='Profile', str, no extension, max 32chars] [MainCap=32, int, max 256, buffer size for Main thread in Megabytes] [WorkerCap=8, int, max 256, buffer size for each Worker thread in Megabytes] [debug=false, dumps a binary snapshot as well]\nWill stream <mainCap>MB worth of data and generate a JSON snapshot that can be viewed in Perfetto or similar tools";

		// Token: 0x04008688 RID: 34440
		private const string WatchAllocsHelp = "Params: [Name = 'Allocs'] [maxStackDepth = 16].\nStarts tracking of allocs, dumping a [Name].json.gz record once conditions are met";

		// Token: 0x04008689 RID: 34441
		private static uint notifyOnTotalAllocCount = 16000U;

		// Token: 0x0400868A RID: 34442
		private static uint notifyOnTotalMemKB = 12288U;

		// Token: 0x0400868B RID: 34443
		private static uint notifyOnMainAllocCount = 0U;

		// Token: 0x0400868C RID: 34444
		private static uint notifyOnMainMemKB = 0U;

		// Token: 0x0400868D RID: 34445
		private static uint notifyOnWorkerAllocCount = 0U;

		// Token: 0x0400868E RID: 34446
		private static uint notifyOnWorkerMemKB = 0U;
	}
}
