using System;
using System.Linq;
using Facepunch.Extend;
using UnityEngine;

// Token: 0x02000CBD RID: 3261
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/MountEntityType")]
public class MissionObjective_MountEntityType : global::MissionObjective
{
	// Token: 0x06005D7E RID: 23934 RVA: 0x00210E40 File Offset: 0x0020F040
	private void EnsureInitialized()
	{
		if (this.isInitalized)
		{
			return;
		}
		this.isInitalized = true;
		this.targetPrefabIDs = (from e in this.targetEntities
		where e.isValid
		select e.Get().prefabID).ToArray<uint>();
	}

	// Token: 0x06005D7F RID: 23935 RVA: 0x00210EB8 File Offset: 0x0020F0B8
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		if (this.numToMount > 1)
		{
			instance.objectiveStatuses[index].progressTarget = (float)this.numToMount;
		}
	}

	// Token: 0x06005D80 RID: 23936 RVA: 0x00210F08 File Offset: 0x0020F108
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
		this.EnsureInitialized();
		global::BaseMountable baseMountable = new global::EntityRef<global::BaseMountable>
		{
			uid = payload.NetworkIdentifier
		}.Get(true);
		if (!baseMountable.IsValid())
		{
			return;
		}
		foreach (uint num in this.targetPrefabIDs)
		{
			global::BaseVehicle baseVehicle = baseMountable.VehicleParent();
			if (num == baseMountable.prefabID || (!(baseVehicle == null) && num == baseVehicle.prefabID))
			{
				instance.objectiveStatuses[index].progressCurrent += (float)((int)amount);
				if (instance.objectiveStatuses[index].progressCurrent >= (float)this.numToMount)
				{
					base.CompleteObjective(index, instance, playerFor);
				}
				playerFor.MissionsDirty(true);
				return;
			}
		}
	}

	// Token: 0x06005D81 RID: 23937 RVA: 0x00211000 File Offset: 0x0020F200
	protected override void DoServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float delta)
	{
		if (!this.shouldUpdateMissionLocation || !base.IsStarted(index, instance))
		{
			return;
		}
		ref RealTimeSince ptr = ref instance.objectiveStatuses[index].sinceLastThink;
		if (ptr < 1f)
		{
			return;
		}
		ptr = 0f;
		if (this.searchFilter == null)
		{
			this.searchFilter = ((global::BaseEntity e) => this.targetPrefabIDs.TryFindWith((uint id) => id, e.prefabID, null) != null);
		}
		global::BaseEntity baseEntity;
		if (base.TryFindNearby<global::BaseEntity>(assignee.transform.position, this.searchFilter, out baseEntity, 20f))
		{
			base.SetObjectiveWorldLocation(index, instance, baseEntity.transform.position);
			assignee.MissionsDirty(false);
		}
	}

	// Token: 0x04004C33 RID: 19507
	public global::BaseEntityRef[] targetEntities;

	// Token: 0x04004C34 RID: 19508
	public int numToMount = 1;

	// Token: 0x04004C35 RID: 19509
	public bool shouldUpdateMissionLocation = true;

	// Token: 0x04004C36 RID: 19510
	private bool isInitalized;

	// Token: 0x04004C37 RID: 19511
	private uint[] targetPrefabIDs;

	// Token: 0x04004C38 RID: 19512
	private Func<global::BaseEntity, bool> searchFilter;
}
