using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B6B RID: 2923
public class TriggerAnalytic : global::TriggerBase, IServerComponent
{
	// Token: 0x060057EB RID: 22507 RVA: 0x001F215C File Offset: 0x001F035C
	internal override GameObject InterestedInObject(GameObject obj)
	{
		global::BasePlayer basePlayer = obj.ToBaseEntity(false) as global::BasePlayer;
		if (basePlayer != null && !basePlayer.IsNpc && basePlayer.isServer)
		{
			return basePlayer.gameObject;
		}
		return null;
	}

	// Token: 0x060057EC RID: 22508 RVA: 0x001F2194 File Offset: 0x001F0394
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		global::BasePlayer basePlayer = ent.ToPlayer();
		if (basePlayer != null && !basePlayer.IsNpc)
		{
			this.CheckTimeouts();
			if (this.IsPlayerValid(basePlayer))
			{
				this.recentEntrances.Add(new global::TriggerAnalytic.RecentPlayerEntrance
				{
					Player = basePlayer,
					Time = 0f
				});
			}
		}
	}

	// Token: 0x060057ED RID: 22509 RVA: 0x001F21FC File Offset: 0x001F03FC
	private void CheckTimeouts()
	{
		for (int i = this.recentEntrances.Count - 1; i >= 0; i--)
		{
			if (this.recentEntrances[i].Time > this.Timeout)
			{
				this.recentEntrances.RemoveAt(i);
			}
		}
	}

	// Token: 0x060057EE RID: 22510 RVA: 0x001F224C File Offset: 0x001F044C
	private bool IsPlayerValid(global::BasePlayer p)
	{
		for (int i = 0; i < this.recentEntrances.Count; i++)
		{
			if (this.recentEntrances[i].Player == p)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040045DC RID: 17884
	public string AnalyticMessage;

	// Token: 0x040045DD RID: 17885
	public float Timeout = 120f;

	// Token: 0x040045DE RID: 17886
	private List<global::TriggerAnalytic.RecentPlayerEntrance> recentEntrances = new List<global::TriggerAnalytic.RecentPlayerEntrance>();

	// Token: 0x02000B6C RID: 2924
	private struct RecentPlayerEntrance
	{
		// Token: 0x040045DF RID: 17887
		public global::BasePlayer Player;

		// Token: 0x040045E0 RID: 17888
		public TimeSince Time;
	}
}
