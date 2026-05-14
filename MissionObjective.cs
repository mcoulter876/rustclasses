using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000CA3 RID: 3235
public abstract class MissionObjective : ScriptableObject
{
	// Token: 0x17000736 RID: 1846
	// (get) Token: 0x06005CF2 RID: 23794 RVA: 0x0020E38C File Offset: 0x0020C58C
	public virtual global::BasePlayer.PingType PingType
	{
		get
		{
			return global::BasePlayer.PingType.GoTo;
		}
	}

	// Token: 0x06005CF3 RID: 23795 RVA: 0x0020E390 File Offset: 0x0020C590
	public virtual void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
	}

	// Token: 0x06005CF4 RID: 23796 RVA: 0x0020E394 File Offset: 0x0020C594
	public virtual void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		global::BaseMission mission = instance.GetMission();
		if (mission == null)
		{
			return;
		}
		int count = instance.objectiveStatuses.Count;
		int num = mission.objectives.Length;
		if (count != num)
		{
			Debug.LogError(string.Format("Mission instance for mission {0} contains data for {1} objectives but mission has {2} objectives", mission.name, count, num), mission);
			return;
		}
		instance.objectiveStatuses[index].started = true;
		if (mission.objectives[index].requiredEntities != null)
		{
			foreach (string identifier in mission.objectives[index].requiredEntities)
			{
				instance.GetSpawnedMissionEntity(identifier, playerFor);
			}
		}
		playerFor.MissionsDirty(false);
	}

	// Token: 0x06005CF5 RID: 23797 RVA: 0x0020E448 File Offset: 0x0020C648
	public virtual void ObjectiveCompleted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
	}

	// Token: 0x06005CF6 RID: 23798 RVA: 0x0020E44C File Offset: 0x0020C64C
	public virtual void ObjectiveFailed(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
	}

	// Token: 0x06005CF7 RID: 23799 RVA: 0x0020E450 File Offset: 0x0020C650
	public void ResetObjective(int index, global::BaseMission.MissionInstance instance, global::BasePlayer playerFor, bool resetStartedStatus = false, bool resetSoftCompletedStatus = true, float newProgressCurrent = 0f)
	{
		global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus = instance.objectiveStatuses[index];
		if (resetStartedStatus)
		{
			objectiveStatus.started = false;
		}
		if (resetSoftCompletedStatus)
		{
			objectiveStatus.softCompleted = false;
		}
		objectiveStatus.completed = false;
		objectiveStatus.failed = false;
		objectiveStatus.progressCurrent = newProgressCurrent;
		playerFor.MissionsDirty(true);
	}

	// Token: 0x06005CF8 RID: 23800 RVA: 0x0020E4A0 File Offset: 0x0020C6A0
	public void ResetFollowupObjectives(int fromIndex, global::BaseMission.MissionInstance instance, global::BasePlayer playerFor, bool resetStartedStatus)
	{
		for (int i = fromIndex + 1; i < instance.objectiveStatuses.Count; i++)
		{
			this.ResetObjective(i, instance, playerFor, resetStartedStatus, true, 0f);
		}
	}

	// Token: 0x06005CF9 RID: 23801 RVA: 0x0020E4D8 File Offset: 0x0020C6D8
	public void ClearSoftCompletedStatus(int index, global::BaseMission.MissionInstance instance, global::BasePlayer playerFor)
	{
		instance.objectiveStatuses[index].softCompleted = false;
		playerFor.MissionsDirty(true);
	}

	// Token: 0x06005CFA RID: 23802 RVA: 0x0020E4F4 File Offset: 0x0020C6F4
	public void SoftCompleteObjective(int index, global::BaseMission.MissionInstance instance, global::BasePlayer playerFor)
	{
		instance.objectiveStatuses[index].softCompleted = true;
		playerFor.MissionsDirty(true);
	}

	// Token: 0x06005CFB RID: 23803 RVA: 0x0020E510 File Offset: 0x0020C710
	public void CompleteObjective(int index, global::BaseMission.MissionInstance instance, global::BasePlayer playerFor)
	{
		if (!instance.objectiveStatuses[index].completed && !instance.objectiveStatuses[index].failed)
		{
			instance.objectiveStatuses[index].completed = true;
			instance.GetMission().OnObjectiveCompleted(index, instance, playerFor);
			this.ObjectiveCompleted(playerFor, index, instance);
			playerFor.MissionsDirty(true);
		}
	}

	// Token: 0x06005CFC RID: 23804 RVA: 0x0020E574 File Offset: 0x0020C774
	public void FailObjective(int index, global::BaseMission.MissionInstance instance, global::BasePlayer playerFor)
	{
		if (!instance.objectiveStatuses[index].completed && !instance.objectiveStatuses[index].failed)
		{
			instance.objectiveStatuses[index].failed = true;
			instance.GetMission().OnObjectiveFailed(index, instance, playerFor);
			this.ObjectiveFailed(playerFor, index, instance);
			playerFor.MissionsDirty(true);
		}
	}

	// Token: 0x06005CFD RID: 23805 RVA: 0x0020E5D8 File Offset: 0x0020C7D8
	public void FailMission(global::BaseMission.MissionInstance instance, global::BasePlayer assignee, global::BaseMission.MissionFailReason failReason)
	{
		instance.GetMission().MissionFailed(instance, assignee, failReason, true);
	}

	// Token: 0x06005CFE RID: 23806 RVA: 0x0020E5EC File Offset: 0x0020C7EC
	public virtual void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
	}

	// Token: 0x06005CFF RID: 23807 RVA: 0x0020E5F0 File Offset: 0x0020C7F0
	public void ServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float timeSinceLastThink)
	{
		if (this.ArePrerequisiteObjectivesMet(index, instance) && !this.IsStarted(index, instance))
		{
			this.ServerObjectiveStarted(assignee, index, instance);
		}
		this.DoServerThink(index, instance, assignee, timeSinceLastThink);
	}

	// Token: 0x06005D00 RID: 23808 RVA: 0x0020E61C File Offset: 0x0020C81C
	protected virtual void DoServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float timeSinceLastThink)
	{
	}

	// Token: 0x06005D01 RID: 23809 RVA: 0x0020E620 File Offset: 0x0020C820
	protected bool TryFindNearby<T>(Vector3 origin, Func<T, bool> filter, out T entity, float radius = 20f) where T : global::BaseEntity
	{
		List<T> list = Pool.Get<List<T>>();
		global::Vis.Entities<T>(origin, radius, list, -1, QueryTriggerInteraction.Collide);
		int num = -1;
		float num2 = float.PositiveInfinity;
		for (int i = 0; i < list.Count; i++)
		{
			T t = list[i];
			if (filter == null || filter(t))
			{
				float num3 = Vector3.SqrMagnitude(t.transform.position - origin);
				if (num3 < num2)
				{
					num = i;
					num2 = num3;
				}
			}
		}
		bool flag = num != -1;
		entity = (flag ? list[num] : default(T));
		Pool.FreeUnmanaged<T>(ref list);
		return flag;
	}

	// Token: 0x06005D02 RID: 23810 RVA: 0x0020E6CC File Offset: 0x0020C8CC
	public virtual void PostServerLoad(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
	}

	// Token: 0x06005D03 RID: 23811 RVA: 0x0020E6D0 File Offset: 0x0020C8D0
	public void SetObjectiveWorldLocation(int index, global::BaseMission.MissionInstance instance, Vector3 worldLocation)
	{
		instance.objectiveStatuses[index].worldLocation = worldLocation;
	}

	// Token: 0x06005D04 RID: 23812 RVA: 0x0020E6E4 File Offset: 0x0020C8E4
	public bool ArePrerequisiteObjectivesMet(int index, global::BaseMission.MissionInstance instance)
	{
		global::BaseMission mission = instance.GetMission();
		if (index < 0 || index >= mission.objectives.Length)
		{
			Debug.LogError(string.Format("Objective index {0} is invalid, mission {1} has {2} objectives", index, mission.name, mission.objectives.Length));
			return false;
		}
		global::BaseMission.MissionObjectiveEntry missionObjectiveEntry = mission.objectives[index];
		if (missionObjectiveEntry.startAfterPriorObjectives)
		{
			for (int i = 0; i < index; i++)
			{
				if (!this.IsCompleted(i, instance) && mission.objectives[i].isRequired)
				{
					return false;
				}
			}
			return true;
		}
		for (int j = 0; j < missionObjectiveEntry.startAfterCompletedObjectives.Length; j++)
		{
			int num = missionObjectiveEntry.startAfterCompletedObjectives[j];
			if (!this.IsCompleted(num, instance) && mission.objectives[num].isRequired)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005D05 RID: 23813 RVA: 0x0020E7A8 File Offset: 0x0020C9A8
	public bool CanProgress(int index, global::BaseMission.MissionInstance instance)
	{
		return !instance.GetMission().objectives[index].onlyProgressIfStarted || this.IsStarted(index, instance);
	}

	// Token: 0x06005D06 RID: 23814 RVA: 0x0020E7C8 File Offset: 0x0020C9C8
	public bool IsStarted(int index, global::BaseMission.MissionInstance instance)
	{
		return instance != null && instance.objectiveStatuses != null && index >= 0 && index < instance.objectiveStatuses.Count && instance.objectiveStatuses[index] != null && instance.objectiveStatuses[index].started;
	}

	// Token: 0x06005D07 RID: 23815 RVA: 0x0020E818 File Offset: 0x0020CA18
	public bool IsCompleted(int index, global::BaseMission.MissionInstance instance)
	{
		return instance.objectiveStatuses[index].completed || instance.objectiveStatuses[index].failed;
	}

	// Token: 0x06005D08 RID: 23816 RVA: 0x0020E840 File Offset: 0x0020CA40
	public bool IsObjectiveActive(int index, global::BaseMission.MissionInstance instance)
	{
		return instance.objectiveStatuses[index].IsObjectiveActive() && instance.IsActive();
	}

	// Token: 0x06005D09 RID: 23817 RVA: 0x0020E860 File Offset: 0x0020CA60
	public Vector3 GetObjectiveWorldLocation(int index, global::BaseMission.MissionInstance instance)
	{
		if (index < 0 || index >= instance.objectiveStatuses.Count)
		{
			Debug.LogError(string.Format("Failed to retrieve a world location for objective {0} index {1} on instance for mission {2} as it is out of range of objectiveStatuses count {3}", new object[]
			{
				base.name,
				index,
				instance.GetMission().name,
				instance.objectiveStatuses.Count
			}));
			return Vector3.zero;
		}
		return instance.objectiveStatuses[index].worldLocation;
	}

	// Token: 0x06005D0A RID: 23818 RVA: 0x0020E8E0 File Offset: 0x0020CAE0
	public virtual bool IsObjectiveValid(int index, global::BaseMission.MissionInstance instance)
	{
		return true;
	}
}
