using System;
using UnityEngine;

// Token: 0x02000CAD RID: 3245
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/FreeCrate")]
public class MissionObjective_FreeCrate : global::MissionObjective
{
	// Token: 0x06005D33 RID: 23859 RVA: 0x0020F650 File Offset: 0x0020D850
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)this.targetAmount;
	}

	// Token: 0x06005D34 RID: 23860 RVA: 0x0020F68C File Offset: 0x0020D88C
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.FREE_CRATE)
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
		instance.objectiveStatuses[index].progressCurrent += (float)((int)amount);
		if (instance.objectiveStatuses[index].progressCurrent >= (float)this.targetAmount)
		{
			base.CompleteObjective(index, instance, playerFor);
		}
		playerFor.MissionsDirty(true);
	}

	// Token: 0x04004BEF RID: 19439
	public int targetAmount;
}
