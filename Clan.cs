using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Facepunch;
using Facepunch.Extend;
using UnityEngine;

namespace ConVar
{
	// Token: 0x0200173C RID: 5948
	[ConsoleSystem.Factory("clan")]
	public class Clan : ConsoleSystem
	{
		// Token: 0x06008998 RID: 35224 RVA: 0x0031254C File Offset: 0x0031074C
		[ServerVar(Help = "Prints info about a clan given its ID")]
		public static void Info(ConsoleSystem.Arg arg)
		{
			Clan.<>c__DisplayClass13_0 CS$<>8__locals1 = new Clan.<>c__DisplayClass13_0();
			if (global::ClanManager.ServerInstance == null)
			{
				arg.ReplyWith("ClanManager is null!");
				return;
			}
			CS$<>8__locals1.clanId = arg.GetLong(0, 0L);
			if (CS$<>8__locals1.clanId != 0L)
			{
				Clan.<Info>g__SendClanInfoConsole|13_1(CS$<>8__locals1.clanId);
				return;
			}
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				arg.ReplyWith("Usage: clan.info <clanID>");
				return;
			}
			CS$<>8__locals1.<Info>g__SendClanInfoPlayer|0(basePlayer);
		}

		// Token: 0x06008999 RID: 35225 RVA: 0x003125C0 File Offset: 0x003107C0
		private static ValueTask<IClan> GetPlayerClan(global::BasePlayer player)
		{
			Clan.<GetPlayerClan>d__14 <GetPlayerClan>d__;
			<GetPlayerClan>d__.<>t__builder = AsyncValueTaskMethodBuilder<IClan>.Create();
			<GetPlayerClan>d__.player = player;
			<GetPlayerClan>d__.<>1__state = -1;
			<GetPlayerClan>d__.<>t__builder.Start<Clan.<GetPlayerClan>d__14>(ref <GetPlayerClan>d__);
			return <GetPlayerClan>d__.<>t__builder.Task;
		}

		// Token: 0x0600899A RID: 35226 RVA: 0x00312604 File Offset: 0x00310804
		private static ValueTask<IClan> GetClanByID(long clanId, global::BasePlayer player = null)
		{
			Clan.<GetClanByID>d__15 <GetClanByID>d__;
			<GetClanByID>d__.<>t__builder = AsyncValueTaskMethodBuilder<IClan>.Create();
			<GetClanByID>d__.clanId = clanId;
			<GetClanByID>d__.player = player;
			<GetClanByID>d__.<>1__state = -1;
			<GetClanByID>d__.<>t__builder.Start<Clan.<GetClanByID>d__15>(ref <GetClanByID>d__);
			return <GetClanByID>d__.<>t__builder.Task;
		}

		// Token: 0x0600899B RID: 35227 RVA: 0x00312650 File Offset: 0x00310850
		public static int GetScoreForEvent(ClanScoreEventType eventType)
		{
			int result;
			switch (eventType)
			{
			case ClanScoreEventType.Invalid:
				result = 0;
				break;
			case ClanScoreEventType.Generic:
				result = 1;
				break;
			case ClanScoreEventType.ClanPlayerKilled:
				result = Clan.scoreForKillingPlayerInOtherClan;
				break;
			case ClanScoreEventType.ClanPlayerDied:
				result = Clan.scoreForKilledByPlayerInOtherClan;
				break;
			case ClanScoreEventType.UnarmedPlayerKilled:
				result = Clan.scoreForKillingUnarmedPlayer;
				break;
			case ClanScoreEventType.DestroyedToolCupboard:
				result = Clan.scoreForDestroyingToolCupboards;
				break;
			case ClanScoreEventType.HackedCrate:
				result = Clan.scoreForHackingCrates;
				break;
			case ClanScoreEventType.OpenedHackedCrate:
				result = Clan.scoreForOpeningHackedCrates;
				break;
			case ClanScoreEventType.DestroyedBradley:
				result = Clan.scoreForDestroyingBradley;
				break;
			case ClanScoreEventType.RanExcavator:
				result = Clan.scoreForRunningExcavator;
				break;
			case ClanScoreEventType.ReachedCargoShip:
				result = Clan.scoreForReachingCargoShip;
				break;
			case ClanScoreEventType.LootedEliteCrate:
				result = Clan.scoreForLootingEliteCrate;
				break;
			default:
				result = Clan.<GetScoreForEvent>g__Unknown|16_0(eventType);
				break;
			}
			return result;
		}

