using System;
using ConVar;
using Facepunch.Network.Raknet;
using Facepunch.Rust;
using Network;

// Token: 0x02000553 RID: 1363
public static class PlayerNetworkingProfiler
{
	// Token: 0x06003E24 RID: 15908 RVA: 0x0017A334 File Offset: 0x00178534
	public static void Serialize(Facepunch.Rust.AzureAnalyticsUploader uploader, Facepunch.Rust.AnalyticsTable table, int frameIndex, DateTime timestamp)
	{
		if (global::PlayerNetworkingProfiler.level == 0)
		{
			return;
		}
		if (global::PlayerNetworkingProfiler.currentIndex >= Network.Net.sv.connections.Count)
		{
			if (global::PlayerNetworkingProfiler.flushCooldown > DateTime.UtcNow)
			{
				return;
			}
			global::PlayerNetworkingProfiler.flushCooldown = DateTime.UtcNow + global::PlayerNetworkingProfiler.MinFlushInterval;
			global::PlayerNetworkingProfiler.currentIndex = 0;
		}
		Facepunch.Network.Raknet.Server server = Network.Net.sv as Facepunch.Network.Raknet.Server;
		if (server != null)
		{
			global::PlayerNetworkingProfiler.SerializeRaknet(uploader, table, frameIndex, timestamp, server);
		}
	}

	// Token: 0x06003E25 RID: 15909 RVA: 0x0017A3A4 File Offset: 0x001785A4
	private unsafe static void SerializeRaknet(Facepunch.Rust.AzureAnalyticsUploader uploader, Facepunch.Rust.AnalyticsTable table, int frameIndex, DateTime timestamp, Facepunch.Network.Raknet.Server server)
	{
		int num = Math.Min(server.connections.Count, global::PlayerNetworkingProfiler.currentIndex + global::PlayerNetworkingProfiler.ConnectionsPerFrame);
		while (global::PlayerNetworkingProfiler.currentIndex < num)
		{
			Connection connection = server.connections[global::PlayerNetworkingProfiler.currentIndex];
			Native.RaknetStats raknetStats;
			if (server.TryGetConnectionStats(connection, out raknetStats))
			{
				string ipaddress = connection.ipaddress;
				string value = ipaddress.Split(':', StringSplitOptions.None)[0];
				string value2 = ipaddress.Split(':', StringSplitOptions.None)[1];
				int latestPing = server.GetLatestPing(connection);
				Facepunch.Rust.EventRecord eventRecord = Facepunch.Rust.EventRecord.CSV().AddField("", timestamp).AddField("", frameIndex).AddField("", ConVar.Server.server_id).AddField("", connection.guid).AddField("", connection.userid).AddField("", value).AddField("", value2).AddField("", latestPing).AddField("", raknetStats.connectionStartTime).AddField("", raknetStats.isLimitedByCongestionControl).AddField("", raknetStats.isLimitedByOutgoingBandwidthLimit).AddField("", raknetStats.BPSLimitByCongestionControl).AddField("", raknetStats.BPSLimitByOutgoingBandwidthLimit).AddField("", raknetStats.messagesInResendBuffer).AddField("", raknetStats.bytesInResendBuffer).AddField("", raknetStats.packetlossLastSecond).AddField("", raknetStats.packetlossTotal);
				for (int i = 0; i < 4; i++)
				{
					eventRecord.AddField("", (ulong)(*(ref raknetStats.bytesInSendBuffer.FixedElementField + (IntPtr)i * 8)));
				}
				for (int j = 0; j < 4; j++)
				{
					eventRecord.AddField("", (ulong)(*(ref raknetStats.messageInSendBuffer.FixedElementField + (IntPtr)j * 4)));
				}
				eventRecord.AddField("", raknetStats.runningTotal.FixedElementField);
				eventRecord.AddField("", *(ref raknetStats.runningTotal.FixedElementField + 8));
				eventRecord.AddField("", *(ref raknetStats.runningTotal.FixedElementField + (IntPtr)2 * 8));
				eventRecord.AddField("", *(ref raknetStats.runningTotal.FixedElementField + (IntPtr)3 * 8));
				eventRecord.AddField("", *(ref raknetStats.runningTotal.FixedElementField + (IntPtr)4 * 8));
				eventRecord.AddField("", *(ref raknetStats.runningTotal.FixedElementField + (IntPtr)5 * 8));
				eventRecord.AddField("", *(ref raknetStats.runningTotal.FixedElementField + (IntPtr)6 * 8));
				if (Facepunch.Rust.Analytics.UseV2)
				{
					table.Append(eventRecord);
				}
				else
				{
					uploader.Append(eventRecord);
				}
			}
			global::PlayerNetworkingProfiler.currentIndex++;
		}
	}

	// Token: 0x040028E1 RID: 10465
	public static int level = 0;

	// Token: 0x040028E2 RID: 10466
	public static TimeSpan MinFlushInterval = TimeSpan.FromSeconds(1.0);

	// Token: 0x040028E3 RID: 10467
	public static int ConnectionsPerFrame = 30;

	// Token: 0x040028E4 RID: 10468
	private static int currentIndex;

	// Token: 0x040028E5 RID: 10469
	private static DateTime flushCooldown;
}
