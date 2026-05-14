using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CompanionServer;
using Steamworks;
using UnityEngine;

namespace ConVar
{
	// Token: 0x0200172F RID: 5935
	[ConsoleSystem.Factory("app")]
	public class App : ConsoleSystem
	{
		// Token: 0x06008956 RID: 35158 RVA: 0x00310BA0 File Offset: 0x0030EDA0
		[ServerUserVar]
		public static void pair(ConsoleSystem.Arg arg)
		{
			App.<pair>d__11 <pair>d__;
			<pair>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<pair>d__.arg = arg;
			<pair>d__.<>1__state = -1;
			<pair>d__.<>t__builder.Start<App.<pair>d__11>(ref <pair>d__);
		}

		// Token: 0x06008957 RID: 35159 RVA: 0x00310BD8 File Offset: 0x0030EDD8
		[ServerUserVar]
		public static void regeneratetoken(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			SingletonComponent<global::ServerMgr>.Instance.persistance.RegenerateAppToken(basePlayer.userID);
			arg.ReplyWith("Regenerated Rust+ token");
		}

		// Token: 0x06008958 RID: 35160 RVA: 0x00310C1C File Offset: 0x0030EE1C
		[ServerVar]
		public static void info(ConsoleSystem.Arg arg)
		{
			if (!CompanionServer.Server.IsEnabled)
			{
				arg.ReplyWith("Companion server is not enabled");
				return;
			}
			CompanionServer.Listener listener = CompanionServer.Server.Listener;
			arg.ReplyWith(string.Format("Server ID: {0}\nListening on: {1}:{2}\nApp connects to: {3}:{4}", new object[]
			{
				App.serverid,
				listener.Address,
				listener.Port,
				App.GetPublicIP() ?? "null",
				App.port
			}));
		}

		// Token: 0x06008959 RID: 35161 RVA: 0x00310C98 File Offset: 0x0030EE98
		[ServerVar(Help = "Retry initializing the Rust+ companion server if it previously failed")]
		public static void retry_initialize(ConsoleSystem.Arg arg)
		{
			if (CompanionServer.Server.IsEnabled)
			{
				arg.ReplyWith("Companion server is already initialized!");
				return;
			}
			if (App.port < 0)
			{
				arg.ReplyWith("Companion server port is invalid, cannot initialize companion server");
				return;
			}
			global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
			if (activeGameMode != null && !activeGameMode.rustPlus)
			{
				arg.ReplyWith("Companion server is disabled by gamemode, cannot initialize companion server");
				return;
			}
			arg.ReplyWith("Trying to initialize companion server...");
			CompanionServer.Server.Initialize(false);
		}

		// Token: 0x0600895A RID: 35162 RVA: 0x00310D04 File Offset: 0x0030EF04
		[ServerVar]
		public static void resetlimiter(ConsoleSystem.Arg arg)
		{
			CompanionServer.Listener listener = CompanionServer.Server.Listener;
			if (listener == null)
			{
				return;
			}
			CompanionServer.ConnectionLimiter limiter = listener.Limiter;
			if (limiter == null)
			{
				return;
			}
			limiter.Clear();
		}

		// Token: 0x0600895B RID: 35163 RVA: 0x00310D20 File Offset: 0x0030EF20
		[ServerVar]
		public static void connections(ConsoleSystem.Arg arg)
		{
			CompanionServer.Listener listener = CompanionServer.Server.Listener;
			string text;
			if (listener == null)
			{
				text = null;
			}
			else
			{
				CompanionServer.ConnectionLimiter limiter = listener.Limiter;
				text = ((limiter != null) ? limiter.ToString() : null);
			}
			string strValue = text ?? "Not available";
			arg.ReplyWith(strValue);
		}

		// Token: 0x0600895C RID: 35164 RVA: 0x00310D5C File Offset: 0x0030EF5C
		[ServerVar]
		public static void appban(ConsoleSystem.Arg arg)
		{
			ulong @ulong = arg.GetULong(0, 0UL);
			if (@ulong == 0UL)
			{
				arg.ReplyWith("Usage: app.appban <steamID64>");
				return;
			}
			string strValue = SingletonComponent<global::ServerMgr>.Instance.persistance.SetAppTokenLocked(@ulong, true) ? string.Format("Banned {0} from using the companion app", @ulong) : string.Format("{0} is already banned from using the companion app", @ulong);
			arg.ReplyWith(strValue);
		}

