using System;
using UnityEngine;

// Token: 0x02000CBB RID: 3259
public class MissionObjective_MetalDetectorDeepSeaTreasure : global::MissionObjective
{
	// Token: 0x06005D77 RID: 23927 RVA: 0x00210BBC File Offset: 0x0020EDBC
	public override bool IsObjectiveValid(int index, global::BaseMission.MissionInstance instance)
	{
		if (global::PointEntity<global::DeepSeaManager>.ServerInstance == null)
		{
			return false;
		}
		for (int i = 0; i < global::DeepSeaManager.ServerIslands.Count; i++)
		{
			if (global::DeepSeaManager.ServerIslands[i] != null)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005D78 RID: 23928 RVA: 0x00210C04 File Offset: 0x0020EE04
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		if (global::PointEntity<global::DeepSeaManager>.ServerInstance == null)
		{
			Debug.LogError("Mission instance for " + instance.GetMission().name + " failed to retrieve server instance for DeepSeaManager", instance.GetMission());
			return;
		}
		base.SetObjectiveWorldLocation(index, instance, global::DeepSeaManager.DeepSeaBounds.center);
	}

	// Token: 0x06005D79 RID: 23929 RVA: 0x00210C60 File Offset: 0x0020EE60
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (!base.IsObjectiveActive(index, instance))
		{
			return;
		}
		if (type != global::BaseMission.MissionEventType.KILL_ENTITY)
		{
			if (type != global::BaseMission.MissionEventType.OPEN_STORAGE)
			{
				if (type != global::BaseMission.MissionEventType.METAL_DETECTOR_FIND)
				{
					return;
				}
				if (payload.UintIdentifier == this.treasurePrefab.resourceID)
				{
					instance.objectiveStatuses[index].progressCurrent = float.PositiveInfinity;
					base.SoftCompleteObjective(index, instance, playerFor);
					return;
				}
				if (global::DeepSeaManager.IsInsideDeepSea(payload.WorldPosition) && !instance.objectiveStatuses[index].progressCurrent.IsInfinity())
				{
					instance.objectiveStatuses[index].progressCurrent += 1f;
					return;
				}
			}
			else if (payload.UintIdentifier == this.treasurePrefab.resourceID)
			{
				base.CompleteObjective(index, instance, playerFor);
			}
		}
		else if (payload.UintIdentifier == this.treasurePrefab.resourceID)
		{
			base.ClearSoftCompletedStatus(index, instance, playerFor);
			return;
		}
	}

	// Token: 0x04004C2D RID: 19501
	public global::GameObjectRef treasurePrefab;

	// Token: 0x04004C2E RID: 19502
	public Translate.Phrase notePhrase;

	// Token: 0x04004C2F RID: 19503
	[Tooltip("Player must have dug this many metal detector sources already for the treasure to spawn.")]
	[Min(0f)]
	public int minimumDigAttempts;

	// Token: 0x04004C30 RID: 19504
	[Min(0f)]
	[Tooltip("After this many dug up metal detector sources treasure spawn is guaranteed.")]
	public int maximumDigAttempts;

	// Token: 0x04004C31 RID: 19505
	[Tooltip("Random chance of treasure spawning after Minimum Dig Attempts.")]
	[Range(0f, 1f)]
	public float successfulDigChange = 0.33f;
}
