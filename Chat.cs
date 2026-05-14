using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CircularBuffer;
using Facepunch;
using Facepunch.Math;
using Facepunch.Rust;
using Oxide.Core;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001736 RID: 5942
	[ConsoleSystem.Factory("chat")]
	public class Chat : ConsoleSystem
	{
		// Token: 0x06008978 RID: 35192 RVA: 0x00311614 File Offset: 0x0030F814
		public static void Broadcast(string message, string username = "SERVER", string color = "#eee", ulong userid = 0UL)
		{
			if (Interface.CallHook("OnServerMessage", message, username, color, userid) != null)
			{
				return;
			}
			string text = username.EscapeRichText(false);
			global::ConsoleNetwork.BroadcastToAllClients("chat.add", new object[]
			{
				2,
				0,
				string.Concat(new string[]
				{
					"<color=",
					color,
					">",
					text,
					"</color> ",
					message
				})
			});
			Chat.Record(new Chat.ChatEntry
			{
				Channel = Chat.ChatChannel.Server,
				Message = message,
				UserId = userid.ToString(),
				Username = username,
				Color = color,
				Time = Epoch.Current
			});
		}

		// Token: 0x06008979 RID: 35193 RVA: 0x003116DC File Offset: 0x0030F8DC
		[ServerUserVar]
		public static void say(ConsoleSystem.Arg arg)
		{
			if (Chat.globalchat)
			{
				Chat.sayImpl(Chat.ChatChannel.Global, arg);
			}
		}

		// Token: 0x0600897A RID: 35194 RVA: 0x003116EC File Offset: 0x0030F8EC
		[ServerUserVar]
		public static void localsay(ConsoleSystem.Arg arg)
		{
			if (Chat.localchat)
			{
				Chat.sayImpl(Chat.ChatChannel.Local, arg);
			}
		}

		// Token: 0x0600897B RID: 35195 RVA: 0x003116FC File Offset: 0x0030F8FC
		[ServerUserVar]
		public static void teamsay(ConsoleSystem.Arg arg)
		{
			Chat.sayImpl(Chat.ChatChannel.Team, arg);
		}

		// Token: 0x0600897C RID: 35196 RVA: 0x00311708 File Offset: 0x0030F908
		[ServerUserVar]
		public static void cardgamesay(ConsoleSystem.Arg arg)
		{
			Chat.sayImpl(Chat.ChatChannel.Cards, arg);
		}

		// Token: 0x0600897D RID: 35197 RVA: 0x00311714 File Offset: 0x0030F914
		[ServerUserVar]
		public static void clansay(ConsoleSystem.Arg arg)
		{
			Chat.sayImpl(Chat.ChatChannel.Clan, arg);
		}

		// Token: 0x0600897E RID: 35198 RVA: 0x00311720 File Offset: 0x0030F920
		private static void sayImpl(Chat.ChatChannel targetChannel, ConsoleSystem.Arg arg)
		{
			if (!Chat.enabled)
			{
				arg.ReplyWith("Chat is disabled.");
				return;
			}
			global::BasePlayer player = arg.Player();
			if (!player)
			{
				return;
			}
			if (Chat.hideChatInTutorial && player.IsInTutorial)
			{
				return;
			}
			if (player.HasPlayerFlag(global::BasePlayer.PlayerFlags.ChatMute))
			{
				return;
			}
			if (!player.IsAdmin && !player.IsDeveloper)
			{
				if (player.NextChatTime == 0f)
				{
					player.NextChatTime = Time.realtimeSinceStartup - 30f;
				}
				if (player.NextChatTime > Time.realtimeSinceStartup)
				{
					player.NextChatTime += 2f;
					float num = player.NextChatTime - Time.realtimeSinceStartup;
					global::ConsoleNetwork.SendClientCommand(player.net.connection, "chat.add", new object[]
					{
						2,
						0,
						"You're chatting too fast - try again in " + (num + 0.5f).ToString("0") + " seconds"
					});
					if (num > 120f)
					{
						player.Kick("Chatting too fast", true);
					}
					return;
				}
			}
			string @string = arg.GetString(0, "text");
			ValueTask<bool> valueTask = Chat.sayAs(targetChannel, player.userID, player.displayName, @string, player);
			Facepunch.Rust.Analytics.Azure.OnChatMessage(player, @string, (int)targetChannel);
			player.NextChatTime = Time.realtimeSinceStartup + 1.5f;
			if (valueTask.IsCompletedSuccessfully)
			{
				if (!valueTask.Result)
				{
					player.NextChatTime = Time.realtimeSinceStartup;
					return;
				}
			}
			else
			{
				Task<bool> task = valueTask.AsTask();
				task.GetAwaiter().OnCompleted(delegate
				{
					try
					{
						if (!task.Result)
						{
							player.NextChatTime = Time.realtimeSinceStartup;
						}
					}
					catch (Exception message)
					{
						Debug.LogError(message);
					}
				});
			}
		}

		// Token: 0x0600897F RID: 35199 RVA: 0x0031192C File Offset: 0x0030FB2C
		internal static string GetNameColor(ulong userId, global::BasePlayer player = null)
		{
			global::ServerUsers.User user = global::ServerUsers.Get(userId);
			global::ServerUsers.UserGroup userGroup = (user != null) ? user.group : global::ServerUsers.UserGroup.None;
			bool flag = userGroup == global::ServerUsers.UserGroup.Owner || userGroup == global::ServerUsers.UserGroup.Moderator;
			bool flag2 = (player != null) ? player.IsDeveloper : global::DeveloperList.Contains(userId);
			string result = "#5af";
			if (flag)
			{
				result = "#af5";
			}
			if (flag2)
			{
				result = "#fa5";
			}
			return result;
		}

		// Token: 0x06008980 RID: 35200 RVA: 0x00311988 File Offset: 0x0030FB88
		internal static ValueTask<bool> sayAs(Chat.ChatChannel targetChannel, ulong userId, string username, string message, global::BasePlayer player = null)
		{
			Chat.<sayAs>d__19 <sayAs>d__;
			<sayAs>d__.<>t__builder = AsyncValueTaskMethodBuilder<bool>.Create();
			<sayAs>d__.targetChannel = targetChannel;
			<sayAs>d__.userId = userId;
			<sayAs>d__.username = username;
			<sayAs>d__.message = message;
			<sayAs>d__.player = player;
			<sayAs>d__.<>1__state = -1;
			<sayAs>d__.<>t__builder.Start<Chat.<sayAs>d__19>(ref <sayAs>d__);
			return <sayAs>d__.<>t__builder.Task;
		}

		// Token: 0x06008981 RID: 35201 RVA: 0x003119EC File Offset: 0x0030FBEC
		[ServerVar]
		[Help("Return the last x lines of the console. Default is 200")]
		public static IEnumerable<Chat.ChatEntry> tail(ConsoleSystem.Arg arg)
		{
			int @int = arg.GetInt(0, 200);
			int num = Chat.History.Size - @int;
			if (num < 0)
			{
				num = 0;
			}
			return Chat.History.Skip(num);
		}

		// Token: 0x06008982 RID: 35202 RVA: 0x00311A24 File Offset: 0x0030FC24
		[ServerVar]
		[Help("Search the console for a particular string")]
		public static IEnumerable<Chat.ChatEntry> search(ConsoleSystem.Arg arg)
		{
			string search = arg.GetString(0, null);
			if (search == null)
			{
				return Enumerable.Empty<Chat.ChatEntry>();
			}
			return from x in Chat.History
			where x.Message.Length < 4096 && x.Message.Contains(search, CompareOptions.IgnoreCase)
			select x;
		}

		// Token: 0x06008983 RID: 35203 RVA: 0x00311A6C File Offset: 0x0030FC6C
		public static void Record(Chat.ChatEntry ce)
		{
			int num = Mathf.Max(Chat.historysize, 10);
			if (Chat.History.Capacity != num)
			{
				CircularBuffer<Chat.ChatEntry> circularBuffer = new CircularBuffer<Chat.ChatEntry>(num);
				foreach (Chat.ChatEntry item in Chat.History)
				{
					circularBuffer.PushBack(item);
				}
				Chat.History = circularBuffer;
			}
			Chat.History.PushBack(ce);
			Facepunch.RCon.Broadcast(Facepunch.RCon.LogType.Chat, ce);
		}

		// Token: 0x0400848C RID: 33932
		[ServerVar]
		public static float localChatRange = 100f;

		// Token: 0x0400848D RID: 33933
		[ReplicatedVar]
		public static bool globalchat = true;

		// Token: 0x0400848E RID: 33934
		[ReplicatedVar]
		public static bool localchat = false;

		// Token: 0x0400848F RID: 33935
		private const float textVolumeBoost = 0.2f;

		// Token: 0x04008490 RID: 33936
		[ReplicatedVar]
		public static bool hideChatInTutorial = true;

		// Token: 0x04008491 RID: 33937
		[ClientVar]
		[ServerVar]
		public static bool enabled = true;

		// Token: 0x04008492 RID: 33938
		[ServerVar(Help = "Number of messages to keep in memory for chat history")]
		public static int historysize = 1000;

		// Token: 0x04008493 RID: 33939
		public static CircularBuffer<Chat.ChatEntry> History = new CircularBuffer<Chat.ChatEntry>(Chat.historysize);

		// Token: 0x04008494 RID: 33940
		[ServerVar]
		public static bool serverlog = true;

		// Token: 0x02001737 RID: 5943
		public enum ChatChannel
		{
			// Token: 0x04008496 RID: 33942
			Global,
			// Token: 0x04008497 RID: 33943
			Team,
			// Token: 0x04008498 RID: 33944
			Server,
			// Token: 0x04008499 RID: 33945
			Cards,
			// Token: 0x0400849A RID: 33946
			Local,
			// Token: 0x0400849B RID: 33947
			Clan,
			// Token: 0x0400849C RID: 33948
			ExternalDM,
			// Token: 0x0400849D RID: 33949
			MaxValue = 6
		}

		// Token: 0x02001738 RID: 5944
		public struct ChatEntry
		{
			// Token: 0x17000C80 RID: 3200
			// (get) Token: 0x06008986 RID: 35206 RVA: 0x00311B50 File Offset: 0x0030FD50
			// (set) Token: 0x06008987 RID: 35207 RVA: 0x00311B58 File Offset: 0x0030FD58
			public Chat.ChatChannel Channel { readonly get; set; }

			// Token: 0x17000C81 RID: 3201
			// (get) Token: 0x06008988 RID: 35208 RVA: 0x00311B64 File Offset: 0x0030FD64
			// (set) Token: 0x06008989 RID: 35209 RVA: 0x00311B6C File Offset: 0x0030FD6C
			public string Message { readonly get; set; }

			// Token: 0x17000C82 RID: 3202
			// (get) Token: 0x0600898A RID: 35210 RVA: 0x00311B78 File Offset: 0x0030FD78
			// (set) Token: 0x0600898B RID: 35211 RVA: 0x00311B80 File Offset: 0x0030FD80
			public string UserId { readonly get; set; }

			// Token: 0x17000C83 RID: 3203
			// (get) Token: 0x0600898C RID: 35212 RVA: 0x00311B8C File Offset: 0x0030FD8C
			// (set) Token: 0x0600898D RID: 35213 RVA: 0x00311B94 File Offset: 0x0030FD94
			public string Username { readonly get; set; }

			// Token: 0x17000C84 RID: 3204
			// (get) Token: 0x0600898E RID: 35214 RVA: 0x00311BA0 File Offset: 0x0030FDA0
			// (set) Token: 0x0600898F RID: 35215 RVA: 0x00311BA8 File Offset: 0x0030FDA8
			public string Color { readonly get; set; }

			// Token: 0x17000C85 RID: 3205
			// (get) Token: 0x06008990 RID: 35216 RVA: 0x00311BB4 File Offset: 0x0030FDB4
			// (set) Token: 0x06008991 RID: 35217 RVA: 0x00311BBC File Offset: 0x0030FDBC
			public int Time { readonly get; set; }
		}
	}
}
