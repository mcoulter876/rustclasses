using System;
using System.Collections.Generic;
using ConVar;
using Facepunch.Extend;
using Network;
using UnityEngine;

namespace Facepunch.Rust.Profiling
{
	// Token: 0x0200164D RID: 5709
	public static class LagSpikeProfiler
	{
		// Token: 0x06007FD2 RID: 32722 RVA: 0x002D1478 File Offset: 0x002CF678
		public static void Serialize(AzureAnalyticsUploader uploader, AnalyticsTable table, int frameIndex, DateTime timestamp)
		{
			try
			{
				if (LagSpikeProfiler.enabled)
				{
					foreach (EventRecord eventRecord in LagSpikeProfiler.pendingEvents)
					{
						eventRecord.Timestamp = timestamp;
						eventRecord.AddField("frame_index", frameIndex);
						if (Analytics.UseV2)
						{
							table.Append(eventRecord);
						}
						else
						{
							uploader.Append(eventRecord);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to serialize lag spikes: " + ex.Message);
			}
		}

		// Token: 0x06007FD3 RID: 32723 RVA: 0x002D151C File Offset: 0x002CF71C
		public static void Reset()
		{
			LagSpikeProfiler.pendingEvents.Clear();
		}

		// Token: 0x06007FD4 RID: 32724 RVA: 0x002D1528 File Offset: 0x002CF728
		private static void AddPendingRecord(EventRecord record)
		{
			LagSpikeProfiler.pendingEvents.Add(record);
			if (LagSpikeProfiler.pendingEvents.Count > 5000)
			{
				Facepunch.Pool.Free<EventRecord>(ref record);
			}
		}

		// Token: 0x06007FD5 RID: 32725 RVA: 0x002D1550 File Offset: 0x002CF750
		public static void RPC(TimeSpan time, Message packet, global::BaseEntity entity, uint rpcId)
		{
			if (!LagSpikeProfiler.enabled)
			{
				return;
			}
			string value = global::StringPool.Get(rpcId);
			EventRecord eventRecord = LagSpikeProfiler.CreateRecord(time, "rpc").AddField("entity", entity).AddField("rpc", value);
			string key = "connection_user";
			ulong? num;
			if (packet == null)
			{
				num = null;
			}
			else
			{
				Connection connection = packet.connection;
				num = ((connection != null) ? new ulong?(connection.userid) : null);
			}
			ulong? num2 = num;
			LagSpikeProfiler.AddPendingRecord(eventRecord.AddField(key, num2.GetValueOrDefault()));
		}

		// Token: 0x06007FD6 RID: 32726 RVA: 0x002D15D4 File Offset: 0x002CF7D4
		public static void ConsoleCommand(TimeSpan time, Message packet, string command)
		{
			if (!LagSpikeProfiler.enabled)
			{
				return;
			}
			string value = command.Truncate(4096, null);
			EventRecord eventRecord = LagSpikeProfiler.CreateRecord(time, "console_command").AddField("command", value).AddField("command_length", command.Length);
			string key = "connection_user";
			ulong? num;
			if (packet == null)
			{
				num = null;
			}
			else
			{
				Connection connection = packet.connection;
				num = ((connection != null) ? new ulong?(connection.userid) : null);
			}
			ulong? num2 = num;
			LagSpikeProfiler.AddPendingRecord(eventRecord.AddField(key, num2.GetValueOrDefault()));
		}

		// Token: 0x06007FD7 RID: 32727 RVA: 0x002D1660 File Offset: 0x002CF860
		public static void RconCommand(TimeSpan time, string command)
		{
			if (!LagSpikeProfiler.enabled)
			{
				return;
			}
			string value = command.Truncate(4096, null);
			LagSpikeProfiler.AddPendingRecord(LagSpikeProfiler.CreateRecord(time, "console_command").AddField("command", value).AddField("command_length", command.Length));
		}

		// Token: 0x06007FD8 RID: 32728 RVA: 0x002D16B0 File Offset: 0x002CF8B0
		private static EventRecord CreateRecord(TimeSpan duration, string reason)
		{
			return EventRecord.New("lag_spike", true).AddField("duration", duration).AddField("reason", reason).AddField("server_id", ConVar.Server.server_id);
		}

		// Token: 0x04007A12 RID: 31250
		public static bool enabled = false;

		// Token: 0x04007A13 RID: 31251
		private static List<EventRecord> pendingEvents = new List<EventRecord>();
	}
}
