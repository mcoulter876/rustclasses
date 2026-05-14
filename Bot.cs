using System;
using Facepunch;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001734 RID: 5940
	[ConsoleSystem.Factory("bot")]
	public class Bot : ConsoleSystem
	{
		// Token: 0x0600896F RID: 35183 RVA: 0x003112FC File Offset: 0x0030F4FC
		[ServerVar(ShowInAdminUI = false)]
		public static string sv_exec_command(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer;
			string result;
			if (Bot.TryGetBotServer(args, out basePlayer, out result))
			{
				return result;
			}
			string @string = args.GetString(1, "");
			if (string.IsNullOrEmpty(@string))
			{
				return "No command provided";
			}
			basePlayer.Command(@string, Array.Empty<object>());
			return string.Empty;
		}

		// Token: 0x06008970 RID: 35184 RVA: 0x00311344 File Offset: 0x0030F544
		[ServerVar(ShowInAdminUI = false)]
		public static string sv_exec_command_sphere(ConsoleSystem.Arg args)
		{
			string @string = args.GetString(1, "");
			if (string.IsNullOrEmpty(@string))
			{
				return "invalid command";
			}
			global::BasePlayer basePlayer = args.Player();
			if (basePlayer == null)
			{
				return "no player context";
			}
			string result;
			using (PooledList<global::BasePlayer> pooledList = Pool.Get<PooledList<global::BasePlayer>>())
			{
				global::Vis.Entities<global::BasePlayer>(basePlayer.transform.position, args.GetFloat(0, 50f), pooledList, -1, QueryTriggerInteraction.Collide);
				int num = 0;
				foreach (global::BasePlayer basePlayer2 in pooledList)
				{
					if (basePlayer2.IsBot && basePlayer2.isServer && !basePlayer2.IsNpc)
					{
						basePlayer2.Command(@string, Array.Empty<object>());
						num++;
					}
				}
				result = string.Format("Executed command on {0} bots.", num);
			}
			return result;
		}

		// Token: 0x06008971 RID: 35185 RVA: 0x00311440 File Offset: 0x0030F640
		[ServerVar(ShowInAdminUI = false)]
		public static string sv_exec_command_all(ConsoleSystem.Arg args)
		{
			string @string = args.GetString(0, "");
			if (string.IsNullOrEmpty(@string))
			{
				return "invalid command";
			}
			int num = 0;
			foreach (global::BasePlayer basePlayer in global::BasePlayer.bots)
			{
				if (basePlayer.IsBot && basePlayer.isServer && !basePlayer.IsNpc)
				{
					num++;
					basePlayer.Command(@string, Array.Empty<object>());
				}
			}
			return string.Format("Executed command on {0} bots.", num);
		}

		// Token: 0x06008972 RID: 35186 RVA: 0x003114E0 File Offset: 0x0030F6E0
		[ServerVar(ShowInAdminUI = false)]
		public static string crouch_server(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer;
			string result;
			if (Bot.TryGetBotServer(args, out basePlayer, out result))
			{
				return result;
			}
			basePlayer.modelState.ducked = args.GetBool(0, true);
			basePlayer.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return "Crouched " + basePlayer.displayName + ".";
		}

		// Token: 0x06008973 RID: 35187 RVA: 0x0031152C File Offset: 0x0030F72C
		private static bool TryGetBotServer(ConsoleSystem.Arg args, out global::BasePlayer bot, out string error)
		{
			ulong @ulong = args.GetULong(0, 0UL);
			if (@ulong == 0UL)
			{
				bot = null;
				error = "No user id";
				return true;
			}
			bot = global::BasePlayer.FindBot(@ulong);
			if (bot == null || bot.IsNpc)
			{
				error = string.Format("No bot found with id{0}", @ulong);
				return true;
			}
			error = string.Empty;
			return false;
		}
	}
}
