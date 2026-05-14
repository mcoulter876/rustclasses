using System;
using UnityEngine;

// Token: 0x02000CA5 RID: 3237
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Activate Long Use Object")]
public class MissionObjective_ActivateLongUseObject : global::MissionObjective
{
	// Token: 0x06005D12 RID: 23826 RVA: 0x0020EB64 File Offset: 0x0020CD64
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.LONG_USE_OBJECT)
		{
			return;
		}
		if (base.IsCompleted(index, instance) || !base.CanProgress(index, instance))
		{
			return;
		}
		global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(payload.NetworkIdentifier);
		if (baseNetworkable != null && this.RequiredEntity != null && this.RequiredEntity.prefabID == baseNetworkable.prefabID)
		{
			base.CompleteObjective(index, instance, playerFor);
			playerFor.MissionsDirty(true);
		}
	}

	// Token: 0x04004BD7 RID: 19415
	public global::BaseEntity RequiredEntity;
}
