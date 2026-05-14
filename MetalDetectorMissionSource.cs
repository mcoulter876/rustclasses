using System;
using UnityEngine;

// Token: 0x02000472 RID: 1138
public class MetalDetectorMissionSource : global::MetalDetectorSource
{
	// Token: 0x0600391B RID: 14619 RVA: 0x00164588 File Offset: 0x00162788
	public override bool IsValidSource(global::BasePlayer forPlayer)
	{
		if (forPlayer == null)
		{
			return false;
		}
		global::BaseMission.MissionInstance missionInstance;
		if (!forPlayer.TryGetActiveMissionInstance(out missionInstance))
		{
			return false;
		}
		global::BaseMission baseMission = missionInstance.GetMission();
		if (baseMission == null)
		{
			return false;
		}
		if (baseMission != this.mission)
		{
			return false;
		}
		int count = missionInstance.objectiveStatuses.Count;
		int num = baseMission.objectives.Length;
		if (count != num)
		{
			Debug.LogError(string.Format("Mission instance for mission {0} contains data for {1} objectives but mission has {2} objectives", baseMission.name, count, num), baseMission);
			return false;
		}
		for (int i = 0; i < missionInstance.objectiveStatuses.Count; i++)
		{
			if (missionInstance.objectiveStatuses[i].IsObjectiveActive() && baseMission.objectives[i].objective == this.objective)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x040024E9 RID: 9449
	[Header("Mission settings")]
	public global::BaseMission mission;

	// Token: 0x040024EA RID: 9450
	public global::MissionObjective objective;
}
