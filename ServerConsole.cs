using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Network;
using UnityEngine;
using Windows;

// Token: 0x020006D0 RID: 1744
public class ServerConsole : SingletonComponent<global::ServerConsole>
{
	// Token: 0x170004DE RID: 1246
	// (get) Token: 0x060042CE RID: 17102 RVA: 0x00191E08 File Offset: 0x00190008
	private static bool consoleEnabled
	{
		get
		{
			return !CommandLine.HasSwitch("-noconsole");
		}
	}

	// Token: 0x060042CF RID: 17103 RVA: 0x00191E18 File Offset: 0x00190018
	public void OnEnable()
	{
		if (!global::ServerConsole.consoleEnabled)
		{
			base.enabled = false;
			return;
		}
		this.console = new Windows.ConsoleWindow();
		this.input = new Windows.ConsoleInput();
		this.console.Initialize();
		this.input.OnInputText += this.OnInputText;
		Facepunch.Output.OnMessage += this.HandleLog;
		this.input.ClearLine(System.Console.WindowHeight);
		for (int i = 0; i < System.Console.WindowHeight; i++)
		{
			System.Console.WriteLine("");
		}
		if (this.logThreadCancellation != null)
		{
			this.logThreadCancellation.Cancel();
			this.logThreadCancellation.Dispose();
		}
		this.logThreadCancellation = new CancellationTokenSource();
		Task.Run(delegate()
		{
			global::ServerConsole.<<OnEnable>b__6_0>d <<OnEnable>b__6_0>d;
			<<OnEnable>b__6_0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
			<<OnEnable>b__6_0>d.<>4__this = this;
			<<OnEnable>b__6_0>d.<>1__state = -1;
			<<OnEnable>b__6_0>d.<>t__builder.Start<global::ServerConsole.<<OnEnable>b__6_0>d>(ref <<OnEnable>b__6_0>d);
			return <<OnEnable>b__6_0>d.<>t__builder.Task;
		});
	}

	// Token: 0x060042D0 RID: 17104 RVA: 0x00191EE4 File Offset: 0x001900E4
	private void OnDisable()
	{
		if (this.logThreadCancellation != null)
		{
			this.logThreadCancellation.Cancel();
			this.logThreadCancellation.Dispose();
			this.logThreadCancellation = null;
		}
		Facepunch.Output.OnMessage -= this.HandleLog;
		if (this.input != null)
		{
			this.input.OnInputText -= this.OnInputText;
		}
		Windows.ConsoleWindow consoleWindow = this.console;
		if (consoleWindow == null)
		{
			return;
		}
		consoleWindow.Shutdown();
	}

	// Token: 0x060042D1 RID: 17105 RVA: 0x00191F58 File Offset: 0x00190158
	private void OnInputText(string obj)
	{
		this.queuedCommands.Enqueue(obj);
	}

	// Token: 0x060042D2 RID: 17106 RVA: 0x00191F68 File Offset: 0x00190168
	public static void PrintColoured(string text, ConsoleColor color)
	{
		global::ServerConsole.ignoreLogs = true;
		DebugEx.Log(text, StackTraceLogType.None);
		global::ServerConsole.ignoreLogs = false;
		if (SingletonComponent<global::ServerConsole>.Instance == null || SingletonComponent<global::ServerConsole>.Instance.input == null)
		{
			return;
		}
		SingletonComponent<global::ServerConsole>.Instance.queuedMessages.Enqueue(new global::ServerConsole.ConsoleMessage(text, null, LogType.Log)
		{
			Color = new ConsoleColor?(color)
		});
	}

	// Token: 0x060042D3 RID: 17107 RVA: 0x00191FCC File Offset: 0x001901CC
	private void HandleLog(string message, string stackTrace, LogType type)
	{
		if (global::ServerConsole.ignoreLogs)
		{
			return;
		}
		this.queuedMessages.Enqueue(new global::ServerConsole.ConsoleMessage(message, stackTrace, type));
	}