		// Token: 0x0600899E RID: 35230 RVA: 0x00312764 File Offset: 0x00310964
		[CompilerGenerated]
		internal static void <Info>g__SendClanInfoConsole|13_1(long id)
		{
			Clan.<<Info>g__SendClanInfoConsole|13_1>d <<Info>g__SendClanInfoConsole|13_1>d;
			<<Info>g__SendClanInfoConsole|13_1>d.<>t__builder = AsyncVoidMethodBuilder.Create();
			<<Info>g__SendClanInfoConsole|13_1>d.id = id;
			<<Info>g__SendClanInfoConsole|13_1>d.<>1__state = -1;
			<<Info>g__SendClanInfoConsole|13_1>d.<>t__builder.Start<Clan.<<Info>g__SendClanInfoConsole|13_1>d>(ref <<Info>g__SendClanInfoConsole|13_1>d);
		}

		// Token: 0x0600899F RID: 35231 RVA: 0x0031279C File Offset: 0x0031099C
		[CompilerGenerated]
		internal static string <Info>g__FormatClan|13_2(IClan clan)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Format("Clan ID: {0}", clan.ClanId));
			stringBuilder.AppendLine("Name: " + clan.Name);
			stringBuilder.AppendLine("MoTD: " + clan.Motd);
			stringBuilder.AppendLine("Members:");
			string result;
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.AddColumns(new string[]
				{
					"steamID",
					"username",
					"online",
					"role"
				});
				foreach (ClanMember clanMember in clan.Members)
				{
					ClanRole? clanRole = clan.Roles.TryFindWith((ClanRole r) => r.RoleId, clanMember.RoleId, null);
					string text = SingletonComponent<global::ServerMgr>.Instance.persistance.GetPlayerName(clanMember.SteamId) ?? "[unknown]";
					bool flag = global::NexusServer.Started ? global::NexusServer.IsOnline(clanMember.SteamId) : global::ServerPlayers.IsOnline(clanMember.SteamId);
					TextTable textTable2 = textTable;
					string[] array = new string[4];
					int num = 0;
					ulong steamId = clanMember.SteamId;
					array[num] = steamId.ToString();
					array[1] = text;
					array[2] = (flag ? "x" : "");
					array[3] = (((clanRole != null) ? clanRole.GetValueOrDefault().Name : null) ?? "[null]");
					textTable2.AddRow(array);
				}
				stringBuilder.Append(textTable);
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x060089A0 RID: 35232 RVA: 0x00312988 File Offset: 0x00310B88
		[CompilerGenerated]
		internal static int <GetScoreForEvent>g__Unknown|16_0(ClanScoreEventType type)
		{
			Debug.LogError(string.Format("Unhandled score event type: {0}", type));
			return 0;
		}

		// Token: 0x040084B2 RID: 33970
		[ReplicatedVar(Help = "If enabled then players will need to be near a Clan Table to make changes to clans", Default = "true")]
		public static bool editsRequireClanTable = true;

		// Token: 0x040084B3 RID: 33971
		[ServerVar(Help = "Enables the clan system if set to true (must be set at boot, requires restart)")]
		public static bool enabled = false;

		// Token: 0x040084B4 RID: 33972
		[ServerVar(Help = "Maximum number of members each clan can have (local backend only!)")]
		public static int maxMemberCount = 100;

		// Token: 0x040084B5 RID: 33973
		[ServerVar(Help = "How much score players earn for killing a player in another clan")]
		public static int scoreForKillingPlayerInOtherClan = 10;

		// Token: 0x040084B6 RID: 33974
		[ServerVar(Help = "How much score players earn for being killed by a player in another clan (this value should be negative)")]
		public static int scoreForKilledByPlayerInOtherClan = -10;

		// Token: 0x040084B7 RID: 33975
		[ServerVar(Help = "How much score players earn for killing unarmed players (this value should be negative)")]
		public static int scoreForKillingUnarmedPlayer = -10;

		// Token: 0x040084B8 RID: 33976
		[ServerVar(Help = "How much score players earn for destroying other player's tool cupboards")]
		public static int scoreForDestroyingToolCupboards = 10;

		// Token: 0x040084B9 RID: 33977
		[ServerVar(Help = "How much score players earn for hacking crates")]
		public static int scoreForHackingCrates = 5;

		// Token: 0x040084BA RID: 33978
		[ServerVar(Help = "How much score players earn for opening hacked crates")]
		public static int scoreForOpeningHackedCrates = 5;

		// Token: 0x040084BB RID: 33979
		[ServerVar(Help = "How much score players earn for destroying bradley")]
		public static int scoreForDestroyingBradley = 10;

		// Token: 0x040084BC RID: 33980
		[ServerVar(Help = "How much score players earn for running the excavator")]
		public static int scoreForRunningExcavator = 10;

		// Token: 0x040084BD RID: 33981
		[ServerVar(Help = "How much score players earn for reaching cargo ship")]
		public static int scoreForReachingCargoShip = 10;

		// Token: 0x040084BE RID: 33982
		[ServerVar(Help = "How much score players earn for looting an elite crate")]
		public static int scoreForLootingEliteCrate = 10;
	}
}
