using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using ConVar;
using Facepunch.Rcon;
using Facepunch.Rust.Profiling;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Oxide.Core;
using UnityEngine;

namespace Facepunch
{
	// Token: 0x020015C7 RID: 5575
	public class RCon
	{
		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06007C07 RID: 31751 RVA: 0x002BC5D8 File Offset: 0x002BA7D8
		public static bool HasSubscribers
		{
			get
			{
				return RCon.EnableSubscriptions && RCon.listenerNew.HasSubscribers;
			}
		}

		// Token: 0x06007C08 RID: 31752 RVA: 0x002BC5F0 File Offset: 0x002BA7F0
		[ServerVar(Help = "Ban an IP address from RCON, preventing it from connecting and kick any clients from this IP, this is permanent and persistent")]
		public static void ban_ip(ConsoleSystem.Arg arg)
		{
			if (RCon.listenerNew == null)
			{
				arg.ReplyWith("No RCON server running");
				return;
			}
			if (arg.Args.Length < 1)
			{
				arg.ReplyWith("Usage: rcon.ban_ip <ip or cidr network>");
				return;
			}
			arg.ReplyWith(RCon.listenerNew.BanIP(arg.Args[0]) ? ("Banned " + arg.Args[0]) : (arg.Args[0] + " is not a valid IP address or CIDR formatted network."));
		}

		// Token: 0x06007C09 RID: 31753 RVA: 0x002BC668 File Offset: 0x002BA868
		[ServerVar(Help = "Unban an IP address from connecting to RCON, will also remove all attempt history")]
		public static void unban_ip(ConsoleSystem.Arg arg)
		{
			if (RCon.listenerNew == null)
			{
				arg.ReplyWith("No RCON server running");
				return;
			}
			if (arg.Args.Length < 1)
			{
				arg.ReplyWith("Usage: rcon.unban_ip <ip>");
				return;
			}
			try
			{
				arg.ReplyWith(RCon.listenerNew.UnbanIP(arg.Args[0]) ? ("Unbanned IP " + arg.Args[0]) : ("IP " + arg.Args[0] + " was not banned"));
			}
			catch
			{
				arg.ReplyWith("Invalid IP address");
			}
		}

		// Token: 0x06007C0A RID: 31754 RVA: 0x002BC708 File Offset: 0x002BA908
		[ServerVar(Help = "Clear all failed login attempts")]
		public static void clear_rcon_failed_logins(ConsoleSystem.Arg arg)
		{
			if (RCon.listenerNew == null)
			{
				arg.ReplyWith("No RCON server running");
				return;
			}
			RCon.listenerNew.ClearFailedIPData();
			arg.ReplyWith("Cleared failed login attempts");
		}

		// Token: 0x06007C0B RID: 31755 RVA: 0x002BC734 File Offset: 0x002BA934
		[ServerVar(Help = "Print a table of permanently banned IPs and networks. Use '--json' to return a JSON object")]
		public static void print_rcon_bans(ConsoleSystem.Arg arg)
		{
			if (RCon.listenerNew == null)
			{
				arg.ReplyWith("No RCON server running");
				return;
			}
			bool flag = arg.HasArg("--json", true);
			IList<Listener.IPNetwork> bannedNetworks = RCon.listenerNew.GetBannedNetworks();
			using (TextTable textTable = Facepunch.Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumns(new string[]
				{
					"address",
					"prefix",
					"netmask",
					"cidr"
				});
				foreach (Listener.IPNetwork ipnetwork in bannedNetworks)
				{
					TextTable textTable2 = textTable;
					string[] array = new string[4];
					array[0] = ipnetwork.NetworkAddress().ToString();
					int num = 1;
					byte prefixLength = ipnetwork.PrefixLength;
					array[num] = prefixLength.ToString();
					array[2] = ipnetwork.Netmask().ToString();
					array[3] = ipnetwork.ToString();
					textTable2.AddRow(array);
				}
				arg.ReplyWith(flag ? textTable.ToJson(true) : textTable.ToString());
			}
		}

