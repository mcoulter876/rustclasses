using System;
using UnityEngine;

// Token: 0x02000CAC RID: 3244
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Fill Tutorial TC")]
public class MissionObjective_FillTutorialToolCupboard : global::MissionObjective
{
	// Token: 0x06005D30 RID: 23856 RVA: 0x0020F584 File Offset: 0x0020D784
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)this.RequiredUpkeepHours;
	}

	// Token: 0x06005D31 RID: 23857 RVA: 0x0020F5C0 File Offset: 0x0020D7C0
	protected override void DoServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float delta)
	{
		if (!base.IsStarted(index, instance))
		{
			return;
		}
		global::BuildingPrivlidge buildingPrivilege = assignee.GetBuildingPrivilege();
		if (buildingPrivilege != null)
		{
			int num = Mathf.RoundToInt(buildingPrivilege.GetProtectedMinutes(false) / 60f);
			if (num != Mathf.RoundToInt(instance.objectiveStatuses[index].progressCurrent))
			{
				instance.objectiveStatuses[index].progressCurrent = (float)num;
				if (num >= this.RequiredUpkeepHours)
				{
					base.CompleteObjective(index, instance, assignee);
				}
				assignee.MissionsDirty(false);
			}
		}
	}

	// Token: 0x04004BEE RID: 19438
	public int RequiredUpkeepHours = 24;
}
