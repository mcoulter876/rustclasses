using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ConVar;
using Cysharp.Text;
using Epic.OnlineServices;
using Epic.OnlineServices.Version;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;

namespace Facepunch.Rust
{
	// Token: 0x0200160D RID: 5645
	public static class Analytics
	{
		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06007DD4 RID: 32212 RVA: 0x002C598C File Offset: 0x002C3B8C
		// (set) Token: 0x06007DD5 RID: 32213 RVA: 0x002C5994 File Offset: 0x002C3B94
		public static string ClientAnalyticsUrl { get; set; } = "https://rust-api.facepunch.com/api/public/analytics/rust/client";

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06007DD6 RID: 32214 RVA: 0x002C599C File Offset: 0x002C3B9C
		// (set) Token: 0x06007DD7 RID: 32215 RVA: 0x002C59A4 File Offset: 0x002C3BA4
		[RconVar(Name = "server_analytics_url")]
		public static string ServerAnalyticsUrl { get; set; } = "https://rust-api.facepunch.com/api/public/analytics/rust/server";

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06007DD8 RID: 32216 RVA: 0x002C59AC File Offset: 0x002C3BAC
		// (set) Token: 0x06007DD9 RID: 32217 RVA: 0x002C59B4 File Offset: 0x002C3BB4
		[RconVar(Name = "analytics_header", Saved = true, Help = "Header key of secret when uploading analytics")]
		public static string AnalyticsHeader { get; set; } = "X-API-KEY";

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06007DDA RID: 32218 RVA: 0x002C59BC File Offset: 0x002C3BBC
		// (set) Token: 0x06007DDB RID: 32219 RVA: 0x002C59C4 File Offset: 0x002C3BC4
		[RconVar(Name = "analytics_secret", Saved = true, Help = "Header secret value when uploading analytics")]
		public static string AnalyticsSecret { get; set; } = "";

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06007DDC RID: 32220 RVA: 0x002C59CC File Offset: 0x002C3BCC
		// (set) Token: 0x06007DDD RID: 32221 RVA: 0x002C59D4 File Offset: 0x002C3BD4
		public static string AnalyticsPublicKey { get; set; } = "pub878ABLezSB6onshSwBCRGYDCpEI";

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06007DDE RID: 32222 RVA: 0x002C59DC File Offset: 0x002C3BDC
		// (set) Token: 0x06007DDF RID: 32223 RVA: 0x002C59E4 File Offset: 0x002C3BE4
		[RconVar(Name = "analytics_bulk_upload_url", Saved = true, Help = "Azure blob container url + SAS token, enables a more efficient upload method")]
		public static string BulkUploadConnectionString { get; set; }

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06007DE0 RID: 32224 RVA: 0x002C59EC File Offset: 0x002C3BEC
		// (set) Token: 0x06007DE1 RID: 32225 RVA: 0x002C59F4 File Offset: 0x002C3BF4
		[RconVar(Name = "analytics_bulk_container_url", Saved = true, Help = "Azure blob container url for use with client secret authentication")]
		public static string BulkContainerUrl { get; set; }

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06007DE2 RID: 32226 RVA: 0x002C59FC File Offset: 0x002C3BFC
		// (set) Token: 0x06007DE3 RID: 32227 RVA: 0x002C5A04 File Offset: 0x002C3C04
		[RconVar(Name = "azure_tenant_id", Saved = true, Help = "Azure tenant id for authentication")]
		public static string AzureTenantId { get; set; }

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06007DE4 RID: 32228 RVA: 0x002C5A0C File Offset: 0x002C3C0C
		// (set) Token: 0x06007DE5 RID: 32229 RVA: 0x002C5A14 File Offset: 0x002C3C14
		[RconVar(Name = "azure_client_id", Saved = true, Help = "Azure client id for authentication")]
		public static string AzureClientId { get; set; }

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06007DE6 RID: 32230 RVA: 0x002C5A1C File Offset: 0x002C3C1C
		// (set) Token: 0x06007DE7 RID: 32231 RVA: 0x002C5A24 File Offset: 0x002C3C24
		[RconVar(Name = "azure_client_secret", Saved = true, Help = "Azure client secret for authentication")]
		public static string AzureClientSecret { get; set; }

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06007DE8 RID: 32232 RVA: 0x002C5A2C File Offset: 0x002C3C2C
		// (set) Token: 0x06007DE9 RID: 32233 RVA: 0x002C5A34 File Offset: 0x002C3C34
		[RconVar(Name = "performance_analytics", Saved = true, Help = "Toggle to turn off server performance collection")]
		public static bool ServerPerformanceConVar { get; set; } = true;

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06007DEA RID: 32234 RVA: 0x002C5A3C File Offset: 0x002C3C3C
		// (set) Token: 0x06007DEB RID: 32235 RVA: 0x002C5A44 File Offset: 0x002C3C44
		[RconVar(Name = "gameplay_analytics", Saved = true, Help = "Toggle whether gameplay analytics is collected")]
		public static bool GameplayAnalyticsConVar { get; set; }

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06007DEC RID: 32236 RVA: 0x002C5A4C File Offset: 0x002C3C4C
		// (set) Token: 0x06007DED RID: 32237 RVA: 0x002C5A54 File Offset: 0x002C3C54
		[RconVar(Name = "gameplay_tick_analytics", Saved = true, Help = "Toggle whether gameplay tick analytics is collected")]
		public static bool GameplayTickAnalyticsConVar { get; set; }

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06007DEE RID: 32238 RVA: 0x002C5A5C File Offset: 0x002C3C5C
		// (set) Token: 0x06007DEF RID: 32239 RVA: 0x002C5A64 File Offset: 0x002C3C64
		[RconVar(Name = "gameplay_rpc_analytics", Saved = true, Help = "Toggle whether gameplay rpc logging is collected")]
		public static bool GameplayRpcAnalyticsConVar { get; set; } = false;

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06007DF0 RID: 32240 RVA: 0x002C5A6C File Offset: 0x002C3C6C
		// (set) Token: 0x06007DF1 RID: 32241 RVA: 0x002C5A74 File Offset: 0x002C3C74
		[RconVar(Name = "small_buffer_send_limit", Saved = true, Help = "Size of analytics events, in bytes, that we try to send off using the same task thread. To disable, set to -1")]
		public static int SmallBufferSendLimit
		{
			get
			{
				return AzureAnalyticsUploader.SmallBufferSendLimit;
			}
			set
			{
				AzureAnalyticsUploader.SmallBufferSendLimit = value;
			}
		}

		// Token: 0x06007DF2 RID: 32242 RVA: 0x002C5A7C File Offset: 0x002C3C7C
		[RconVar(Name = "pending_analytics", Help = "Shows how many analytics events are pending upload")]
		[ClientVar(Name = "pending_analytics", Help = "Shows how many analytics events are pending upload")]
		public static void GetPendingAnalytics(ConsoleSystem.Arg arg)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Format("Server Pending: {0}", Analytics.AzureWebInterface.server.PendingCount));
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06007DF3 RID: 32243 RVA: 0x002C5ABC File Offset: 0x002C3CBC
		public static string GetContainerUrl()
		{
			if (string.IsNullOrEmpty(Analytics.BulkUploadConnectionString))
			{
				return Analytics.BulkContainerUrl;
			}
			return Analytics.BulkUploadConnectionString;
		}

		// Token: 0x06007DF4 RID: 32244 RVA: 0x002C5AD8 File Offset: 0x002C3CD8
		public static void StartForServer()
		{
			if (!Analytics.started)
			{
				Analytics.Manager.StartThead();
				Analytics.started = true;
			}
			Analytics.Azure.Initialize();
		}

		// Token: 0x06007DF5 RID: 32245 RVA: 0x002C5AF8 File Offset: 0x002C3CF8
		public static void ShutdownForServer()
		{
			if (Analytics.started)
			{
				Analytics.Manager.Shutdown(10000);
			}
			Analytics.started = false;
		}

		// Token: 0x06007DF6 RID: 32246 RVA: 0x002C5B18 File Offset: 0x002C3D18
		[ConsoleVar(Clientside = true, Serverside = true, ServerAdmin = true)]
		public static void Stats(ConsoleSystem.Arg arg)
		{
			if (!Analytics.UseV2)
			{
				arg.ReplyWith("Stats only available in V2 analytics");
				return;
			}
			AnalyticsManager.TelemStats telemStats = Analytics.Manager.GatherStats();
			string text = string.Empty;
			text += string.Format("Total Events: {0}\n", telemStats.SerializedCount);
			text += string.Format("Total Bytes: {0}\n", telemStats.SerializedSize);
			text += string.Format("Uploaded Bytes: {0}\n", telemStats.UploadedSize);
			text += string.Format("Queue Count: {0}\n", telemStats.QueueCount);
			text += string.Format("Max Queue Count: {0}", telemStats.MaxQueueCount);
			arg.ReplyWith(text);
		}

		// Token: 0x06007DF7 RID: 32247 RVA: 0x002C5BDC File Offset: 0x002C3DDC
		[ConsoleVar(Clientside = true, Serverside = true, ServerAdmin = true)]
		public unsafe static void TableStats(ConsoleSystem.Arg arg)
		{
			if (!Analytics.UseV2)
			{
				arg.ReplyWith("Stats only available in V2 analytics");
				return;
			}
			TextTable textTable = Facepunch.Pool.Get<TextTable>();
			textTable.ResizeColumns(8);
			textTable.AddColumn("Table Name");
			textTable.AddColumn("Uploader Name");
			textTable.AddColumn("Compressed");
			textTable.AddColumn("Upload interval");
			textTable.AddColumn("Total Events");
			textTable.AddColumn("Total Bytes");
			textTable.AddColumn("Avg Event/s");
			textTable.AddColumn("Avg Bytes/s");
			double totalSeconds = (DateTime.Now - Analytics.Manager.StatsStartTime).TotalSeconds;
			ReadOnlySpan<AnalyticsManager.UploadingTable> tables = Analytics.Manager.Tables;
			textTable.ResizeRows(tables.Length);
			ReadOnlySpan<AnalyticsManager.UploadingTable> readOnlySpan = tables;
			for (int i = 0; i < readOnlySpan.Length; i++)
			{
				AnalyticsManager.UploadingTable uploadingTable = *readOnlySpan[i];
				AnalyticsTable table = uploadingTable.Table;
				AnalyticsManager.IUploader uploader = uploadingTable.Uploader.Resolve();
				object obj = ((uploader != null) ? uploader.GetAccumulatorFor(table) : null) ?? null;
				textTable.AddValue(table.Name);
				textTable.AddValue(((uploader != null) ? uploader.Name : null) ?? "None");
				textTable.AddValue(uploader != null && uploader.IsCompressed);
				textTable.AddValue(table.UploadInterval.ToString());
				object obj2 = obj;
				int num = (obj2 != null) ? ((AnalyticsManager.IAccumulator)obj2).ItemsWritten : 0;
				textTable.AddValue(num);
				long num2 = (obj2 != null) ? ((AnalyticsManager.IAccumulator)obj2).BytesWritten : 0L;
				textTable.AddValue(num2);
				float num3 = (float)((double)num / totalSeconds);
				textTable.AddValue(string.Format("{0:F2}", num3));
				float num4 = (float)((double)num2 / totalSeconds);
				textTable.AddValue(string.Format("{0:F2}", num4));
			}
			arg.ReplyWith(textTable.ToString());
			Facepunch.Pool.Free<TextTable>(ref textTable);
		}

		// Token: 0x06007DF8 RID: 32248 RVA: 0x002C5DC8 File Offset: 0x002C3FC8
		[ConsoleVar(Clientside = true, Serverside = true, ServerAdmin = true)]
		public unsafe static void UploaderStats(ConsoleSystem.Arg arg)
		{
			if (!Analytics.UseV2)
			{
				arg.ReplyWith("Stats only available in V2 analytics");
				return;
			}
			TextTable textTable = Facepunch.Pool.Get<TextTable>();
			textTable.ResizeColumns(7);
			textTable.AddColumn("Uploader Name");
			textTable.AddColumn("Is Enabled");
			textTable.AddColumn("Compressed");
			textTable.AddColumn("Total Events");
			textTable.AddColumn("Total Bytes");
			textTable.AddColumn("Avg Event/s");
			textTable.AddColumn("Avg Bytes/s");
			double totalSeconds = (DateTime.Now - Analytics.Manager.StatsStartTime).TotalSeconds;
			ReadOnlySpan<AnalyticsManager.IUploader> uploaders = Analytics.Manager.Uploaders;
			for (int i = 0; i < uploaders.Length; i++)
			{
				AnalyticsManager.IUploader uploader = *uploaders[i];
				textTable.AddValue(uploader.Name);
				textTable.AddValue(uploader.Enabled);
				textTable.AddValue(uploader.IsCompressed);
				int itemsSerialized = uploader.ItemsSerialized;
				textTable.AddValue(itemsSerialized);
				long bytesSerialized = uploader.BytesSerialized;
				textTable.AddValue(bytesSerialized);
				float num = (float)((double)itemsSerialized / totalSeconds);
				textTable.AddValue(string.Format("{0:F2}", num));
				float num2 = (float)((double)bytesSerialized / totalSeconds);
				textTable.AddValue(string.Format("{0:F2}", num2));
			}
			arg.ReplyWith(textTable.ToString());
			Facepunch.Pool.Free<TextTable>(ref textTable);
		}

		// Token: 0x06007DF9 RID: 32249 RVA: 0x002C5F2C File Offset: 0x002C412C
		[ConsoleVar(Clientside = true, Serverside = true, ServerAdmin = true)]
		public static void ResetStats(ConsoleSystem.Arg arg)
		{
			if (!Analytics.UseV2)
			{
				arg.ReplyWith("Stats only available in V2 analytics");
				return;
			}
			Analytics.Manager.ResetStats();
		}

		// Token: 0x04007873 RID: 30835
		[ConsoleVar(Clientside = true, Serverside = true, ServerAdmin = true)]
		public static bool UseV2 = true;

		// Token: 0x04007874 RID: 30836
		private const int ShutdownTimeoutMs = 10000;

		// Token: 0x04007875 RID: 30837
		public static AnalyticsManager Manager = new AnalyticsManager();

		// Token: 0x04007876 RID: 30838
		private static bool started;

		// Token: 0x04007877 RID: 30839
		private const string DryRunDocs = "Executes entire flow without actually sending out anything";

		// Token: 0x04007878 RID: 30840
		[ConsoleVar(Clientside = true, Serverside = true, ServerAdmin = true, Help = "Executes entire flow without actually sending out anything")]
		public static bool DryRun;

		// Token: 0x04007879 RID: 30841
		[ConsoleVar(Clientside = true, Serverside = true, ServerAdmin = true)]
		public static bool Log;

		// Token: 0x0200160E RID: 5646
		public static class Azure
		{
			// Token: 0x17000A96 RID: 2710
			// (get) Token: 0x06007DFB RID: 32251 RVA: 0x002C5FA8 File Offset: 0x002C41A8
			public static bool GameplayAnalytics
			{
				get
				{
					return Analytics.GameplayAnalyticsConVar;
				}
			}

