using System;
using UnityEngine;

// Token: 0x02000CAB RID: 3243
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Equip Clothing")]
public class MissionObjective_EquipClothing : global::MissionObjective
{
	// Token: 0x06005D2D RID: 23853 RVA: 0x0020F4B8 File Offset: 0x0020D6B8
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		if (this.CheckExistingClothingOnStart)
		{
			this.ProcessMissionEvent(playerFor, instance, index, global::BaseMission.MissionEventType.CLOTHINGCHANGED, default(global::BaseMission.MissionEventPayload), 0f);
		}
	}

	// Token: 0x06005D2E RID: 23854 RVA: 0x0020F4F0 File Offset: 0x0020D6F0
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (base.IsCompleted(index, instance))
		{
			return;
		}
		if (!base.CanProgress(index, instance))
		{
			return;
		}
		if (type == global::BaseMission.MissionEventType.CLOTHINGCHANGED)
		{
			foreach (global::ItemDefinition searchFor in this.RequiredItems)
			{
				if (!playerFor.inventory.containerWear.HasItem(searchFor))
				{
					return;
				}
			}
			base.CompleteObjective(index, instance, playerFor);
			playerFor.MissionsDirty(true);
		}
	}

	// Token: 0x04004BEC RID: 19436
	public global::ItemDefinition[] RequiredItems = new global::ItemDefinition[0];

	// Token: 0x04004BED RID: 19437
	public bool CheckExistingClothingOnStart = true;
}
