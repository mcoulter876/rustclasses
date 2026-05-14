using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000CA9 RID: 3241
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Deploy")]
public class MissionObjective_DeployItem : global::MissionObjective
{
	// Token: 0x1700073A RID: 1850
	// (get) Token: 0x06005D22 RID: 23842 RVA: 0x0020F0BC File Offset: 0x0020D2BC
	public override global::BasePlayer.PingType PingType
	{
		get
		{
			return global::BasePlayer.PingType.Build;
		}
	}

	// Token: 0x06005D23 RID: 23843 RVA: 0x0020F0C0 File Offset: 0x0020D2C0
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)this.RequiredAmount;
	}

	// Token: 0x06005D24 RID: 23844 RVA: 0x0020F0FC File Offset: 0x0020D2FC
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		if (base.IsCompleted(index, instance))
		{
			return;
		}
		if (!base.CanProgress(index, instance))
		{
			return;
		}
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type == global::BaseMission.MissionEventType.DEPLOY && this.Matches(payload))
		{
			instance.objectiveStatuses[index].progressCurrent += amount;
			if (this.PingTutorialTargets)
			{
				this.UpdatePings(playerFor);
			}
			if (instance.objectiveStatuses[index].progressCurrent >= instance.objectiveStatuses[index].progressTarget)
			{
				base.CompleteObjective(index, instance, playerFor);
			}
			playerFor.MissionsDirty(true);
		}
	}

	// Token: 0x06005D25 RID: 23845 RVA: 0x0020F19C File Offset: 0x0020D39C
	private bool Matches(global::BaseMission.MissionEventPayload payload)
	{
		global::BaseEntity[] possibleOptions = this.PossibleOptions;
		for (int i = 0; i < possibleOptions.Length; i++)
		{
			if (possibleOptions[i].prefabID == payload.UintIdentifier)
			{
				return true;
			}
		}
		global::ItemDefinition itemDefinition = null;
		foreach (global::ItemDefinition itemDefinition2 in this.PossibleItems)
		{
			if (itemDefinition2.itemid == payload.IntIdentifier)
			{
				return true;
			}
			if (itemDefinition == null)
			{
				itemDefinition = global::ItemManager.FindItemDefinition(payload.IntIdentifier);
			}
			if (itemDefinition != null && itemDefinition.isRedirectOf == itemDefinition2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005D26 RID: 23846 RVA: 0x0020F230 File Offset: 0x0020D430
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		if (this.PingTutorialTargets)
		{
			this.UpdatePings(playerFor);
		}
	}

	// Token: 0x06005D27 RID: 23847 RVA: 0x0020F24C File Offset: 0x0020D44C
	private void UpdatePings(global::BasePlayer playerFor)
	{
		global::TutorialIsland currentTutorialIsland = playerFor.GetCurrentTutorialIsland();
		if (currentTutorialIsland != null)
		{
			List<global::TutorialBuildTarget> list = Pool.Get<List<global::TutorialBuildTarget>>();
			foreach (global::BaseEntity baseEntity in this.PossibleOptions)
			{
				currentTutorialIsland.GetBuildTargets(list, baseEntity.prefabID);
			}
			foreach (global::TutorialBuildTarget tutorialBuildTarget in list)
			{
				tutorialBuildTarget.UpdateActive(playerFor);
				if (tutorialBuildTarget.gameObject.activeSelf)
				{
					playerFor.AddPingAtLocation(this.PingType, tutorialBuildTarget.transform.position, 86400f, currentTutorialIsland.net.ID);
				}
				else
				{
					playerFor.RemovePingAtLocation(this.PingType, tutorialBuildTarget.transform.position, 0.5f, currentTutorialIsland.net.ID);
				}
			}
			Pool.FreeUnmanaged<global::TutorialBuildTarget>(ref list);
		}
	}

	// Token: 0x04004BE2 RID: 19426
	public global::BaseEntity[] PossibleOptions = new global::BaseEntity[0];

	// Token: 0x04004BE3 RID: 19427
	public global::ItemDefinition[] PossibleItems = new global::ItemDefinition[0];

	// Token: 0x04004BE4 RID: 19428
	public int RequiredAmount = 1;

	// Token: 0x04004BE5 RID: 19429
	public bool PingTutorialTargets;
}