		// Token: 0x0600895D RID: 35165 RVA: 0x00310DC0 File Offset: 0x0030EFC0
		[ServerVar]
		public static void appunban(ConsoleSystem.Arg arg)
		{
			ulong @ulong = arg.GetULong(0, 0UL);
			if (@ulong == 0UL)
			{
				arg.ReplyWith("Usage: app.appunban <steamID64>");
				return;
			}
			string strValue = SingletonComponent<global::ServerMgr>.Instance.persistance.SetAppTokenLocked(@ulong, false) ? string.Format("Unbanned {0}, they can use the companion app again", @ulong) : string.Format("{0} is not banned from using the companion app", @ulong);
			arg.ReplyWith(strValue);
		}

		// Token: 0x0600895E RID: 35166 RVA: 0x00310E24 File Offset: 0x0030F024
		public static IPAddress GetListenIP()
		{
			if (string.IsNullOrWhiteSpace(App.listenip))
			{
				return IPAddress.Any;
			}
			IPAddress ipaddress;
			if (!IPAddress.TryParse(App.listenip, out ipaddress) || ipaddress.AddressFamily != AddressFamily.InterNetwork)
			{
				Debug.LogError("Invalid app.listenip: " + App.listenip);
				return IPAddress.Any;
			}
			return ipaddress;
		}

		// Token: 0x0600895F RID: 35167 RVA: 0x00310E78 File Offset: 0x0030F078
		public static ValueTask<string> GetPublicIPAsync()
		{
			App.<GetPublicIPAsync>d__20 <GetPublicIPAsync>d__;
			<GetPublicIPAsync>d__.<>t__builder = AsyncValueTaskMethodBuilder<string>.Create();
			<GetPublicIPAsync>d__.<>1__state = -1;
			<GetPublicIPAsync>d__.<>t__builder.Start<App.<GetPublicIPAsync>d__20>(ref <GetPublicIPAsync>d__);
			return <GetPublicIPAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06008960 RID: 35168 RVA: 0x00310EB4 File Offset: 0x0030F0B4
		public static string GetPublicIP()
		{
			IPAddress ipaddress;
			if (!string.IsNullOrWhiteSpace(App.publicip) && IPAddress.TryParse(App.publicip, out ipaddress) && ipaddress.AddressFamily == AddressFamily.InterNetwork)
			{
				return App.publicip;
			}
			if (!SteamServer.IsValid)
			{
				return null;
			}
			return SteamServer.PublicIp.ToString();
		}

		// Token: 0x0400845F RID: 33887
		[ServerVar]
		public static string listenip = "";

		// Token: 0x04008460 RID: 33888
		[ServerVar]
		public static int port;

		// Token: 0x04008461 RID: 33889
		[ServerVar]
		public static string publicip = "";

		// Token: 0x04008462 RID: 33890
		[ServerVar(Help = "Disables updating entirely - emergency use only")]
		public static bool update = true;

		// Token: 0x04008463 RID: 33891
		[ServerVar(Help = "Enables sending push notifications")]
		public static bool notifications = true;

		// Token: 0x04008464 RID: 33892
		[ServerVar(Help = "Max number of queued messages - set to 0 to disable message processing")]
		public static int queuelimit = 100;

		// Token: 0x04008465 RID: 33893
		[ReplicatedVar(Default = "")]
		public static string serverid = "";

		// Token: 0x04008466 RID: 33894
		[ServerVar(Help = "Cooldown time before alarms can send another notification (in seconds)")]
		public static float alarmcooldown = 30f;

		// Token: 0x04008467 RID: 33895
		[ServerVar]
		public static int maxconnections = 500;

		// Token: 0x04008468 RID: 33896
		[ServerVar]
		public static int maxconnectionsperip = 5;

		// Token: 0x04008469 RID: 33897
		[ServerVar]
		public static int maxmessagesize = 1048576;
	}
}
