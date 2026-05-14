using System;
using ConVar;
using UnityEngine;

namespace Facepunch.Rust.Profiling
{
	// Token: 0x02001654 RID: 5716
	public static class WorkQueueProfiler
	{
		// Token: 0x06008027 RID: 32807 RVA: 0x002D34A4 File Offset: 0x002D16A4
		public static void Serialize(AzureAnalyticsUploader uploader, AnalyticsTable table, int frameIndex, DateTime timestamp)
		{
			if (!WorkQueueProfiler.enabled)
			{
				return;
			}
			try
			{
				foreach (ObjectWorkQueue objectWorkQueue in ObjectWorkQueue.All)
				{
					if (objectWorkQueue.LastProcessedCount != 0)
					{
						EventRecord eventRecord = EventRecord.CSV();
						eventRecord.AddField("", frameIndex).AddField("", timestamp).AddField("", objectWorkQueue.Name).AddField("", objectWorkQueue.LastQueueLength).AddField("", objectWorkQueue.LastExecutionTime).AddField("", objectWorkQueue.LastProcessedCount).AddField("", ConVar.Server.server_id);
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
				foreach (PersistentObjectWorkQueue persistentObjectWorkQueue in PersistentObjectWorkQueue.All)
				{
					if (persistentObjectWorkQueue.ListLength != 0)
					{
						EventRecord eventRecord2 = EventRecord.CSV();
						eventRecord2.AddField("", frameIndex).AddField("", timestamp).AddField("", persistentObjectWorkQueue.Name).AddField("", persistentObjectWorkQueue.ListLength).AddField("", persistentObjectWorkQueue.LastExecutionTime).AddField("", persistentObjectWorkQueue.LastProcessedCount).AddField("", ConVar.Server.server_id);
						if (Analytics.UseV2)
						{
							table.Append(eventRecord2);
						}
						else
						{
							uploader.Append(eventRecord2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to serialize work queues: " + ex.Message);
			}
		}

		// Token: 0x06008028 RID: 32808 RVA: 0x002D36B4 File Offset: 0x002D18B4
		public static void Reset()
		{
		}

		// Token: 0x04007A48 RID: 31304
		public static bool enabled;
	}
}
