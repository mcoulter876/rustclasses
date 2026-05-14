using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Rust;
using UnityEngine;

namespace Facepunch.Rust.Profiling
{
	// Token: 0x0200164B RID: 5707
	public static class EntityProfiler
	{
		// Token: 0x06007FCA RID: 32714 RVA: 0x002D10D4 File Offset: 0x002CF2D4
		public static void OnSpawned(global::BaseNetworkable entity)
		{
			EntityProfiler.EntityCounter entityCounter;
			if (!EntityProfiler.counts.TryGetValue(entity.prefabID, out entityCounter))
			{
				entityCounter = new EntityProfiler.EntityCounter(entity.ShortPrefabName);
				EntityProfiler.counts[entity.prefabID] = entityCounter;
			}
			if (!entityCounter.queued)
			{
				EntityProfiler.list.Add(entityCounter);
				entityCounter.queued = true;
			}
			entityCounter.spawned++;
			entityCounter.count++;
		}

		// Token: 0x06007FCB RID: 32715 RVA: 0x002D1148 File Offset: 0x002CF348
		public static void OnKilled(global::BaseNetworkable entity)
		{
			EntityProfiler.EntityCounter entityCounter;
			if (!EntityProfiler.counts.TryGetValue(entity.prefabID, out entityCounter))
			{
				entityCounter = new EntityProfiler.EntityCounter(entity.ShortPrefabName);
				EntityProfiler.counts[entity.prefabID] = entityCounter;
			}
			if (!entityCounter.queued)
			{
				EntityProfiler.list.Add(entityCounter);
				entityCounter.queued = true;
			}
			entityCounter.killed++;
			entityCounter.count--;
		}

		// Token: 0x06007FCC RID: 32716 RVA: 0x002D11BC File Offset: 0x002CF3BC
		public static void Reset()
		{
			EntityProfiler.killed = 0;
			EntityProfiler.spawned = 0;
			foreach (EntityProfiler.EntityCounter entityCounter in EntityProfiler.list)
			{
				entityCounter.Reset();
			}
			EntityProfiler.list.Clear();
		}

		// Token: 0x06007FCD RID: 32717 RVA: 0x002D1224 File Offset: 0x002CF424
		public static void TrySerializeEntityAggregates(int frameIndex, DateTime timestamp, AzureAnalyticsUploader uploader, AnalyticsTable table)
		{
			if (EntityProfiler.mode < 3)
			{
				return;
			}
			if (Rust.Application.isLoadingSave)
			{
				return;
			}
			if (EntityProfiler.aggregateEntityCountCooldown > DateTime.UtcNow)
			{
				return;
			}
			EntityProfiler.aggregateEntityCountCooldown = DateTime.UtcNow + EntityProfiler.aggregateEntityCountDelay;
			foreach (EntityProfiler.EntityCounter entityCounter in EntityProfiler.counts.Values)
			{
				EventRecord eventRecord = EventRecord.CSV();
				eventRecord.AddField("", timestamp).AddField("", ConVar.Server.server_id).AddField("", frameIndex).AddField("", entityCounter.Name).AddField("", entityCounter.count);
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

		// Token: 0x06007FCE RID: 32718 RVA: 0x002D1310 File Offset: 0x002CF510
		public static void Serialize(EventRecord record, int frameIndex, DateTime timestamp, AzureAnalyticsUploader uploader, AnalyticsTable table)
		{
			if (EntityProfiler.mode == 0)
			{
				return;
			}
			try
			{
				record.AddField("entities_spawned", EntityProfiler.spawned);
				record.AddField("entities_killed", EntityProfiler.killed);
				if (EntityProfiler.mode >= 3)
				{
					foreach (EntityProfiler.EntityCounter entityCounter in EntityProfiler.list)
					{
						EventRecord eventRecord = EventRecord.CSV();
						eventRecord.AddField("", timestamp).AddField("", ConVar.Server.server_id).AddField("", frameIndex).AddField("", entityCounter.Name).AddField("", entityCounter.spawned).AddField("", entityCounter.killed);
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
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		// Token: 0x04007A06 RID: 31238
		public static int mode = 0;

		// Token: 0x04007A07 RID: 31239
		public static TimeSpan aggregateEntityCountDelay = TimeSpan.FromSeconds(300.0);

		// Token: 0x04007A08 RID: 31240
		public static int spawned;

		// Token: 0x04007A09 RID: 31241
		public static int killed;

		// Token: 0x04007A0A RID: 31242
		public static Dictionary<uint, EntityProfiler.EntityCounter> counts = new Dictionary<uint, EntityProfiler.EntityCounter>();

		// Token: 0x04007A0B RID: 31243
		public static List<EntityProfiler.EntityCounter> list = new List<EntityProfiler.EntityCounter>();

		// Token: 0x04007A0C RID: 31244
		private static DateTime aggregateEntityCountCooldown;

		// Token: 0x0200164C RID: 5708
		public class EntityCounter
		{
			// Token: 0x06007FD0 RID: 32720 RVA: 0x002D1450 File Offset: 0x002CF650
			public EntityCounter(string name)
			{
				this.Name = name;
			}

			// Token: 0x06007FD1 RID: 32721 RVA: 0x002D1460 File Offset: 0x002CF660
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void Reset()
			{
				this.spawned = 0;
				this.killed = 0;
				this.queued = false;
			}

			// Token: 0x04007A0D RID: 31245
			public string Name;

			// Token: 0x04007A0E RID: 31246
			public int count;

			// Token: 0x04007A0F RID: 31247
			public int spawned;

			// Token: 0x04007A10 RID: 31248
			public int killed;

			// Token: 0x04007A11 RID: 31249
			public bool queued;
		}
	}
}