	// Token: 0x060042D4 RID: 17108 RVA: 0x00191FEC File Offset: 0x001901EC
	private Task LogThread(CancellationToken cancellationToken)
	{
		global::ServerConsole.<LogThread>d__14 <LogThread>d__;
		<LogThread>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<LogThread>d__.<>4__this = this;
		<LogThread>d__.cancellationToken = cancellationToken;
		<LogThread>d__.<>1__state = -1;
		<LogThread>d__.<>t__builder.Start<global::ServerConsole.<LogThread>d__14>(ref <LogThread>d__);
		return <LogThread>d__.<>t__builder.Task;
	}

	// Token: 0x060042D5 RID: 17109 RVA: 0x00192038 File Offset: 0x00190238
	private void PrintMessage(string message, LogType type, ConsoleColor? colorOverride)
	{
		if (message == null)
		{
			return;
		}
		if (message.StartsWith("[CHAT]") || message.StartsWith("[TEAM CHAT]") || message.StartsWith("[CARDS CHAT]"))
		{
			return;
		}
		ConsoleColor foregroundColor = System.Console.ForegroundColor;
		if (colorOverride != null)
		{
			try
			{
				System.Console.ForegroundColor = colorOverride.Value;
				goto IL_E0;
			}
			catch
			{
				System.Console.ForegroundColor = ConsoleColor.Gray;
				goto IL_E0;
			}
		}
		if (type == LogType.Warning)
		{
			if (message.StartsWith("HDR RenderTexture format is not") || message.StartsWith("The image effect") || message.StartsWith("Image Effects are not supported on this platform") || message.StartsWith("[AmplifyColor]") || message.StartsWith("Skipping profile frame.") || message.StartsWith("Kinematic body only supports Speculative Continuous collision detection"))
			{
				return;
			}
			System.Console.ForegroundColor = ConsoleColor.Yellow;
		}
		else if (type == LogType.Error)
		{
			System.Console.ForegroundColor = ConsoleColor.Red;
		}
		else if (type == LogType.Exception)
		{
			System.Console.ForegroundColor = ConsoleColor.Red;
		}
		else if (type == LogType.Assert)
		{
			System.Console.ForegroundColor = ConsoleColor.Red;
		}
		else
		{
			System.Console.ForegroundColor = ConsoleColor.Gray;
		}
		IL_E0:
		if (this.input != null)
		{
			System.Console.WriteLine(message);
		}
		System.Console.ForegroundColor = foregroundColor;
	}

	// Token: 0x060042D6 RID: 17110 RVA: 0x0019214C File Offset: 0x0019034C
	private void Update()
	{
		this.UpdateStatus();
		string strCommand;
		while (this.queuedCommands.TryDequeue(out strCommand))
		{
			ConsoleSystem.Run(ConsoleSystem.Option.Server.FromServerConsole(), strCommand, Array.Empty<object>());
		}
	}

	// Token: 0x060042D7 RID: 17111 RVA: 0x0019218C File Offset: 0x0019038C
	private void UpdateStatus()
	{
		if (this.nextUpdate > UnityEngine.Time.realtimeSinceStartup)
		{
			return;
		}
		if (Network.Net.sv == null || !Network.Net.sv.IsConnected())
		{
			return;
		}
		this.nextUpdate = UnityEngine.Time.realtimeSinceStartup + 0.33f;
		if (this.input == null || !this.input.valid)
		{
			return;
		}
		string text = ((long)UnityEngine.Time.realtimeSinceStartup).FormatSeconds();
		string text2 = this.currentGameTime.ToString("[H:mm]");
		string text3 = string.Concat(new string[]
		{
			" ",
			text2,
			" [",
			this.currentPlayerCount.ToString(),
			"/",
			this.maxPlayerCount.ToString(),
			"] ",
			ConVar.Server.hostname,
			" [",
			ConVar.Server.level,
			"]"
		});
		string text4 = string.Concat(new string[]
		{
			global::Performance.current.frameRate.ToString(),
			"fps ",
			global::Performance.current.memoryCollections.ToString(),
			"gc ",
			text
		});
		string text5 = Network.Net.sv.GetStat(null, BaseNetwork.StatTypeLong.BytesReceived_LastSecond).FormatBytes(true) + "/s in, " + Network.Net.sv.GetStat(null, BaseNetwork.StatTypeLong.BytesSent_LastSecond).FormatBytes(true) + "/s out";
		string text6 = text4.PadLeft(this.input.lineWidth - 1);
		text6 = text3 + ((text3.Length < text6.Length) ? text6.Substring(text3.Length) : "");
		string text7 = string.Concat(new string[]
		{
			" ",
			this.currentEntityCount.ToString("n0"),
			" ents, ",
			this.currentSleeperCount.ToString("n0"),
			" slprs"
		});
		string text8 = text5.PadLeft(this.input.lineWidth - 1);
		text8 = text7 + ((text7.Length < text8.Length) ? text8.Substring(text7.Length) : "");
		global::ServerConsole.ConsoleMessage consoleMessage = new global::ServerConsole.ConsoleMessage
		{
			StatusUpdate = Facepunch.Pool.Get<List<string>>()
		};
		consoleMessage.StatusUpdate.Add("");
		consoleMessage.StatusUpdate.Add(text6);
		consoleMessage.StatusUpdate.Add(text8);
		this.queuedMessages.Enqueue(consoleMessage);
	}