		// Token: 0x06007C0C RID: 31756 RVA: 0x002BC85C File Offset: 0x002BAA5C
		[ServerVar(Help = "Print a table of clients with failed passwords.  Use '--json' to return a JSON object")]
		public static void print_rcon_failed_logins(ConsoleSystem.Arg arg)
		{
			if (RCon.listenerNew == null)
			{
				arg.ReplyWith("No RCON server running");
				return;
			}
			bool flag = arg.HasArg("--json", true);
			Dictionary<IPAddress, Listener.FailedIPData> failedIPs = RCon.listenerNew.GetFailedIPs();
			using (TextTable textTable = Facepunch.Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumns(new string[]
				{
					"ip",
					"attempts",
					"banned",
					"ban_time"
				});
				foreach (KeyValuePair<IPAddress, Listener.FailedIPData> keyValuePair in failedIPs)
				{
					TextTable textTable2 = textTable;
					string[] array = new string[4];
					array[0] = keyValuePair.Key.ToString();
					int num = 1;
					Listener.FailedIPData value = keyValuePair.Value;
					array[num] = value.Attempts.ToString();
					int num2 = 2;
					value = keyValuePair.Value;
					array[num2] = value.IsBanned.ToString();
					array[3] = ((int)keyValuePair.Value.BanTime).ToString();
					textTable2.AddRow(array);
				}
				arg.ReplyWith(flag ? textTable.ToJson(true) : textTable.ToString());
			}
		}

