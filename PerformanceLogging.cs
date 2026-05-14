using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ConVar;
using Facepunch.Ping;
using Network;
using UnityEngine;

namespace Facepunch.Rust
{
	// Token: 0x0200163F RID: 5695
	public class PerformanceLogging
	{
		// Token: 0x06007FB0 RID: 32688 RVA: 0x002D0004 File Offset: 0x002CE204
		public PerformanceLogging(bool client)
		{
			this.isClient = client;
		}

		// Token: 0x06007FB1 RID: 32689 RVA: 0x002D00B0 File Offset: 0x002CE2B0
		private TimeSpan GetLagSpikeThreshold()
		{
			if (!this.isClient)
			{
				return TimeSpan.FromMilliseconds(200.0);
			}
			return TimeSpan.FromMilliseconds(100.0);
		}

		// Token: 0x06007FB2 RID: 32690 RVA: 0x002D00D8 File Offset: 0x002CE2D8
		public void OnFrame()
		{
			if (!this.isClient && !Analytics.ServerPerformanceConVar)
			{
				this.ResetMeasurements();
				return;
			}
			TimeSpan elapsed = this.frameWatch.Elapsed;
			PerformanceLogging.FrameType frameType = PerformanceLogging.FrameType.InGame;
			if (!this.isClient)
			{
				frameType = PerformanceLogging.<OnFrame>g__GetServerFrameType|30_0();
			}
			if (frameType == PerformanceLogging.FrameType.InGame)
			{
				this.Frametimes.Add(elapsed);
			}
			this.frameWatch.Restart();
			DateTime utcNow = DateTime.UtcNow;
			int num = System.GC.CollectionCount(0);
			bool flag = this.lastFrameGC != num;
			this.lastFrameGC = num;
			if (flag)
			{
				PerformanceLogging.GarbageCollect item = new PerformanceLogging.GarbageCollect
				{
					FrameIndex = this.Frametimes.Count - 1,
					Time = elapsed
				};
				if (frameType == PerformanceLogging.FrameType.InGame)
				{
					this.garbageCollections.Add(item);
				}
			}
			if (elapsed > this.GetLagSpikeThreshold())
			{
				PerformanceLogging.LagSpike item2 = new PerformanceLogging.LagSpike
				{
					FrameIndex = this.Frametimes.Count - 1,
					Time = elapsed,
					WasGC = flag
				};
				if (frameType == PerformanceLogging.FrameType.InGame)
				{
					this.lagSpikes.Add(item2);
				}
				if (!flag)
				{
					this.nonGCLagSpikes++;
				}
			}
			if (utcNow > this.nextFlushTime)
			{
				try
				{
					this.FlushMainThread();
				}
				catch (Exception ex)
				{
					string str = "Failed to flush analytics: ";
					Exception ex2 = ex;
					UnityEngine.Debug.LogError(str + ((ex2 != null) ? ex2.ToString() : null));
				}
			}
		}

