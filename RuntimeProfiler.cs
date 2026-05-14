using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using ConVar;
using Network;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;

namespace Facepunch.Rust.Profiling
{
	// Token: 0x0200164E RID: 5710
	[ConsoleSystem.Factory("profile")]
	public static class RuntimeProfiler
	{
		// Token: 0x06007FDA RID: 32730 RVA: 0x002D16F8 File Offset: 0x002CF8F8
		[ClientVar(ClientAdmin = true)]
		[ServerVar]
		public static void dump_profile_recorders(ConsoleSystem.Arg arg)
		{
			List<ProfilerRecorderHandle> list = new List<ProfilerRecorderHandle>();
			ProfilerRecorderHandle.GetAvailable(list);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Name,Category,UnitType,Flags");
			foreach (ProfilerRecorderHandle handle in list)
			{
				ProfilerRecorderDescription description = ProfilerRecorderHandle.GetDescription(handle);
				stringBuilder.Append(description.Name).Append(",").Append(description.Category.ToString()).Append(",").Append(description.UnitType.ToString()).Append(",").Append(description.Flags.ToString()).AppendLine();
			}
			string contents = stringBuilder.ToString();
			File.WriteAllText("profiler_recorders.csv", contents);
			arg.ReplyWith(string.Format("Successfully dumped '{0}' markers", list.Count));
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06007FDB RID: 32731 RVA: 0x002D1818 File Offset: 0x002CFA18
		// (set) Token: 0x06007FDC RID: 32732 RVA: 0x002D1834 File Offset: 0x002CFA34
		[RconVar]
		public static int rpc_lagspike_threshold
		{
			get
			{
				return (int)RuntimeProfiler.RpcWarningThreshold.TotalMilliseconds;
			}
			set
			{
				RuntimeProfiler.RpcWarningThreshold = TimeSpan.FromMilliseconds((double)value);
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06007FDD RID: 32733 RVA: 0x002D1844 File Offset: 0x002CFA44
		// (set) Token: 0x06007FDE RID: 32734 RVA: 0x002D1860 File Offset: 0x002CFA60
		[RconVar]
		public static int command_lagspike_threshold
		{
			get
			{
				return (int)RuntimeProfiler.ConsoleCommandWarningThreshold.TotalMilliseconds;
			}
			set
			{
				RuntimeProfiler.ConsoleCommandWarningThreshold = TimeSpan.FromMilliseconds((double)value);
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06007FDF RID: 32735 RVA: 0x002D1870 File Offset: 0x002CFA70
		// (set) Token: 0x06007FE0 RID: 32736 RVA: 0x002D188C File Offset: 0x002CFA8C
		[RconVar]
		public static int rcon_lagspike_threshold
		{
			get
			{
				return (int)RuntimeProfiler.RconCommandWarningThreshold.TotalMilliseconds;
			}
			set
			{
				RuntimeProfiler.RconCommandWarningThreshold = TimeSpan.FromMilliseconds((double)value);
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06007FE1 RID: 32737 RVA: 0x002D189C File Offset: 0x002CFA9C
		// (set) Token: 0x06007FE2 RID: 32738 RVA: 0x002D18A4 File Offset: 0x002CFAA4
		public static TimeSpan RpcWarningThreshold { get; private set; } = TimeSpan.FromMilliseconds(40.0);

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06007FE3 RID: 32739 RVA: 0x002D18AC File Offset: 0x002CFAAC
		// (set) Token: 0x06007FE4 RID: 32740 RVA: 0x002D18B4 File Offset: 0x002CFAB4
		public static TimeSpan ConsoleCommandWarningThreshold { get; private set; } = TimeSpan.FromMilliseconds(40.0);

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06007FE5 RID: 32741 RVA: 0x002D18BC File Offset: 0x002CFABC
		// (set) Token: 0x06007FE6 RID: 32742 RVA: 0x002D18C4 File Offset: 0x002CFAC4
		public static TimeSpan RconCommandWarningThreshold { get; private set; } = TimeSpan.FromMilliseconds(40.0);

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06007FE7 RID: 32743 RVA: 0x002D18CC File Offset: 0x002CFACC
		// (set) Token: 0x06007FE8 RID: 32744 RVA: 0x002D18D4 File Offset: 0x002CFAD4
		[RconVar(Saved = true, Help = "0 = off, 1 = basic, 2 = everything. This will reset all profiling convars, however they can be modified afterwards")]
		public static int runtime_profiling
		{
			get
			{
				return RuntimeProfiler.profilingPreset;
			}
			set
			{
				RuntimeProfiler.profilingPreset = Mathf.Max(0, value);
				RuntimeProfiler.OnProfilingPresetChanged();
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06007FE9 RID: 32745 RVA: 0x002D18E8 File Offset: 0x002CFAE8
		// (set) Token: 0x06007FEA RID: 32746 RVA: 0x002D18F0 File Offset: 0x002CFAF0
		[RconVar(Saved = true, Help = "Enable to allow runtime profiling to persist across restarts")]
		public static bool runtime_profiling_persist { get; set; } = false;

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06007FEB RID: 32747 RVA: 0x002D18F8 File Offset: 0x002CFAF8
		// (set) Token: 0x06007FEC RID: 32748 RVA: 0x002D1900 File Offset: 0x002CFB00
		[RconVar(Help = "Record inbound RPC & ConsoleCommands that cause lag spikes")]
		public static bool profiling_lagspikes
		{
			get
			{
				return LagSpikeProfiler.enabled;
			}
			set
			{
				LagSpikeProfiler.enabled = value;
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06007FED RID: 32749 RVA: 0x002D1908 File Offset: 0x002CFB08
		// (set) Token: 0x06007FEE RID: 32750 RVA: 0x002D1910 File Offset: 0x002CFB10
		[RconVar(Help = "Record type of packets inbound/outbound per frame")]
		public static bool profiling_packets
		{
			get
			{
				return PacketProfiler.enabled;
			}
			set
			{
				PacketProfiler.enabled = value;
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06007FEF RID: 32751 RVA: 0x002D1918 File Offset: 0x002CFB18
		// (set) Token: 0x06007FF0 RID: 32752 RVA: 0x002D1924 File Offset: 0x002CFB24
		[RconVar(Help = "0 = off, 1 = stats per frame, 2 = stats per method")]
		public static int profiling_invokes
		{
			get
			{
				return InvokeProfiler.update.mode;
			}
			set
			{
				InvokeProfiler.update.mode = Mathf.Max(0, value);
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06007FF1 RID: 32753 RVA: 0x002D1938 File Offset: 0x002CFB38
		// (set) Token: 0x06007FF2 RID: 32754 RVA: 0x002D1944 File Offset: 0x002CFB44
		[RconVar(Help = "0 = off, 1 = stats per frame, 2 = stats per method")]
		public static int profiling_fixed_invokes
		{
			get
			{
				return InvokeProfiler.fixedUpdate.mode;
			}
			set
			{
				InvokeProfiler.fixedUpdate.mode = Mathf.Max(0, value);
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06007FF3 RID: 32755 RVA: 0x002D1958 File Offset: 0x002CFB58
		// (set) Token: 0x06007FF4 RID: 32756 RVA: 0x002D1960 File Offset: 0x002CFB60
		[RconVar(Help = "0 = off, 1 = spawn/kill, 2 = spawn/kill per entity, 3 = count every '5 min'")]
		public static int profiling_entities
		{
			get
			{
				return EntityProfiler.mode;
			}
			set
			{
				EntityProfiler.mode = Mathf.Max(0, value);
			}
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06007FF5 RID: 32757 RVA: 0x002D1970 File Offset: 0x002CFB70
		// (set) Token: 0x06007FF6 RID: 32758 RVA: 0x002D1980 File Offset: 0x002CFB80
		[RconVar(Help = "How frequently to count all entities across the server")]
		public static int profiling_entity_count_interval
		{
			get
			{
				return (int)EntityProfiler.aggregateEntityCountDelay.TotalSeconds;
			}
			set
			{
				EntityProfiler.aggregateEntityCountDelay = TimeSpan.FromSeconds((double)Mathf.Max(60, value));
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06007FF7 RID: 32759 RVA: 0x002D1998 File Offset: 0x002CFB98
		// (set) Token: 0x06007FF8 RID: 32760 RVA: 0x002D19A0 File Offset: 0x002CFBA0
		[RconVar(Help = "Record execution time of ObjectWorkQueues per frame")]
		public static bool profiling_work_queue
		{
			get
			{
				return WorkQueueProfiler.enabled;
			}
			set
			{
				WorkQueueProfiler.enabled = value;
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06007FF9 RID: 32761 RVA: 0x002D19A8 File Offset: 0x002CFBA8
		// (set) Token: 0x06007FFA RID: 32762 RVA: 0x002D19B0 File Offset: 0x002CFBB0
		[RconVar(Help = "0 = off, 1 = count per frame, 2 = connection attempts, 3 = messages")]
		public static int profiling_rcon
		{
			get
			{
				return RconProfiler.mode;
			}
			set
			{
				RconProfiler.mode = Mathf.Max(0, value);
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06007FFB RID: 32763 RVA: 0x002D19C0 File Offset: 0x002CFBC0
		// (set) Token: 0x06007FFC RID: 32764 RVA: 0x002D19C8 File Offset: 0x002CFBC8
		[RconVar(Help = "Clamp the length of logged RCON messages to prevent the profiler from being flooded with large messages")]
		public static int profiling_rcon_message_length
		{
			get
			{
				return RconProfiler.ClampedMessageLength;
			}
			set
			{
				RconProfiler.ClampedMessageLength = Mathf.Max(64, value);
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06007FFD RID: 32765 RVA: 0x002D19D8 File Offset: 0x002CFBD8
		// (set) Token: 0x06007FFE RID: 32766 RVA: 0x002D19E0 File Offset: 0x002CFBE0
		[RconVar]
		public static int runtime_profiling_interval
		{
			get
			{
				return RuntimeProfiler._profilingInterval;
			}
			set
			{
				RuntimeProfiler._profilingInterval = Mathf.Clamp(value, 60, 1800);
				TimeSpan uploadInterval = TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval);
				RuntimeProfiler.FrameProfilingTable.UploadInterval = uploadInterval;
				RuntimeProfiler.EntityProfilingTable.UploadInterval = uploadInterval;
				RuntimeProfiler.EntityAggregateTable.UploadInterval = uploadInterval;
				RuntimeProfiler.InvokeDetailsTable.UploadInterval = uploadInterval;
				RuntimeProfiler.MethodTable.UploadInterval = uploadInterval;
				RuntimeProfiler.ObjectWorkQueueTable.UploadInterval = uploadInterval;
				RuntimeProfiler.PacketTable.UploadInterval = uploadInterval;
				RuntimeProfiler.LagSpikeTable.UploadInterval = uploadInterval;
				RuntimeProfiler.RconTable.UploadInterval = uploadInterval;
				RuntimeProfiler.RaknetTable.UploadInterval = uploadInterval;
				RuntimeProfiler.PoolTable.UploadInterval = uploadInterval;
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06007FFF RID: 32767 RVA: 0x002D1A84 File Offset: 0x002CFC84
		// (set) Token: 0x06008000 RID: 32768 RVA: 0x002D1A8C File Offset: 0x002CFC8C
		[RconVar(Help = "Should analytics bulk uploaders use pooling")]
		public static bool runtime_profiling_uploader_pooling
		{
			get
			{
				return AzureAnalyticsUploader.UsePooling;
			}
			set
			{
				AzureAnalyticsUploader.UsePooling = value;
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06008001 RID: 32769 RVA: 0x002D1A94 File Offset: 0x002CFC94
		// (set) Token: 0x06008002 RID: 32770 RVA: 0x002D1A9C File Offset: 0x002CFC9C
		[RconVar(Help = "Raknet statistics, 0 = off, 2 = per connection")]
		public static int profiling_ping
		{
			get
			{
				return global::PlayerNetworkingProfiler.level;
			}
			set
			{
				global::PlayerNetworkingProfiler.level = Mathf.Max(0, value);
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06008003 RID: 32771 RVA: 0x002D1AAC File Offset: 0x002CFCAC
		// (set) Token: 0x06008004 RID: 32772 RVA: 0x002D1AB4 File Offset: 0x002CFCB4
		[RconVar(Help = "0 = off, 1 = flush every 5 minutes")]
		public static int runtime_profiling_pooling { get; set; }

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06008005 RID: 32773 RVA: 0x002D1ABC File Offset: 0x002CFCBC
		// (set) Token: 0x06008006 RID: 32774 RVA: 0x002D1ACC File Offset: 0x002CFCCC
		[RconVar(Help = "How often to flush raknet stats per second")]
		public static float profiling_ping_interval
		{
			get
			{
				return (float)global::PlayerNetworkingProfiler.MinFlushInterval.TotalSeconds;
			}
			set
			{
				global::PlayerNetworkingProfiler.MinFlushInterval = TimeSpan.FromSeconds((double)value);
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06008007 RID: 32775 RVA: 0x002D1ADC File Offset: 0x002CFCDC
		// (set) Token: 0x06008008 RID: 32776 RVA: 0x002D1AE4 File Offset: 0x002CFCE4
		[RconVar]
		public static int profiling_ping_per_frame
		{
			get
			{
				return global::PlayerNetworkingProfiler.ConnectionsPerFrame;
			}
			set
			{
				global::PlayerNetworkingProfiler.ConnectionsPerFrame = Mathf.Max(1, value);
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06008009 RID: 32777 RVA: 0x002D1AF4 File Offset: 0x002CFCF4
		// (set) Token: 0x0600800A RID: 32778 RVA: 0x002D1AFC File Offset: 0x002CFCFC
		[RconVar(Help = "How often to flush pooling stats in seconds")]
		public static int runtime_profiling_pool_flush_interval { get; set; } = 300;

		// Token: 0x0600800B RID: 32779 RVA: 0x002D1B04 File Offset: 0x002CFD04
		public static void Disable()
		{
			RuntimeProfiler.runtime_profiling = 0;
		}

		// Token: 0x0600800C RID: 32780 RVA: 0x002D1B0C File Offset: 0x002CFD0C
		private static void Start()
		{
			Analytics.Manager.AddTable(RuntimeProfiler.FrameProfilingTable, Analytics.Manager.AzureBulkUploader);
			Analytics.Manager.AddTable(RuntimeProfiler.EntityProfilingTable, Analytics.Manager.AzureBulkUploader);
			Analytics.Manager.AddTable(RuntimeProfiler.EntityAggregateTable, Analytics.Manager.AzureBulkUploader);
			Analytics.Manager.AddTable(RuntimeProfiler.InvokeDetailsTable, Analytics.Manager.AzureBulkUploader);
			Analytics.Manager.AddTable(RuntimeProfiler.MethodTable, Analytics.Manager.AzureBulkUploader);
			Analytics.Manager.AddTable(RuntimeProfiler.ObjectWorkQueueTable, Analytics.Manager.AzureBulkUploader);
			Analytics.Manager.AddTable(RuntimeProfiler.PacketTable, Analytics.Manager.AzureBulkUploader);
			Analytics.Manager.AddTable(RuntimeProfiler.LagSpikeTable, Analytics.Manager.AzureBulkUploader);
			Analytics.Manager.AddTable(RuntimeProfiler.RconTable, Analytics.Manager.AzureBulkUploader);
			Analytics.Manager.AddTable(RuntimeProfiler.RaknetTable, Analytics.Manager.AzureBulkUploader);
			Analytics.Manager.AddTable(RuntimeProfiler.PoolTable, Analytics.Manager.AzureBulkUploader);
			RuntimeProfiler.ResetAllMeasurements();
		}

		// Token: 0x0600800D RID: 32781 RVA: 0x002D1C34 File Offset: 0x002CFE34
		private static void OnProfilingPresetChanged()
		{
			RuntimeProfiler.profiling_lagspikes = false;
			RuntimeProfiler.profiling_packets = false;
			RuntimeProfiler.profiling_invokes = 0;
			RuntimeProfiler.profiling_fixed_invokes = 0;
			RuntimeProfiler.profiling_entities = 0;
			RuntimeProfiler.profiling_work_queue = false;
			RuntimeProfiler.profiling_rcon = 0;
			if (RuntimeProfiler.profilingPreset >= 1)
			{
				RuntimeProfiler.profiling_entities = 1;
				RuntimeProfiler.profiling_lagspikes = true;
				RuntimeProfiler.profiling_rcon = 1;
				RuntimeProfiler.runtime_profiling_pooling = 1;
			}
			if (RuntimeProfiler.profilingPreset >= 2)
			{
				RuntimeProfiler.profiling_packets = true;
				RuntimeProfiler.profiling_invokes = 2;
				RuntimeProfiler.profiling_fixed_invokes = 2;
				RuntimeProfiler.profiling_entities = 3;
				RuntimeProfiler.profiling_work_queue = true;
				RuntimeProfiler.profiling_rcon = 3;
				RuntimeProfiler.profiling_ping = 2;
			}
		}

		// Token: 0x0600800E RID: 32782 RVA: 0x002D1CC0 File Offset: 0x002CFEC0
		public static void Update()
		{
			if (!global::Bootstrap.bootstrapInitRun)
			{
				return;
			}
			if (RuntimeProfiler.runtime_profiling == 0)
			{
				RuntimeProfiler._init = false;
				return;
			}
			if (string.IsNullOrEmpty(Analytics.BulkUploadConnectionString) && string.IsNullOrEmpty(Analytics.BulkContainerUrl))
			{
				return;
			}
			if (!RuntimeProfiler._init)
			{
				RuntimeProfiler.Start();
				RuntimeProfiler._init = true;
			}
			RuntimeProfiler.EnsureUploadersCreated();
			RuntimeProfiler.CollectLastFrameStats();
		}

		// Token: 0x0600800F RID: 32783 RVA: 0x002D1D18 File Offset: 0x002CFF18
		private static void EnsureUploadersCreated()
		{
			if (RuntimeProfiler.frameProfilingUploader.NeedsCreation())
			{
				if (Analytics.UseV2)
				{
					RuntimeProfiler.frameProfilingUploader = null;
				}
				else
				{
					RuntimeProfiler.frameProfilingUploader = AzureAnalyticsUploader.Create("frame_profiling", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.JSON);
				}
			}
			if (RuntimeProfiler.entityProfilingUploader.NeedsCreation())
			{
				if (Analytics.UseV2)
				{
					RuntimeProfiler.entityProfilingUploader = null;
				}
				else
				{
					RuntimeProfiler.entityProfilingUploader = AzureAnalyticsUploader.Create("entity_profiling", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV);
				}
			}
			if (RuntimeProfiler.entityAggregateUploader.NeedsCreation())
			{
				if (Analytics.UseV2)
				{
					RuntimeProfiler.entityAggregateUploader = null;
				}
				else
				{
					RuntimeProfiler.entityAggregateUploader = AzureAnalyticsUploader.Create("entity_aggregates", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV);
				}
			}
			if (RuntimeProfiler.invokeDetailsUploader.NeedsCreation())
			{
				if (Analytics.UseV2)
				{
					RuntimeProfiler.invokeDetailsUploader = null;
				}
				else
				{
					RuntimeProfiler.invokeDetailsUploader = AzureAnalyticsUploader.Create("invoke_minute_breakdown", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV);
				}
			}
			if (RuntimeProfiler.methodUploader.NeedsCreation())
			{
				if (Analytics.UseV2)
				{
					RuntimeProfiler.methodUploader = null;
				}
				else
				{
					RuntimeProfiler.methodUploader = AzureAnalyticsUploader.Create("unity_methods", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV);
				}
			}
			if (RuntimeProfiler.objectWorkQueueUploader.NeedsCreation())
			{
				if (Analytics.UseV2)
				{
					RuntimeProfiler.objectWorkQueueUploader = null;
				}
				else
				{
					RuntimeProfiler.objectWorkQueueUploader = AzureAnalyticsUploader.Create("object_work_queue", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV);
				}
			}
			if (RuntimeProfiler.packetUploader.NeedsCreation())
			{
				if (Analytics.UseV2)
				{
					RuntimeProfiler.packetUploader = null;
				}
				else
				{
					RuntimeProfiler.packetUploader = AzureAnalyticsUploader.Create("packets_per_type", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV);
				}
			}
			if (RuntimeProfiler.lagSpikeUploader.NeedsCreation())
			{
				if (Analytics.UseV2)
				{
					RuntimeProfiler.lagSpikeUploader = null;
				}
				else
				{
					RuntimeProfiler.lagSpikeUploader = AzureAnalyticsUploader.Create("lag_spikes", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.JSON);
					RuntimeProfiler.lagSpikeUploader.UseJsonDataObject = true;
				}
			}
			if (RuntimeProfiler.rconUploader.NeedsCreation())
			{
				if (Analytics.UseV2)
				{
					RuntimeProfiler.rconUploader = null;
				}
				else
				{
					RuntimeProfiler.rconUploader = AzureAnalyticsUploader.Create("rcon_profiling", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.JSON);
				}
			}
			if (RuntimeProfiler.raknetUploader.NeedsCreation())
			{
				if (Analytics.UseV2)
				{
					RuntimeProfiler.raknetUploader = null;
				}
				else
				{
					RuntimeProfiler.raknetUploader = AzureAnalyticsUploader.Create("raknet", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV);
				}
			}
			if (RuntimeProfiler.poolUploader.NeedsCreation())
			{
				if (Analytics.UseV2)
				{
					RuntimeProfiler.poolUploader = null;
					return;
				}
				RuntimeProfiler.poolUploader = AzureAnalyticsUploader.Create("pool_profiling", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.JSON);
				RuntimeProfiler.poolUploader.UseJsonDataObject = true;
			}
		}

		// Token: 0x06008010 RID: 32784 RVA: 0x002D1F8C File Offset: 0x002D018C
		private static void CollectLastFrameStats()
		{
			RuntimeProfiler.WriteFrameData(UnityEngine.Time.frameCount - 1);
		}

		// Token: 0x06008011 RID: 32785 RVA: 0x002D1F9C File Offset: 0x002D019C
		private static void WriteFrameData(int frameIndex)
		{
			RuntimeProfiler.serializationTimer.Restart();
			RconProfilerStats currentStats = RconProfiler.GetCurrentStats(true);
			DateTime utcNow = DateTime.UtcNow;
			EventRecord eventRecord = EventRecord.New("frame_profiling", true).AddField("frame_index", frameIndex);
			eventRecord.Timestamp = utcNow;
			LagSpikeProfiler.Serialize(RuntimeProfiler.lagSpikeUploader, RuntimeProfiler.LagSpikeTable, frameIndex, utcNow);
			RuntimeProfiler.SerializeCommon(eventRecord, currentStats);
			RuntimeProfiler.SerializeNetworking(eventRecord, frameIndex, utcNow);
			RuntimeProfiler.SerializeInvokes(eventRecord);
			if (DateTime.UtcNow >= RuntimeProfiler.lastInvokeSerialization + TimeSpan.FromSeconds(60.0))
			{
				RuntimeProfiler.SerializeInvokeExecutionTime(InvokeProfiler.update, RuntimeProfiler.invokeDetailsUploader, RuntimeProfiler.InvokeDetailsTable, utcNow, true);
				RuntimeProfiler.SerializeInvokeExecutionTime(InvokeProfiler.fixedUpdate, RuntimeProfiler.invokeDetailsUploader, RuntimeProfiler.InvokeDetailsTable, utcNow, true);
				RuntimeProfiler.lastInvokeSerialization = DateTime.UtcNow;
			}
			RuntimeProfiler.SerializeProfilingSamples(eventRecord);
			EntityProfiler.Serialize(eventRecord, frameIndex, utcNow, RuntimeProfiler.entityProfilingUploader, RuntimeProfiler.EntityProfilingTable);
			EntityProfiler.TrySerializeEntityAggregates(frameIndex, utcNow, RuntimeProfiler.entityAggregateUploader, RuntimeProfiler.EntityAggregateTable);
			WorkQueueProfiler.Serialize(RuntimeProfiler.objectWorkQueueUploader, RuntimeProfiler.ObjectWorkQueueTable, frameIndex, utcNow);
			global::PlayerNetworkingProfiler.Serialize(RuntimeProfiler.raknetUploader, RuntimeProfiler.RaknetTable, frameIndex, utcNow);
			RuntimeProfiler.SerializeRconEvents(RuntimeProfiler.rconUploader, RuntimeProfiler.RconTable, frameIndex, utcNow, currentStats);
			RuntimeProfiler.SerializeMemoryPool(RuntimeProfiler.poolUploader, RuntimeProfiler.PoolTable, frameIndex, utcNow);
			RuntimeProfiler.ResetAllMeasurements();
			Facepunch.Pool.Free<RconProfilerStats>(ref currentStats);
			eventRecord.AddField("serialization_time", RuntimeProfiler.serializationTimer.Elapsed);
			if (Analytics.UseV2)
			{
				RuntimeProfiler.FrameProfilingTable.Append(eventRecord);
				return;
			}
			RuntimeProfiler.frameProfilingUploader.Append(eventRecord);
		}

		// Token: 0x06008012 RID: 32786 RVA: 0x002D210C File Offset: 0x002D030C
		private static void ResetAllMeasurements()
		{
			LagSpikeProfiler.Reset();
			PacketProfiler.Reset();
			InvokeProfiler update = InvokeProfiler.update;
			if (update != null)
			{
				update.Reset();
			}
			InvokeProfiler fixedUpdate = InvokeProfiler.fixedUpdate;
			if (fixedUpdate != null)
			{
				fixedUpdate.Reset();
			}
			EntityProfiler.Reset();
			WorkQueueProfiler.Reset();
			EntityProfiler.Reset();
			RconProfiler.Reset();
		}

		// Token: 0x06008013 RID: 32787 RVA: 0x002D214C File Offset: 0x002D034C
		private static void SerializeCommon(EventRecord record, RconProfilerStats rconStats)
		{
			try
			{
				string hostname = ConVar.Server.hostname;
				global::PerformanceSamplePoint lastFrame = global::PerformanceMetrics.LastFrame;
				record.AddField("server_id", ConVar.Server.server_id).AddField("hostname", hostname).AddField("unity_time", UnityEngine.Time.time).AddField("unity_realtime", UnityEngine.Time.realtimeSinceStartup).AddField("garbage_collects", System.GC.CollectionCount(0)).AddField("ram_get_total_memory", System.GC.GetTotalMemory(false)).AddField("players_connected", global::BasePlayer.activePlayerList.Count).AddField("players_sleeping", global::BasePlayer.sleepingPlayerList.Count).AddField("connection_count", Network.Net.sv.connections.Count).AddField("entity_count", global::BaseNetworkable.serverEntities.Count).AddField("servermgr_update", RuntimeProfiler.ServerMgr_Update).AddField("net_cycle", RuntimeProfiler.Net_Cycle).AddField("physics_sync_time", RuntimeProfiler.Physics_SyncTransforms).AddField("companion_tick", RuntimeProfiler.Companion_Tick).AddField("baseplayer_tick", RuntimeProfiler.BasePlayer_ServerCycle).AddField("fixed_update_scripts", lastFrame.FixedUpdate).AddField("update_scripts", lastFrame.Update).AddField("late_update_scripts", lastFrame.LateUpdate).AddField("physics_update", lastFrame.PhysicsUpdate).AddField("rcon_execution_time", RconProfiler.ExecutionTime).AddField("rcon_new_connections", rconStats.NewConnectionCount).AddField("rcon_failed_connections", rconStats.FailedConnectionCount).AddField("rcon_connection_count", rconStats.ConnectionCount).AddField("rcon_message_count", rconStats.MessageCount).AddField("rcon_messages_length", rconStats.MessageLengthSum).AddField("rcon_errors", rconStats.ErrorCount);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("Failed to serialize common data: " + ex.Message);
			}
		}

		// Token: 0x06008014 RID: 32788 RVA: 0x002D2344 File Offset: 0x002D0544
		private static void SerializeNetworking(EventRecord frameRecord, int frameIndex, DateTime timestamp)
		{
			if (!PacketProfiler.enabled)
			{
				return;
			}
			try
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				for (int i = 0; i < 29; i++)
				{
					int num6 = PacketProfiler.inboundCount[i];
					int num7 = PacketProfiler.inboundBytes[i];
					int num8 = PacketProfiler.outboundCount[i];
					int num9 = PacketProfiler.outboundSum[i];
					int num10 = PacketProfiler.outboundBytes[i];
					num += num6;
					num2 += num7;
					num3 += num8;
					num4 += num9;
					num5 += num10;
					if (num6 > 0 || num8 > 0)
					{
						EventRecord eventRecord = EventRecord.CSV();
						eventRecord.AddField("", frameIndex).AddField("", timestamp).AddField("", PacketProfiler.AnalyticsKeys.MessageType[i]).AddField("", num6).AddField("", num7).AddField("", num8).AddField("", num9).AddField("", num10).AddField("", ConVar.Server.server_id);
						if (Analytics.UseV2)
						{
							RuntimeProfiler.PacketTable.Append(eventRecord);
						}
						else
						{
							RuntimeProfiler.packetUploader.Append(eventRecord);
						}
					}
				}
				frameRecord.AddField("inbound_count_total", num);
				frameRecord.AddField("inbound_bytes_total", num2);
				frameRecord.AddField("outbound_count_total", num3);
				frameRecord.AddField("outbound_sum_total", num4);
				frameRecord.AddField("outbound_bytes_total", num5);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("Failed to serialize networking data: " + ex.Message);
			}
		}

		// Token: 0x06008015 RID: 32789 RVA: 0x002D24F0 File Offset: 0x002D06F0
		private static void SerializeInvokes(EventRecord record)
		{
			try
			{
				if (InvokeProfiler.update.mode != 0)
				{
					record.AddField("invokes_elapsed_time", InvokeProfiler.update.elapsedTime).AddField("invokes_executed", InvokeProfiler.update.executedCount).AddField("invokes_count", InvokeProfiler.update.tickCount).AddField("invokes_added", InvokeProfiler.update.addCount).AddField("invokes_removed", InvokeProfiler.update.deletedCount);
				}
				if (InvokeProfiler.fixedUpdate.mode != 0)
				{
					record.AddField("invokes_fixed_elapsed_time", InvokeProfiler.fixedUpdate.elapsedTime).AddField("invokes_fixed_executed", InvokeProfiler.fixedUpdate.executedCount).AddField("invokes_fixed_count", InvokeProfiler.fixedUpdate.tickCount).AddField("invokes_fixed_added", InvokeProfiler.fixedUpdate.addCount).AddField("invokes_fixed_removed", InvokeProfiler.fixedUpdate.deletedCount);
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("Failed to serialize invoke data: " + ex.Message);
			}
		}

		// Token: 0x06008016 RID: 32790 RVA: 0x002D260C File Offset: 0x002D080C
		private static void SerializeInvokeExecutionTime(InvokeProfiler profiler, AzureAnalyticsUploader uploader, AnalyticsTable table, DateTime timestamp, bool reset = true)
		{
			if (profiler.mode < 2)
			{
				return;
			}
			try
			{
				RuntimeProfiler.invokeExecutionResetTimer.Restart();
				foreach (InvokeTrackingData invokeTrackingData in profiler.trackingDataList)
				{
					if (invokeTrackingData.Calls != 0)
					{
						EventRecord eventRecord = EventRecord.CSV();
						eventRecord.AddField("", timestamp).AddField("", profiler.Name).AddField("", invokeTrackingData.TypeName).AddField("", invokeTrackingData.Key.MethodName).AddField("", invokeTrackingData.ExecutionTime).AddField("", invokeTrackingData.Calls).AddField("", ConVar.Server.server_id);
						if (Analytics.UseV2)
						{
							table.Append(eventRecord);
						}
						else
						{
							uploader.Append(eventRecord);
						}
						if (reset)
						{
							invokeTrackingData.Reset();
						}
					}
				}
				RuntimeProfiler.invokeExecutionResetTimer.Stop();
				EventRecord eventRecord2 = EventRecord.CSV();
				eventRecord2.AddField("", timestamp).AddField("", "Update").AddField("", "RuntimeProfiler").AddField("", "Invoke_Execution_Serialization").AddField("", RuntimeProfiler.invokeExecutionResetTimer.Elapsed).AddField("", 1).AddField("", ConVar.Server.server_id);
				if (Analytics.UseV2)
				{
					table.Append(eventRecord2);
				}
				else
				{
					uploader.Append(eventRecord2);
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("Failed to serialize '" + profiler.Name + "' invoke execution time: " + ex.Message);
			}
		}

		// Token: 0x06008017 RID: 32791 RVA: 0x002D27F0 File Offset: 0x002D09F0
		private static void SerializeProfilingSamples(EventRecord record)
		{
			try
			{
				foreach (RustProfilerRecorder rustProfilerRecorder in RuntimeProfiler.recorders)
				{
					string columnName = rustProfilerRecorder.ColumnName;
					ProfilerRecorder recorder = rustProfilerRecorder.Recorder;
					record.AddField(columnName, recorder.LastValue);
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("Failed to serialize profiling samples: " + ex.Message);
			}
		}

		// Token: 0x06008018 RID: 32792 RVA: 0x002D287C File Offset: 0x002D0A7C
		private static void SerializeRconEvents(AzureAnalyticsUploader uploader, AnalyticsTable table, int frameIndex, DateTime timestamp, RconProfilerStats rconStats)
		{
			foreach (RconConnectionAttempt rconConnectionAttempt in rconStats.ConnectionAttempts)
			{
				EventRecord record = RuntimeProfiler.CreatePoint("rcon_connection_attempt", frameIndex, timestamp).AddField("ip", rconConnectionAttempt.IP).AddField("port", rconConnectionAttempt.Port).AddField("connection_id", rconConnectionAttempt.ConnectionId).AddField("password", rconConnectionAttempt.PasswordAttempt).AddField("success", rconConnectionAttempt.Success);
				if (Analytics.UseV2)
				{
					table.Append(record);
				}
				else
				{
					uploader.Append(record);
				}
			}
			foreach (RconMessageStats rconMessageStats in rconStats.Messages)
			{
				EventRecord record2 = RuntimeProfiler.CreatePoint("rcon_message", frameIndex, timestamp).AddField("ip", rconMessageStats.IP).AddField("port", rconMessageStats.Port).AddField("connection_id", rconMessageStats.ConnectionId).AddField("message", rconMessageStats.Message).AddField("message_length", rconMessageStats.MessageLength);
				if (Analytics.UseV2)
				{
					table.Append(record2);
				}
				else
				{
					uploader.Append(record2);
				}
			}
			foreach (RconDisconnects rconDisconnects in rconStats.Disconnects)
			{
				EventRecord record3 = RuntimeProfiler.CreatePoint("rcon_disconnect", frameIndex, timestamp).AddField("ip", rconDisconnects.IP).AddField("port", rconDisconnects.Port).AddField("connection_id", rconDisconnects.ConnectionId);
				if (Analytics.UseV2)
				{
					table.Append(record3);
				}
				else
				{
					uploader.Append(record3);
				}
			}
		}

		// Token: 0x06008019 RID: 32793 RVA: 0x002D2A98 File Offset: 0x002D0C98
		private static void SerializeMemoryPool(AzureAnalyticsUploader uploader, AnalyticsTable table, int frameIndex, DateTime timestamp)
		{
			if (RuntimeProfiler.runtime_profiling_pooling == 0)
			{
				return;
			}
			if (timestamp > RuntimeProfiler.nextPoolFlush)
			{
				RuntimeProfiler.nextPoolFlush = timestamp.AddSeconds((double)RuntimeProfiler.runtime_profiling_pool_flush_interval);
				foreach (KeyValuePair<Type, Facepunch.Pool.IPoolCollection> keyValuePair in Facepunch.Pool.Directory)
				{
					Facepunch.Pool.IPoolCollection value = keyValuePair.Value;
					string name = global::TypeNameCache.GetName(keyValuePair.Key);
					EventRecord record = RuntimeProfiler.CreatePoint("pool_facepunch", frameIndex, timestamp).AddField("type_name", name).AddField("capacity", value.ItemsCapacity).AddField("stack", value.ItemsInStack).AddField("used", value.ItemsInUse).AddField("created", value.ItemsCreated).AddField("taken", value.ItemsTaken).AddField("spilled", value.ItemsSpilled).AddField("max_used", value.MaxItemsInUse);
					if (Analytics.UseV2)
					{
						table.Append(record);
					}
					else
					{
						uploader.Append(record);
					}
				}
				ArrayPool<byte> arrayPool = BaseNetwork.ArrayPool;
				ConcurrentQueue<byte[]>[] buffer = arrayPool.GetBuffer();
				for (int i = 0; i < buffer.Length; i++)
				{
					ConcurrentQueue<byte[]> concurrentQueue = buffer[i];
					EventRecord record2 = RuntimeProfiler.CreatePoint("pool_networking", frameIndex, timestamp).AddField("size", arrayPool.IndexToSize(i)).AddField("amount", concurrentQueue.Count);
					if (Analytics.UseV2)
					{
						table.Append(record2);
					}
					else
					{
						uploader.Append(record2);
					}
				}
				return;
			}
		}

		// Token: 0x0600801A RID: 32794 RVA: 0x002D2C40 File Offset: 0x002D0E40
		private static EventRecord CreatePoint(string type, int frameIndex, DateTime timestamp)
		{
			return EventRecord.New(type, true).AddField("frame_index", frameIndex).SetTimestamp(timestamp).AddField("server_id", ConVar.Server.server_id);
		}

		// Token: 0x04007A17 RID: 31255
		private static int profilingPreset = 0;

		// Token: 0x04007A19 RID: 31257
		private static int _profilingInterval = 60;

		// Token: 0x04007A1C RID: 31260
		private static bool _init = false;

		// Token: 0x04007A1D RID: 31261
		private static Stopwatch serializationTimer = new Stopwatch();

		// Token: 0x04007A1E RID: 31262
		private static AzureAnalyticsUploader frameProfilingUploader;

		// Token: 0x04007A1F RID: 31263
		private static AzureAnalyticsUploader entityProfilingUploader;

		// Token: 0x04007A20 RID: 31264
		private static AzureAnalyticsUploader entityAggregateUploader;

		// Token: 0x04007A21 RID: 31265
		private static AzureAnalyticsUploader invokeDetailsUploader;

		// Token: 0x04007A22 RID: 31266
		private static AzureAnalyticsUploader methodUploader;

		// Token: 0x04007A23 RID: 31267
		private static AzureAnalyticsUploader objectWorkQueueUploader;

		// Token: 0x04007A24 RID: 31268
		private static AzureAnalyticsUploader packetUploader;

		// Token: 0x04007A25 RID: 31269
		private static AzureAnalyticsUploader lagSpikeUploader;

		// Token: 0x04007A26 RID: 31270
		private static AzureAnalyticsUploader rconUploader;

		// Token: 0x04007A27 RID: 31271
		private static AzureAnalyticsUploader raknetUploader;

		// Token: 0x04007A28 RID: 31272
		private static AzureAnalyticsUploader poolUploader;

		// Token: 0x04007A29 RID: 31273
		public static AnalyticsTable FrameProfilingTable = new AnalyticsTable("frame_profiling", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.JSON, false);

		// Token: 0x04007A2A RID: 31274
		public static AnalyticsTable EntityProfilingTable = new AnalyticsTable("entity_profiling", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV, false);

		// Token: 0x04007A2B RID: 31275
		public static AnalyticsTable EntityAggregateTable = new AnalyticsTable("entity_aggregates", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV, false);

		// Token: 0x04007A2C RID: 31276
		public static AnalyticsTable InvokeDetailsTable = new AnalyticsTable("invoke_minute_breakdown", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV, false);

		// Token: 0x04007A2D RID: 31277
		public static AnalyticsTable MethodTable = new AnalyticsTable("unity_methods", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV, false);

		// Token: 0x04007A2E RID: 31278
		public static AnalyticsTable ObjectWorkQueueTable = new AnalyticsTable("object_work_queue", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV, false);

		// Token: 0x04007A2F RID: 31279
		public static AnalyticsTable PacketTable = new AnalyticsTable("packets_per_type", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV, false);

		// Token: 0x04007A30 RID: 31280
		public static AnalyticsTable LagSpikeTable = new AnalyticsTable("lag_spikes", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.JSON, true);

		// Token: 0x04007A31 RID: 31281
		public static AnalyticsTable RconTable = new AnalyticsTable("rcon_profiling", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.JSON, false);

		// Token: 0x04007A32 RID: 31282
		public static AnalyticsTable RaknetTable = new AnalyticsTable("raknet", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.CSV, false);

		// Token: 0x04007A33 RID: 31283
		public static AnalyticsTable PoolTable = new AnalyticsTable("pool_profiling", TimeSpan.FromSeconds((double)RuntimeProfiler.runtime_profiling_interval), AnalyticsDocumentMode.JSON, true);

		// Token: 0x04007A34 RID: 31284
		public static TimeSpan ServerMgr_Update;

		// Token: 0x04007A35 RID: 31285
		public static TimeSpan Net_Cycle;

		// Token: 0x04007A36 RID: 31286
		public static TimeSpan Physics_SyncTransforms;

		// Token: 0x04007A37 RID: 31287
		public static TimeSpan Companion_Tick;

		// Token: 0x04007A38 RID: 31288
		public static TimeSpan BasePlayer_ServerCycle;

		// Token: 0x04007A39 RID: 31289
		private static DateTime nextPoolFlush;

		// Token: 0x04007A3A RID: 31290
		private static DateTime lastInvokeSerialization = DateTime.UtcNow;

		// Token: 0x04007A3B RID: 31291
		private static readonly ProfilerRecorderOptions PhysicsRecorderOptions = ProfilerRecorderOptions.WrapAroundWhenCapacityReached;

		// Token: 0x04007A3C RID: 31292
		private static readonly List<RustProfilerRecorder> recorders = new List<RustProfilerRecorder>
		{
			new RustProfilerRecorder("cpu_total", ProfilerCategory.Scripts, "CPU Total Frame Time", 1, ProfilerRecorderOptions.Default),
			new RustProfilerRecorder("main_thread", ProfilerCategory.Scripts, "CPU Main Thread Frame Time", 1, ProfilerRecorderOptions.Default),
			new RustProfilerRecorder("gc_collect_time", ProfilerCategory.Memory, "GC.Collect", 1, ProfilerRecorderOptions.Default),
			new RustProfilerRecorder("player_loop", RuntimeProfiler.ProfilerCategories.PlayerLoop, "PlayerLoop", 1, ProfilerRecorderOptions.Default),
			new RustProfilerRecorder("wait_for_target_fps", RuntimeProfiler.ProfilerCategories.VSync, "WaitForTargetFPS", 1, ProfilerRecorderOptions.Default),
			new RustProfilerRecorder("ram_app_resident", ProfilerCategory.Memory, "App Resident Memory", 1, ProfilerRecorderOptions.Default),
			new RustProfilerRecorder("ram_total_used", ProfilerCategory.Memory, "Total Used Memory", 1, ProfilerRecorderOptions.Default),
			new RustProfilerRecorder("ram_gc_used", ProfilerCategory.Memory, "GC Used Memory", 1, ProfilerRecorderOptions.Default),
			new RustProfilerRecorder("gc_alloc_bytes", ProfilerCategory.Memory, "GC Allocated In Frame", 1, ProfilerRecorderOptions.Default),
			new RustProfilerRecorder("gc_alloc_count", ProfilerCategory.Memory, "GC Allocation In Frame Count", 1, ProfilerRecorderOptions.Default),
			new RustProfilerRecorder("active_dynamic_bodies", ProfilerCategory.Physics, "ctive Dynamic Bodies", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("active_kinematic_bodies", ProfilerCategory.Physics, "Active Kinematic Bodies", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("static_colliders", ProfilerCategory.Physics, "Static Colliders", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("dynamic_bodies", ProfilerCategory.Physics, "Dynamic Bodies", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("articulation_bodies", ProfilerCategory.Physics, "Articulation Bodies", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("active_constraints", ProfilerCategory.Physics, "Active Constraints", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("overlaps", ProfilerCategory.Physics, "Overlaps", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("discreet_overlaps", ProfilerCategory.Physics, "Discreet Overlaps", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("continuous_overlaps", ProfilerCategory.Physics, "Continuous Overlaps", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("modified_overlaps", ProfilerCategory.Physics, "Modified Overlaps", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("trigger_overlaps", ProfilerCategory.Physics, "Trigger Overlaps", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("colliders_synced", ProfilerCategory.Physics, "Colliders Synced", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("rigidbodies_synced", ProfilerCategory.Physics, "Rigidbodies Synced", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("physics_queries", ProfilerCategory.Physics, "Physics Queries", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("broadphase_adds_removes", ProfilerCategory.Physics, "Broadphase Adds/Removes", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("broadphase_adds", ProfilerCategory.Physics, "Broadphase Adds", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("broadphase_removes", ProfilerCategory.Physics, "Broadphase Removes", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("narrowphase_touches", ProfilerCategory.Physics, "Narrowphase Touches", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("narrowphase_new_touches", ProfilerCategory.Physics, "Narrowphase New Touches", 1, RuntimeProfiler.PhysicsRecorderOptions),
			new RustProfilerRecorder("narrowphase_lost_touches", ProfilerCategory.Physics, "Narrowphase Lost Touches", 1, RuntimeProfiler.PhysicsRecorderOptions)
		};

		// Token: 0x04007A3D RID: 31293
		private static Stopwatch invokeExecutionResetTimer = new Stopwatch();

		// Token: 0x0200164F RID: 5711
		private static class ProfilerCategories
		{
			// Token: 0x04007A3E RID: 31294
			public static readonly ProfilerCategory VSync = new ProfilerCategory("VSync");

			// Token: 0x04007A3F RID: 31295
			public static readonly ProfilerCategory PlayerLoop = new ProfilerCategory("PlayerLoop");
		}
	}
}
