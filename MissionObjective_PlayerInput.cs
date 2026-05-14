using System;
using UnityEngine;

// Token: 0x02000CC4 RID: 3268
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/PlayerInput")]
public class MissionObjective_PlayerInput : global::MissionObjective
{
	// Token: 0x06005DA3 RID: 23971 RVA: 0x0021188C File Offset: 0x0020FA8C
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		instance.EnablePlayerInput();
	}

	// Token: 0x06005DA4 RID: 23972 RVA: 0x002118A0 File Offset: 0x0020FAA0
	public override void ObjectiveCompleted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ObjectiveCompleted(playerFor, index, instance);
		instance.DisablePlayerInput();
	}

	// Token: 0x06005DA5 RID: 23973 RVA: 0x002118B4 File Offset: 0x0020FAB4
	public override void ObjectiveFailed(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ObjectiveFailed(playerFor, index, instance);
		instance.DisablePlayerInput();
	}

	// Token: 0x06005DA6 RID: 23974 RVA: 0x002118C8 File Offset: 0x0020FAC8
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.PLAYER_TICK)
		{
			return;
		}
		if (base.IsCompleted(index, instance) || !base.CanProgress(index, instance))
		{
			return;
		}
		if (playerFor.serverInput.IsDown(this.requiredButton))
		{
			base.CompleteObjective(index, instance, playerFor);
		}
	}

	// Token: 0x04004C57 RID: 19543
	public global::BUTTON requiredButton;
}
