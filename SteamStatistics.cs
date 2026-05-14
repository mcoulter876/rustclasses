using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ConVar;
using UnityEngine;

// Token: 0x02000902 RID: 2306
public class SteamStatistics
{
	// Token: 0x06004CE4 RID: 19684 RVA: 0x001BEF30 File Offset: 0x001BD130
	public SteamStatistics(global::BasePlayer p)
	{
		this.player = p;
	}

	// Token: 0x06004CE5 RID: 19685 RVA: 0x001BEF4C File Offset: 0x001BD14C
	public void Init()
	{
		if (!PlatformService.Instance.IsValid)
		{
			return;
		}
		this.refresh = PlatformService.Instance.LoadPlayerStats(this.player.userID);
		this.intStats.Clear();
	}

	// Token: 0x06004CE6 RID: 19686 RVA: 0x001BEF88 File Offset: 0x001BD188
	public void Save()
	{
		if (!PlatformService.Instance.IsValid)
		{
			return;
		}
		PlatformService.Instance.SavePlayerStats(this.player.userID);
	}

	// Token: 0x06004CE7 RID: 19687 RVA: 0x001BEFB4 File Offset: 0x001BD1B4
	public void Add(string name, int var)
	{
		if (!PlatformService.Instance.IsValid)
		{
			return;
		}
		if (this.refresh == null || !this.refresh.IsCompleted)
		{
			return;
		}
		using (TimeWarning.New("PlayerStats.Add", 0))
		{
			int num = 0;
			if (this.intStats.TryGetValue(name, out num))
			{
				Dictionary<string, int> dictionary = this.intStats;
				dictionary[name] += var;
				PlatformService.Instance.SetPlayerStatInt(this.player.userID, name, (long)this.intStats[name]);
			}
			else
			{
				num = (int)PlatformService.Instance.GetPlayerStatInt(this.player.userID, name, 0L);
				if (!PlatformService.Instance.SetPlayerStatInt(this.player.userID, name, (long)(num + var)))
				{
					if (ConVar.Global.developer > 0)
					{
						Debug.LogWarning("[STEAMWORKS] Couldn't SetUserStat: " + name);
					}
				}
				else
				{
					this.intStats.Add(name, num + var);
				}
			}
		}
	}

	// Token: 0x06004CE8 RID: 19688 RVA: 0x001BF0CC File Offset: 0x001BD2CC
	public int Get(string name)
	{
		if (!PlatformService.Instance.IsValid)
		{
			return 0;
		}
		if (this.refresh == null || !this.refresh.IsCompleted)
		{
			return 0;
		}
		int result;
		using (TimeWarning.New("PlayerStats.Get", 0))
		{
			int num;
			if (this.intStats.TryGetValue(name, out num))
			{
				result = num;
			}
			else
			{
				result = (int)PlatformService.Instance.GetPlayerStatInt(this.player.userID, name, 0L);
			}
		}
		return result;
	}

	// Token: 0x04003A33 RID: 14899
	private global::BasePlayer player;

	// Token: 0x04003A34 RID: 14900
	public Dictionary<string, int> intStats = new Dictionary<string, int>();

	// Token: 0x04003A35 RID: 14901
	private Task refresh;
}
