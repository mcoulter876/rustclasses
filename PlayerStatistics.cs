using System;
using ConVar;

// Token: 0x020008FF RID: 2303
public class PlayerStatistics
{
	// Token: 0x06004CD7 RID: 19671 RVA: 0x001BED40 File Offset: 0x001BCF40
	public PlayerStatistics(global::BasePlayer player)
	{
		this.steam = new global::SteamStatistics(player);
		this.server = new global::ServerStatistics(player);
		this.combat = new global::CombatLog(player);
		this.forPlayer = player;
	}

	// Token: 0x06004CD8 RID: 19672 RVA: 0x001BED74 File Offset: 0x001BCF74
	public void Init()
	{
		this.steam.Init();
		this.server.Init();
		this.combat.Init();
	}

	// Token: 0x06004CD9 RID: 19673 RVA: 0x001BED98 File Offset: 0x001BCF98
	public void Save(bool forceSteamSave = false)
	{
		if (ConVar.Server.official && (forceSteamSave || this.lastSteamSave > 60f))
		{
			this.lastSteamSave = 0f;
			this.steam.Save();
		}
		this.server.Save();
		this.combat.Save();
	}

	// Token: 0x06004CDA RID: 19674 RVA: 0x001BEDF4 File Offset: 0x001BCFF4
	public void Add(string name, int val, global::Stats stats = global::Stats.Steam)
	{
		if ((stats & global::Stats.Steam) != (global::Stats)0)
		{
			this.steam.Add(name, val);
		}
		if ((stats & global::Stats.Server) != (global::Stats)0)
		{
			this.server.Add(name, val);
		}
		if ((stats & global::Stats.Life) != (global::Stats)0)
		{
			this.forPlayer.LifeStoryGenericStat(name, val);
		}
	}

	// Token: 0x04003A2A RID: 14890
	public global::SteamStatistics steam;

	// Token: 0x04003A2B RID: 14891
	public global::ServerStatistics server;

	// Token: 0x04003A2C RID: 14892
	public global::CombatLog combat;

	// Token: 0x04003A2D RID: 14893
	public global::BasePlayer forPlayer;

	// Token: 0x04003A2E RID: 14894
	private TimeSince lastSteamSave;
}
