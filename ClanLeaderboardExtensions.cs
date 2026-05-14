using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;

// Token: 0x02000A60 RID: 2656
public static class ClanLeaderboardExtensions
{
	// Token: 0x060053E4 RID: 21476 RVA: 0x001E02DC File Offset: 0x001DE4DC
	public static ClanLeaderboard ToProto(this List<ClanLeaderboardEntry> leaderboard)
	{
		List<ClanLeaderboard.Entry> list = Pool.Get<List<ClanLeaderboard.Entry>>();
		foreach (ClanLeaderboardEntry entry in leaderboard)
		{
			list.Add(entry.ToProto());
		}
		ClanLeaderboard clanLeaderboard = Pool.Get<ClanLeaderboard>();
		clanLeaderboard.entries = list;
		return clanLeaderboard;
	}

	// Token: 0x060053E5 RID: 21477 RVA: 0x001E0344 File Offset: 0x001DE544
	public static ClanLeaderboard.Entry ToProto(this ClanLeaderboardEntry entry)
	{
		ClanLeaderboard.Entry entry2 = Pool.Get<ClanLeaderboard.Entry>();
		entry2.clanId = entry.ClanId;
		entry2.name = entry.Name;
		entry2.score = entry.Score;
		return entry2;
	}
}
