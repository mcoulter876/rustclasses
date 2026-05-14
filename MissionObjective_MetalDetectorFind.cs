using System;
using UnityEngine;

// Token: 0x02000CBC RID: 3260
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Metal Detector")]
public class MissionObjective_MetalDetectorFind : global::MissionObjective
{
	// Token: 0x06005D7B RID: 23931 RVA: 0x00210D68 File Offset: 0x0020EF68
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)this.RequiredFinds;
	}

	// Token: 0x06005D7C RID: 23932 RVA: 0x00210DA4 File Offset: 0x0020EFA4
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.METAL_DETECTOR_FIND)
		{
			return;
		}
		if (base.IsCompleted(index, instance))
		{
			return;
		}
		if (!base.CanProgress(index, instance))
		{
			return;
		}
		instance.objectiveStatuses[index].progressCurrent += 1f;
		if (instance.objectiveStatuses[index].progressCurrent >= instance.objectiveStatuses[index].progressTarget)
		{
			base.CompleteObjective(index, instance, playerFor);
		}
		playerFor.MissionsDirty(true);
	}

	// Token: 0x04004C32 RID: 19506
	public int RequiredFinds = 3;
}