		// Token: 0x06007C0D RID: 31757 RVA: 0x002BC9A0 File Offset: 0x002BABA0
		[ServerVar(Help = "Print a table of connected RCON clients. Use '--json' to return a JSON object")]
		public static void print_rcon_clients(ConsoleSystem.Arg arg)
		{
			if (RCon.listenerNew == null)
			{
				arg.ReplyWith("No RCON server running");
				return;
			}
			bool flag = arg.HasArg("--json", true);
			IList<RconClientStats> clientStats = RCon.listenerNew.GetClientStats();
			using (TextTable textTable = Facepunch.Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumns(new string[]
				{
					"index",
					"connection_id",
					"ip",
					"port",
					"connected_time",
					"inbound_messages",
					"outbound_messages",
					"broadcast_messages",
					"subscribed"
				});
				for (int i = 0; i < clientStats.Count; i++)
				{
					RconClientStats rconClientStats = clientStats[i];
					TimeSpan timeSpan = DateTime.UtcNow.Subtract(rconClientStats.ConnectedAt);
					textTable.AddRow(new string[]
					{
						i.ToString(),
						rconClientStats.ConnectionId.ToString(),
						rconClientStats.IP.ToString(),
						rconClientStats.Port.ToString(),
						Math.Floor(timeSpan.TotalSeconds).ToString(),
						rconClientStats.RecievedMessages.ToString(),
						rconClientStats.SentMessages.ToString(),
						rconClientStats.BroadcastedMessages.ToString(),
						rconClientStats.IsSubscribed.ToString()
					});
				}
				arg.ReplyWith(flag ? textTable.ToJson(true) : textTable.ToString());
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06007C0E RID: 31758 RVA: 0x002BCB4C File Offset: 0x002BAD4C
		// (set) Token: 0x06007C0F RID: 31759 RVA: 0x002BCB54 File Offset: 0x002BAD54
		[ServerVar(Help = "If true, allow RCON connections to subscribe to server events. This could be a performance hit and should only be used if you need it.", Saved = true, ShowInAdminUI = true)]
		public static bool EnableSubscriptions
		{
			get
			{
				return RCon._enableSubscriptions;
			}
			set
			{
				if (RCon._enableSubscriptions != value)
				{
					RCon._enableSubscriptions = value;
					if (value)
					{
						global::ServerSubscriptions.StartSubscribeFeed();
						return;
					}
					global::ServerSubscriptions.StopSubscribeFeed();
				}
			}
		}

		// Token: 0x06007C10 RID: 31760 RVA: 0x002BCB74 File Offset: 0x002BAD74
		[ServerVar(Help = "Clears all subscribers from the server.")]
		public static void clear_subscribers(ConsoleSystem.Arg arg)
		{
			RCon.listenerNew.ClearSubscribers();
			arg.ReplyWith("Cleared subscribers");
		}

		// Token: 0x06007C11 RID: 31761 RVA: 0x002BCB8C File Offset: 0x002BAD8C
		[ServerVar(Help = "Un/Subscribes the current RCON connection to changes in server state. This could be a performance hit and should only be used if you need it.")]
		public static void subscribe(ConsoleSystem.Arg arg)
		{
			if (!RCon.EnableSubscriptions)
			{
				arg.ReplyWith("Subscriptions are disabled. Enable them with enablesubscriptions");
				return;
			}
			if (!arg.IsRcon || arg.Option.RconConnectionId == 0)
			{
				arg.ReplyWith("Must be an RCON connection to subscribe to server state");
				return;
			}
			arg.ReplyWith(RCon.SetEventSubscriber(arg.Option.RconConnectionId) ? "Subscribed" : "Unsubscribed");
		}

		// Token: 0x06007C12 RID: 31762 RVA: 0x002BCBF4 File Offset: 0x002BADF4
		public static void Initialize()
		{
			if (Interface.CallHook("IOnRconInitialize") != null)
			{
				return;
			}
			if (RCon.Port == 0)
			{
				RCon.Port = ConVar.Server.port;
			}
			RCon.Password = CommandLine.GetSwitch("-rcon.password", CommandLine.GetSwitch("+rcon.password", ""));
			if (RCon.Password.Length < 8)
			{
				UnityEngine.Debug.Log("\r\n*******************************************************\r\n**                                                   **\r\n** RCON password length is very insecure.            **\r\n** Support for passwords less than 8 characters may  **\r\n** be removed in the future.                         **\r\n**                                                   **\r\n*******************************************************\r\n");
			}
			string text = RCon.Password.ToLower();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1575112463U)
			{
				if (num <= 910909208U)
				{
					if (num != 451232857U)
					{
						if (num != 910909208U)
						{
							goto IL_171;
						}
						if (!(text == "password"))
						{
							goto IL_171;
						}
					}
					else if (!(text == "qwerty"))
					{
						goto IL_171;
					}
				}
				else if (num != 951228933U)
				{
					if (num != 1575112463U)
					{
						goto IL_171;
					}
					if (!(text == "changeme"))
					{
						goto IL_171;
					}
				}
				else if (!(text == "abc123"))
				{
					goto IL_171;
				}
			}
			else if (num <= 2166136261U)
			{
				if (num != 1758877277U)
				{
					if (num != 2166136261U)
					{
						goto IL_171;
					}
					if (text == null || text.Length != 0)
					{
						goto IL_171;
					}
				}
				else if (!(text == "000000"))
				{
					goto IL_171;
				}
			}
			else if (num != 2576725674U)
			{
				if (num != 2850437784U)
				{
					if (num != 3489494647U)
					{
						goto IL_171;
					}
					if (!(text == "qwerty123"))
					{
						goto IL_171;
					}
				}
				else if (!(text == "password123"))
				{
					goto IL_171;
				}
			}
			else if (!(text == "123456"))
			{
				goto IL_171;
			}
			UnityEngine.Debug.Log("\r\n*******************************************************\r\n**                                                   **\r\n** RCON password is very insecure, RCON is disabled. **\r\n**                                                   **\r\n*******************************************************\r\n");
			return;
			IL_171:
			Output.OnMessage += RCon.OnMessage;
			if (RCon.Web)
			{
				RCon.listenerNew = new Listener();
				string serverFolder = ConVar.Server.GetServerFolder("cfg");
				RCon.listenerNew.BansFile = serverFolder + "/rcon-bans.cfg";
				if (!string.IsNullOrEmpty(RCon.Ip))
				{
					RCon.listenerNew.Address = RCon.Ip;
				}
				RCon.listenerNew.Password = RCon.Password;
				RCon.listenerNew.Port = RCon.Port;
				RCon.listenerNew.SslCertificate = CommandLine.GetSwitch("-rcon.ssl", CommandLine.GetSwitch("+rcon.ssl", null));
				RCon.listenerNew.SslCertificatePassword = CommandLine.GetSwitch("-rcon.sslpwd", CommandLine.GetSwitch("+rcon.sslpwd", null));
				RCon.listenerNew.OnMessage = delegate(IPAddress ip, int id, string msg)
				{
					RCon.Command item = JsonConvert.DeserializeObject<RCon.Command>(msg);
					item.Ip = ip;
					item.ConnectionId = id;
					RCon.Commands.Enqueue(item);
				};
				RCon.listenerNew.Start();
				UnityEngine.Debug.Log(string.Format("WebSocket RCON Started on {0}:{1}", RCon.Ip, RCon.Port));
				return;
			}
			RCon.listener = new RCon.RConListener();
			UnityEngine.Debug.Log("RCON Started on " + RCon.Port.ToString());
			UnityEngine.Debug.Log("\r\n*********************************************************************\r\n**                                                                 **\r\n** Source engine style TCP RCON is deprecated and will be removed. **\r\n** Please switch to Websocket RCON by setting rcon.web to true     **\r\n**                                                                 **\r\n*********************************************************************");
		}

		// Token: 0x06007C13 RID: 31763 RVA: 0x002BCEB0 File Offset: 0x002BB0B0
		public static void Shutdown()
		{
			if (RCon.listenerNew != null)
			{
				RCon.listenerNew.Shutdown();
				RCon.listenerNew = null;
			}
			if (RCon.listener != null)
			{
				RCon.listener.Shutdown();
				RCon.listener = null;
			}
		}

		// Token: 0x06007C14 RID: 31764 RVA: 0x002BCEE0 File Offset: 0x002BB0E0
		public static void SendMessageToSubscribers(string message, int identifier = -1)
		{
			if (RCon.listenerNew == null)
			{
				return;
			}
			string message2 = JsonConvert.SerializeObject(new RCon.Response
			{
				Identifier = identifier,
				Message = message,
				Type = RCon.LogType.Subscription
			}, Formatting.Indented);
			RCon.listenerNew.SendMessageToSubscribers(message2);
		}

		// Token: 0x06007C15 RID: 31765 RVA: 0x002BCF30 File Offset: 0x002BB130
		public static void Broadcast(RCon.LogType type, object obj)
		{
			if (RCon.listenerNew == null)
			{
				return;
			}
			string message = JsonConvert.SerializeObject(obj, Formatting.Indented);
			RCon.Broadcast(type, message);
		}

		// Token: 0x06007C16 RID: 31766 RVA: 0x002BCF54 File Offset: 0x002BB154
		public static void Broadcast(RCon.LogType type, string message)
		{
			if (RCon.listenerNew == null || string.IsNullOrWhiteSpace(message))
			{
				return;
			}
			RCon.Response response = default(RCon.Response);
			response.Identifier = -1;
			response.Message = message;
			response.Type = type;
			if (RCon.responseConnection < 0)
			{
				RCon.listenerNew.BroadcastMessage(JsonConvert.SerializeObject(response, Formatting.Indented));
				return;
			}
			RCon.listenerNew.SendMessage(RCon.responseConnection, JsonConvert.SerializeObject(response, Formatting.Indented));
		}

		// Token: 0x06007C17 RID: 31767 RVA: 0x002BCFCC File Offset: 0x002BB1CC
		public static void Update()
		{
			RCon.Command cmd;
			while (RCon.Commands.TryDequeue(out cmd))
			{
				RCon.OnCommand(cmd);
			}
			if (RCon.listener == null)
			{
				return;
			}
			if (RCon.lastRunTime + 0.02f >= UnityEngine.Time.realtimeSinceStartup)
			{
				return;
			}
			RCon.lastRunTime = UnityEngine.Time.realtimeSinceStartup;
			try
			{
				RCon.bannedAddresses.RemoveAll((RCon.BannedAddresses x) => x.banTime < UnityEngine.Time.realtimeSinceStartup);
				RCon.listener.Cycle();
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogWarning("Rcon Exception");
				UnityEngine.Debug.LogException(exception);
			}
		}

		// Token: 0x06007C18 RID: 31768 RVA: 0x002BD06C File Offset: 0x002BB26C
		public static void BanIP(IPAddress addr, float seconds)
		{
			RCon.bannedAddresses.RemoveAll((RCon.BannedAddresses x) => x.addr == addr);
			RCon.BannedAddresses bannedAddresses = default(RCon.BannedAddresses);
			bannedAddresses.addr = addr;
			bannedAddresses.banTime = UnityEngine.Time.realtimeSinceStartup + seconds;
		}

		// Token: 0x06007C19 RID: 31769 RVA: 0x002BD0C0 File Offset: 0x002BB2C0
		public static bool IsBanned(IPAddress addr)
		{
			return RCon.bannedAddresses.Count((RCon.BannedAddresses x) => x.addr == addr && x.banTime > UnityEngine.Time.realtimeSinceStartup) > 0;
		}

		// Token: 0x06007C1A RID: 31770 RVA: 0x002BD0F4 File Offset: 0x002BB2F4
		private static void OnCommand(RCon.Command cmd)
		{
			try
			{
				RCon.responseIdentifier = cmd.Identifier;
				RCon.responseConnection = cmd.ConnectionId;
				RCon.isInput = true;
				if (RCon.Print)
				{
					string str = "[rcon] ";
					IPAddress ip = cmd.Ip;
					UnityEngine.Debug.Log(str + ((ip != null) ? ip.ToString() : null) + ": " + cmd.Message);
				}
				RCon.isInput = false;
				RCon.timer.Restart();
				string text = ConsoleSystem.Run(ConsoleSystem.Option.Server.Quiet().FromRconConnection(cmd.ConnectionId, cmd.Ip.ToString(), cmd.Name), cmd.Message, Array.Empty<object>());
				RCon.timer.Stop();
				TimeSpan elapsed = RCon.timer.Elapsed;
				if (RconProfiler.mode > 0)
				{
					RconProfiler.ExecutionTime += elapsed;
				}
				if (elapsed > Facepunch.Rust.Profiling.RuntimeProfiler.RconCommandWarningThreshold)
				{
					Facepunch.Rust.Profiling.LagSpikeProfiler.RconCommand(RCon.timer.Elapsed, cmd.Message);
				}
				if (text != null)
				{
					RCon.OnMessage(text, string.Empty, UnityEngine.LogType.Log);
				}
			}
			finally
			{
				RCon.responseIdentifier = 0;
				RCon.responseConnection = -1;
			}
		}

		// Token: 0x06007C1B RID: 31771 RVA: 0x002BD21C File Offset: 0x002BB41C
		private static void OnMessage(string message, string stacktrace, UnityEngine.LogType type)
		{
			if (RCon.isInput)
			{
				return;
			}
			if (RCon.listenerNew != null)
			{
				RCon.Response response = default(RCon.Response);
				response.Identifier = RCon.responseIdentifier;
				response.Message = message;
				response.Stacktrace = stacktrace;
				response.Type = RCon.LogType.Generic;
				if (type == UnityEngine.LogType.Error || type == UnityEngine.LogType.Exception)
				{
					response.Type = RCon.LogType.Error;
				}
				if (type == UnityEngine.LogType.Assert || type == UnityEngine.LogType.Warning)
				{
					response.Type = RCon.LogType.Warning;
				}
				if (RCon.responseConnection < 0)
				{
					RCon.listenerNew.BroadcastMessage(JsonConvert.SerializeObject(response, Formatting.Indented));
					return;
				}
				RCon.listenerNew.SendMessage(RCon.responseConnection, JsonConvert.SerializeObject(response, Formatting.Indented));
			}
		}

		// Token: 0x06007C1C RID: 31772 RVA: 0x002BD2C0 File Offset: 0x002BB4C0
		public static bool SetEventSubscriber(int optionRconConnectionId)
		{
			return RCon.listenerNew.AddOrRemoveEventListener(optionRconConnectionId);
		}

		// Token: 0x040076F7 RID: 30455
		public static string Password = "";

		// Token: 0x040076F8 RID: 30456
		[ServerVar(Help = "Port to listen for RCON connections")]
		public static int Port = 0;

		// Token: 0x040076F9 RID: 30457
		[ServerVar(Help = "IP Address to listen for RCON connections")]
		public static string Ip = "";

		// Token: 0x040076FA RID: 30458
		[ServerVar(Help = "If set to true, use websocket RCON. If set to false use legacy, source engine RCON. Source engine RCON is DEPRECATED")]
		public static bool Web = true;

		// Token: 0x040076FB RID: 30459
		[ServerVar(Help = "If true, RCON commands will be printed in the console")]
		public static bool Print = false;

		// Token: 0x040076FC RID: 30460
		private static bool _enableSubscriptions;

		// Token: 0x040076FD RID: 30461
		internal static RCon.RConListener listener = null;

		// Token: 0x040076FE RID: 30462
		public static Listener listenerNew = null;

		// Token: 0x040076FF RID: 30463
		private static ConcurrentQueue<RCon.Command> Commands = new ConcurrentQueue<RCon.Command>();

		// Token: 0x04007700 RID: 30464
		private static float lastRunTime = 0f;

		// Token: 0x04007701 RID: 30465
		internal static List<RCon.BannedAddresses> bannedAddresses = new List<RCon.BannedAddresses>();

		// Token: 0x04007702 RID: 30466
		private static int responseIdentifier;

		// Token: 0x04007703 RID: 30467
		private static int responseConnection = -1;

		// Token: 0x04007704 RID: 30468
		private static bool isInput;

		// Token: 0x04007705 RID: 30469
		private static Stopwatch timer = new Stopwatch();

		// Token: 0x04007706 RID: 30470
		internal static int SERVERDATA_AUTH = 3;

		// Token: 0x04007707 RID: 30471
		internal static int SERVERDATA_EXECCOMMAND = 2;

		// Token: 0x04007708 RID: 30472
		internal static int SERVERDATA_AUTH_RESPONSE = 2;

		// Token: 0x04007709 RID: 30473
		internal static int SERVERDATA_RESPONSE_VALUE = 0;

		// Token: 0x0400770A RID: 30474
		internal static int SERVERDATA_CONSOLE_LOG = 4;

		// Token: 0x0400770B RID: 30475
		internal static int SERVERDATA_SWITCH_UTF8 = 5;

		// Token: 0x020015C8 RID: 5576
		public struct Command
		{
			// Token: 0x0400770C RID: 30476
			public IPAddress Ip;

			// Token: 0x0400770D RID: 30477
			public int ConnectionId;

			// Token: 0x0400770E RID: 30478
			public string Name;

			// Token: 0x0400770F RID: 30479
			public string Message;

			// Token: 0x04007710 RID: 30480
			public int Identifier;
		}

		// Token: 0x020015C9 RID: 5577
		public enum LogType
		{
			// Token: 0x04007712 RID: 30482
			Generic,
			// Token: 0x04007713 RID: 30483
			Error,
			// Token: 0x04007714 RID: 30484
			Warning,
			// Token: 0x04007715 RID: 30485
			Chat,
			// Token: 0x04007716 RID: 30486
			Report,
			// Token: 0x04007717 RID: 30487
			ClientPerf,
			// Token: 0x04007718 RID: 30488
			Subscription
		}

		// Token: 0x020015CA RID: 5578
		public struct Response
		{
			// Token: 0x04007719 RID: 30489
			public string Message;

			// Token: 0x0400771A RID: 30490
			public int Identifier;

			// Token: 0x0400771B RID: 30491
			[JsonConverter(typeof(StringEnumConverter))]
			public RCon.LogType Type;

			// Token: 0x0400771C RID: 30492
			public string Stacktrace;
		}

		// Token: 0x020015CB RID: 5579
		internal struct BannedAddresses
		{
			// Token: 0x0400771D RID: 30493
			public IPAddress addr;

			// Token: 0x0400771E RID: 30494
			public float banTime;
		}

		// Token: 0x020015CC RID: 5580
		public static class ReservedIdentifiers
		{
			// Token: 0x0400771F RID: 30495
			public const int PlayerPostionsUpdate = -64001;

			// Token: 0x04007720 RID: 30496
			public const int FoundationsUpdate = -64002;
		}

		// Token: 0x020015CD RID: 5581
		internal class RConClient
		{
			// Token: 0x06007C1F RID: 31775 RVA: 0x002BD36C File Offset: 0x002BB56C
			internal RConClient(Socket cl)
			{
				this.socket = cl;
				this.socket.NoDelay = true;
				this.connectionName = this.socket.RemoteEndPoint.ToString();
			}

			// Token: 0x06007C20 RID: 31776 RVA: 0x002BD3A4 File Offset: 0x002BB5A4
			internal bool IsValid()
			{
				return this.socket != null;
			}

			// Token: 0x06007C21 RID: 31777 RVA: 0x002BD3B0 File Offset: 0x002BB5B0
			internal void Update()
			{
				if (this.socket == null)
				{
					return;
				}
				if (!this.socket.Connected)
				{
					this.Close("Disconnected");
					return;
				}
				int available = this.socket.Available;
				if (available < 14)
				{
					return;
				}
				if (available > 4096)
				{
					this.Close("overflow");
					return;
				}
				byte[] buffer = new byte[available];
				this.socket.Receive(buffer);
				using (BinaryReader binaryReader = new BinaryReader(new MemoryStream(buffer, false), this.utf8Mode ? Encoding.UTF8 : Encoding.ASCII))
				{
					int num = binaryReader.ReadInt32();
					if (available < num)
					{
						this.Close("invalid packet");
					}
					else
					{
						this.lastMessageID = binaryReader.ReadInt32();
						int type = binaryReader.ReadInt32();
						string msg = this.ReadNullTerminatedString(binaryReader);
						this.ReadNullTerminatedString(binaryReader);
						if (!this.HandleMessage(type, msg))
						{
							this.Close("invalid packet");
						}
						else
						{
							this.lastMessageID = -1;
						}
					}
				}
			}

			// Token: 0x06007C22 RID: 31778 RVA: 0x002BD4B4 File Offset: 0x002BB6B4
			internal bool HandleMessage(int type, string msg)
			{
				if (!this.isAuthorised)
				{
					return this.HandleMessage_UnAuthed(type, msg);
				}
				if (type == RCon.SERVERDATA_SWITCH_UTF8)
				{
					this.utf8Mode = true;
					return true;
				}
				if (type == RCon.SERVERDATA_EXECCOMMAND)
				{
					UnityEngine.Debug.Log("[RCON][" + this.connectionName + "] " + msg);
					this.runningConsoleCommand = true;
					ConsoleSystem.Run(ConsoleSystem.Option.Server, msg, Array.Empty<object>());
					this.runningConsoleCommand = false;
					this.Reply(-1, RCon.SERVERDATA_RESPONSE_VALUE, "");
					return true;
				}
				if (type == RCon.SERVERDATA_RESPONSE_VALUE)
				{
					this.Reply(this.lastMessageID, RCon.SERVERDATA_RESPONSE_VALUE, "");
					return true;
				}
				UnityEngine.Debug.Log(string.Concat(new string[]
				{
					"[RCON][",
					this.connectionName,
					"] Unhandled: ",
					this.lastMessageID.ToString(),
					" -> ",
					type.ToString(),
					" -> ",
					msg
				}));
				return false;
			}

			// Token: 0x06007C23 RID: 31779 RVA: 0x002BD5B0 File Offset: 0x002BB7B0
			internal bool HandleMessage_UnAuthed(int type, string msg)
			{
				if (type != RCon.SERVERDATA_AUTH)
				{
					RCon.BanIP((this.socket.RemoteEndPoint as IPEndPoint).Address, 60f);
					this.Close("Invalid Command - Not Authed");
					return false;
				}
				this.Reply(this.lastMessageID, RCon.SERVERDATA_RESPONSE_VALUE, "");
				this.isAuthorised = (RCon.Password == msg);
				if (!this.isAuthorised)
				{
					this.Reply(-1, RCon.SERVERDATA_AUTH_RESPONSE, "");
					RCon.BanIP((this.socket.RemoteEndPoint as IPEndPoint).Address, 60f);
					this.Close("Invalid Password");
					return true;
				}
				this.Reply(this.lastMessageID, RCon.SERVERDATA_AUTH_RESPONSE, "");
				UnityEngine.Debug.Log("[RCON] Auth: " + this.connectionName);
				Output.OnMessage += this.Output_OnMessage;
				return true;
			}

			// Token: 0x06007C24 RID: 31780 RVA: 0x002BD69C File Offset: 0x002BB89C
			private void Output_OnMessage(string message, string stacktrace, UnityEngine.LogType type)
			{
				if (!this.isAuthorised)
				{
					return;
				}
				if (!this.IsValid())
				{
					return;
				}
				if (this.lastMessageID != -1 && this.runningConsoleCommand)
				{
					this.Reply(this.lastMessageID, RCon.SERVERDATA_RESPONSE_VALUE, message);
				}
				this.Reply(0, RCon.SERVERDATA_CONSOLE_LOG, message);
			}

			// Token: 0x06007C25 RID: 31781 RVA: 0x002BD6EC File Offset: 0x002BB8EC
			internal void Reply(int id, int type, string msg)
			{
				MemoryStream memoryStream = new MemoryStream(1024);
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					if (this.utf8Mode)
					{
						byte[] bytes = Encoding.UTF8.GetBytes(msg);
						int value = 10 + bytes.Length;
						binaryWriter.Write(value);
						binaryWriter.Write(id);
						binaryWriter.Write(type);
						binaryWriter.Write(bytes);
					}
					else
					{
						int value2 = 10 + msg.Length;
						binaryWriter.Write(value2);
						binaryWriter.Write(id);
						binaryWriter.Write(type);
						foreach (char c in msg)
						{
							binaryWriter.Write((sbyte)c);
						}
					}
					binaryWriter.Write(0);
					binaryWriter.Write(0);
					binaryWriter.Flush();
					try
					{
						this.socket.Send(memoryStream.GetBuffer(), (int)memoryStream.Position, SocketFlags.None);
					}
					catch (Exception ex)
					{
						string str = "Error sending rcon reply: ";
						Exception ex2 = ex;
						UnityEngine.Debug.LogWarning(str + ((ex2 != null) ? ex2.ToString() : null));
						this.Close("Exception");
					}
				}
			}

			// Token: 0x06007C26 RID: 31782 RVA: 0x002BD814 File Offset: 0x002BBA14
			internal void Close(string strReasn)
			{
				Output.OnMessage -= this.Output_OnMessage;
				if (this.socket == null)
				{
					return;
				}
				UnityEngine.Debug.Log("[RCON][" + this.connectionName + "] Disconnected: " + strReasn);
				this.socket.Close();
				this.socket = null;
			}

			// Token: 0x06007C27 RID: 31783 RVA: 0x002BD868 File Offset: 0x002BBA68
			internal string ReadNullTerminatedString(BinaryReader read)
			{
				string text = "";
				while (read.BaseStream.Position != read.BaseStream.Length)
				{
					char c = read.ReadChar();
					if (c == '\0')
					{
						return text;
					}
					text += c.ToString();
					if (text.Length > 8192)
					{
						return string.Empty;
					}
				}
				return "";
			}

			// Token: 0x04007721 RID: 30497
			private Socket socket;

			// Token: 0x04007722 RID: 30498
			private bool isAuthorised;

			// Token: 0x04007723 RID: 30499
			private string connectionName;

			// Token: 0x04007724 RID: 30500
			private int lastMessageID = -1;

			// Token: 0x04007725 RID: 30501
			private bool runningConsoleCommand;

			// Token: 0x04007726 RID: 30502
			private bool utf8Mode;
		}

