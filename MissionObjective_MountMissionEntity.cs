using System;
using UnityEngine;

// Token: 0x02000CBF RID: 3263
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/MountMissionEntity")]
public class MissionObjective_MountMissionEntity : global::MissionObjective
{
	// Token: 0x06005D89 RID: 23945 RVA: 0x0021113C File Offset: 0x0020F33C
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		instance.GetSpawnedMissionEntity(this.targetIdentifier, playerFor);
	}

	// Token: 0x06005D8A RID: 23946 RVA: 0x00211158 File Offset: 0x0020F358
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.MOUNT_ENTITY)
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
		global::BaseMountable baseMountable = new global::EntityRef<global::BaseMountable>
		{
			uid = payload.NetworkIdentifier
		}.Get(true);
		if (!baseMountable.IsValid())
		{
			return;
		}
		global::BaseVehicle baseVehicle = baseMountable.VehicleParent();
		if (baseMountable.EqualNetID(entity) || (baseVehicle != null && baseVehicle.EqualNetID(entity)))
		{
			base.CompleteObjective(index, instance, playerFor);
		}
	}

	// Token: 0x06005D8B RID: 23947 RVA: 0x00211224 File Offset: 0x0020F424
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

	// Token: 0x04004C3D RID: 19517
	public string targetIdentifier;

	// Token: 0x04004C3E RID: 19518
	public bool shouldUpdateMissionLocation = true;
}