			// Token: 0x06007DFC RID: 32252 RVA: 0x002C5FB0 File Offset: 0x002C41B0
			public static void Initialize()
			{
				TickLogging.RegisterForAnalytics(Analytics.Manager);
				Analytics.Manager.AddTable(Analytics.AzureWebInterface.GameplayEventsTableServer, Analytics.Manager.ServerUploader);
				Analytics.Azure.PushItemDefinitions();
				Analytics.Azure.PushEntityManifest();
				SingletonComponent<global::ServerMgr>.Instance.StartCoroutine(Analytics.Azure.AggregateLoop());
			}

			// Token: 0x06007DFD RID: 32253 RVA: 0x002C5FF0 File Offset: 0x002C41F0
			private static void PushServerInfo()
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					EventRecord eventRecord = EventRecord.New("server_info", true).AddField("seed", global::World.Seed).AddField("size", global::World.Size).AddField("url", global::World.Url).AddField("ip_convar", Network.Net.sv.ip).AddField("port_convar", Network.Net.sv.port).AddField("net_protocol", Network.Net.sv.ProtocolId).AddField("protocol_network", 2621).AddField("protocol_save", 281);
					string key = "changeset";
					BuildInfo buildInfo = BuildInfo.Current;
					EventRecord eventRecord2 = eventRecord.AddField(key, ((buildInfo != null) ? buildInfo.Scm.ChangeId : null) ?? "0").AddField("unity_version", UnityEngine.Application.unityVersion);
					string key2 = "branch";
					BuildInfo buildInfo2 = BuildInfo.Current;
					Analytics.Azure.SubmitPoint(eventRecord2.AddField(key2, ((buildInfo2 != null) ? buildInfo2.Scm.Branch : null) ?? "empty").AddField("server_tags", ConVar.Server.tags).AddField("device_id", SystemInfo.deviceUniqueIdentifier).AddField("network_id", Network.Net.sv.GetLastUIDGiven()));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007DFE RID: 32254 RVA: 0x002C6158 File Offset: 0x002C4358
			private static void PushItemDefinitions()
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					if (!(global::GameManifest.Current == null))
					{
						BuildInfo buildInfo = BuildInfo.Current;
						bool flag;
						if (buildInfo == null)
						{
							flag = (null != null);
						}
						else
						{
							BuildInfo.ScmInfo scm = buildInfo.Scm;
							flag = (((scm != null) ? scm.ChangeId : null) != null);
						}
						if (flag)
						{
							Analytics.Azure.SubmitPoint(EventRecord.New("item_definitions", true).AddObject("items", (from x in global::ItemManager.itemDictionary
							select x.Value).Select(delegate(global::ItemDefinition x)
							{
								int itemid = x.itemid;
								string shortname = x.shortname;
								global::ItemBlueprint blueprint = x.Blueprint;
								float craft_time = (blueprint != null) ? blueprint.GetCraftTime() : 0f;
								global::ItemBlueprint blueprint2 = x.Blueprint;
								int workbench = (blueprint2 != null) ? blueprint2.GetWorkbenchLevel() : 0;
								string category = x.category.ToString();
								string english = x.displayName.english;
								Rarity despawnRarity = x.despawnRarity;
								global::ItemBlueprint blueprint3 = x.Blueprint;
								var ingredients;
								if (blueprint3 == null)
								{
									ingredients = null;
								}
								else
								{
									ingredients = from y in blueprint3.GetIngredients()
									select new
									{
										shortname = y.itemDef.shortname,
										amount = (int)y.amount
									};
								}
								return new
								{
									item_id = itemid,
									shortname = shortname,
									craft_time = craft_time,
									workbench = workbench,
									category = category,
									display_name = english,
									despawn_rarity = despawnRarity,
									ingredients = ingredients
								};
							})).AddField("changeset", BuildInfo.Current.Scm.ChangeId));
						}
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007DFF RID: 32255 RVA: 0x002C6238 File Offset: 0x002C4438
			private static void PushEntityManifest()
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					if (!(global::GameManifest.Current == null))
					{
						BuildInfo buildInfo = BuildInfo.Current;
						bool flag;
						if (buildInfo == null)
						{
							flag = (null != null);
						}
						else
						{
							BuildInfo.ScmInfo scm = buildInfo.Scm;
							flag = (((scm != null) ? scm.ChangeId : null) != null);
						}
						if (flag)
						{
							EventRecord eventRecord = EventRecord.New("entity_manifest", true).AddObject("entities", from x in global::GameManifest.Current.entities
							select new
							{
								shortname = Path.GetFileNameWithoutExtension(x),
								prefab_id = global::StringPool.Get(x.ToLower())
							});
							string key = "changeset";
							BuildInfo buildInfo2 = BuildInfo.Current;
							Analytics.Azure.SubmitPoint(eventRecord.AddField(key, ((buildInfo2 != null) ? buildInfo2.Scm.ChangeId : null) ?? "editor"));
						}
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E00 RID: 32256 RVA: 0x002C6308 File Offset: 0x002C4508
			private static void SubmitPoint(EventRecord point)
			{
				point.Submit();
			}

			// Token: 0x06007E01 RID: 32257 RVA: 0x002C6310 File Offset: 0x002C4510
			public static void OnFiredProjectile(global::BasePlayer player, global::BasePlayer.FiredProjectile projectile, Guid projectileGroupId)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					EventRecord eventRecord = EventRecord.New("entity_damage", true).AddField("start_pos", projectile.position).AddField("start_vel", projectile.initialVelocity).AddField("velocity_inherit", projectile.inheritedVelocity);
					string key = "ammo_item";
					global::ItemDefinition itemDef = projectile.itemDef;
					EventRecord eventRecord2 = eventRecord.AddField(key, (itemDef != null) ? itemDef.shortname : null).AddField("weapon", projectile.weaponSource).AddField("projectile_group", projectileGroupId).AddField("projectile_id", projectile.id).AddField("attacker", player).AddField("look_dir", player.tickViewAngles).AddField("model_state", (player.modelStateTick ?? player.modelState).flags);
					string key2 = "burst_mode";
					global::AttackEntity weaponSource = projectile.weaponSource;
					EventRecord record = eventRecord2.AddField(key2, weaponSource != null && weaponSource.HasFlag(global::BaseEntity.Flags.Reserved6));
					Analytics.Azure.PendingFiredProjectile pendingFiredProjectile = Facepunch.Pool.Get<Analytics.Azure.PendingFiredProjectile>();
					pendingFiredProjectile.Record = record;
					pendingFiredProjectile.FiredProjectile = projectile;
					Analytics.Azure.trackedProjectiles[new Analytics.Azure.FiredProjectileKey(player.userID, projectile.id)] = pendingFiredProjectile;
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E02 RID: 32258 RVA: 0x002C6460 File Offset: 0x002C4660
			public static void OnFiredProjectileRemoved(global::BasePlayer player, global::BasePlayer.FiredProjectile projectile)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.FiredProjectileKey key = new Analytics.Azure.FiredProjectileKey(player.userID, projectile.id);
					Analytics.Azure.PendingFiredProjectile pendingFiredProjectile;
					if (Analytics.Azure.trackedProjectiles.TryGetValue(key, out pendingFiredProjectile))
					{
						if (!pendingFiredProjectile.Hit)
						{
							EventRecord record = pendingFiredProjectile.Record;
							if (projectile.updates.Count > 0)
							{
								record.AddObject("projectile_updates", projectile.updates);
							}
							Analytics.Azure.SubmitPoint(record);
						}
						Facepunch.Pool.Free<Analytics.Azure.PendingFiredProjectile>(ref pendingFiredProjectile);
						Analytics.Azure.trackedProjectiles.Remove(key);
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E03 RID: 32259 RVA: 0x002C6500 File Offset: 0x002C4700
			public static void OnQuarryItem(Analytics.Azure.ResourceMode mode, string item, int amount, global::MiningQuarry sourceEntity)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.AddPendingItems(sourceEntity, item, amount, "quarry", mode == Analytics.Azure.ResourceMode.Consumed, false);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E04 RID: 32260 RVA: 0x002C6544 File Offset: 0x002C4744
			public static void OnExcavatorProduceItem(global::Item item, global::BaseEntity sourceEntity)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.AddPendingItems(sourceEntity, item.info.shortname, item.amount, "excavator", false, false);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E05 RID: 32261 RVA: 0x002C6594 File Offset: 0x002C4794
			public static void OnExcavatorConsumeFuel(global::Item item, int amount, global::BaseEntity dieselEngine)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.LogResource(Analytics.Azure.ResourceMode.Consumed, "excavator", item.info.shortname, amount, dieselEngine, null, false, null, 0UL, null, null, null, 0UL);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E06 RID: 32262 RVA: 0x002C65E8 File Offset: 0x002C47E8
			public static void OnCraftItem(string item, int amount, global::BasePlayer player, global::BaseEntity workbench, bool inSafezone, ulong skin = 0UL)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.LogResource(Analytics.Azure.ResourceMode.Produced, "craft", item, amount, null, null, inSafezone, workbench, (player != null) ? player.userID : 0UL, null, null, null, skin);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E07 RID: 32263 RVA: 0x002C6648 File Offset: 0x002C4848
			public static void OnCraftMaterialConsumed(string item, int amount, global::BasePlayer player, global::BaseEntity workbench, bool inSafezone, string targetItem)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.LogResource(Analytics.Azure.ResourceMode.Consumed, "craft", item, amount, null, null, inSafezone, workbench, (player != null) ? player.userID : 0UL, null, null, targetItem, 0UL);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E08 RID: 32264 RVA: 0x002C66AC File Offset: 0x002C48AC
			public static void OnConsumableUsed(global::BasePlayer player, global::Item item)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("consumeable_used", true).AddField("player", player).AddField("item", item));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E09 RID: 32265 RVA: 0x002C6704 File Offset: 0x002C4904
			public static void OnEntitySpawned(global::BaseEntity entity)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("entity_spawned", true).AddShortEntityField("entity", entity, true));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E0A RID: 32266 RVA: 0x002C6750 File Offset: 0x002C4950
			public static void OnEntityDestroyed(global::BaseEntity entity)
			{
				if (!Analytics.Azure.GameplayAnalytics || !entity.IsValid())
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("entity_killed", true).AddShortEntityField("entity", entity, entity.syncPosition));
					global::LootContainer lootContainer = entity as global::LootContainer;
					if (lootContainer != null && lootContainer.FirstLooterId == 0UL)
					{
						foreach (global::Item item in lootContainer.inventory.itemList)
						{
							Analytics.Azure.OnItemDespawn(lootContainer, item, 3, lootContainer.LastLootedBy);
						}
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E0B RID: 32267 RVA: 0x002C6808 File Offset: 0x002C4A08
			public static void OnMedUsed(string itemName, global::BasePlayer player, global::BaseEntity target)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("med_used", true).AddField("player", player).AddField("target", target).AddField("item_name", itemName));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E0C RID: 32268 RVA: 0x002C6868 File Offset: 0x002C4A68
			public static void OnCodelockChanged(global::BasePlayer player, global::CodeLock codeLock, string oldCode, string newCode, bool isGuest)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("code_change", true).AddField("player", player).AddField("codelock", codeLock).AddField("old_code", oldCode).AddField("new_code", newCode).AddField("is_guest", isGuest));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E0D RID: 32269 RVA: 0x002C68E0 File Offset: 0x002C4AE0
			public static void OnCodeLockEntered(global::BasePlayer player, global::CodeLock codeLock, bool isGuest)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("code_enter", true).AddField("player", player).AddField("codelock", codeLock).AddField("is_guest", isGuest));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E0E RID: 32270 RVA: 0x002C6940 File Offset: 0x002C4B40
			public static void OnTeamChanged(string change, ulong teamId, ulong teamLeader, ulong user, List<ulong> members)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				List<ulong> list = Facepunch.Pool.Get<List<ulong>>();
				try
				{
					if (members != null)
					{
						foreach (ulong item in members)
						{
							list.Add(item);
						}
					}
					Analytics.Azure.SubmitPoint(EventRecord.New("team_change", true).AddField("team_leader", teamLeader).AddField("team", teamId).AddField("target_user", user).AddField("change", change).AddObject("users", list).AddField("member_count", members.Count));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
				Facepunch.Pool.FreeUnmanaged<ulong>(ref list);
			}

