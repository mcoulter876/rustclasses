using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B72 RID: 2930
public class TriggerDanceAchievement : global::TriggerBase
{
	// Token: 0x0600581C RID: 22556 RVA: 0x001F2EE0 File Offset: 0x001F10E0
	public void OnPuzzleReset()
	{
		this.Reset();
	}

	// Token: 0x0600581D RID: 22557 RVA: 0x001F2EE8 File Offset: 0x001F10E8
	public void Reset()
	{
		this.triggeredPlayers.Clear();
	}

	// Token: 0x0600581E RID: 22558 RVA: 0x001F2EF8 File Offset: 0x001F10F8
	internal override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return null;
		}
		if (!(baseEntity is global::BasePlayer))
		{
			return null;
		}
		if (baseEntity.isClient)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x0600581F RID: 22559 RVA: 0x001F2F48 File Offset: 0x001F1148
	public void NotifyDanceStarted()
	{
		if (this.entityContents == null)
		{
			return;
		}
		int num = 0;
		foreach (global::BaseEntity baseEntity in this.entityContents)
		{
			if (baseEntity.ToPlayer() != null && baseEntity.ToPlayer().CurrentGestureIsDance)
			{
				num++;
				if (num >= this.RequiredPlayerCount)
				{
					break;
				}
			}
		}
		if (num >= this.RequiredPlayerCount)
		{
			foreach (global::BaseEntity baseEntity2 in this.entityContents)
			{
				if (!this.triggeredPlayers.Contains(baseEntity2.net.ID) && baseEntity2.ToPlayer() != null)
				{
					baseEntity2.ToPlayer().GiveAchievement(this.AchievementName, false);
					this.triggeredPlayers.Add(baseEntity2.net.ID);
				}
			}
		}
	}

	// Token: 0x040045F1 RID: 17905
	public int RequiredPlayerCount = 3;

	// Token: 0x040045F2 RID: 17906
	public string AchievementName;

	// Token: 0x040045F3 RID: 17907
	[NonSerialized]
	private List<NetworkableId> triggeredPlayers = new List<NetworkableId>();
}
