using System;
using UnityEngine;

// Token: 0x02000CC5 RID: 3269
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Respawn")]
public class MissionObjective_Respawn : global::MissionObjective
{
	// Token: 0x06005DA8 RID: 23976 RVA: 0x00211924 File Offset: 0x0020FB24
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.RESPAWN)
		{
			return;
		}
		if (base.IsCompleted(index, instance) || !base.CanProgress(index, instance))
		{
			return;
		}
		base.CompleteObjective(index, instance, playerFor);
	}
}
