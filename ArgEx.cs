using System;
using System.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x020014E1 RID: 5345
	public static class ArgEx
	{
		// Token: 0x060077F1 RID: 30705 RVA: 0x002A3938 File Offset: 0x002A1B38
		public static global::BasePlayer Player(this ConsoleSystem.Arg arg)
		{
			if (arg == null || arg.Connection == null)
			{
				return null;
			}
			return arg.Connection.player as global::BasePlayer;
		}

		// Token: 0x060077F2 RID: 30706 RVA: 0x002A3958 File Offset: 0x002A1B58
		public static global::BasePlayer GetPlayer(this ConsoleSystem.Arg arg, int iArgNum)
		{
			string @string = arg.GetString(iArgNum, null);
			if (@string == null)
			{
				return null;
			}
			return global::BasePlayer.Find(@string);
		}

		// Token: 0x060077F3 RID: 30707 RVA: 0x002A397C File Offset: 0x002A1B7C
		public static List<global::BasePlayer> GetPlayerArgs(this ConsoleSystem.Arg arg, int startArgIndex)
		{
			List<global::BasePlayer> list = new List<global::BasePlayer>();
			int num = arg.Args.Length - startArgIndex;
			if (num <= 0)
			{
				return list;
			}
			for (int i = 0; i < num; i++)
			{
				global::BasePlayer player = arg.GetPlayer(startArgIndex + i);
				if (player != null)
				{
					list.Add(player);
					Debug.Log("Added player " + player.displayName);
				}
			}
			return list;
		}

		// Token: 0x060077F4 RID: 30708 RVA: 0x002A39DC File Offset: 0x002A1BDC
		public static global::BasePlayer GetSleeper(this ConsoleSystem.Arg arg, int iArgNum)
		{
			string @string = arg.GetString(iArgNum, "");
			if (@string == null)
			{
				return null;
			}
			return global::BasePlayer.FindSleeping(@string);
		}

		// Token: 0x060077F5 RID: 30709 RVA: 0x002A3A04 File Offset: 0x002A1C04
		public static global::BasePlayer GetPlayerOrSleeper(this ConsoleSystem.Arg arg, int iArgNum)
		{
			string @string = arg.GetString(iArgNum, "");
			if (@string == null)
			{
				return null;
			}
			return global::BasePlayer.FindAwakeOrSleeping(@string);
		}

		// Token: 0x060077F6 RID: 30710 RVA: 0x002A3A2C File Offset: 0x002A1C2C
		public static global::BasePlayer GetPlayerOrSleeperOrBot(this ConsoleSystem.Arg arg, int iArgNum)
		{
			uint num;
			if (arg.TryGetUInt(iArgNum, out num))
			{
				return global::BasePlayer.FindBot((ulong)num);
			}
			return arg.GetPlayerOrSleeper(iArgNum);
		}

		// Token: 0x060077F7 RID: 30711 RVA: 0x002A3A54 File Offset: 0x002A1C54
		public static NetworkableId GetEntityID(this ConsoleSystem.Arg arg, int iArg, NetworkableId def = default(NetworkableId))
		{
			return new NetworkableId(arg.GetUInt64(iArg, def.Value));
		}

		// Token: 0x060077F8 RID: 30712 RVA: 0x002A3A68 File Offset: 0x002A1C68
		public static ItemId GetItemID(this ConsoleSystem.Arg arg, int iArg, ItemId def = default(ItemId))
		{
			return new ItemId(arg.GetUInt64(iArg, def.Value));
		}
	}
}
