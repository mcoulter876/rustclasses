using System;
using UnityEngine;

// Token: 0x02000CB4 RID: 3252
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Heal")]
public class MissionObjective_Heal : global::MissionObjective
{
	// Token: 0x06005D54 RID: 23892 RVA: 0x0021012C File Offset: 0x0020E32C
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (base.IsCompleted(index, instance))
		{
			return;
		}
		if (!base.CanProgress(index, instance))
		{
			return;
		}
		if (type == global::BaseMission.MissionEventType.HEAL)
		{
			if (this.RequireHealSource != null && this.RequireHealSource.Get().prefabID != payload.UintIdentifier)
			{
				return;
			}
			if (playerFor.healthFraction >= this.RequiredHealthNormalised)
			{
				base.CompleteObjective(index, instance, playerFor);
				playerFor.MissionsDirty(true);
			}
		}
	}

	// Token: 0x04004C0A RID: 19466
	[Range(0f, 1f)]
	public float RequiredHealthNormalised = 0.5f;

	// Token: 0x04004C0B RID: 19467
	public global::BaseEntityRef RequireHealSource;
}