	// Token: 0x170004DF RID: 1247
	// (get) Token: 0x060042D8 RID: 17112 RVA: 0x00192418 File Offset: 0x00190618
	private DateTime currentGameTime
	{
		get
		{
			if (!TOD_Sky.Instance)
			{
				return DateTime.Now;
			}
			return TOD_Sky.Instance.Cycle.DateTime;
		}
	}

	// Token: 0x170004E0 RID: 1248
	// (get) Token: 0x060042D9 RID: 17113 RVA: 0x0019243C File Offset: 0x0019063C
	private int currentPlayerCount
	{
		get
		{
			return global::BasePlayer.activePlayerList.Count;
		}
	}

	// Token: 0x170004E1 RID: 1249
	// (get) Token: 0x060042DA RID: 17114 RVA: 0x00192448 File Offset: 0x00190648
	private int maxPlayerCount
	{
		get
		{
			return ConVar.Server.maxplayers;
		}
	}

	// Token: 0x170004E2 RID: 1250
	// (get) Token: 0x060042DB RID: 17115 RVA: 0x00192450 File Offset: 0x00190650
	private int currentEntityCount
	{
		get
		{
			return global::BaseNetworkable.serverEntities.Count;
		}
	}

	// Token: 0x170004E3 RID: 1251
	// (get) Token: 0x060042DC RID: 17116 RVA: 0x0019245C File Offset: 0x0019065C
	private int currentSleeperCount
	{
		get
		{
			return global::BasePlayer.sleepingPlayerList.Count;
		}
	}

	// Token: 0x04002FC3 RID: 12227
	private Windows.ConsoleWindow console;

	// Token: 0x04002FC4 RID: 12228
	private Windows.ConsoleInput input;

	// Token: 0x04002FC5 RID: 12229
	private CancellationTokenSource logThreadCancellation;

	// Token: 0x04002FC6 RID: 12230
	private static bool ignoreLogs;

	// Token: 0x04002FC7 RID: 12231
	private ConcurrentQueue<global::ServerConsole.ConsoleMessage> queuedMessages = new ConcurrentQueue<global::ServerConsole.ConsoleMessage>();

	// Token: 0x04002FC8 RID: 12232
	private ConcurrentQueue<string> queuedCommands = new ConcurrentQueue<string>();

	// Token: 0x04002FC9 RID: 12233
	private float nextUpdate;

	// Token: 0x020006D1 RID: 1745
	private struct ConsoleMessage
	{
		// Token: 0x060042DF RID: 17119 RVA: 0x001924CC File Offset: 0x001906CC
		public ConsoleMessage(string message, string stackTrace, LogType type)
		{
			this.Message = message;
			this.StackTrace = stackTrace;
			this.Type = type;
			this.StatusUpdate = null;
			this.Color = null;
		}

		// Token: 0x04002FCA RID: 12234
		public string Message;

		// Token: 0x04002FCB RID: 12235
		public string StackTrace;

		// Token: 0x04002FCC RID: 12236
		public LogType Type;

		// Token: 0x04002FCD RID: 12237
		public ConsoleColor? Color;

		// Token: 0x04002FCE RID: 12238
		public List<string> StatusUpdate;
	}
}
