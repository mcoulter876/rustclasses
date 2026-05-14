using System;
using UnityEngine;

// Token: 0x02000471 RID: 1137
public class MetalDetectorMissionFlag : global::MetalDetectorFlag
{
	// Token: 0x06003919 RID: 14617 RVA: 0x001643A0 File Offset: 0x001625A0
	public override void OnFullyDug(global::BasePlayer player)
	{
		if (player == null)
		{
			return;
		}
		global::BaseMission.MissionInstance missionInstance;
		if (player.TryGetActiveMissionInstance(out missionInstance))
		{
			global::BaseMission mission = missionInstance.GetMission();
			int count = missionInstance.objectiveStatuses.Count;
			int num = mission.objectives.Length;
			if (count != num)
			{
				Debug.LogError(string.Format("Mission instance for mission {0} contains data for {1} objectives but mission has {2} objectives", mission.name, count, num), mission);
				return;
			}
			for (int i = 0; i < missionInstance.objectiveStatuses.Count; i++)
			{
				global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus = missionInstance.objectiveStatuses[i];
				if (objectiveStatus.IsObjectiveActive() && !objectiveStatus.softCompleted)
				{
					global::MissionObjective_MetalDetectorDeepSeaTreasure missionObjective_MetalDetectorDeepSeaTreasure = mission.objectives[i].objective as global::MissionObjective_MetalDetectorDeepSeaTreasure;
					if (missionObjective_MetalDetectorDeepSeaTreasure != null && objectiveStatus.progressCurrent >= (float)missionObjective_MetalDetectorDeepSeaTreasure.minimumDigAttempts && (objectiveStatus.progressCurrent >= (float)missionObjective_MetalDetectorDeepSeaTreasure.maximumDigAttempts || UnityEngine.Random.Range(0f, 1f) <= missionObjective_MetalDetectorDeepSeaTreasure.successfulDigChange))
					{
						if (this.Collision != null)
						{
							this.Collision.enabled = false;
						}
						global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(missionObjective_MetalDetectorDeepSeaTreasure.treasurePrefab.resourcePath, base.transform.position, Quaternion.Euler(0f, (float)UnityEngine.Random.Range(0, 360), 0f), true);
						baseEntity.Spawn();
						global::SingleUseMissionStorageContainer singleUseMissionStorageContainer = baseEntity as global::SingleUseMissionStorageContainer;
						if (singleUseMissionStorageContainer != null)
						{
							singleUseMissionStorageContainer.PermitUserId(player.userID.Get());
						}
						global::BaseMission.MissionEventPayload payload = new global::BaseMission.MissionEventPayload
						{
							NetworkIdentifier = baseEntity.net.ID,
							UintIdentifier = baseEntity.prefabID,
							WorldPosition = base.transform.position
						};
						player.ProcessMissionEvent(global::BaseMission.MissionEventType.METAL_DETECTOR_FIND, payload, 1f);
						return;
					}
				}
			}
		}
		base.OnFullyDug(player);
	}
}
