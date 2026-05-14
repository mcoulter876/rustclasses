using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000CA7 RID: 3239
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/CookItem")]
public class MissionObjective_CookItem : global::MissionObjective
{
	// Token: 0x17000737 RID: 1847
	// (get) Token: 0x06005D17 RID: 23831 RVA: 0x0020ECD4 File Offset: 0x0020CED4
	public override global::BasePlayer.PingType PingType
	{
		get
		{
			return this.pingType;
		}
	}

	// Token: 0x17000738 RID: 1848
	// (get) Token: 0x06005D18 RID: 23832 RVA: 0x0020ECDC File Offset: 0x0020CEDC
	private bool HasPings
	{
		get
		{
			return this.pingEntitiesOnTutorialIsland != null && this.pingEntitiesOnTutorialIsland.Length != 0;
		}
	}

	// Token: 0x06005D19 RID: 23833 RVA: 0x0020ECF4 File Offset: 0x0020CEF4
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)this.targetItemAmount;
	}

	// Token: 0x06005D1A RID: 23834 RVA: 0x0020ED30 File Offset: 0x0020CF30
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		if (this.HasPings)
		{
			global::TutorialIsland currentTutorialIsland = playerFor.GetCurrentTutorialIsland();
			if (currentTutorialIsland != null)
			{
				List<global::TutorialBuildTarget> list = Pool.Get<List<global::TutorialBuildTarget>>();
				foreach (global::BaseEntityRef baseEntityRef in this.pingEntitiesOnTutorialIsland)
				{
					list.Clear();
					currentTutorialIsland.GetBuildTargets(list, baseEntityRef.Get().prefabID);
					if (list.Count > 0)
					{
						List<global::BaseOven> list2 = Pool.Get<List<global::BaseOven>>();
						global::Vis.Entities<global::BaseOven>(list[0].transform.position, 0.25f, list2, 153092352, QueryTriggerInteraction.Collide);
						if (list2.Count > 0)
						{
							playerFor.RegisterPingedEntity(list2[0], this.pingType);
						}
						Pool.FreeUnmanaged<global::BaseOven>(ref list2);
						break;
					}
				}
				Pool.FreeUnmanaged<global::TutorialBuildTarget>(ref list);
			}
		}
		if (this.checkExistingInventory)
		{
			int amount = playerFor.inventory.GetAmount(this.targetItem);
			if (amount > 0)
			{
				this.ProcessMissionEvent(playerFor, instance, index, global::BaseMission.MissionEventType.COOK, new global::BaseMission.MissionEventPayload
				{
					IntIdentifier = this.targetItem.itemid
				}, (float)amount);
			}
		}
	}

	// Token: 0x06005D1B RID: 23835 RVA: 0x0020EE4C File Offset: 0x0020D04C
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.COOK)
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
		if (this.targetItem.itemid == payload.IntIdentifier)
		{
			instance.objectiveStatuses[index].progressCurrent += (float)((int)amount);
			if (instance.objectiveStatuses[index].progressCurrent >= (float)this.targetItemAmount)
			{
				base.CompleteObjective(index, instance, playerFor);
				if (this.HasPings)
				{
					playerFor.DeregisterPingedEntity(payload.NetworkIdentifier, this.pingType);
				}
			}
			playerFor.MissionsDirty(true);
		}
	}

	// Token: 0x04004BDA RID: 19418
	[global::ItemSelector]
	[Tooltip("The cooked result that this objective is looking for (eg cooked chicken, not raw)")]
	public global::ItemDefinition targetItem;

	// Token: 0x04004BDB RID: 19419
	public int targetItemAmount;

	// Token: 0x04004BDC RID: 19420
	public global::BaseEntityRef[] pingEntitiesOnTutorialIsland;

	// Token: 0x04004BDD RID: 19421
	[SerializeField]
	private global::BasePlayer.PingType pingType = global::BasePlayer.PingType.GoTo;

	// Token: 0x04004BDE RID: 19422
	public bool checkExistingInventory;
}
