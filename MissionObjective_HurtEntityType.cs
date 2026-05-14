using System;
using System.Linq;
using Facepunch.Extend;
using UnityEngine;

// Token: 0x02000CB5 RID: 3253
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/HurtEntityType")]
public class MissionObjective_HurtEntityType : global::MissionObjective
{
	// Token: 0x06005D56 RID: 23894 RVA: 0x002101B8 File Offset: 0x0020E3B8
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

	// Token: 0x06005D57 RID: 23895 RVA: 0x00210230 File Offset: 0x0020E430
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = this.targetDamage;
	}

	// Token: 0x06005D58 RID: 23896 RVA: 0x00210268 File Offset: 0x0020E468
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
		this.EnsureInitialized();
		global::BaseCombatEntity baseCombatEntity = new global::EntityRef<global::BaseCombatEntity>
		{
			uid = payload.NetworkIdentifier
		}.Get(true);
		if (!baseCombatEntity.IsValid())
		{
			return;
		}
		uint[] array = this.targetPrefabIDs;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == baseCombatEntity.prefabID)
			{
				instance.objectiveStatuses[index].progressCurrent += amount;
				if (instance.objectiveStatuses[index].progressCurrent >= this.targetDamage)
				{
					base.CompleteObjective(index, instance, playerFor);
				}
				playerFor.MissionsDirty(true);
				return;
			}
		}
	}

	// Token: 0x06005D59 RID: 23897 RVA: 0x0021033C File Offset: 0x0020E53C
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
			this.searchFilter = ((global::BaseCombatEntity e) => this.targetPrefabIDs.TryFindWith((uint id) => id, e.prefabID, null) != null && e.IsAlive());
		}
		global::BaseCombatEntity baseCombatEntity;
		if (base.TryFindNearby<global::BaseCombatEntity>(assignee.transform.position, this.searchFilter, out baseCombatEntity, 20f))
		{
			base.SetObjectiveWorldLocation(index, instance, baseCombatEntity.transform.position);
			assignee.MissionsDirty(false);
		}
	}

	// Token: 0x04004C0C RID: 19468
	public global::BaseEntityRef[] targetEntities;

	// Token: 0x04004C0D RID: 19469
	public float targetDamage = 1f;

	// Token: 0x04004C0E RID: 19470
	public bool shouldUpdateMissionLocation = true;

	// Token: 0x04004C0F RID: 19471
	private bool isInitalized;

	// Token: 0x04004C10 RID: 19472
	private uint[] targetPrefabIDs;

	// Token: 0x04004C11 RID: 19473
	private Func<global::BaseCombatEntity, bool> searchFilter;
}
