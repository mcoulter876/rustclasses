using System;
using UnityEngine;

// Token: 0x02000CAE RID: 3246
public class MissionObjective_GoToDeepSea : global::MissionObjective
{
	// Token: 0x06005D36 RID: 23862 RVA: 0x0020F714 File Offset: 0x0020D914
	public override bool IsObjectiveValid(int index, global::BaseMission.MissionInstance instance)
	{
		return global::PointEntity<global::DeepSeaManager>.ServerInstance != null && global::PointEntity<global::DeepSeaManager>.ServerInstance.IsOpen() && (this.maximumTimeToDeepSeaWipe <= 0 || global::PointEntity<global::DeepSeaManager>.ServerInstance.GetTimeToWipe() > (float)this.maximumTimeToDeepSeaWipe);
	}

	// Token: 0x06005D37 RID: 23863 RVA: 0x0020F750 File Offset: 0x0020D950
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		if (global::PointEntity<global::DeepSeaManager>.ServerInstance == null)
		{
			Debug.LogError("Mission instance for " + instance.GetMission().name + " failed to retrieve server instance for DeepSeaManager", instance.GetMission());
			return;
		}
		base.SetObjectiveWorldLocation(index, instance, global::DeepSeaManager.DeepSeaBounds.center);
		playerFor.MissionsDirty(false);
	}

	// Token: 0x06005D38 RID: 23864 RVA: 0x0020F7B4 File Offset: 0x0020D9B4
	protected override void DoServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float delta)
	{
		if (global::PointEntity<global::DeepSeaManager>.ServerInstance == null)
		{
			return;
		}
		if (this.shouldFailMissionWhenDeepSeaCloses && !global::PointEntity<global::DeepSeaManager>.ServerInstance.IsOpen())
		{
			base.FailMission(instance, assignee, global::BaseMission.MissionFailReason.DeepSeaClosed);
		}
		if (!base.CanProgress(index, instance) || (base.IsCompleted(index, instance) && instance.objectiveStatuses[index].blockReset))
		{
			return;
		}
		bool completed = instance.objectiveStatuses[index].completed;
		bool flag = global::DeepSeaManager.IsInsideDeepSea(assignee);
		if (completed != flag)
		{
			if (flag)
			{
				base.CompleteObjective(index, instance, assignee);
				return;
			}
			base.ResetObjective(index, instance, assignee, false, true, 0f);
		}
	}

	// Token: 0x04004BF0 RID: 19440
	[Tooltip("Time in seconds from deep sea wipe in which this objective will be considered as valid. If current time to wipe is less than this, then the mission cannot be started. If value <= 0, then this value is ignored.")]
	[global::InspectorName("Maximum Time To Wipe (s)")]
	public int maximumTimeToDeepSeaWipe;

	// Token: 0x04004BF1 RID: 19441
	[Tooltip("Should fail mission when deep sea closes.")]
	public bool shouldFailMissionWhenDeepSeaCloses;
}