		// Token: 0x020015CE RID: 5582
		internal class RConListener
		{
			// Token: 0x06007C28 RID: 31784 RVA: 0x002BD8C8 File Offset: 0x002BBAC8
			internal RConListener()
			{
				IPAddress any = IPAddress.Any;
				if (!IPAddress.TryParse(RCon.Ip, out any))
				{
					any = IPAddress.Any;
				}
				this.server = new TcpListener(any, RCon.Port);
				try
				{
					this.server.Start();
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogWarning("Couldn't start RCON Listener: " + ex.Message);
					this.server = null;
				}
			}

			// Token: 0x06007C29 RID: 31785 RVA: 0x002BD950 File Offset: 0x002BBB50
			internal void Shutdown()
			{
				if (this.server != null)
				{
					this.server.Stop();
					this.server = null;
				}
			}

			// Token: 0x06007C2A RID: 31786 RVA: 0x002BD96C File Offset: 0x002BBB6C
			internal void Cycle()
			{
				if (this.server == null)
				{
					return;
				}
				this.ProcessConnections();
				this.RemoveDeadClients();
				this.UpdateClients();
			}

			// Token: 0x06007C2B RID: 31787 RVA: 0x002BD98C File Offset: 0x002BBB8C
			private void ProcessConnections()
			{
				if (!this.server.Pending())
				{
					return;
				}
				Socket socket = this.server.AcceptSocket();
				if (socket == null)
				{
					return;
				}
				IPEndPoint ipendPoint = socket.RemoteEndPoint as IPEndPoint;
				if (Interface.CallHook("OnRconConnection", ipendPoint.Address) != null)
				{
					socket.Close();
					return;
				}
				if (RCon.IsBanned(ipendPoint.Address))
				{
					UnityEngine.Debug.Log("[RCON] Ignoring connection - banned. " + ipendPoint.Address.ToString());
					socket.Close();
					return;
				}
				this.clients.Add(new RCon.RConClient(socket));
			}

			// Token: 0x06007C2C RID: 31788 RVA: 0x002BDA1C File Offset: 0x002BBC1C
			private void UpdateClients()
			{
				foreach (RCon.RConClient rconClient in this.clients)
				{
					rconClient.Update();
				}
			}

			// Token: 0x06007C2D RID: 31789 RVA: 0x002BDA6C File Offset: 0x002BBC6C
			private void RemoveDeadClients()
			{
				this.clients.RemoveAll((RCon.RConClient x) => !x.IsValid());
			}

			// Token: 0x04007727 RID: 30503
			private TcpListener server;

			// Token: 0x04007728 RID: 30504
			private List<RCon.RConClient> clients = new List<RCon.RConClient>();
		}
	}
}
