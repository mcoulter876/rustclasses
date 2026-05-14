using System;
using UnityEngine;

// Token: 0x02000CB7 RID: 3255
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/HurtMissionEntity")]
public class MissionObjective_HurtMissionEntity : global::MissionObjective
{
	// Token: 0x06005D61 RID: 23905 RVA: 0x00210484 File Offset: 0x0020E684
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = this.targetDamage;
	}

	// Token: 0x06005D62 RID: 23906 RVA: 0x002104BC File Offset: 0x0020E6BC
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.HURT_ENTITY)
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
		global::MissionEntity spawnedMissionEntity = instance.GetSpawnedMissionEntity(this.targetIdentifier, playerFor);
		if (spawnedMissionEntity == null)
		{
			base.FailObjective(index, instance, playerFor);
			return;
		}
		global::BaseEntity entity = spawnedMissionEntity.GetEntity();
		if (!entity.IsValid())
		{
			base.FailObjective(index, instance, playerFor);
			return;
		}
		global::BaseCombatEntity baseCombatEntity = new global::EntityRef<global::BaseCombatEntity>
		{
			uid = payload.NetworkIdentifier
		}.Get(true);
		if (!baseCombatEntity.IsValid() || !baseCombatEntity.EqualNetID(entity))
		{
			return;
		}
		instance.objectiveStatuses[index].progressCurrent += amount;
		if (instance.objectiveStatuses[index].progressCurrent >= this.targetDamage)
		{
			base.CompleteObjective(index, instance, playerFor);
		}
		playerFor.MissionsDirty(true);
	}

	// Token: 0x06005D63 RID: 23907 RVA: 0x002105A8 File Offset: 0x0020E7A8
	protected override void DoServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float delta)
	{
		if (!base.IsStarted(index, instance) || base.IsCompleted(index, instance))
		{
			return;
		}
		ref RealTimeSince ptr = ref instance.objectiveStatuses[index].sinceLastThink;
		if (ptr < 1f)
		{
			return;
		}
		ptr = 0f;
		global::MissionEntity spawnedMissionEntity = instance.GetSpawnedMissionEntity(this.targetIdentifier, assignee);
		if (spawnedMissionEntity == null)
		{
			base.FailObjective(index, instance, assignee);
			return;
		}
		if (this.shouldUpdateMissionLocation)
		{
			Vector3 position = spawnedMissionEntity.transform.position;
			if (position != base.GetObjectiveWorldLocation(index, instance))
			{
				base.SetObjectiveWorldLocation(index, instance, position);
				assignee.MissionsDirty(false);
			}
		}
	}

	// Token: 0x04004C16 RID: 19478
	public string targetIdentifier;

	// Token: 0x04004C17 RID: 19479
	public float targetDamage = 1f;

	// Token: 0x04004C18 RID: 19480
	public bool shouldUpdateMissionLocation = true;
}
