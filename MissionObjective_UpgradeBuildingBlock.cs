using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000CCA RID: 3274
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Upgrade Building Block")]
public class MissionObjective_UpgradeBuildingBlock : global::MissionObjective
{
	// Token: 0x17000742 RID: 1858
	// (get) Token: 0x06005DC3 RID: 24003 RVA: 0x002127F4 File Offset: 0x002109F4
	public override global::BasePlayer.PingType PingType
	{
		get
		{
			return this.pingType;
		}
	}

	// Token: 0x06005DC4 RID: 24004 RVA: 0x002127FC File Offset: 0x002109FC
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)this.RequiredCount;
		if (this.ShouldPingBlocksLessThanTargetGrade)
		{
			global::TutorialIsland currentTutorialIsland = forPlayer.GetCurrentTutorialIsland();
			if (currentTutorialIsland != null)
			{
				Vector3 worldPosOfBuildTarget = currentTutorialIsland.GetWorldPosOfBuildTarget(0);
				List<global::BuildingBlock> list = Pool.Get<List<global::BuildingBlock>>();
				global::Vis.Entities<global::BuildingBlock>(worldPosOfBuildTarget, 32f, list, 2097152, QueryTriggerInteraction.Collide);
				if (list.Count != this.RequiredCount)
				{
					Debug.LogWarning("Non matching building block count, check RequiredCount on " + base.name);
				}
				foreach (global::BuildingBlock entity in list)
				{
					forPlayer.RegisterPingedEntity(entity, this.pingType);
				}
				Pool.FreeUnmanaged<global::BuildingBlock>(ref list);
			}
		}
	}

	// Token: 0x06005DC5 RID: 24005 RVA: 0x002128EC File Offset: 0x00210AEC
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.UPGRADE_BUILDING_GRADE)
		{
			return;
		}
		if (base.IsCompleted(index, instance) || !base.CanProgress(index, instance))
		{
			return;
		}
		if (payload.IntIdentifier >= (int)this.TargetGrade)
		{
			instance.objectiveStatuses[index].progressCurrent += 1f;
			if (instance.objectiveStatuses[index].progressCurrent >= (float)this.RequiredCount)
			{
				base.CompleteObjective(index, instance, playerFor);
			}
			playerFor.MissionsDirty(true);
			if (this.ShouldPingBlocksLessThanTargetGrade)
			{
				playerFor.DeregisterPingedEntity(payload.NetworkIdentifier, this.pingType);
			}
		}
	}

	// Token: 0x04004C69 RID: 19561
	public bool ShouldPingBlocksLessThanTargetGrade;

	// Token: 0x04004C6A RID: 19562
	[SerializeField]
	[FormerlySerializedAs("PingType")]
	private global::BasePlayer.PingType pingType;

	// Token: 0x04004C6B RID: 19563
	public global::BuildingGrade.Enum TargetGrade;

	// Token: 0x04004C6C RID: 19564
	public int RequiredCount = 6;
}
