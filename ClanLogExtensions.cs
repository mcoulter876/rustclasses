using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;

// Token: 0x02000A61 RID: 2657
public static class ClanLogExtensions
{
	// Token: 0x060053E6 RID: 21478 RVA: 0x001E0370 File Offset: 0x001DE570
	public static ClanLog ToProto(this ClanLogs clanLogs)
	{
		List<ClanLog.Entry> list = Pool.Get<List<ClanLog.Entry>>();
		foreach (ClanLogEntry clanLogEntry in clanLogs.Entries)
		{
			ClanLog.Entry entry = Pool.Get<ClanLog.Entry>();
			entry.timestamp = clanLogEntry.Timestamp;
			entry.eventKey = clanLogEntry.EventKey;
			entry.arg1 = clanLogEntry.Arg1;
			entry.arg2 = clanLogEntry.Arg2;
			entry.arg3 = clanLogEntry.Arg3;
			entry.arg4 = clanLogEntry.Arg4;
			list.Add(entry);
		}
		ClanLog clanLog = Pool.Get<ClanLog>();
		clanLog.clanId = clanLogs.ClanId;
		clanLog.logEntries = list;
		return clanLog;
	}

	// Token: 0x060053E7 RID: 21479 RVA: 0x001E0430 File Offset: 0x001DE630
	public static ProtoBuf.ClanScoreEvents ToProto(this global::ClanScoreEvents clanScoreEvents)
	{
		List<ProtoBuf.ClanScoreEvents.Entry> list = Pool.Get<List<ProtoBuf.ClanScoreEvents.Entry>>();
		foreach (ClanScoreEvent clanScoreEvent in clanScoreEvents.ScoreEvents)
		{
			ProtoBuf.ClanScoreEvents.Entry entry = Pool.Get<ProtoBuf.ClanScoreEvents.Entry>();
			entry.timestamp = clanScoreEvent.Timestamp;
			entry.type = (int)clanScoreEvent.Type;
			entry.score = clanScoreEvent.Score;
			entry.multiplier = clanScoreEvent.Multiplier;
			entry.steamId = clanScoreEvent.SteamId.GetValueOrDefault();
			entry.otherSteamId = clanScoreEvent.OtherSteamId.GetValueOrDefault();
			entry.otherClanId = clanScoreEvent.OtherClanId.GetValueOrDefault();
			entry.arg1 = clanScoreEvent.Arg1;
			entry.arg2 = clanScoreEvent.Arg2;
			list.Add(entry);
		}
		ProtoBuf.ClanScoreEvents clanScoreEvents2 = Pool.Get<ProtoBuf.ClanScoreEvents>();
		clanScoreEvents2.clanId = clanScoreEvents.ClanId;
		clanScoreEvents2.scoreEvents = list;
		return clanScoreEvents2;
	}
}