			// Token: 0x06007E0F RID: 32271 RVA: 0x002C6A18 File Offset: 0x002C4C18
			public static void OnEntityAuthChanged(global::BaseEntity entity, global::BasePlayer player, IEnumerable<ulong> authedList, string change, ulong targetUser)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("auth_change", true).AddField("entity", entity).AddField("player", player).AddField("target", targetUser).AddObject("auth_list", authedList).AddField("change", change));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E10 RID: 32272 RVA: 0x002C6A90 File Offset: 0x002C4C90
			public static void OnSleepingBagAssigned(global::BasePlayer player, global::SleepingBag bag, ulong targetUser)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("sleeping_bag_assign", true).AddField("entity", bag).AddField("player", player).AddField("target", targetUser));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E11 RID: 32273 RVA: 0x002C6AF0 File Offset: 0x002C4CF0
			public static void OnFallDamage(global::BasePlayer player, float velocity, float damage)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("fall_damage", true).AddField("player", player).AddField("velocity", velocity).AddField("damage", damage));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E12 RID: 32274 RVA: 0x002C6B50 File Offset: 0x002C4D50
			public static void OnResearchStarted(global::BasePlayer player, global::BaseEntity entity, global::Item item, int scrapCost)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("research_start", true).AddField("player", player).AddField("item", item.info.shortname).AddField("scrap", scrapCost).AddField("entity", entity));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E13 RID: 32275 RVA: 0x002C6BC8 File Offset: 0x002C4DC8
			public static void OnBlueprintLearned(global::BasePlayer player, global::ItemDefinition item, string reason, int scrapCost, global::BaseEntity entity)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("blueprint_learned", true).AddField("player", player).AddField("item", item.shortname).AddField("reason", reason).AddField("entity", entity).AddField("scrap_cost", scrapCost));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E14 RID: 32276 RVA: 0x002C6C44 File Offset: 0x002C4E44
			public static void OnItemRecycled(string item, int amount, global::Recycler recycler)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.LogResource(Analytics.Azure.ResourceMode.Consumed, "recycler", item, amount, recycler, null, false, null, recycler.LastLootedBy, null, null, null, 0UL);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E15 RID: 32277 RVA: 0x002C6C90 File Offset: 0x002C4E90
			public static void OnRecyclerItemProduced(string item, int amount, global::Recycler recycler, global::Item sourceItem)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.LogResource(Analytics.Azure.ResourceMode.Produced, "recycler", item, amount, recycler, null, false, null, recycler.LastLootedBy, null, sourceItem, null, 0UL);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E16 RID: 32278 RVA: 0x002C6CDC File Offset: 0x002C4EDC
			public static void OnGatherItem(string item, int amount, global::BaseEntity sourceEntity, global::BasePlayer player, global::AttackEntity weapon = null)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.LogResource(Analytics.Azure.ResourceMode.Produced, "gather", item, amount, sourceEntity, weapon, false, null, player.userID, null, null, null, 0UL);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E17 RID: 32279 RVA: 0x002C6D30 File Offset: 0x002C4F30
			public static void OnFirstLooted(global::BaseEntity entity, global::BasePlayer player)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					global::LootContainer lootContainer = entity as global::LootContainer;
					if (lootContainer != null)
					{
						Analytics.Azure.LogItemsLooted(player, entity, lootContainer.inventory, null);
						Analytics.Azure.SubmitPoint(EventRecord.New("loot_entity", true).AddField("entity", entity).AddField("player", player).AddField("monument", Analytics.Azure.GetMonument(entity)).AddField("biome", Analytics.Azure.GetBiome(entity.transform.position)));
					}
					else
					{
						global::LootableCorpse lootableCorpse = entity as global::LootableCorpse;
						if (lootableCorpse != null)
						{
							foreach (global::ItemContainer container in lootableCorpse.containers)
							{
								Analytics.Azure.LogItemsLooted(player, entity, container, null);
							}
						}
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E18 RID: 32280 RVA: 0x002C6DF8 File Offset: 0x002C4FF8
			public static void OnLootContainerDestroyed(global::LootContainer entity, global::BasePlayer player, global::AttackEntity weapon)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					if (entity.DropsLoot && player != null && Vector3.Distance(entity.transform.position, player.transform.position) < 50f)
					{
						global::ItemContainer inventory = entity.inventory;
						if (((inventory != null) ? inventory.itemList : null) != null && entity.inventory.itemList.Count > 0)
						{
							Analytics.Azure.LogItemsLooted(player, entity, entity.inventory, weapon);
						}
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E19 RID: 32281 RVA: 0x002C6E90 File Offset: 0x002C5090
			public static void OnEntityBuilt(global::BaseEntity entity, global::BasePlayer player)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					EventRecord eventRecord = EventRecord.New("entity_built", true).AddField("player", player).AddField("entity", entity);
					if (entity is global::SleepingBag)
					{
						int sleepingBagCount = global::SleepingBag.GetSleepingBagCount(player.userID);
						eventRecord.AddField("bags_active", sleepingBagCount);
						eventRecord.AddField("max_sleeping_bags", ConVar.Server.max_sleeping_bags);
					}
					Analytics.Azure.SubmitPoint(eventRecord);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E1A RID: 32282 RVA: 0x002C6F20 File Offset: 0x002C5120
			public static void OnMountEntity(global::BasePlayer player, global::BaseEntity seat, global::BaseEntity vehicle)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("mount", true).AddField("player", player).AddField("vehicle", vehicle).AddField("seat", seat));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E1B RID: 32283 RVA: 0x002C6F80 File Offset: 0x002C5180
			public static void OnDismountEntity(global::BasePlayer player, global::BaseEntity seat, global::BaseEntity vehicle)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("dismount", true).AddField("player", player).AddField("vehicle", vehicle).AddField("seat", seat));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E1C RID: 32284 RVA: 0x002C6FE0 File Offset: 0x002C51E0
			public static void OnKeycardSwiped(global::BasePlayer player, global::CardReader cardReader)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("keycard_swiped", true).AddField("player", player).AddField("card_level", cardReader.accessLevel).AddField("entity", cardReader));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E1D RID: 32285 RVA: 0x002C7048 File Offset: 0x002C5248
			public static void OnLockedCrateStarted(global::BasePlayer player, global::HackableLockedCrate crate)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("hackable_crate_started", true).AddField("player", player).AddField("entity", crate));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E1E RID: 32286 RVA: 0x002C70A0 File Offset: 0x002C52A0
			public static void OnLockedCrateFinished(ulong player, global::HackableLockedCrate crate)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("hackable_crate_ended", true).AddField("player_steamid", player).AddField("entity", crate));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E1F RID: 32287 RVA: 0x002C70F8 File Offset: 0x002C52F8
			public static void OnStashHidden(global::BasePlayer player, global::StashContainer entity)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("stash_hidden", true).AddField("player", player).AddField("entity", entity).AddField("owner", entity.OwnerID));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E20 RID: 32288 RVA: 0x002C7160 File Offset: 0x002C5360
			public static void OnStashRevealed(global::BasePlayer player, global::StashContainer entity)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("stash_reveal", true).AddField("player", player).AddField("entity", entity).AddField("owner", entity.OwnerID));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E21 RID: 32289 RVA: 0x002C71C8 File Offset: 0x002C53C8
			public static void OnAntihackViolation(global::BasePlayer player, global::AntiHackType type, string message)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					EventRecord eventRecord = EventRecord.New("antihack_violation", true).AddField("player", player).AddField("violation_type", (int)type).AddField("violation", type.ToString()).AddField("message", message);
					if (BuildInfo.Current != null)
					{
						eventRecord.AddField("changeset", BuildInfo.Current.Scm.ChangeId).AddField("network", 2621);
					}
					switch (type)
					{
					case global::AntiHackType.NoClip:
						eventRecord.AddField("noclip_protection", ConVar.AntiHack.noclip_protection).AddField("noclip_penalty", ConVar.AntiHack.noclip_penalty).AddField("noclip_maxsteps", ConVar.AntiHack.noclip_maxsteps).AddField("noclip_margin_dismount", ConVar.AntiHack.noclip_margin_dismount).AddField("noclip_margin", ConVar.AntiHack.noclip_margin).AddField("noclip_backtracking", ConVar.AntiHack.noclip_backtracking).AddField("noclip_reject", ConVar.AntiHack.noclip_reject).AddField("noclip_stepsize", ConVar.AntiHack.noclip_stepsize);
						break;
					case global::AntiHackType.SpeedHack:
						eventRecord.AddField("speedhack_protection", ConVar.AntiHack.speedhack_protection).AddField("speedhack_forgiveness", ConVar.AntiHack.speedhack_forgiveness).AddField("speedhack_forgiveness_inertia", ConVar.AntiHack.speedhack_forgiveness_inertia).AddField("speedhack_penalty", ConVar.AntiHack.speedhack_penalty).AddField("speedhack_penalty", ConVar.AntiHack.speedhack_reject).AddField("speedhack_slopespeed", ConVar.AntiHack.speedhack_slopespeed);
						break;
					case global::AntiHackType.FlyHack:
						eventRecord.AddField("flyhack_extrusion", ConVar.AntiHack.flyhack_extrusion).AddField("flyhack_forgiveness_horizontal", ConVar.AntiHack.flyhack_forgiveness_horizontal).AddField("flyhack_forgiveness_horizontal_inertia", ConVar.AntiHack.flyhack_forgiveness_horizontal_inertia).AddField("flyhack_forgiveness_vertical", ConVar.AntiHack.flyhack_forgiveness_vertical).AddField("flyhack_forgiveness_vertical_inertia", ConVar.AntiHack.flyhack_forgiveness_vertical_inertia).AddField("flyhack_margin", ConVar.AntiHack.flyhack_margin).AddField("flyhack_maxsteps", ConVar.AntiHack.flyhack_maxsteps).AddField("flyhack_penalty", ConVar.AntiHack.flyhack_penalty).AddField("flyhack_protection", ConVar.AntiHack.flyhack_protection).AddField("flyhack_reject", ConVar.AntiHack.flyhack_reject);
						break;
					case global::AntiHackType.ProjectileHack:
						eventRecord.AddField("projectile_anglechange", ConVar.AntiHack.projectile_anglechange).AddField("projectile_backtracking", ConVar.AntiHack.projectile_backtracking).AddField("projectile_clientframes", ConVar.AntiHack.projectile_clientframes).AddField("projectile_damagedepth", ConVar.AntiHack.projectile_damagedepth).AddField("projectile_desync", ConVar.AntiHack.projectile_desync).AddField("projectile_forgiveness", ConVar.AntiHack.projectile_forgiveness).AddField("projectile_impactspawndepth", ConVar.AntiHack.projectile_impactspawndepth).AddField("projectile_losforgiveness", ConVar.AntiHack.projectile_losforgiveness).AddField("projectile_penalty", ConVar.AntiHack.projectile_penalty).AddField("projectile_positionoffset", ConVar.AntiHack.projectile_positionoffset).AddField("projectile_protection", ConVar.AntiHack.projectile_protection).AddField("projectile_serverframes", ConVar.AntiHack.projectile_serverframes).AddField("projectile_terraincheck", ConVar.AntiHack.projectile_terraincheck).AddField("projectile_trajectory", ConVar.AntiHack.projectile_trajectory).AddField("projectile_vehiclecheck", ConVar.AntiHack.projectile_vehiclecheck).AddField("projectile_velocitychange", ConVar.AntiHack.projectile_velocitychange);
						break;
					case global::AntiHackType.MeleeHack:
						eventRecord.AddField("melee_backtracking", ConVar.AntiHack.melee_backtracking).AddField("melee_clientframes", ConVar.AntiHack.melee_clientframes).AddField("melee_forgiveness", ConVar.AntiHack.melee_forgiveness).AddField("melee_losforgiveness", ConVar.AntiHack.melee_losforgiveness).AddField("melee_penalty", ConVar.AntiHack.melee_penalty).AddField("melee_protection", ConVar.AntiHack.melee_protection).AddField("melee_serverframes", ConVar.AntiHack.melee_serverframes).AddField("melee_terraincheck", ConVar.AntiHack.melee_terraincheck).AddField("melee_vehiclecheck", ConVar.AntiHack.melee_vehiclecheck);
						break;
					case global::AntiHackType.EyeHack:
						eventRecord.AddField("eye_clientframes", ConVar.AntiHack.eye_clientframes).AddField("eye_forgiveness", ConVar.AntiHack.eye_forgiveness).AddField("eye_history_forgiveness", ConVar.AntiHack.eye_history_forgiveness).AddField("eye_history_penalty", ConVar.AntiHack.eye_history_penalty).AddField("eye_losradius", ConVar.AntiHack.eye_losradius).AddField("eye_noclip_backtracking", ConVar.AntiHack.eye_noclip_backtracking).AddField("eye_noclip_cutoff", ConVar.AntiHack.eye_noclip_cutoff).AddField("eye_penalty", ConVar.AntiHack.eye_penalty).AddField("eye_protection", ConVar.AntiHack.eye_protection).AddField("eye_serverframes", ConVar.AntiHack.eye_serverframes).AddField("eye_terraincheck", ConVar.AntiHack.eye_terraincheck).AddField("eye_vehiclecheck", ConVar.AntiHack.eye_vehiclecheck);
						break;
					case global::AntiHackType.AttackHack:
						eventRecord.AddField("maxdesync", ConVar.AntiHack.maxdesync);
						break;
					case global::AntiHackType.InsideTerrain:
						eventRecord.AddField("terrain_check_geometry", ConVar.AntiHack.terrain_check_geometry).AddField("terrain_kill", ConVar.AntiHack.terrain_kill).AddField("terrain_padding", ConVar.AntiHack.terrain_padding).AddField("terrain_penalty", ConVar.AntiHack.terrain_penalty).AddField("terrain_protection", ConVar.AntiHack.terrain_protection).AddField("terrain_timeslice", ConVar.AntiHack.terrain_timeslice);
						break;
					case global::AntiHackType.Ticks:
						eventRecord.AddField("max_distance", ConVar.AntiHack.tick_max_distance).AddField("max_distance_falling", ConVar.AntiHack.tick_max_distance_falling).AddField("max_distance_parented", ConVar.AntiHack.tick_max_distance_parented).AddField("tick_buffer_noclip_threshold", ConVar.AntiHack.tick_buffer_noclip_threshold).AddField("tick_buffer_reject_threshold", ConVar.AntiHack.tick_buffer_reject_threshold);
						break;
					}
					Analytics.Azure.SubmitPoint(eventRecord);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E22 RID: 32290 RVA: 0x002C773C File Offset: 0x002C593C
			public static void OnEyehackViolation(global::BasePlayer player, Vector3 eyePos)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("antihack_violation_detailed", true).AddField("player", player).AddField("violation_type", 6).AddField("eye_pos", eyePos));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E23 RID: 32291 RVA: 0x002C779C File Offset: 0x002C599C
			public static void OnNoclipViolation(global::BasePlayer player, Vector3 startPos, Vector3 endPos, int tickCount, Collider collider)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("antihack_violation_detailed", true).AddField("player", player).AddField("violation_type", 1).AddField("start_pos", startPos).AddField("end_pos", endPos).AddField("tick_count", tickCount).AddField("collider_name", collider.name));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E24 RID: 32292 RVA: 0x002C7824 File Offset: 0x002C5A24
			public static void OnFlyhackViolation(global::BasePlayer player, Vector3 startPos, Vector3 endPos, int tickCount)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("antihack_violation_detailed", true).AddField("player", player).AddField("violation_type", 3).AddField("start_pos", startPos).AddField("end_pos", endPos).AddField("tick_count", tickCount));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E25 RID: 32293 RVA: 0x002C789C File Offset: 0x002C5A9C
			public static void OnProjectileHackViolation(global::BasePlayer.FiredProjectile projectile)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					if (!projectile.invalid)
					{
						Analytics.Azure.FiredProjectileKey key = new Analytics.Azure.FiredProjectileKey(projectile.attacker.userID, projectile.id);
						Analytics.Azure.PendingFiredProjectile pendingFiredProjectile;
						if (Analytics.Azure.trackedProjectiles.TryGetValue(key, out pendingFiredProjectile))
						{
							projectile.invalid = true;
							pendingFiredProjectile.Record.AddField("projectile_invalid", true).AddObject("updates", projectile.updates);
						}
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E26 RID: 32294 RVA: 0x002C792C File Offset: 0x002C5B2C
			public static void OnSpeedhackViolation(global::BasePlayer player, Vector3 startPos, Vector3 endPos, int tickCount)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("antihack_violation_detailed", true).AddField("player", player).AddField("violation_type", 2).AddField("start_pos", startPos).AddField("end_pos", endPos).AddField("tick_count", tickCount).AddField("distance", Vector3.Distance(startPos, endPos)).AddField("distance_2d", Vector3Ex.Distance2D(startPos, endPos)));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E27 RID: 32295 RVA: 0x002C79C4 File Offset: 0x002C5BC4
			public static void OnTickViolation(global::BasePlayer player, Vector3 startPos, Vector3 endPos, int tickCount)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("antihack_violation_detailed", true).AddField("player", player).AddField("violation_type", 13).AddField("start_pos", startPos).AddField("end_pos", endPos).AddField("tick_count", tickCount).AddField("distance", Vector3.Distance(startPos, endPos)).AddField("distance_2d", Vector3Ex.Distance2D(startPos, endPos)));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E28 RID: 32296 RVA: 0x002C7A60 File Offset: 0x002C5C60
			public static void OnTerrainHackViolation(global::BasePlayer player)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("antihack_violation_detailed", true).AddField("player", player).AddField("violation_type", 10).AddField("seed", global::World.Seed).AddField("size", global::World.Size).AddField("map_url", global::World.Url).AddField("map_checksum", global::World.Checksum));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E29 RID: 32297 RVA: 0x002C7AF4 File Offset: 0x002C5CF4
			public static void OnEntityTakeDamage(global::HitInfo info, bool isDeath)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					global::BasePlayer initiatorPlayer = info.InitiatorPlayer;
					global::BasePlayer basePlayer = info.HitEntity as global::BasePlayer;
					if (!(info.Initiator == null) || isDeath)
					{
						if ((!(initiatorPlayer == null) && !initiatorPlayer.IsNpc && !initiatorPlayer.IsBot) || (!(basePlayer == null) && !basePlayer.IsNpc && !basePlayer.IsBot))
						{
							EventRecord eventRecord = null;
							float value = -1f;
							float value2 = -1f;
							if (initiatorPlayer != null)
							{
								if (info.IsProjectile())
								{
									Analytics.Azure.FiredProjectileKey key = new Analytics.Azure.FiredProjectileKey(initiatorPlayer.userID, info.ProjectileID);
									Analytics.Azure.PendingFiredProjectile pendingFiredProjectile;
									if (Analytics.Azure.trackedProjectiles.TryGetValue(key, out pendingFiredProjectile))
									{
										eventRecord = pendingFiredProjectile.Record;
										value = Vector3.Distance(info.HitPositionWorld, pendingFiredProjectile.FiredProjectile.initialPosition);
										value = Vector3Ex.Distance2D(info.HitPositionWorld, pendingFiredProjectile.FiredProjectile.initialPosition);
										pendingFiredProjectile.Hit = info.DidHit;
										if (eventRecord != null && pendingFiredProjectile.FiredProjectile.updates.Count > 0)
										{
											eventRecord.AddObject("projectile_updates", pendingFiredProjectile.FiredProjectile.updates);
										}
										if (eventRecord != null && pendingFiredProjectile.FiredProjectile.simulatedPositions.Count > 0)
										{
											eventRecord.AddObject("simulated_position", pendingFiredProjectile.FiredProjectile.simulatedPositions);
										}
										if (eventRecord != null)
										{
											eventRecord.AddField("partial_time", pendingFiredProjectile.FiredProjectile.partialTime);
											eventRecord.AddField("desync_lifetime", pendingFiredProjectile.FiredProjectile.desyncLifeTime);
											eventRecord.AddField("startpoint_mismatch", pendingFiredProjectile.FiredProjectile.startPointMismatch);
											eventRecord.AddField("endpoint_mismatch", pendingFiredProjectile.FiredProjectile.endPointMismatch);
											eventRecord.AddField("entity_distance", pendingFiredProjectile.FiredProjectile.entityDistance);
											eventRecord.AddField("position_offset", pendingFiredProjectile.FiredProjectile.initialPositionOffset);
										}
										Analytics.Azure.trackedProjectiles.Remove(key);
										Facepunch.Pool.Free<Analytics.Azure.PendingFiredProjectile>(ref pendingFiredProjectile);
									}
								}
								else
								{
									value = Vector3.Distance(info.HitNormalWorld, initiatorPlayer.eyes.position);
									value2 = Vector3Ex.Distance2D(info.HitNormalWorld, initiatorPlayer.eyes.position);
								}
							}
							if (eventRecord == null)
							{
								eventRecord = EventRecord.New("entity_damage", true);
							}
							eventRecord.AddField("is_headshot", info.isHeadshot).AddField("victim", info.HitEntity).AddField("damage", info.damageTypes.Total()).AddField("damage_type", info.damageTypes.GetMajorityDamageType().ToString()).AddField("pos_world", info.HitPositionWorld).AddField("pos_local", info.HitPositionLocal).AddField("point_start", info.PointStart).AddField("point_end", info.PointEnd).AddField("normal_world", info.HitNormalWorld).AddField("normal_local", info.HitNormalLocal).AddField("distance_cl", info.ProjectileDistance).AddField("distance", value).AddField("distance_2d", value2);
							if (info.HitEntity != null && info.HitEntity.model != null)
							{
								eventRecord.AddField("pos_local_model", info.HitEntity.model.transform.InverseTransformPoint(info.HitPositionWorld));
							}
							if (!info.IsProjectile())
							{
								eventRecord.AddField("weapon", info.Weapon);
								eventRecord.AddField("attacker", info.Initiator);
							}
							if (info.HitBone != 0U)
							{
								eventRecord.AddField("bone", info.HitBone).AddField("bone_name", info.boneName).AddField("hit_area", (int)info.boneArea);
							}
							if (info.ProjectileID != 0)
							{
								eventRecord.AddField("projectile_integrity", info.ProjectileIntegrity).AddField("projectile_hits", info.ProjectileHits).AddField("trajectory_mismatch", info.ProjectileTrajectoryMismatch).AddField("travel_time", info.ProjectileTravelTime).AddField("projectile_velocity", info.ProjectileVelocity).AddField("projectile_prefab", info.ProjectilePrefab.name);
							}
							if (initiatorPlayer != null && !info.IsProjectile())
							{
								eventRecord.AddField("attacker_eye_pos", initiatorPlayer.eyes.position);
								eventRecord.AddField("attacker_eye_dir", initiatorPlayer.eyes.BodyForward());
								if (initiatorPlayer.GetType() == typeof(global::BasePlayer))
								{
									eventRecord.AddField("attacker_life", initiatorPlayer.respawnId);
								}
							}
							else if (initiatorPlayer != null)
							{
								eventRecord.AddObject("attacker_worn", from x in initiatorPlayer.inventory.containerWear.itemList
								select new Analytics.Azure.SimpleItemAmount(x));
								eventRecord.AddObject("attacker_hotbar", from x in initiatorPlayer.inventory.containerBelt.itemList
								select new Analytics.Azure.SimpleItemAmount(x));
							}
							if (basePlayer != null)
							{
								eventRecord.AddField("victim_life", basePlayer.respawnId);
								eventRecord.AddObject("victim_worn", from x in basePlayer.inventory.containerWear.itemList
								select new Analytics.Azure.SimpleItemAmount(x));
								eventRecord.AddObject("victim_hotbar", from x in basePlayer.inventory.containerBelt.itemList
								select new Analytics.Azure.SimpleItemAmount(x));
								eventRecord.AddField("victim_view_dir", basePlayer.tickViewAngles);
								eventRecord.AddField("victim_eye_pos", basePlayer.eyes.position);
								eventRecord.AddField("victim_eye_dir", basePlayer.eyes.BodyForward());
							}
							Analytics.Azure.SubmitPoint(eventRecord);
						}
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E2A RID: 32298 RVA: 0x002C814C File Offset: 0x002C634C
			public static void OnPlayerRespawned(global::BasePlayer player, global::BaseEntity targetEntity)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("player_respawn", true).AddField("player", player).AddField("bag", targetEntity).AddField("life_id", player.respawnId));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E2B RID: 32299 RVA: 0x002C81B4 File Offset: 0x002C63B4
			public static void OnExplosiveLaunched(global::BasePlayer player, global::BaseEntity explosive, global::BaseEntity launcher = null)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					EventRecord eventRecord = EventRecord.New("explosive_launch", true).AddField("player", player).AddField("explosive", explosive).AddField("explosive_velocity", explosive.GetWorldVelocity()).AddField("explosive_direction", explosive.GetWorldVelocity().normalized);
					if (launcher != null)
					{
						eventRecord.AddField("launcher", launcher);
					}
					Analytics.Azure.SubmitPoint(eventRecord);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E2C RID: 32300 RVA: 0x002C824C File Offset: 0x002C644C
			public static void OnExplosion(global::TimedExplosive explosive)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("explosion", true).AddField("entity", explosive));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E2D RID: 32301 RVA: 0x002C8298 File Offset: 0x002C6498
			public static void OnItemDespawn(global::BaseEntity itemContainer, global::Item item, int dropReason, ulong userId)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					EventRecord eventRecord = EventRecord.New("item_despawn", true).AddField("entity", itemContainer).AddField("item", item).AddField("drop_reason", dropReason);
					if (userId != 0UL)
					{
						eventRecord.AddField("player_userid", userId);
					}
					Analytics.Azure.SubmitPoint(eventRecord);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E2E RID: 32302 RVA: 0x002C830C File Offset: 0x002C650C
			public static void OnItemDropped(global::BasePlayer player, global::WorldItem entity, global::DroppedItem.DropReasonEnum dropReason)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("item_drop", true).AddField("player", player).AddField("entity", entity).AddField("item", entity.GetItem()).AddField("drop_reason", (int)dropReason));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E2F RID: 32303 RVA: 0x002C837C File Offset: 0x002C657C
			public static void OnItemPickup(global::BasePlayer player, global::WorldItem entity)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("item_pickup", true).AddField("player", player).AddField("entity", entity).AddField("item", entity.GetItem()));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E30 RID: 32304 RVA: 0x002C83E4 File Offset: 0x002C65E4
			public static void OnPlayerConnected(Connection connection)
			{
				try
				{
					string userWipeId = SingletonComponent<global::ServerMgr>.Instance.persistance.GetUserWipeId(connection.userid);
					Analytics.Azure.SubmitPoint(EventRecord.New("player_connect", true).AddField("player_userid", userWipeId).AddField("steam_id", connection.userid).AddField("username", connection.username).AddField("ip", connection.ipaddress));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E31 RID: 32305 RVA: 0x002C846C File Offset: 0x002C666C
			public static void OnPlayerDisconnected(Connection connection, string reason)
			{
				try
				{
					string userWipeId = SingletonComponent<global::ServerMgr>.Instance.persistance.GetUserWipeId(connection.userid);
					Analytics.Azure.SubmitPoint(EventRecord.New("player_disconnect", true).AddField("player_userid", userWipeId).AddField("steam_id", connection.userid).AddField("username", connection.username).AddField("reason", reason));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E32 RID: 32306 RVA: 0x002C84F0 File Offset: 0x002C66F0
			public static void OnEntityPickedUp(global::BasePlayer player, global::BaseEntity entity)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("entity_pickup", true).AddField("player", player).AddField("entity", entity));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E33 RID: 32307 RVA: 0x002C8548 File Offset: 0x002C6748
			public static void OnChatMessage(global::BasePlayer player, string message, int channel)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("chat", true).AddField("player", player).AddField("message", message).AddField("channel", channel));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E34 RID: 32308 RVA: 0x002C85A8 File Offset: 0x002C67A8
			public static void OnVendingMachineOrderChanged(global::BasePlayer player, global::VendingMachine vendingMachine, int sellItemId, int sellAmount, bool sellingBp, int buyItemId, int buyAmount, bool buyingBp, bool added)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(sellItemId);
					global::ItemDefinition itemDefinition2 = global::ItemManager.FindItemDefinition(buyItemId);
					Analytics.Azure.SubmitPoint(EventRecord.New("vending_changed", true).AddField("player", player).AddField("entity", vendingMachine).AddField("sell_item", itemDefinition.shortname).AddField("sell_amount", sellAmount).AddField("buy_item", itemDefinition2.shortname).AddField("buy_amount", buyAmount).AddField("is_selling_bp", sellingBp).AddField("is_buying_bp", buyingBp).AddField("change", added ? "added" : "removed"));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E35 RID: 32309 RVA: 0x002C8678 File Offset: 0x002C6878
			public static void OnBuyFromVendingMachine(global::BasePlayer player, global::VendingMachine vendingMachine, int sellItemId, int sellAmount, bool sellingBp, int buyItemId, int buyAmount, bool buyingBp, int numberOfTransactions, float discount, global::BaseEntity drone = null)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(sellItemId);
					global::ItemDefinition itemDefinition2 = global::ItemManager.FindItemDefinition(buyItemId);
					Analytics.Azure.SubmitPoint(EventRecord.New("vending_sale", true).AddField("player", player).AddField("entity", vendingMachine).AddField("sell_item", itemDefinition.shortname).AddField("sell_amount", sellAmount).AddField("buy_item", itemDefinition2.shortname).AddField("buy_amount", buyAmount).AddField("transactions", numberOfTransactions).AddField("is_selling_bp", sellingBp).AddField("is_buying_bp", buyingBp).AddField("drone_terminal", drone).AddField("discount", discount));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E36 RID: 32310 RVA: 0x002C8750 File Offset: 0x002C6950
			public static void OnNPCVendor(global::BasePlayer player, global::NPCTalking vendor, int scrapCost, string action)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("npc_vendor", true).AddField("player", player).AddField("vendor", vendor).AddField("scrap_amount", scrapCost).AddField("action", action));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E37 RID: 32311 RVA: 0x002C87BC File Offset: 0x002C69BC
			private static void LogItemsLooted(global::BasePlayer looter, global::BaseEntity entity, global::ItemContainer container, global::AttackEntity tool = null)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					if (!(entity == null) && container != null)
					{
						foreach (global::Item item in container.itemList)
						{
							if (item != null)
							{
								Analytics.Azure.ResourceMode mode = Analytics.Azure.ResourceMode.Produced;
								string category = "loot";
								string shortname = item.info.shortname;
								int amount = item.amount;
								ulong steamId = (looter != null) ? looter.userID : 0UL;
								Analytics.Azure.LogResource(mode, category, shortname, amount, entity, tool, false, null, steamId, null, null, null, 0UL);
							}
						}
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E38 RID: 32312 RVA: 0x002C8878 File Offset: 0x002C6A78
			public static void LogResource(Analytics.Azure.ResourceMode mode, string category, string itemName, int amount, global::BaseEntity sourceEntity = null, global::AttackEntity tool = null, bool safezone = false, global::BaseEntity workbench = null, ulong steamId = 0UL, string sourceEntityPrefab = null, global::Item sourceItem = null, string targetItem = null, ulong skinId = 0UL)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					EventRecord eventRecord = EventRecord.New("item_event", true).AddField("item_mode", mode.ToString()).AddField("category", category).AddField("item_name", itemName).AddField("amount", amount);
					if (sourceEntity != null)
					{
						eventRecord.AddField("entity", sourceEntity);
						string biome = Analytics.Azure.GetBiome(sourceEntity.transform.position);
						if (biome != null)
						{
							eventRecord.AddField("biome", biome);
						}
						if (Analytics.Azure.IsOcean(sourceEntity.transform.position))
						{
							eventRecord.AddField("ocean", true);
						}
						string monument = Analytics.Azure.GetMonument(sourceEntity);
						if (monument != null)
						{
							eventRecord.AddField("monument", monument);
						}
					}
					if (sourceEntityPrefab != null)
					{
						eventRecord.AddField("entity_prefab", sourceEntityPrefab);
					}
					if (tool != null)
					{
						eventRecord.AddField("tool", tool);
					}
					if (safezone)
					{
						eventRecord.AddField("safezone", true);
					}
					if (workbench != null)
					{
						eventRecord.AddField("workbench", workbench);
					}
					global::GrowableEntity growableEntity = sourceEntity as global::GrowableEntity;
					if (growableEntity != null)
					{
						eventRecord.AddField("genes", Analytics.Azure.GetGenesAsString(growableEntity));
					}
					if (sourceItem != null)
					{
						eventRecord.AddField("source_item", sourceItem.info.shortname);
					}
					if (targetItem != null)
					{
						eventRecord.AddField("target_item", targetItem);
					}
					if (steamId != 0UL)
					{
						string userWipeId = SingletonComponent<global::ServerMgr>.Instance.persistance.GetUserWipeId(steamId);
						eventRecord.AddField("player_userid", userWipeId);
						eventRecord.AddField("player_steamid", steamId);
					}
					if (skinId != 0UL)
					{
						eventRecord.AddField("item_skin_id", skinId);
					}
					Analytics.Azure.SubmitPoint(eventRecord);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E39 RID: 32313 RVA: 0x002C8A54 File Offset: 0x002C6C54
			public static void OnSkinChanged(global::BasePlayer player, global::RepairBench repairBench, global::Item item, ulong workshopId)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("item_skinned", true).AddField("player", player).AddField("entity", repairBench).AddField("item", item).AddField("new_skin", workshopId));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E3A RID: 32314 RVA: 0x002C8AC0 File Offset: 0x002C6CC0
			public static void OnEntitySkinChanged(global::BasePlayer player, global::BaseNetworkable entity, int newSkin)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("entity_skinned", true).AddField("player", player).AddField("entity", entity).AddField("new_skin", newSkin));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E3B RID: 32315 RVA: 0x002C8B20 File Offset: 0x002C6D20
			public static void OnItemRepaired(global::BasePlayer player, global::BaseEntity repairBench, global::Item itemToRepair, float conditionBefore, float maxConditionBefore)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("item_repair", true).AddField("player", player).AddField("entity", repairBench).AddField("item", itemToRepair).AddField("old_condition", conditionBefore).AddField("old_max_condition", maxConditionBefore).AddField("max_condition", itemToRepair.maxConditionNormalized));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E3C RID: 32316 RVA: 0x002C8BA8 File Offset: 0x002C6DA8
			public static void OnEntityRepaired(global::BasePlayer player, global::BaseEntity entity, float healthBefore, float healthAfter)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("entity_repair", true).AddField("player", player).AddField("entity", entity).AddField("healing", healthAfter - healthBefore).AddField("health_before", healthBefore).AddField("health_after", healthAfter));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E3D RID: 32317 RVA: 0x002C8C20 File Offset: 0x002C6E20
			public static void OnBuildingBlockUpgraded(global::BasePlayer player, global::BuildingBlock buildingBlock, global::BuildingGrade.Enum targetGrade, uint targetColor, ulong targetSkin)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("block_upgrade", true).AddField("player", player).AddField("entity", buildingBlock).AddField("old_grade", (int)buildingBlock.grade).AddField("new_grade", (int)targetGrade).AddField("color", targetColor).AddField("biome", Analytics.Azure.GetBiome(buildingBlock.transform.position)).AddField("skin_old", buildingBlock.skinID).AddField("skin", targetSkin));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E3E RID: 32318 RVA: 0x002C8CD4 File Offset: 0x002C6ED4
			public static void OnBuildingBlockDemolished(global::BasePlayer player, global::StabilityEntity buildingBlock)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("block_demolish", true).AddField("player", player).AddField("entity", buildingBlock));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E3F RID: 32319 RVA: 0x002C8D2C File Offset: 0x002C6F2C
			public static void OnPlayerInitializedWipeId(ulong userId, string wipeId)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("player_wipe_id_set", true).AddField("user_id", userId).AddField("player_wipe_id", wipeId));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E40 RID: 32320 RVA: 0x002C8D84 File Offset: 0x002C6F84
			public static void OnFreeUnderwaterCrate(global::BasePlayer player, global::FreeableLootContainer freeableLootContainer)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("crate_untied", true).AddField("player", player).AddField("entity", freeableLootContainer));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E41 RID: 32321 RVA: 0x002C8DDC File Offset: 0x002C6FDC
			public static void OnVehiclePurchased(global::BasePlayer player, global::BaseEntity vehicle)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("vehicle_purchase", true).AddField("player", player).AddField("entity", vehicle).AddField("price", vehicle));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E42 RID: 32322 RVA: 0x002C8E3C File Offset: 0x002C703C
			public static void OnMissionComplete(global::BasePlayer player, global::BaseMission mission, global::BaseMission.MissionFailReason? failReason = null)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					EventRecord eventRecord = EventRecord.New("mission_complete", true).AddField("player", player).AddField("mission", mission.shortname);
					if (failReason != null)
					{
						eventRecord.AddField("mission_succeed", false).AddField("fail_reason", failReason.Value.ToString());
					}
					else
					{
						eventRecord.AddField("mission_succeed", true);
					}
					Analytics.Azure.SubmitPoint(eventRecord);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E43 RID: 32323 RVA: 0x002C8EDC File Offset: 0x002C70DC
			public static void OnGamblingResult(global::BasePlayer player, global::BaseEntity entity, int scrapPaid, int scrapRecieved, Guid? gambleGroupId = null)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					EventRecord eventRecord = EventRecord.New("gambing", true).AddField("player", player).AddField("entity", entity).AddField("scrap_input", scrapPaid).AddField("scrap_output", scrapRecieved);
					if (gambleGroupId != null)
					{
						eventRecord.AddField("gamble_grouping", gambleGroupId.Value);
					}
					Analytics.Azure.SubmitPoint(eventRecord);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E44 RID: 32324 RVA: 0x002C8F68 File Offset: 0x002C7168
			public static void OnPlayerPinged(global::BasePlayer player, global::BasePlayer.PingType type, bool wasViaWheel)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("player_pinged", true).AddField("player", player).AddField("pingType", (int)type).AddField("viaWheel", wasViaWheel));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E45 RID: 32325 RVA: 0x002C8FC8 File Offset: 0x002C71C8
			public static void OnBagUnclaimed(global::BasePlayer player, global::SleepingBag bag)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("bag_unclaim", true).AddField("player", player).AddField("entity", bag));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E46 RID: 32326 RVA: 0x002C9020 File Offset: 0x002C7220
			public static void OnSteamAuth(ulong userId, ulong ownerUserId, string authResponse)
			{
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("steam_auth", true).AddField("user", userId).AddField("owner", ownerUserId).AddField("response", authResponse).AddField("server_port", Network.Net.sv.port).AddField("network_mode", Network.Net.sv.ProtocolId).AddField("player_count", global::BasePlayer.activePlayerList.Count).AddField("max_players", ConVar.Server.maxplayers).AddField("hostname", ConVar.Server.hostname).AddField("secure", Network.Net.sv.secure));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E47 RID: 32327 RVA: 0x002C90E8 File Offset: 0x002C72E8
			public static void OnBuildingBlockColorChanged(global::BasePlayer player, global::BuildingBlock block, uint oldColor, uint newColor)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("player_pinged", true).AddField("player", player).AddField("entity", block).AddField("color_old", oldColor).AddField("color_new", newColor).AddField("biome", Analytics.Azure.GetBiome(block.transform.position)));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E48 RID: 32328 RVA: 0x002C9170 File Offset: 0x002C7370
			public static void OnBurstModeToggled(global::BasePlayer player, global::BaseProjectile gun, bool state)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("burst_toggle", true).AddField("player", player).AddField("weapon", gun).AddField("enabled", state));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E49 RID: 32329 RVA: 0x002C91D0 File Offset: 0x002C73D0
			public static void OnParachuteUsed(global::BasePlayer player, float distanceTravelled, float deployHeight, float timeInAir)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("parachute_used", true).AddField("player", player).AddField("distanceTravelled", distanceTravelled).AddField("deployHeight", deployHeight).AddField("timeInAir", timeInAir));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E4A RID: 32330 RVA: 0x002C923C File Offset: 0x002C743C
			public static void OnTutorialStarted(global::BasePlayer player)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("tutorial_started", true).AddField("player", player));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E4B RID: 32331 RVA: 0x002C9288 File Offset: 0x002C7488
			public static void OnTutorialCompleted(global::BasePlayer player, float timeElapsed)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("tutorial_completed", true).AddField("player", player).AddLegacyTimespan("duration", TimeSpan.FromSeconds((double)timeElapsed)));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E4C RID: 32332 RVA: 0x002C92E4 File Offset: 0x002C74E4
			public static void OnTutorialQuit(global::BasePlayer player, string activeMissionName)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("tutorial_quit", true).AddField("player", player).AddField("activeMissionName", activeMissionName));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E4D RID: 32333 RVA: 0x002C933C File Offset: 0x002C753C
			public static void OnBaseInteract(global::BasePlayer player, global::BaseEntity entity)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("base_interaction", true).AddField("player", player).AddField("entity", entity));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E4E RID: 32334 RVA: 0x002C9394 File Offset: 0x002C7594
			public static void OnPlayerDeath(global::BasePlayer player, global::BasePlayer killer)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("player_death", true).AddField("player", player).AddField("killer", killer));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E4F RID: 32335 RVA: 0x002C93EC File Offset: 0x002C75EC
			public static void OnCarShredded(global::MagnetLiftable car, List<global::Item> produced)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					EventRecord eventRecord = EventRecord.New("car_shredded", true).AddField("player", car.associatedPlayer).AddField("car", car.GetBaseEntity());
					foreach (global::Item item in produced)
					{
						eventRecord.AddField("item_" + item.info.shortname, item);
					}
					Analytics.Azure.SubmitPoint(eventRecord);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E50 RID: 32336 RVA: 0x002C94A0 File Offset: 0x002C76A0
			public static void OnPlayerTick(global::BasePlayer player, Vector3 pos, in global::BasePlayer.CachedState tickState)
			{
				if (!Analytics.GameplayTickAnalyticsConVar)
				{
					return;
				}
				EventRecord record = EventRecord.New("player_tick", true).AddField("player_steamid", player.UserIDString).AddField("modelstate", (player.modelStateTick ?? player.modelState).flags).AddField("heldentity", (player.GetHeldEntity() != null) ? player.GetHeldEntity().ShortPrefabName : "").AddField("pitch", player.tickViewAngles.x).AddField("yaw", player.tickViewAngles.y).AddField("pos_x", pos.x).AddField("pos_y", pos.y).AddField("pos_z", pos.z).AddField("eye_pos_x", tickState.EyePos.x).AddField("eye_pos_y", tickState.EyePos.y).AddField("eye_pos_z", tickState.EyePos.z).AddField("mouse_delta_x", player.tickMouseDelta.x).AddField("mouse_delta_y", player.tickMouseDelta.y).AddField("mouse_delta_z", player.tickMouseDelta.z).AddField("parented", player.HasParent()).AddField("mounted", player.isMounted).AddField("admin", player.IsAdmin || player.IsDeveloper).AddField("water_factor", tickState.WaterFactor).AddField("Timestamp", DateTime.UtcNow);
				if (TickLogging.tickUploader.NeedsCreation())
				{
					if (Analytics.UseV2)
					{
						TickLogging.tickUploader = null;
					}
					else
					{
						BuildInfo buildInfo = BuildInfo.Current;
						bool flag = (buildInfo.Scm.Branch != null && buildInfo.Scm.Branch == "experimental/release") || buildInfo.Scm.Branch == "release";
						bool isEditor = UnityEngine.Application.isEditor;
						string str = (flag && !isEditor) ? "release" : (isEditor ? "editor" : "staging");
						TickLogging.tickUploader = AzureAnalyticsUploader.Create("player_ticks_" + str, TimeSpan.FromSeconds((double)TickLogging.tick_uploader_lifetime), AnalyticsDocumentMode.CSV);
					}
				}
				if (Analytics.UseV2)
				{
					TickLogging.TickTable.Append(record);
					return;
				}
				TickLogging.tickUploader.Append(record);
			}

			// Token: 0x06007E51 RID: 32337 RVA: 0x002C9710 File Offset: 0x002C7910
			public static void OnWallpaperPlaced(global::BasePlayer player, global::BuildingBlock buildingBlock, ulong skinID, int side, bool reskin)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("wallpaper_placed", true).AddField("player", player).AddField("buildingBlock", buildingBlock).AddField("skin", skinID).AddField("side", side).AddField("reskin", reskin));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E52 RID: 32338 RVA: 0x002C9788 File Offset: 0x002C7988
			public static void OnStartFish(global::BasePlayer player, global::Item lure, Vector3 targetPos)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("fishing_start", true).AddField("player", player).AddField("lure", lure).AddField("target_pos", targetPos));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E53 RID: 32339 RVA: 0x002C97E8 File Offset: 0x002C79E8
			public static void OnFailedFish(global::BasePlayer player, global::BaseFishingRod.FailReason reason)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("fishing_failed", true).AddField("player", player).AddField("fail_reason", (int)reason));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E54 RID: 32340 RVA: 0x002C9840 File Offset: 0x002C7A40
			public static void OnCaughtFish(global::BasePlayer player, global::Item item)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("fishing_caught", true).AddField("player", player).AddField("item", item));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E55 RID: 32341 RVA: 0x002C9898 File Offset: 0x002C7A98
			public static void OnPlayerChangeInjureState(global::BasePlayer player, global::BasePlayer.InjureState oldState, global::BasePlayer.InjureState newState)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("injure_state", true).AddField("player", player).AddField("old_state", (int)oldState).AddField("new_state", (int)newState));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E56 RID: 32342 RVA: 0x002C98F8 File Offset: 0x002C7AF8
			public static void OnPlayerLifeStoryEnd(global::BasePlayer player, PlayerLifeStory lifeStory)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("life_story_end", true).AddField("player", player).AddField("time_born", lifeStory.timeBorn).AddField("time_died", lifeStory.timeDied).AddField("meters_walked", lifeStory.metersWalked).AddField("meters_ran", lifeStory.metersRun).AddField("seconds_alive", lifeStory.secondsAlive).AddField("seconds_in_base", lifeStory.secondsInBase).AddField("seconds_in_wilderness", lifeStory.secondsWilderness).AddField("seconds_in_monument", lifeStory.secondsInMonument).AddField("seconds_driving", lifeStory.secondsDriving).AddField("seconds_flying", lifeStory.secondsFlying).AddField("seconds_boating", lifeStory.secondsBoating).AddField("seconds_sleeping", lifeStory.secondsSleeping).AddField("seconds_swimming", lifeStory.secondsSwimming).AddField("total_damage_taken", lifeStory.totalDamageTaken).AddField("total_healed", lifeStory.totalHealing).AddField("killed_players", lifeStory.killedPlayers).AddField("killed_animals", lifeStory.killedAnimals).AddField("killed_scientists", lifeStory.killedScientists).AddObject("death_info", lifeStory.deathInfo).AddObject("weapon_stats", lifeStory.weaponStats));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E57 RID: 32343 RVA: 0x002C9A90 File Offset: 0x002C7C90
			public static void OnServerRPC(global::BasePlayer player, uint nameID, byte[] data, int length)
			{
				if (!Analytics.Azure.GameplayAnalytics || !Analytics.GameplayRpcAnalyticsConVar)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("server_rpc", true).AddField("player", player).AddField("rpc", global::StringPool.Get(nameID)).AddField("data", data).AddField("length", length));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E58 RID: 32344 RVA: 0x002C9B08 File Offset: 0x002C7D08
			public static void OnClientRanCommand(Connection connection, string command)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("admin_command", true).AddField("steam_id", connection.userid).AddField("owner_id", connection.ownerid).AddField("ip", connection.ipaddress).AddField("auth_level", connection.authLevel).AddField("connected_time", connection.connectionTime).AddField("username", connection.username).AddField("command", command));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E59 RID: 32345 RVA: 0x002C9BB4 File Offset: 0x002C7DB4
			public static void OnPuzzleReset(global::PuzzleReset reset, float timeTaken, float timeSpentBlocked, float timeBlockedRadiation, float timeBeforeLooted)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					if (timeSpentBlocked != 0f)
					{
						if (reset.playersBlockReset)
						{
							if (reset.timeBetweenResets > 0f && reset.timeBetweenResets < 100000f)
							{
								List<global::SpawnGroup> spawnGroups = reset.GetSpawnGroups();
								if (spawnGroups.Count != 0)
								{
									string value = string.Join("|", from x in spawnGroups
									where x != null
									select x.name into x
									orderby x
									select x);
									EventRecord eventRecord = EventRecord.New("puzzle_reset", true).AddField("time_blocked_total", timeSpentBlocked).AddField("time_blocked_radiation", timeBlockedRadiation).AddField("time_intended", reset.timeBetweenResets).AddField("time_taken", timeTaken).AddField("time_until_looted", timeBeforeLooted).AddField("ai_zone_enabled", reset.CheckSleepingAIZForPlayers).AddField("player_radius", reset.playerDetectionRadius).AddField("ignore_above_ground", reset.ignoreAboveGroundPlayers).AddField("scales_with_population", reset.scaleWithServerPopulation).AddField("spawn_groups", value);
									global::AIInformationZone aizone = reset.GetAIZone();
									if (aizone != null)
									{
										eventRecord.AddField("zone_size", aizone.bounds.size);
										eventRecord.AddField("zone_size_magnitude", aizone.bounds.size.magnitude);
									}
									global::MonumentInfo monumentInfo = (from x in spawnGroups
									where x != null
									select x.GetComponentInParent<global::MonumentInfo>()).FirstOrDefault((global::MonumentInfo x) => x != null);
									if (monumentInfo != null)
									{
										eventRecord.AddField("monument", monumentInfo.name);
									}
									Analytics.Azure.SubmitPoint(eventRecord);
								}
							}
						}
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E5A RID: 32346 RVA: 0x002C9E24 File Offset: 0x002C8024
			public static void OnDeepSeaTraverse(global::BasePlayer entity, bool entering, float timeToWipe)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("deep_sea_traverse", true).AddField("player", entity).AddField("entering", entering).AddField("time_to_wipe", timeToWipe));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E5B RID: 32347 RVA: 0x002C9E84 File Offset: 0x002C8084
			public static void OnDeepSeaToggled(bool toggle)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("deep_sea_toggle", true).AddField("open", toggle));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E5C RID: 32348 RVA: 0x002C9ED0 File Offset: 0x002C80D0
			public static void OnPlayerBoatFinish(global::BasePlayer player, int blockCount, int deployableCount)
			{
				if (!Analytics.Azure.GameplayAnalytics)
				{
					return;
				}
				try
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("player_boat_finish", true).AddField("player", player).AddField("block_count", blockCount).AddField("deployable_count", deployableCount));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}

			// Token: 0x06007E5D RID: 32349 RVA: 0x002C9F30 File Offset: 0x002C8130
			private static string GetGenesAsString(global::GrowableEntity plant)
			{
				int key = global::GrowableGeneEncoding.EncodeGenesToInt(plant.Genes);
				string result;
				if (!Analytics.Azure.geneCache.TryGetValue(key, out result))
				{
					result = string.Join("", from x in plant.Genes.Genes
					group x by x.GetDisplayCharacter() into x
					orderby x.Key
					select x.Count<global::GrowableGene>().ToString() + x.Key);
				}
				return result;
			}

			// Token: 0x06007E5E RID: 32350 RVA: 0x002C9FE0 File Offset: 0x002C81E0
			private static string GetMonument(global::BaseEntity entity)
			{
				if (entity == null)
				{
					return null;
				}
				global::SpawnGroup spawnGroup = null;
				global::BaseCorpse baseCorpse = entity as global::BaseCorpse;
				if (baseCorpse != null)
				{
					spawnGroup = baseCorpse.spawnGroup;
				}
				if (spawnGroup == null)
				{
					global::SpawnPointInstance component = entity.GetComponent<global::SpawnPointInstance>();
					if (component != null)
					{
						spawnGroup = (component.parentSpawnPointUser as global::SpawnGroup);
					}
				}
				if (spawnGroup != null)
				{
					if (!string.IsNullOrEmpty(spawnGroup.category))
					{
						return spawnGroup.category;
					}
					if (spawnGroup.Monument != null)
					{
						return spawnGroup.Monument.name;
					}
				}
				global::MonumentInfo monumentInfo = global::TerrainMeta.Path.FindMonumentWithBoundsOverlap(entity.transform.position, null);
				if (monumentInfo != null)
				{
					return monumentInfo.name;
				}
				return null;
			}

			// Token: 0x06007E5F RID: 32351 RVA: 0x002CA090 File Offset: 0x002C8290
			private static string GetBiome(Vector3 position)
			{
				string result = null;
				TerrainBiome.Enum biomeMaxType = (TerrainBiome.Enum)global::TerrainMeta.BiomeMap.GetBiomeMaxType(position, -1);
				if (biomeMaxType <= TerrainBiome.Enum.Arctic)
				{
					switch (biomeMaxType)
					{
					case TerrainBiome.Enum.Arid:
						result = "arid";
						break;
					case TerrainBiome.Enum.Temperate:
						result = "grass";
						break;
					case TerrainBiome.Enum.Arid | TerrainBiome.Enum.Temperate:
						break;
					case TerrainBiome.Enum.Tundra:
						result = "tundra";
						break;
					default:
						if (biomeMaxType == TerrainBiome.Enum.Arctic)
						{
							result = "arctic";
						}
						break;
					}
				}
				else if (biomeMaxType != TerrainBiome.Enum.Jungle)
				{
					if (biomeMaxType == TerrainBiome.Enum.DeepSea)
					{
						result = "deepsea";
					}
				}
				else
				{
					result = "jungle";
				}
				return result;
			}

			// Token: 0x06007E60 RID: 32352 RVA: 0x002CA10C File Offset: 0x002C830C
			private static bool IsOcean(Vector3 position)
			{
				return global::TerrainMeta.TopologyMap.GetTopology(position) == 128;
			}

			// Token: 0x06007E61 RID: 32353 RVA: 0x002CA120 File Offset: 0x002C8320
			public static Dictionary<string, string> GetHardwareData()
			{
				string value;
				using (SHA256 sha = SHA256.Create())
				{
					value = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(SystemInfo.deviceUniqueIdentifier)));
				}
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary["device_name"] = SystemInfo.deviceName;
				dictionary["device_hash"] = value;
				dictionary["gpu_name"] = SystemInfo.graphicsDeviceName;
				dictionary["gpu_ram"] = SystemInfo.graphicsMemorySize.ToString();
				dictionary["gpu_vendor"] = SystemInfo.graphicsDeviceVendor;
				dictionary["gpu_version"] = SystemInfo.graphicsDeviceVersion;
				dictionary["gpu_shader_level"] = SystemInfo.graphicsShaderLevel.ToString();
				dictionary["gpu_max_buffer_size"] = SystemInfo.maxGraphicsBufferSize.ToString();
				dictionary["gpu_device_version"] = SystemInfo.graphicsDeviceVersion.ToString();
				dictionary["cpu_cores"] = SystemInfo.processorCount.ToString();
				dictionary["max_compute_work_size"] = SystemInfo.maxComputeWorkGroupSize.ToString();
				dictionary["max_compute_work_size_x"] = SystemInfo.maxComputeWorkGroupSizeX.ToString();
				dictionary["max_compute_work_size_y"] = SystemInfo.maxComputeWorkGroupSizeY.ToString();
				dictionary["max_compute_work_size_z"] = SystemInfo.maxComputeWorkGroupSizeZ.ToString();
				dictionary["cpu_frequency"] = SystemInfo.processorFrequency.ToString();
				dictionary["gpu_max_texture_size"] = SystemInfo.maxTextureSize.ToString();
				dictionary["cpu_name"] = SystemInfo.processorType.Trim();
				dictionary["system_memory"] = SystemInfo.systemMemorySize.ToString();
				dictionary["os"] = SystemInfo.operatingSystem;
				dictionary["supports_compute_shaders"] = SystemInfo.supportsComputeShaders.ToString();
				dictionary["supports_async_compute"] = SystemInfo.supportsAsyncCompute.ToString();
				dictionary["supports_async_gpu_readback"] = SystemInfo.supportsAsyncGPUReadback.ToString();
				dictionary["supports_3d_textures"] = SystemInfo.supports3DTextures.ToString();
				dictionary["supports_instancing"] = SystemInfo.supportsInstancing.ToString();
				return dictionary;
			}

			// Token: 0x06007E62 RID: 32354 RVA: 0x002CA37C File Offset: 0x002C857C
			public static Dictionary<string, string> GetApplicationData()
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary["unity"] = (UnityEngine.Application.unityVersion ?? "editor");
				string key = "changeset";
				BuildInfo buildInfo = BuildInfo.Current;
				dictionary[key] = (((buildInfo != null) ? buildInfo.Scm.ChangeId : null) ?? "editor");
				string key2 = "branch";
				BuildInfo buildInfo2 = BuildInfo.Current;
				dictionary[key2] = (((buildInfo2 != null) ? buildInfo2.Scm.Branch : null) ?? "editor");
				dictionary["network_version"] = 2621.ToString();
				Utf8String version = VersionInterface.GetVersion();
				dictionary["eos_sdk"] = (((version != null) ? version.ToString() : null) ?? "disabled");
				return dictionary;
			}

			// Token: 0x06007E63 RID: 32355 RVA: 0x002CA43C File Offset: 0x002C863C
			private static IEnumerator AggregateLoop()
			{
				int loop = 0;
				while (!Rust.Application.isQuitting)
				{
					yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(60f);
					if (Analytics.Azure.GameplayAnalytics)
					{
						yield return Analytics.Azure.TryCatch(Analytics.Azure.AggregatePlayers(false, true));
						if (loop % 60 == 0)
						{
							Analytics.Azure.PushServerInfo();
							yield return Analytics.Azure.TryCatch(Analytics.Azure.AggregateEntitiesAndItems());
							yield return Analytics.Azure.TryCatch(Analytics.Azure.AggregatePlayers(true, false));
							yield return Analytics.Azure.TryCatch(Analytics.Azure.AggregateTeams());
							Dictionary<Analytics.Azure.PendingItemsKey, Analytics.Azure.PendingItemsData> dict = Analytics.Azure.pendingItems;
							Analytics.Azure.pendingItems = new Dictionary<Analytics.Azure.PendingItemsKey, Analytics.Azure.PendingItemsData>();
							yield return Analytics.Azure.PushPendingItemsLoopAsync(dict);
						}
						int num = loop;
						loop = num + 1;
					}
				}
				yield break;
			}

			// Token: 0x06007E64 RID: 32356 RVA: 0x002CA444 File Offset: 0x002C8644
			private static IEnumerator TryCatch(IEnumerator coroutine)
			{
				for (;;)
				{
					try
					{
						if (!coroutine.MoveNext())
						{
							yield break;
						}
					}
					catch (Exception exception)
					{
						UnityEngine.Debug.LogException(exception);
						yield break;
					}
					yield return coroutine.Current;
				}
				yield break;
			}

			// Token: 0x06007E65 RID: 32357 RVA: 0x002CA454 File Offset: 0x002C8654
			private static IEnumerator AggregateEntitiesAndItems()
			{
				List<global::BaseNetworkable> entityQueue = new List<global::BaseNetworkable>();
				entityQueue.Clear();
				int totalCount = global::BaseNetworkable.serverEntities.Count;
				entityQueue.AddRange(global::BaseNetworkable.serverEntities);
				Dictionary<string, int> itemDict = new Dictionary<string, int>();
				Dictionary<Analytics.Azure.EntityKey, int> entityDict = new Dictionary<Analytics.Azure.EntityKey, int>();
				yield return null;
				UnityEngine.Debug.Log("Starting to aggregate entities & items...");
				DateTime startTime = DateTime.UtcNow;
				Stopwatch watch = Stopwatch.StartNew();
				foreach (global::BaseNetworkable entity in entityQueue)
				{
					if (watch.ElapsedMilliseconds > (long)Analytics.Azure.MaxMSPerFrame)
					{
						yield return null;
						watch.Restart();
					}
					if (!(entity == null) && !entity.IsDestroyed)
					{
						Analytics.Azure.EntityKey key = new Analytics.Azure.EntityKey
						{
							PrefabId = entity.prefabID
						};
						global::BuildingBlock buildingBlock = entity as global::BuildingBlock;
						if (buildingBlock != null)
						{
							key.Grade = (int)(buildingBlock.grade + 1);
						}
						int num;
						entityDict.TryGetValue(key, out num);
						entityDict[key] = num + 1;
						if (!(entity is global::LootContainer))
						{
							global::BasePlayer basePlayer = entity as global::BasePlayer;
							if ((basePlayer == null || !basePlayer.IsNpc) && !(entity is global::NPCPlayer))
							{
								global::BasePlayer basePlayer2 = entity as global::BasePlayer;
								if (basePlayer2 != null)
								{
									Analytics.Azure.AddItemsToDict(basePlayer2.inventory.containerMain, itemDict);
									Analytics.Azure.AddItemsToDict(basePlayer2.inventory.containerBelt, itemDict);
									Analytics.Azure.AddItemsToDict(basePlayer2.inventory.containerWear, itemDict);
								}
								else
								{
									global::IItemContainerEntity itemContainerEntity = entity as global::IItemContainerEntity;
									if (itemContainerEntity != null)
									{
										Analytics.Azure.AddItemsToDict(itemContainerEntity.inventory, itemDict);
									}
									else
									{
										global::DroppedItemContainer droppedItemContainer = entity as global::DroppedItemContainer;
										if (droppedItemContainer != null && droppedItemContainer.inventory != null)
										{
											Analytics.Azure.AddItemsToDict(droppedItemContainer.inventory, itemDict);
										}
									}
								}
								entity = null;
							}
						}
					}
				}
				List<global::BaseNetworkable>.Enumerator enumerator = default(List<global::BaseNetworkable>.Enumerator);
				UnityEngine.Debug.Log(string.Format("Took {0}s to aggregate {1} entities & items...", Math.Round(DateTime.UtcNow.Subtract(startTime).TotalSeconds, 1), totalCount));
				DateTime utcNow = DateTime.UtcNow;
				Analytics.Azure.SubmitPoint(EventRecord.New("entity_sum", true).AddObject("counts", from x in entityDict
				select new Analytics.Azure.EntitySumItem
				{
					PrefabId = x.Key.PrefabId,
					Grade = x.Key.Grade,
					Count = x.Value
				}));
				yield return null;
				Analytics.Azure.SubmitPoint(EventRecord.New("item_sum", true).AddObject("counts", itemDict));
				yield return null;
				yield break;
				yield break;
			}

			// Token: 0x06007E66 RID: 32358 RVA: 0x002CA45C File Offset: 0x002C865C
			private static void AddItemsToDict(global::ItemContainer container, Dictionary<string, int> dict)
			{
				if (container == null || container.itemList == null)
				{
					return;
				}
				foreach (global::Item item in container.itemList)
				{
					string shortname = item.info.shortname;
					int num;
					dict.TryGetValue(shortname, out num);
					dict[shortname] = num + item.amount;
					if (item.contents != null)
					{
						Analytics.Azure.AddItemsToDict(item.contents, dict);
					}
				}
			}

			// Token: 0x06007E67 RID: 32359 RVA: 0x002CA4F0 File Offset: 0x002C86F0
			private static IEnumerator PushPendingItemsLoopAsync(Dictionary<Analytics.Azure.PendingItemsKey, Analytics.Azure.PendingItemsData> dict)
			{
				Stopwatch watch = Stopwatch.StartNew();
				foreach (Analytics.Azure.PendingItemsData pendingItemsData in dict.Values)
				{
					try
					{
						Analytics.Azure.LogResource(pendingItemsData.Key.Consumed ? Analytics.Azure.ResourceMode.Consumed : Analytics.Azure.ResourceMode.Produced, pendingItemsData.category, pendingItemsData.Key.Item, pendingItemsData.amount, null, null, false, null, 0UL, pendingItemsData.Key.Entity, null, null, 0UL);
					}
					catch (Exception exception)
					{
						UnityEngine.Debug.LogException(exception);
					}
					Analytics.Azure.PendingItemsData pendingItemsData2 = pendingItemsData;
					Facepunch.Pool.Free<Analytics.Azure.PendingItemsData>(ref pendingItemsData2);
					if (watch.ElapsedMilliseconds > (long)Analytics.Azure.MaxMSPerFrame)
					{
						yield return null;
						watch.Restart();
					}
				}
				Dictionary<Analytics.Azure.PendingItemsKey, Analytics.Azure.PendingItemsData>.ValueCollection.Enumerator enumerator = default(Dictionary<Analytics.Azure.PendingItemsKey, Analytics.Azure.PendingItemsData>.ValueCollection.Enumerator);
				dict.Clear();
				yield break;
				yield break;
			}

			// Token: 0x06007E68 RID: 32360 RVA: 0x002CA500 File Offset: 0x002C8700
			public static void AddPendingItems(global::BaseEntity entity, string itemName, int amount, string category, bool consumed = true, bool perEntity = false)
			{
				Analytics.Azure.PendingItemsKey key = new Analytics.Azure.PendingItemsKey
				{
					Entity = entity.ShortPrefabName,
					Category = category,
					Item = itemName,
					Consumed = consumed,
					EntityId = (perEntity ? entity.net.ID : default(NetworkableId))
				};
				Analytics.Azure.PendingItemsData pendingItemsData;
				if (!Analytics.Azure.pendingItems.TryGetValue(key, out pendingItemsData))
				{
					pendingItemsData = Facepunch.Pool.Get<Analytics.Azure.PendingItemsData>();
					pendingItemsData.Key = key;
					pendingItemsData.category = category;
					Analytics.Azure.pendingItems[key] = pendingItemsData;
				}
				pendingItemsData.amount += amount;
			}

			// Token: 0x06007E69 RID: 32361 RVA: 0x002CA59C File Offset: 0x002C879C
			private static IEnumerator AggregatePlayers(bool blueprints = false, bool positions = false)
			{
				Stopwatch watch = Stopwatch.StartNew();
				Dictionary<int, int> playerBps = blueprints ? new Dictionary<int, int>() : null;
				List<Analytics.Azure.PlayerAggregate> playerPositions = positions ? Facepunch.Pool.Get<List<Analytics.Azure.PlayerAggregate>>() : null;
				foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
				{
					if (!(basePlayer == null) && !basePlayer.IsDestroyed)
					{
						if (blueprints)
						{
							foreach (int key in basePlayer.PersistantPlayerInfo.unlockedItems)
							{
								int num;
								playerBps.TryGetValue(key, out num);
								playerBps[key] = num + 1;
							}
						}
						if (positions)
						{
							Analytics.Azure.PlayerAggregate playerAggregate = Facepunch.Pool.Get<Analytics.Azure.PlayerAggregate>();
							playerAggregate.UserId = basePlayer.UserIDString;
							playerAggregate.Position = basePlayer.transform.position;
							playerAggregate.Direction = basePlayer.eyes.bodyRotation.eulerAngles;
							foreach (global::Item item in basePlayer.inventory.containerBelt.itemList)
							{
								playerAggregate.Hotbar.Add(item.info.shortname);
							}
							foreach (global::Item item2 in basePlayer.inventory.containerWear.itemList)
							{
								playerAggregate.Worn.Add(item2.info.shortname);
							}
							Analytics.Azure.PlayerAggregate playerAggregate2 = playerAggregate;
							global::Item activeItem = basePlayer.GetActiveItem();
							playerAggregate2.ActiveItem = ((activeItem != null) ? activeItem.info.shortname : null);
							playerAggregate.Biome = Analytics.Azure.GetBiome(basePlayer.transform.position);
							playerPositions.Add(playerAggregate);
						}
						if (watch.ElapsedMilliseconds > (long)Analytics.Azure.MaxMSPerFrame)
						{
							yield return null;
							watch.Restart();
						}
					}
				}
				ListHashSet<global::BasePlayer>.Enumerator enumerator = default(ListHashSet<global::BasePlayer>.Enumerator);
				if (blueprints)
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("blueprint_aggregate_online", true).AddObject("blueprints", from x in playerBps
					select new
					{
						Key = global::ItemManager.FindItemDefinition(x.Key).shortname,
						value = x.Value
					}));
				}
				if (positions)
				{
					Analytics.Azure.SubmitPoint(EventRecord.New("player_positions", true).AddObject("positions", playerPositions).AddObject("player_count", playerPositions.Count));
					Facepunch.Pool.Free<Analytics.Azure.PlayerAggregate>(ref playerPositions, true);
				}
				yield break;
				yield break;
			}

			// Token: 0x06007E6A RID: 32362 RVA: 0x002CA5B4 File Offset: 0x002C87B4
			private static IEnumerator AggregateTeams()
			{
				yield return null;
				HashSet<ulong> teamIds = new HashSet<ulong>();
				int inTeam = 0;
				int notInTeam = 0;
				foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
				{
					if (basePlayer != null && !basePlayer.IsDestroyed && basePlayer.currentTeam != 0UL)
					{
						teamIds.Add(basePlayer.currentTeam);
						int num = inTeam;
						inTeam = num + 1;
					}
					else
					{
						int num = notInTeam;
						notInTeam = num + 1;
					}
				}
				yield return null;
				Stopwatch watch = Stopwatch.StartNew();
				List<Analytics.Azure.TeamInfo> teams = Facepunch.Pool.Get<List<Analytics.Azure.TeamInfo>>();
				foreach (ulong teamID in teamIds)
				{
					global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindTeam(teamID);
					if (playerTeam != null && (playerTeam.members != null & playerTeam.members.Count > 0))
					{
						Analytics.Azure.TeamInfo teamInfo = Facepunch.Pool.Get<Analytics.Azure.TeamInfo>();
						teams.Add(teamInfo);
						foreach (ulong num2 in playerTeam.members)
						{
							global::BasePlayer basePlayer2 = global::RelationshipManager.FindByID(num2);
							if (basePlayer2 != null && !basePlayer2.IsDestroyed && basePlayer2.IsConnected && !basePlayer2.IsSleeping())
							{
								teamInfo.online.Add(SingletonComponent<global::ServerMgr>.Instance.persistance.GetUserWipeId(num2));
							}
							else
							{
								teamInfo.offline.Add(SingletonComponent<global::ServerMgr>.Instance.persistance.GetUserWipeId(num2));
							}
						}
						teamInfo.member_count = teamInfo.online.Count + teamInfo.offline.Count;
						if (watch.ElapsedMilliseconds > (long)Analytics.Azure.MaxMSPerFrame)
						{
							yield return null;
							watch.Restart();
						}
					}
				}
				HashSet<ulong>.Enumerator enumerator2 = default(HashSet<ulong>.Enumerator);
				Analytics.Azure.SubmitPoint(EventRecord.New("online_teams", true).AddObject("teams", teams).AddField("users_in_team", inTeam).AddField("users_not_in_team", notInTeam));
				foreach (Analytics.Azure.TeamInfo teamInfo2 in teams)
				{
					Facepunch.Pool.Free<Analytics.Azure.TeamInfo>(ref teamInfo2);
				}
				Facepunch.Pool.Free<Analytics.Azure.TeamInfo>(ref teams, false);
				yield break;
				yield break;
			}

			// Token: 0x0400787A RID: 30842
			private static Dictionary<Analytics.Azure.FiredProjectileKey, Analytics.Azure.PendingFiredProjectile> trackedProjectiles = new Dictionary<Analytics.Azure.FiredProjectileKey, Analytics.Azure.PendingFiredProjectile>();

			// Token: 0x0400787B RID: 30843
			private static Dictionary<int, string> geneCache = new Dictionary<int, string>();

			// Token: 0x0400787C RID: 30844
			public static int MaxMSPerFrame = 5;

			// Token: 0x0400787D RID: 30845
			private static Dictionary<Analytics.Azure.PendingItemsKey, Analytics.Azure.PendingItemsData> pendingItems = new Dictionary<Analytics.Azure.PendingItemsKey, Analytics.Azure.PendingItemsData>();

			// Token: 0x0200160F RID: 5647
			public enum ResourceMode
			{
				// Token: 0x0400787F RID: 30847
				Produced,
				// Token: 0x04007880 RID: 30848
				Consumed
			}

			// Token: 0x02001610 RID: 5648
			private static class EventIds
			{
				// Token: 0x04007881 RID: 30849
				public const string EntityBuilt = "entity_built";

				// Token: 0x04007882 RID: 30850
				public const string EntityPickup = "entity_pickup";

				// Token: 0x04007883 RID: 30851
				public const string EntityDamage = "entity_damage";

				// Token: 0x04007884 RID: 30852
				public const string PlayerRespawn = "player_respawn";

				// Token: 0x04007885 RID: 30853
				public const string ExplosiveLaunched = "explosive_launch";

				// Token: 0x04007886 RID: 30854
				public const string Explosion = "explosion";

				// Token: 0x04007887 RID: 30855
				public const string ItemEvent = "item_event";

				// Token: 0x04007888 RID: 30856
				public const string EntitySum = "entity_sum";

				// Token: 0x04007889 RID: 30857
				public const string ItemSum = "item_sum";

				// Token: 0x0400788A RID: 30858
				public const string ItemDespawn = "item_despawn";

				// Token: 0x0400788B RID: 30859
				public const string ItemDropped = "item_drop";

				// Token: 0x0400788C RID: 30860
				public const string ItemPickup = "item_pickup";

				// Token: 0x0400788D RID: 30861
				public const string AntihackViolation = "antihack_violation";

				// Token: 0x0400788E RID: 30862
				public const string AntihackViolationDetailed = "antihack_violation_detailed";

				// Token: 0x0400788F RID: 30863
				public const string PlayerConnect = "player_connect";

				// Token: 0x04007890 RID: 30864
				public const string PlayerDisconnect = "player_disconnect";

				// Token: 0x04007891 RID: 30865
				public const string ConsumableUsed = "consumeable_used";

				// Token: 0x04007892 RID: 30866
				public const string MedUsed = "med_used";

				// Token: 0x04007893 RID: 30867
				public const string ResearchStarted = "research_start";

				// Token: 0x04007894 RID: 30868
				public const string BlueprintLearned = "blueprint_learned";

				// Token: 0x04007895 RID: 30869
				public const string TeamChanged = "team_change";

				// Token: 0x04007896 RID: 30870
				public const string EntityAuthChange = "auth_change";

				// Token: 0x04007897 RID: 30871
				public const string VendingOrderChanged = "vending_changed";

				// Token: 0x04007898 RID: 30872
				public const string VendingSale = "vending_sale";

				// Token: 0x04007899 RID: 30873
				public const string ChatMessage = "chat";

				// Token: 0x0400789A RID: 30874
				public const string BlockUpgrade = "block_upgrade";

				// Token: 0x0400789B RID: 30875
				public const string BlockDemolish = "block_demolish";

				// Token: 0x0400789C RID: 30876
				public const string ItemRepair = "item_repair";

				// Token: 0x0400789D RID: 30877
				public const string EntityRepair = "entity_repair";

				// Token: 0x0400789E RID: 30878
				public const string ItemSkinned = "item_skinned";

				// Token: 0x0400789F RID: 30879
				public const string EntitySkinned = "entity_skinned";

				// Token: 0x040078A0 RID: 30880
				public const string ItemAggregate = "item_aggregate";

				// Token: 0x040078A1 RID: 30881
				public const string CodelockChanged = "code_change";

				// Token: 0x040078A2 RID: 30882
				public const string CodelockEntered = "code_enter";

				// Token: 0x040078A3 RID: 30883
				public const string SleepingBagAssign = "sleeping_bag_assign";

				// Token: 0x040078A4 RID: 30884
				public const string FallDamage = "fall_damage";

				// Token: 0x040078A5 RID: 30885
				public const string PlayerWipeIdSet = "player_wipe_id_set";

				// Token: 0x040078A6 RID: 30886
				public const string ServerInfo = "server_info";

				// Token: 0x040078A7 RID: 30887
				public const string UnderwaterCrateUntied = "crate_untied";

				// Token: 0x040078A8 RID: 30888
				public const string VehiclePurchased = "vehicle_purchase";

				// Token: 0x040078A9 RID: 30889
				public const string NPCVendor = "npc_vendor";

				// Token: 0x040078AA RID: 30890
				public const string BlueprintsOnline = "blueprint_aggregate_online";

				// Token: 0x040078AB RID: 30891
				public const string PlayerPositions = "player_positions";

				// Token: 0x040078AC RID: 30892
				public const string ProjectileInvalid = "projectile_invalid";

				// Token: 0x040078AD RID: 30893
				public const string ItemDefinitions = "item_definitions";

				// Token: 0x040078AE RID: 30894
				public const string KeycardSwiped = "keycard_swiped";

				// Token: 0x040078AF RID: 30895
				public const string EntitySpawned = "entity_spawned";

				// Token: 0x040078B0 RID: 30896
				public const string EntityKilled = "entity_killed";

				// Token: 0x040078B1 RID: 30897
				public const string HackableCrateStarted = "hackable_crate_started";

				// Token: 0x040078B2 RID: 30898
				public const string HackableCrateEnded = "hackable_crate_ended";

				// Token: 0x040078B3 RID: 30899
				public const string StashHidden = "stash_hidden";

				// Token: 0x040078B4 RID: 30900
				public const string StashRevealed = "stash_reveal";

				// Token: 0x040078B5 RID: 30901
				public const string EntityManifest = "entity_manifest";

				// Token: 0x040078B6 RID: 30902
				public const string LootEntity = "loot_entity";

				// Token: 0x040078B7 RID: 30903
				public const string OnlineTeams = "online_teams";

				// Token: 0x040078B8 RID: 30904
				public const string Gambling = "gambing";

				// Token: 0x040078B9 RID: 30905
				public const string BuildingBlockColor = "building_block_color";

				// Token: 0x040078BA RID: 30906
				public const string MissionComplete = "mission_complete";

				// Token: 0x040078BB RID: 30907
				public const string PlayerPinged = "player_pinged";

				// Token: 0x040078BC RID: 30908
				public const string BagUnclaim = "bag_unclaim";

				// Token: 0x040078BD RID: 30909
				public const string SteamAuth = "steam_auth";

				// Token: 0x040078BE RID: 30910
				public const string ParachuteUsed = "parachute_used";

				// Token: 0x040078BF RID: 30911
				public const string MountEntity = "mount";

				// Token: 0x040078C0 RID: 30912
				public const string DismountEntity = "dismount";

				// Token: 0x040078C1 RID: 30913
				public const string BurstToggle = "burst_toggle";

				// Token: 0x040078C2 RID: 30914
				public const string TutorialStarted = "tutorial_started";

				// Token: 0x040078C3 RID: 30915
				public const string TutorialCompleted = "tutorial_completed";

				// Token: 0x040078C4 RID: 30916
				public const string TutorialQuit = "tutorial_quit";

				// Token: 0x040078C5 RID: 30917
				public const string BaseInteraction = "base_interaction";

				// Token: 0x040078C6 RID: 30918
				public const string PlayerDeath = "player_death";

				// Token: 0x040078C7 RID: 30919
				public const string CarShredded = "car_shredded";

				// Token: 0x040078C8 RID: 30920
				public const string PlayerTick = "player_tick";

				// Token: 0x040078C9 RID: 30921
				public const string WallpaperPlaced = "wallpaper_placed";

				// Token: 0x040078CA RID: 30922
				public const string StartFish = "fishing_start";

				// Token: 0x040078CB RID: 30923
				public const string FailedFish = "fishing_failed";

				// Token: 0x040078CC RID: 30924
				public const string CaughtFish = "fishing_caught";

				// Token: 0x040078CD RID: 30925
				public const string InjureStateChange = "injure_state";

				// Token: 0x040078CE RID: 30926
				public const string LifeStoryEnd = "life_story_end";

				// Token: 0x040078CF RID: 30927
				public const string ServerRPC = "server_rpc";

				// Token: 0x040078D0 RID: 30928
				public const string AdminCommand = "admin_command";

				// Token: 0x040078D1 RID: 30929
				public const string PuzzleReset = "puzzle_reset";

				// Token: 0x040078D2 RID: 30930
				public const string DeepSeaTraverse = "deep_sea_traverse";

				// Token: 0x040078D3 RID: 30931
				public const string DeepSeaToggle = "deep_sea_toggle";

				// Token: 0x040078D4 RID: 30932
				public const string PlayerBoatFinish = "player_boat_finish";
			}

			// Token: 0x02001611 RID: 5649
			private struct SimpleItemAmount
			{
				// Token: 0x06007E6C RID: 32364 RVA: 0x002CA5E4 File Offset: 0x002C87E4
				public SimpleItemAmount(global::Item item)
				{
					this.ItemName = item.info.shortname;
					this.Amount = item.amount;
					this.Skin = item.skin;
					this.Condition = item.conditionNormalized;
				}

				// Token: 0x040078D5 RID: 30933
				public string ItemName;

				// Token: 0x040078D6 RID: 30934
				public int Amount;

				// Token: 0x040078D7 RID: 30935
				public ulong Skin;

				// Token: 0x040078D8 RID: 30936
				public float Condition;
			}

			// Token: 0x02001612 RID: 5650
			private struct FiredProjectileKey : IEquatable<Analytics.Azure.FiredProjectileKey>
			{
				// Token: 0x06007E6D RID: 32365 RVA: 0x002CA61C File Offset: 0x002C881C
				public FiredProjectileKey(ulong userId, int projectileId)
				{
					this.UserId = userId;
					this.ProjectileId = projectileId;
				}

				// Token: 0x06007E6E RID: 32366 RVA: 0x002CA62C File Offset: 0x002C882C
				public bool Equals(Analytics.Azure.FiredProjectileKey other)
				{
					return other.UserId == this.UserId && other.ProjectileId == this.ProjectileId;
				}

				// Token: 0x040078D9 RID: 30937
				public ulong UserId;

				// Token: 0x040078DA RID: 30938
				public int ProjectileId;
			}

			// Token: 0x02001613 RID: 5651
			private class PendingFiredProjectile : Facepunch.Pool.IPooled
			{
				// Token: 0x06007E6F RID: 32367 RVA: 0x002CA64C File Offset: 0x002C884C
				public void EnterPool()
				{
					this.Hit = false;
					this.Record = null;
					this.FiredProjectile = null;
				}

				// Token: 0x06007E70 RID: 32368 RVA: 0x002CA664 File Offset: 0x002C8864
				public void LeavePool()
				{
				}

				// Token: 0x040078DB RID: 30939
				public EventRecord Record;

				// Token: 0x040078DC RID: 30940
				public global::BasePlayer.FiredProjectile FiredProjectile;

				// Token: 0x040078DD RID: 30941
				public bool Hit;
			}

			// Token: 0x02001614 RID: 5652
			[JsonModel]
			private struct EntitySumItem
			{
				// Token: 0x040078DE RID: 30942
				public uint PrefabId;

				// Token: 0x040078DF RID: 30943
				public int Count;

				// Token: 0x040078E0 RID: 30944
				public int Grade;
			}

			// Token: 0x02001615 RID: 5653
			private struct EntityKey : IEquatable<Analytics.Azure.EntityKey>
			{
				// Token: 0x06007E72 RID: 32370 RVA: 0x002CA670 File Offset: 0x002C8870
				public bool Equals(Analytics.Azure.EntityKey other)
				{
					return this.PrefabId == other.PrefabId && this.Grade == other.Grade;
				}

				// Token: 0x06007E73 RID: 32371 RVA: 0x002CA690 File Offset: 0x002C8890
				public override int GetHashCode()
				{
					return (17 * 23 + this.PrefabId.GetHashCode()) * 31 + this.Grade.GetHashCode();
				}

				// Token: 0x040078E1 RID: 30945
				public uint PrefabId;

				// Token: 0x040078E2 RID: 30946
				public int Grade;
			}

			// Token: 0x02001616 RID: 5654
			private class PendingItemsData : Facepunch.Pool.IPooled
			{
				// Token: 0x06007E74 RID: 32372 RVA: 0x002CA6B4 File Offset: 0x002C88B4
				public void EnterPool()
				{
					this.Key = default(Analytics.Azure.PendingItemsKey);
					this.amount = 0;
					this.category = null;
				}

				// Token: 0x06007E75 RID: 32373 RVA: 0x002CA6D0 File Offset: 0x002C88D0
				public void LeavePool()
				{
				}

				// Token: 0x040078E3 RID: 30947
				public Analytics.Azure.PendingItemsKey Key;

				// Token: 0x040078E4 RID: 30948
				public int amount;

				// Token: 0x040078E5 RID: 30949
				public string category;
			}

			// Token: 0x02001617 RID: 5655
			private struct PendingItemsKey : IEquatable<Analytics.Azure.PendingItemsKey>
			{
				// Token: 0x06007E77 RID: 32375 RVA: 0x002CA6DC File Offset: 0x002C88DC
				public bool Equals(Analytics.Azure.PendingItemsKey other)
				{
					return this.Item == other.Item && this.Entity == other.Entity && this.EntityId == other.EntityId && this.Consumed == other.Consumed && this.Category == other.Category;
				}

				// Token: 0x06007E78 RID: 32376 RVA: 0x002CA744 File Offset: 0x002C8944
				public override int GetHashCode()
				{
					return ((((17 * 23 + this.Item.GetHashCode()) * 31 + this.Consumed.GetHashCode()) * 37 + this.Entity.GetHashCode()) * 47 + this.Category.GetHashCode()) * 53 + this.EntityId.GetHashCode();
				}

				// Token: 0x040078E6 RID: 30950
				public string Item;

				// Token: 0x040078E7 RID: 30951
				public bool Consumed;

				// Token: 0x040078E8 RID: 30952
				public string Entity;

				// Token: 0x040078E9 RID: 30953
				public string Category;

				// Token: 0x040078EA RID: 30954
				public NetworkableId EntityId;
			}

			// Token: 0x02001618 RID: 5656
			[JsonModel]
			private class PlayerAggregate : Facepunch.Pool.IPooled
			{
				// Token: 0x06007E79 RID: 32377 RVA: 0x002CA7A4 File Offset: 0x002C89A4
				public void EnterPool()
				{
					this.UserId = null;
					this.Position = default(Vector3);
					this.Direction = default(Vector3);
					this.Hotbar.Clear();
					this.Worn.Clear();
					this.ActiveItem = null;
					this.Biome = null;
				}

				// Token: 0x06007E7A RID: 32378 RVA: 0x002CA7F4 File Offset: 0x002C89F4
				public void LeavePool()
				{
				}

				// Token: 0x040078EB RID: 30955
				public string UserId;

				// Token: 0x040078EC RID: 30956
				public Vector3 Position;

				// Token: 0x040078ED RID: 30957
				public Vector3 Direction;

				// Token: 0x040078EE RID: 30958
				public List<string> Hotbar = new List<string>();

				// Token: 0x040078EF RID: 30959
				public List<string> Worn = new List<string>();

				// Token: 0x040078F0 RID: 30960
				public string ActiveItem;

				// Token: 0x040078F1 RID: 30961
				public string Biome;
			}

			// Token: 0x02001619 RID: 5657
			[JsonModel]
			private class TeamInfo : Facepunch.Pool.IPooled
			{
				// Token: 0x06007E7C RID: 32380 RVA: 0x002CA818 File Offset: 0x002C8A18
				public void EnterPool()
				{
					this.online.Clear();
					this.offline.Clear();
					this.member_count = 0;
				}

				// Token: 0x06007E7D RID: 32381 RVA: 0x002CA838 File Offset: 0x002C8A38
				public void LeavePool()
				{
				}

				// Token: 0x040078F2 RID: 30962
				public List<string> online = new List<string>();

				// Token: 0x040078F3 RID: 30963
				public List<string> offline = new List<string>();

				// Token: 0x040078F4 RID: 30964
				public int member_count;
			}
		}

		// Token: 0x02001621 RID: 5665
		public class AzureWebInterface
		{
			// Token: 0x17000AA3 RID: 2723
			// (get) Token: 0x06007EBC RID: 32444 RVA: 0x002CBAC4 File Offset: 0x002C9CC4
			public int PendingCount
			{
				get
				{
					return this.uploadQueue.Count;
				}
			}

			// Token: 0x06007EBD RID: 32445 RVA: 0x002CBAD4 File Offset: 0x002C9CD4
			public AzureWebInterface(bool isClient)
			{
				this.IsClient = isClient;
				Task.Run(new Func<Task>(this.UploadSchedulingThread));
			}

			// Token: 0x06007EBE RID: 32446 RVA: 0x002CBB3C File Offset: 0x002C9D3C
			public void EnqueueEvent(EventRecord point)
			{
				if (!this.IsClient && !string.IsNullOrEmpty(Analytics.GetContainerUrl()))
				{
					if (this.GameplayBulkUploader.NeedsCreation())
					{
						this.GameplayBulkUploader = AzureAnalyticsUploader.Create("gameplay_events", TimeSpan.FromMinutes(5.0), AnalyticsDocumentMode.JSON);
						this.GameplayBulkUploader.UseJsonDataObject = true;
					}
					this.GameplayBulkUploader.Append(point);
					return;
				}
				point.MarkSubmitted();
				this.uploadQueue.Enqueue(point);
			}

			// Token: 0x06007EBF RID: 32447 RVA: 0x002CBBB4 File Offset: 0x002C9DB4
			private Task UploadSchedulingThread()
			{
				Analytics.AzureWebInterface.<UploadSchedulingThread>d__16 <UploadSchedulingThread>d__;
				<UploadSchedulingThread>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
				<UploadSchedulingThread>d__.<>4__this = this;
				<UploadSchedulingThread>d__.<>1__state = -1;
				<UploadSchedulingThread>d__.<>t__builder.Start<Analytics.AzureWebInterface.<UploadSchedulingThread>d__16>(ref <UploadSchedulingThread>d__);
				return <UploadSchedulingThread>d__.<>t__builder.Task;
			}

			// Token: 0x06007EC0 RID: 32448 RVA: 0x002CBBF8 File Offset: 0x002C9DF8
			private void SerializeEvents(List<EventRecord> records, MemoryStream stream)
			{
				int num = 0;
				Utf8ValueStringBuilder utf8ValueStringBuilder = ZString.CreateUtf8StringBuilder();
				try
				{
					utf8ValueStringBuilder.Append("[");
					foreach (EventRecord eventRecord in records)
					{
						if (num > 0)
						{
							utf8ValueStringBuilder.Append(',');
						}
						eventRecord.SerializeAsJson(ref utf8ValueStringBuilder, true);
						num++;
					}
					utf8ValueStringBuilder.Append("]");
					utf8ValueStringBuilder.WriteTo(stream);
				}
				finally
				{
					utf8ValueStringBuilder.Dispose();
				}
			}

			// Token: 0x06007EC1 RID: 32449 RVA: 0x002CBC98 File Offset: 0x002C9E98
			private Task UploadAsync(List<EventRecord> records, bool useStoredAuthTicket = false)
			{
				Analytics.AzureWebInterface.<UploadAsync>d__18 <UploadAsync>d__;
				<UploadAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
				<UploadAsync>d__.<>4__this = this;
				<UploadAsync>d__.records = records;
				<UploadAsync>d__.<>1__state = -1;
				<UploadAsync>d__.<>t__builder.Start<Analytics.AzureWebInterface.<UploadAsync>d__18>(ref <UploadAsync>d__);
				return <UploadAsync>d__.<>t__builder.Task;
			}

			// Token: 0x0400792E RID: 31022
			public static readonly Analytics.AzureWebInterface client = new Analytics.AzureWebInterface(true);

			// Token: 0x0400792F RID: 31023
			public static readonly Analytics.AzureWebInterface server = new Analytics.AzureWebInterface(false);

			// Token: 0x04007930 RID: 31024
			public AzureAnalyticsUploader GameplayBulkUploader;

			// Token: 0x04007931 RID: 31025
			public static AnalyticsTable GameplayEventsTableServer = new AnalyticsTable("gameplay_events", TimeSpan.FromMinutes(5.0), AnalyticsDocumentMode.JSON, true);

			// Token: 0x04007932 RID: 31026
			public bool IsClient;

			// Token: 0x04007933 RID: 31027
			public int MaxRetries = 1;

			// Token: 0x04007934 RID: 31028
			public int FlushSize = 1000;

			// Token: 0x04007935 RID: 31029
			public TimeSpan FlushDelay = TimeSpan.FromSeconds(30.0);

			// Token: 0x04007936 RID: 31030
			private DateTime nextFlush;

			// Token: 0x04007937 RID: 31031
			private ConcurrentQueue<EventRecord> uploadQueue = new ConcurrentQueue<EventRecord>();

			// Token: 0x04007938 RID: 31032
			private HttpClient HttpClient = new HttpClient();

			// Token: 0x04007939 RID: 31033
			private static readonly MediaTypeHeaderValue JsonContentType = new MediaTypeHeaderValue("application/json")
			{
				CharSet = Encoding.UTF8.WebName
			};
		}
	}
}
