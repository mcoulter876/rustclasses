using System;
using UnityEngine;

// Token: 0x020008B5 RID: 2229
public class StaticMissionItemDispenser : global::StorageContainer
{
	// Token: 0x06004B6C RID: 19308 RVA: 0x001B864C File Offset: 0x001B684C
	public override void ServerInit()
	{
		base.ServerInit();
		if (base.inventory != null)
		{
			base.inventory.SetFlag(global::ItemContainer.Flag.NoItemInput, true);
		}
	}

	// Token: 0x06004B6D RID: 19309 RVA: 0x001B8670 File Offset: 0x001B6870
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return base.CanBeLooted(player) && this.HasValidMission(player);
	}

	// Token: 0x06004B6E RID: 19310 RVA: 0x001B8684 File Offset: 0x001B6884
	public override bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		global::BaseMission.MissionInstance missionInstance;
		if (player.TryGetActiveMissionInstance(out missionInstance))
		{
			global::BaseMission mission = missionInstance.GetMission();
			int count = missionInstance.objectiveStatuses.Count;
			int num = mission.objectives.Length;
			if (count != num)
			{
				Debug.LogError(string.Format("Mission instance for mission {0} contains data for {1} objectives but mission has {2} objectives", mission.name, count, num), mission);
				return false;
			}
			for (int i = 0; i < missionInstance.objectiveStatuses.Count; i++)
			{
				if (missionInstance.objectiveStatuses[i].IsObjectiveActive())
				{
					global::MissionObjective_AcquireItem missionObjective_AcquireItem = mission.objectives[i].objective as global::MissionObjective_AcquireItem;
					if (missionObjective_AcquireItem != null)
					{
						base.inventory.AddItem(missionObjective_AcquireItem.targetItem, missionObjective_AcquireItem.targetItemAmount, 0UL, global::ItemContainer.LimitStack.Existing);
					}
				}
			}
		}
		return base.PlayerOpenLoot(player, panelToOpen, doPositionChecks);
	}

	// Token: 0x06004B6F RID: 19311 RVA: 0x001B8750 File Offset: 0x001B6950
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		base.inventory.Clear();
		base.PlayerStoppedLooting(player);
	}

	// Token: 0x06004B70 RID: 19312 RVA: 0x001B8764 File Offset: 0x001B6964
	private bool HasValidMission(global::BasePlayer player)
	{
		if (player == null)
		{
			return false;
		}
		global::BaseMission.MissionInstance missionInstance;
		if (!player.TryGetActiveMissionInstance(out missionInstance))
		{
			return false;
		}
		global::BaseMission mission = missionInstance.GetMission();
		int count = missionInstance.objectiveStatuses.Count;
		int num = mission.objectives.Length;
		if (count != num)
		{
			Debug.LogError(string.Format("Mission instance for mission {0} contains data for {1} objectives but mission has {2} objectives", mission.name, count, num), mission);
			return false;
		}
		for (int i = 0; i < missionInstance.objectiveStatuses.Count; i++)
		{
			global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus = missionInstance.objectiveStatuses[i];
			if (objectiveStatus.IsObjectiveActive() && !objectiveStatus.softCompleted)
			{
				global::MissionObjective_AcquireItem missionObjective_AcquireItem = mission.objectives[i].Get() as global::MissionObjective_AcquireItem;
				if (missionObjective_AcquireItem != null)
				{
					Vector3 a;
					return string.IsNullOrEmpty(missionObjective_AcquireItem.position) || !base.isServer || (missionInstance.missionPoints.TryGetValue(missionObjective_AcquireItem.position, out a) && Vector3.SqrMagnitude(a - base.transform.position) <= 9f);
				}
			}
		}
		return false;
	}

	// Token: 0x04003806 RID: 14342
	private const float MINIMUM_PROXIMITY_TO_OBJECTIVE = 3f;

	// Token: 0x04003807 RID: 14343
	private const float MINIMUM_PROXIMITY_TO_OBJECTIVE_SQR = 9f;
}
