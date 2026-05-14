using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ConVar
{
	// Token: 0x0200179A RID: 6042
	[ConsoleSystem.Factory("nexus")]
	public class Nexus : ConsoleSystem
	{
		// Token: 0x06008BFE RID: 35838 RVA: 0x00320344 File Offset: 0x0031E544
		[ServerVar]
		public static void transfer(ConsoleSystem.Arg arg)
		{
			if (!global::NexusServer.Started)
			{
				arg.ReplyWith("Server is not connected to a nexus");
				return;
			}
			string @string = arg.GetString(0, "");
			string text = (@string != null) ? @string.Trim() : null;
			if (string.IsNullOrWhiteSpace(text))
			{
				arg.ReplyWith("Usage: nexus.transfer <target_zone>");
				return;
			}
			if (string.Equals(text, global::NexusServer.ZoneKey, StringComparison.InvariantCultureIgnoreCase))
			{
				arg.ReplyWith("You're already on the target zone");
				return;
			}
			global::BasePlayer basePlayer = arg.Connection.player as global::BasePlayer;
			if (basePlayer == null)
			{
				arg.ReplyWith("Must be run as a player");
				return;
			}
			global::NexusServer.TransferEntity(basePlayer, text, "console", false);
		}

		// Token: 0x06008BFF RID: 35839 RVA: 0x003203E0 File Offset: 0x0031E5E0
		[ServerVar]
		public static void refreshislands(ConsoleSystem.Arg arg)
		{
			if (!global::NexusServer.Started)
			{
				arg.ReplyWith("Server is not connected to a nexus");
				return;
			}
			global::NexusServer.UpdateIslands();
		}

		// Token: 0x06008C00 RID: 35840 RVA: 0x003203FC File Offset: 0x0031E5FC
		[ServerVar]
		public static void ping(ConsoleSystem.Arg arg)
		{
			if (!global::NexusServer.Started)
			{
				arg.ReplyWith("Server is not connected to a nexus");
				return;
			}
			string @string = arg.GetString(0, "");
			if (string.IsNullOrWhiteSpace(@string))
			{
				arg.ReplyWith("Usage: nexus.ping <target_zone>");
				return;
			}
			Nexus.<ping>g__SendPing|20_0(arg.Player(), @string);
		}

		// Token: 0x06008C01 RID: 35841 RVA: 0x0032044C File Offset: 0x0031E64C
		[ServerVar]
		public static void broadcast_ping(ConsoleSystem.Arg arg)
		{
			if (!global::NexusServer.Started)
			{
				arg.ReplyWith("Server is not connected to a nexus");
				return;
			}
			Nexus.<broadcast_ping>g__SendBroadcastPing|21_0(arg.Player());
		}

		// Token: 0x06008C02 RID: 35842 RVA: 0x0032046C File Offset: 0x0031E66C
		[ServerVar]
		public static void playeronline(ConsoleSystem.Arg arg)
		{
			if (!global::NexusServer.Started)
			{
				arg.ReplyWith("Server is not connected to a nexus");
				return;
			}
			ulong @uint = arg.GetUInt64(0, 0UL);
			if (@uint == 0UL)
			{
				arg.ReplyWith("Usage: nexus.playeronline <steamID64>");
				return;
			}
			arg.ReplyWith(global::NexusServer.IsOnline(@uint) ? "Online" : "Offline");
		}

		// Token: 0x06008C03 RID: 35843 RVA: 0x003204C4 File Offset: 0x0031E6C4
		[ServerVar(Help = "Reupload the map image to the nexus. Normally happens automatically at server boot. WARNING: This will lag the server!")]
		public static void uploadmap(ConsoleSystem.Arg arg)
		{
			if (!global::NexusServer.Started)
			{
				arg.ReplyWith("Server is not connected to a nexus");
				return;
			}
			global::NexusServer.UploadMapImage(true);
		}

		// Token: 0x06008C06 RID: 35846 RVA: 0x003205A0 File Offset: 0x0031E7A0
		[CompilerGenerated]
		internal static void <ping>g__SendPing|20_0(global::BasePlayer requester, string to)
		{
			Nexus.<<ping>g__SendPing|20_0>d <<ping>g__SendPing|20_0>d;
			<<ping>g__SendPing|20_0>d.<>t__builder = AsyncVoidMethodBuilder.Create();
			<<ping>g__SendPing|20_0>d.requester = requester;
			<<ping>g__SendPing|20_0>d.to = to;
			<<ping>g__SendPing|20_0>d.<>1__state = -1;
			<<ping>g__SendPing|20_0>d.<>t__builder.Start<Nexus.<<ping>g__SendPing|20_0>d>(ref <<ping>g__SendPing|20_0>d);
		}

		// Token: 0x06008C07 RID: 35847 RVA: 0x003205E0 File Offset: 0x0031E7E0
		[CompilerGenerated]
		internal static void <broadcast_ping>g__SendBroadcastPing|21_0(global::BasePlayer requester)
		{
			Nexus.<<broadcast_ping>g__SendBroadcastPing|21_0>d <<broadcast_ping>g__SendBroadcastPing|21_0>d;
			<<broadcast_ping>g__SendBroadcastPing|21_0>d.<>t__builder = AsyncVoidMethodBuilder.Create();
			<<broadcast_ping>g__SendBroadcastPing|21_0>d.requester = requester;
			<<broadcast_ping>g__SendBroadcastPing|21_0>d.<>1__state = -1;
			<<broadcast_ping>g__SendBroadcastPing|21_0>d.<>t__builder.Start<Nexus.<<broadcast_ping>g__SendBroadcastPing|21_0>d>(ref <<broadcast_ping>g__SendBroadcastPing|21_0>d);
		}

		// Token: 0x04008625 RID: 34341
		public static readonly Translate.Phrase RedirectPhrase = new Translate.Phrase("loading.redirect", "Switching servers");

		// Token: 0x04008626 RID: 34342
		private const string DefaultEndpoint = "https://api.facepunch.com/api/nexus/";

		// Token: 0x04008627 RID: 34343
		[ReplicatedVar(Help = "URL endpoint to use for the Nexus API", Default = "https://api.facepunch.com/api/nexus/")]
		public static string endpoint = "https://api.facepunch.com/api/nexus/";

		// Token: 0x04008628 RID: 34344
		[ServerVar(Clientside = true)]
		public static bool logging = true;

		// Token: 0x04008629 RID: 34345
		[ServerVar]
		public static string secretKey = "";

		// Token: 0x0400862A RID: 34346
		[ServerVar]
		public static string zoneController = "basic";

		// Token: 0x0400862B RID: 34347
		[ServerVar(Help = "Time in seconds to allow the server to process nexus messages before re-sending (requires restart)")]
		public static int messageLockDuration = 5;

		// Token: 0x0400862C RID: 34348
		[ServerVar(Help = "Maximum amount of time in seconds that transfers should be cached before auto-saving")]
		public static int transferFlushTime = 60;

		// Token: 0x0400862D RID: 34349
		[ServerVar(Help = "How far away islands should be spawned, as a factor of the map size")]
		public static float islandSpawnDistance = 1.5f;

		// Token: 0x0400862E RID: 34350
		[ServerVar(Help = "Default distance between zones to allow boat travel, if map.contactRadius isn't set in the nexus (uses normalized coordinates)")]
		public static float defaultZoneContactRadius = 0.33f;

		// Token: 0x0400862F RID: 34351
		[ServerVar(Help = "Time offset in hours from the nexus clock")]
		public static float timeOffset = 0f;

		// Token: 0x04008630 RID: 34352
		[ServerVar(Help = "Multiplier for nexus RPC timeout durations in case we expect different latencies")]
		public static float rpcTimeoutMultiplier = 1f;

		// Token: 0x04008631 RID: 34353
		[ServerVar(Help = "Time in seconds to keep players in the loading state before going to sleep")]
		public static float loadingTimeout = 900f;

		// Token: 0x04008632 RID: 34354
		[ServerVar(Help = "Time in seconds to wait between server status pings")]
		public static float pingInterval = 30f;

		// Token: 0x04008633 RID: 34355
		[ServerVar(Help = "Maximum time in seconds to keep transfer protection enabled on entities")]
		public static float protectionDuration = 300f;

		// Token: 0x04008634 RID: 34356
		[ServerVar(Help = "Maximum duration in seconds to batch clan chat messages to send to other servers on the nexus")]
		public static float clanClatBatchDuration = 1f;

		// Token: 0x04008635 RID: 34357
		[ServerVar(Help = "Interval in seconds to broadcast the player manifest to other servers on the nexus")]
		public static float playerManifestInterval = 30f;

		// Token: 0x04008636 RID: 34358
		[ServerVar(Help = "Scale of the map to render and upload to the nexus")]
		public static float mapImageScale = 0.5f;
	}
}
