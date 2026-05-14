using System;
using UnityEngine;

// Token: 0x02000CA6 RID: 3238
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Consume")]
public class MissionObjective_Consume : global::MissionObjective
{
	// Token: 0x06005D14 RID: 23828 RVA: 0x0020EBF0 File Offset: 0x0020CDF0
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)this.RequiredAmount;
	}

	// Token: 0x06005D15 RID: 23829 RVA: 0x0020EC2C File Offset: 0x0020CE2C
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.CONSUME)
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
		if (payload.IntIdentifier == this.TargetItem.itemid)
		{
			instance.objectiveStatuses[index].progressCurrent += 1f;
			if (instance.objectiveStatuses[index].progressCurrent >= instance.objectiveStatuses[index].progressTarget)
			{
				base.CompleteObjective(index, instance, playerFor);
			}
			playerFor.MissionsDirty(true);
		}
	}

	// Token: 0x04004BD8 RID: 19416
	public global::ItemDefinition TargetItem;

	// Token: 0x04004BD9 RID: 19417
	public int RequiredAmount;
}
