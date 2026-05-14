using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B6A RID: 2922
public class TriggerAchievement : global::TriggerBase
{
	// Token: 0x060057E6 RID: 22502 RVA: 0x001F1FAC File Offset: 0x001F01AC
	public void OnPuzzleReset()
	{
		this.Reset();
	}

	// Token: 0x060057E7 RID: 22503 RVA: 0x001F1FB4 File Offset: 0x001F01B4
	public void Reset()
	{
		this.triggeredPlayers.Clear();
	}

	// Token: 0x060057E8 RID: 22504 RVA: 0x001F1FC4 File Offset: 0x001F01C4
	public override GameObject InterestedInObject(GameObject obj)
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
		if (baseEntity.isClient && this.serverSide)
		{
			return null;
		}
		if (baseEntity.isServer && !this.serverSide)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x060057E9 RID: 22505 RVA: 0x001F2024 File Offset: 0x001F0224
	public override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		if (ent == null)
		{
			return;
		}
		global::BasePlayer component = ent.GetComponent<global::BasePlayer>();
		if (component == null || !component.IsAlive() || component.IsSleeping() || component.IsNpc)
		{
			return;
		}
		if (this.triggeredPlayers.Contains(component.userID))
		{
			return;
		}
		if (!string.IsNullOrEmpty(this.requiredVehicleName))
		{
			global::BaseVehicle mountedVehicle = component.GetMountedVehicle();
			if (mountedVehicle == null)
			{
				return;
			}
			if (!mountedVehicle.ShortPrefabName.Contains(this.requiredVehicleName))
			{
				return;
			}
		}
		if (this.serverSide)
		{
			if (!string.IsNullOrEmpty(this.achievementOnEnter))
			{
				component.GiveAchievement(this.achievementOnEnter, this.allowDuringTutorial);
			}
			if (!string.IsNullOrEmpty(this.statToIncrease))
			{
				component.stats.Add(this.statToIncrease, 1, global::Stats.Steam);
				component.stats.Save(true);
			}
			this.triggeredPlayers.Add(component.userID);
		}
	}

	// Token: 0x040045D6 RID: 17878
	public string statToIncrease = "";

	// Token: 0x040045D7 RID: 17879
	public string achievementOnEnter = "";

	// Token: 0x040045D8 RID: 17880
	public string requiredVehicleName = "";

	// Token: 0x040045D9 RID: 17881
	[Tooltip("Always set to true, clientside does not work, currently")]
	public bool serverSide = true;

	// Token: 0x040045DA RID: 17882
	public bool allowDuringTutorial;

	// Token: 0x040045DB RID: 17883
	[NonSerialized]
	private List<ulong> triggeredPlayers = new List<ulong>();
}