		// Token: 0x06007FB3 RID: 32691 RVA: 0x002D0234 File Offset: 0x002CE434
		private Dictionary<string, string> FindModifiedConvars()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (ConsoleSystem.Command command in ConsoleSystem.Index.All)
			{
				if (command.DefaultValue != null && command.GetOveride != null)
				{
					string text = command.GetOveride();
					if (text != command.DefaultValue)
					{
						dictionary[command.FullName] = text;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06007FB4 RID: 32692 RVA: 0x002D029C File Offset: 0x002CE49C
		public void FlushMainThread()
		{
			PerformanceLogging.<>c__DisplayClass32_0 CS$<>8__locals1 = new PerformanceLogging.<>c__DisplayClass32_0();
			CS$<>8__locals1.<>4__this = this;
			this.nextFlushTime = DateTime.UtcNow.Add(this.GetFlushInterval());
			if (!this.isClient && (global::BasePlayer.activePlayerList.Count == 0 || !Analytics.ServerPerformanceConVar))
			{
				this.ResetMeasurements();
				return;
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			CS$<>8__locals1.record = EventRecord.New(this.isClient ? "client_performance" : "server_performance", !this.isClient);
			CS$<>8__locals1.record.AddObject("modified_convars", this.FindModifiedConvars());
			CS$<>8__locals1.record.AddField("command_line", CommandLine.FullSafe);
			bool flag = false;
			if (!this.lagSpikes.IsEmpty<PerformanceLogging.LagSpike>())
			{
				CS$<>8__locals1.record.AddField("lag_spike_count", this.lagSpikes.Count);
				flag = true;
			}
			if (this.nonGCLagSpikes > 0)
			{
				CS$<>8__locals1.record.AddField("lag_spike_no_gc_count", this.nonGCLagSpikes);
				flag = true;
			}
			if (flag)
			{
				CS$<>8__locals1.record.AddLegacyTimespan("lag_spike_threshold", this.GetLagSpikeThreshold());
			}
			if (!this.garbageCollections.IsEmpty<PerformanceLogging.GarbageCollect>())
			{
				CS$<>8__locals1.record.AddField("gc_count", this.garbageCollections.Count);
			}
			CS$<>8__locals1.record.AddField("ram_managed", System.GC.GetTotalMemory(false)).AddField("ram_total", global::SystemInfoEx.systemMemoryUsed).AddField("uptime", (int)UnityEngine.Time.realtimeSinceStartup).AddField("map_url", global::World.Url).AddField("world_size", global::World.Size).AddField("world_seed", global::World.Seed).AddField("world_ts", global::World.Timestamp).AddField("active_scene", global::LevelManager.CurrentLevelName);
			if (this.pendingTimings.Count > 0)
			{
				CS$<>8__locals1.record.AddObject("load_times", this.pendingTimings);
				this.pendingTimings.Clear();
			}
			IPingEstimateResults estimateToAllRegions = PingEstimater.GetEstimateToAllRegions();
			if (estimateToAllRegions != null)
			{
				CS$<>8__locals1.record.AddObject("ping_regions", estimateToAllRegions.GetAllRegions());
			}
			if (!this.isClient && !this.isClient)
			{
				int value = (Network.Net.sv == null) ? 0 : ((int)Network.Net.sv.GetStat(null, BaseNetwork.StatTypeLong.BytesReceived_LastSecond));
				int value2 = (Network.Net.sv == null) ? 0 : ((int)Network.Net.sv.GetStat(null, BaseNetwork.StatTypeLong.BytesSent_LastSecond));
				CS$<>8__locals1.record.AddField("is_official", ConVar.Server.official && ConVar.Server.stats).AddField("bot_count", global::BasePlayer.bots.Count).AddField("player_count", global::BasePlayer.activePlayerList.Count).AddField("max_players", ConVar.Server.maxplayers).AddField("ent_count", global::BaseNetworkable.serverEntities.Count).AddField("hostname", ConVar.Server.hostname).AddField("net_in", value).AddField("net_out", value2);
			}
			if (!this.isClient)
			{
				try
				{
					if (!this.hasOxideType)
					{
						this.oxideType = Type.GetType("Oxide.Core.Interface,Oxide.Core");
						this.hasOxideType = true;
					}
					if (this.oxideType != null)
					{
						CS$<>8__locals1.record.AddField("is_oxide", true);
						PropertyInfo property = this.oxideType.GetProperty("Oxide", BindingFlags.Static | BindingFlags.Public);
						object obj = (property != null) ? property.GetValue(null) : null;
						if (obj != null)
						{
							PropertyInfo property2 = obj.GetType().GetProperty("RootPluginManager", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
							object obj2 = (property2 != null) ? property2.GetValue(obj) : null;
							if (obj2 != null)
							{
								List<PerformanceLogging.PluginInfo> list = new List<PerformanceLogging.PluginInfo>();
								MethodInfo method = obj2.GetType().GetMethod("GetPlugins");
								foreach (object obj3 in (((method != null) ? method.Invoke(obj2, null) : null) as IEnumerable))
								{
									if (obj3 != null)
									{
										PropertyInfo property3 = obj3.GetType().GetProperty("Name");
										string name = ((property3 != null) ? property3.GetValue(obj3) : null) as string;
										PropertyInfo property4 = obj3.GetType().GetProperty("Author");
										string author = ((property4 != null) ? property4.GetValue(obj3) : null) as string;
										PropertyInfo property5 = obj3.GetType().GetProperty("Version");
										string text;
										if (property5 == null)
										{
											text = null;
										}
										else
										{
											object value3 = property5.GetValue(obj3);
											text = ((value3 != null) ? value3.ToString() : null);
										}
										string version = text;
										list.Add(new PerformanceLogging.PluginInfo
										{
											Name = name,
											Author = author,
											Version = version
										});
									}
								}
								CS$<>8__locals1.record.AddObject("oxide_plugins", list);
								CS$<>8__locals1.record.AddField("oxide_plugin_count", list.Count);
							}
						}
					}
				}
				catch (Exception arg)
				{
					UnityEngine.Debug.LogError(string.Format("Failed to get oxide when flushing server performance: {0}", arg));
				}
				try
				{
					List<PerformanceLogging.ProcessInfo> list2 = new List<PerformanceLogging.ProcessInfo>();
					Process[] processes = Process.GetProcesses();
					Process currentProcess = Process.GetCurrentProcess();
					foreach (Process process in processes)
					{
						try
						{
							if (currentProcess.Id != process.Id)
							{
								if (process.ProcessName.Contains("RustDedicated"))
								{
									list2.Add(new PerformanceLogging.ProcessInfo
									{
										Name = process.ProcessName,
										WorkingSet = process.WorkingSet64
									});
								}
							}
						}
						catch (Exception ex)
						{
							if (!(ex is InvalidOperationException))
							{
								UnityEngine.Debug.LogWarning(string.Format("Failed to get memory from process when flushing performance info: {0}", ex));
								list2.Add(new PerformanceLogging.ProcessInfo
								{
									Name = process.ProcessName,
									WorkingSet = -1L
								});
							}
						}
					}
					CS$<>8__locals1.record.AddObject("other_servers", list2);
					CS$<>8__locals1.record.AddField("other_server_count", list2.Count);
				}
				catch (Exception arg2)
				{
					UnityEngine.Debug.LogError(string.Format("Failed to log processes when flushing performance info: {0}", arg2));
				}
			}
			if (!this.isClient)
			{
				IEnumerable<HarmonyModInfo> harmonyMods = HarmonyLoader.GetHarmonyMods();
				CS$<>8__locals1.record.AddObject("harmony_mods", harmonyMods);
				CS$<>8__locals1.record.AddField("harmony_mod_count", harmonyMods.Count<HarmonyModInfo>());
			}
			CS$<>8__locals1.record.AddObject("hardware", Analytics.Azure.GetHardwareData()).AddObject("application", Analytics.Azure.GetApplicationData());
			stopwatch.Stop();
			CS$<>8__locals1.record.AddField("flush_ms", stopwatch.ElapsedMilliseconds);
			CS$<>8__locals1.frametimes = this.Frametimes;
			CS$<>8__locals1.ping = this.PingHistory;
			CS$<>8__locals1.gpuFrameTimes = null;
			CS$<>8__locals1.mainMenuFrametimes = null;
			CS$<>8__locals1.inventoryFrametimes = null;
			CS$<>8__locals1.craftingFrametimes = null;
			CS$<>8__locals1.contactsFrametimes = null;
			CS$<>8__locals1.mapFrametimes = null;
			Task.Run(delegate()
			{
				PerformanceLogging.<>c__DisplayClass32_0.<<FlushMainThread>b__0>d <<FlushMainThread>b__0>d;
				<<FlushMainThread>b__0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
				<<FlushMainThread>b__0>d.<>4__this = CS$<>8__locals1;
				<<FlushMainThread>b__0>d.<>1__state = -1;
				<<FlushMainThread>b__0>d.<>t__builder.Start<PerformanceLogging.<>c__DisplayClass32_0.<<FlushMainThread>b__0>d>(ref <<FlushMainThread>b__0>d);
				return <<FlushMainThread>b__0>d.<>t__builder.Task;
			});
			this.ResetMeasurements();
		}

		// Token: 0x06007FB5 RID: 32693 RVA: 0x002D09D0 File Offset: 0x002CEBD0
		private TimeSpan GetFlushInterval()
		{
			if (this.isClient)
			{
				return TimeSpan.FromHours(1.0);
			}
			if (Analytics.Azure.GameplayAnalytics)
			{
				return this.ServerInterval;
			}
			return this.PublicServerInterval;
		}

		// Token: 0x06007FB6 RID: 32694 RVA: 0x002D0A00 File Offset: 0x002CEC00
		private void ResetMeasurements()
		{
			this.nextFlushTime = DateTime.UtcNow.Add(this.GetFlushInterval());
			if (this.Frametimes.Count == 0)
			{
				return;
			}
			this.Frametimes = Facepunch.Pool.Get<List<TimeSpan>>();
			this.PingHistory = Facepunch.Pool.Get<List<int>>();
			this.lagSpikes.Clear();
			this.garbageCollections.Clear();
			this.nonGCLagSpikes = 0;
		}

		// Token: 0x06007FB7 RID: 32695 RVA: 0x002D0A68 File Offset: 0x002CEC68
		private Task ProcessPerformanceData(EventRecord record, List<TimeSpan> frametimes, List<TimeSpan> mainMenuFrametimes, List<TimeSpan> inventoryFrametimes, List<TimeSpan> craftingFrametimes, List<TimeSpan> contactsFrametimes, List<TimeSpan> mapFrametimes, List<long> gpuFrameTimes, List<int> ping)
		{
			int num = frametimes.Count;
			if (this.isClient)
			{
				num += mainMenuFrametimes.Count;
				num += inventoryFrametimes.Count;
				num += craftingFrametimes.Count;
				num += contactsFrametimes.Count;
				num += mapFrametimes.Count;
			}
			if (num == 0)
			{
				return Task.CompletedTask;
			}
			PerformanceLogging.<ProcessPerformanceData>g__ApendFrameTimes|35_0(record, "", frametimes);
			if (this.isClient)
			{
				PerformanceLogging.<ProcessPerformanceData>g__ApendFrameTimes|35_0(record, "mainmenu_", mainMenuFrametimes);
				PerformanceLogging.<ProcessPerformanceData>g__ApendFrameTimes|35_0(record, "inventory_", inventoryFrametimes);
				PerformanceLogging.<ProcessPerformanceData>g__ApendFrameTimes|35_0(record, "crafting_", craftingFrametimes);
				PerformanceLogging.<ProcessPerformanceData>g__ApendFrameTimes|35_0(record, "contacts_", contactsFrametimes);
				PerformanceLogging.<ProcessPerformanceData>g__ApendFrameTimes|35_0(record, "map_", mapFrametimes);
			}
			record.AddField("gc_generations", System.GC.MaxGeneration).AddField("gc_total", System.GC.CollectionCount(System.GC.MaxGeneration));
			if (this.isClient)
			{
				record.AddField("ping_average", (ping.Count == 0) ? 0 : ((int)ping.Average())).AddField("ping_count", ping.Count);
			}
			record.Submit();
			Facepunch.Pool.FreeUnmanaged<TimeSpan>(ref frametimes);
			if (this.isClient)
			{
				Facepunch.Pool.FreeUnmanaged<TimeSpan>(ref mainMenuFrametimes);
				Facepunch.Pool.FreeUnmanaged<TimeSpan>(ref inventoryFrametimes);
				Facepunch.Pool.FreeUnmanaged<TimeSpan>(ref craftingFrametimes);
				Facepunch.Pool.FreeUnmanaged<TimeSpan>(ref contactsFrametimes);
				Facepunch.Pool.FreeUnmanaged<TimeSpan>(ref mapFrametimes);
			}
			Facepunch.Pool.FreeUnmanaged<int>(ref ping);
			if (gpuFrameTimes != null)
			{
				Facepunch.Pool.FreeUnmanaged<long>(ref gpuFrameTimes);
			}
			return Task.CompletedTask;
		}

		// Token: 0x06007FB8 RID: 32696 RVA: 0x002D0BC0 File Offset: 0x002CEDC0
		public void SetTiming(string category, TimeSpan elapsed)
		{
			this.pendingTimings[category] = (int)elapsed.TotalMilliseconds;
		}

		// Token: 0x06007FBA RID: 32698 RVA: 0x002D0BF0 File Offset: 0x002CEDF0
		[CompilerGenerated]
		internal static PerformanceLogging.FrameType <OnFrame>g__GetServerFrameType|30_0()
		{
			return PerformanceLogging.FrameType.InGame;
		}

		// Token: 0x06007FBB RID: 32699 RVA: 0x002D0BF4 File Offset: 0x002CEDF4
		[CompilerGenerated]
		internal static void <ProcessPerformanceData>g__ApendFrameTimes|35_0(EventRecord record, string prefix, List<TimeSpan> times)
		{
			if (times.Count <= 1)
			{
				return;
			}
			using (PooledList<TimeSpan> pooledList = Facepunch.Pool.Get<PooledList<TimeSpan>>())
			{
				pooledList.AddRange(times);
				pooledList.Sort();
				int count = times.Count;
				Mathf.Max(1, times.Count / 100);
				Mathf.Max(1, times.Count / 1000);
				TimeSpan timeSpan = default(TimeSpan);
				for (int i = 0; i < count; i++)
				{
					TimeSpan t = pooledList[i];
					timeSpan += t;
				}
				double frametime_average = timeSpan.TotalMilliseconds / (double)count;
				double value = Math.Sqrt(pooledList.Sum((TimeSpan x) => Math.Pow(x.TotalMilliseconds - frametime_average, 2.0)) / (double)(pooledList.Count - 1));
				record.AddLegacyTimespan(prefix + "total_time", timeSpan).AddField(prefix + "frames", count).AddField(prefix + "frametime_average", timeSpan.TotalSeconds / (double)count).AddLegacyTimespan(prefix + "frametime_99_9", pooledList[Mathf.Clamp(count - count / 1000, 0, count - 1)]).AddLegacyTimespan(prefix + "frametime_99", pooledList[Mathf.Clamp(count - count / 100, 0, count - 1)]).AddLegacyTimespan(prefix + "frametime_90", pooledList[Mathf.Clamp(count - count / 10, 0, count - 1)]).AddLegacyTimespan(prefix + "frametime_75", pooledList[Mathf.Clamp(count - count / 4, 0, count - 1)]).AddLegacyTimespan(prefix + "frametime_50", pooledList[count / 2]).AddLegacyTimespan(prefix + "frametime_25", pooledList[count / 4]).AddLegacyTimespan(prefix + "frametime_10", pooledList[count / 10]).AddLegacyTimespan(prefix + "frametime_1", pooledList[count / 100]).AddLegacyTimespan(prefix + "frametime_0_1", pooledList[count / 1000]).AddField(prefix + "frametime_std_dev", value);
			}
		}

		// Token: 0x040079D0 RID: 31184
		public static PerformanceLogging server = new PerformanceLogging(false);

		// Token: 0x040079D1 RID: 31185
		public static PerformanceLogging client = new PerformanceLogging(true);

		// Token: 0x040079D2 RID: 31186
		private readonly TimeSpan ClientInterval = TimeSpan.FromMinutes(10.0);

		// Token: 0x040079D3 RID: 31187
		private readonly TimeSpan ServerInterval = TimeSpan.FromMinutes(1.0);

		// Token: 0x040079D4 RID: 31188
		private readonly TimeSpan PublicServerInterval = TimeSpan.FromHours(1.0);

		// Token: 0x040079D5 RID: 31189
		private readonly TimeSpan PingInterval = TimeSpan.FromSeconds(5.0);

		// Token: 0x040079D6 RID: 31190
		private List<TimeSpan> Frametimes = new List<TimeSpan>();

		// Token: 0x040079D7 RID: 31191
		private List<int> PingHistory = new List<int>();

		// Token: 0x040079D8 RID: 31192
		private List<PerformanceLogging.LagSpike> lagSpikes = new List<PerformanceLogging.LagSpike>();

		// Token: 0x040079D9 RID: 31193
		private List<PerformanceLogging.GarbageCollect> garbageCollections = new List<PerformanceLogging.GarbageCollect>();

		// Token: 0x040079DA RID: 31194
		private Dictionary<string, int> pendingTimings = new Dictionary<string, int>();

		// Token: 0x040079DB RID: 31195
		private bool isClient;

		// Token: 0x040079DC RID: 31196
		private Stopwatch frameWatch = new Stopwatch();

		// Token: 0x040079DD RID: 31197
		private DateTime nextPingTime;

		// Token: 0x040079DE RID: 31198
		private DateTime nextFlushTime;

		// Token: 0x040079DF RID: 31199
		private DateTime connectedTime;

		// Token: 0x040079E0 RID: 31200
		private int serverIndex;

		// Token: 0x040079E1 RID: 31201
		private Guid serverSessionId;

		// Token: 0x040079E2 RID: 31202
		private int lastFrameGC;

		// Token: 0x040079E3 RID: 31203
		private int nonGCLagSpikes;

		// Token: 0x040079E4 RID: 31204
		private Type oxideType;

		// Token: 0x040079E5 RID: 31205
		private bool hasOxideType;

		// Token: 0x02001640 RID: 5696
		private enum FrameType : byte
		{
			// Token: 0x040079E7 RID: 31207
			InGame
		}

		// Token: 0x02001641 RID: 5697
		private struct LagSpike
		{
			// Token: 0x040079E8 RID: 31208
			public int FrameIndex;

			// Token: 0x040079E9 RID: 31209
			public TimeSpan Time;

			// Token: 0x040079EA RID: 31210
			public bool WasGC;
		}

		// Token: 0x02001642 RID: 5698
		private struct GarbageCollect
		{
			// Token: 0x040079EB RID: 31211
			public int FrameIndex;

			// Token: 0x040079EC RID: 31212
			public TimeSpan Time;
		}

		// Token: 0x02001643 RID: 5699
		private class PerformancePool
		{
			// Token: 0x040079ED RID: 31213
			public List<TimeSpan> Frametimes;

			// Token: 0x040079EE RID: 31214
			public List<int> Ping;
		}

		// Token: 0x02001644 RID: 5700
		[JsonModel]
		private struct PluginInfo
		{
			// Token: 0x040079EF RID: 31215
			public string Name;

			// Token: 0x040079F0 RID: 31216
			public string Author;

			// Token: 0x040079F1 RID: 31217
			public string Version;
		}

		// Token: 0x02001645 RID: 5701
		[JsonModel]
		private struct ProcessInfo
		{
			// Token: 0x040079F2 RID: 31218
			public string Name;

			// Token: 0x040079F3 RID: 31219
			public long WorkingSet;
		}
	}
}
