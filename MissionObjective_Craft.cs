using System;
using UnityEngine;

// Token: 0x02000CA8 RID: 3240
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Craft")]
public class MissionObjective_Craft : global::MissionObjective
{
	// Token: 0x17000739 RID: 1849
	// (get) Token: 0x06005D1D RID: 23837 RVA: 0x0020EF0C File Offset: 0x0020D10C
	public override global::BasePlayer.PingType PingType
	{
		get
		{
			return global::BasePlayer.PingType.Build;
		}
	}

	// Token: 0x06005D1E RID: 23838 RVA: 0x0020EF10 File Offset: 0x0020D110
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)this.targetItemAmount;
	}

	// Token: 0x06005D1F RID: 23839 RVA: 0x0020EF4C File Offset: 0x0020D14C
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.CRAFT_ITEM)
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
		foreach (global::ItemDefinition itemDefinition in this.targetItems)
		{
			global::ItemDefinition itemDefinition2 = global::ItemManager.FindItemDefinition(payload.IntIdentifier);
			bool flag = itemDefinition2 != null && itemDefinition2.isRedirectOf != null && itemDefinition2.isRedirectOf.itemid == itemDefinition.itemid;
			if (itemDefinition.itemid == payload.IntIdentifier || flag)
			{
				instance.objectiveStatuses[index].progressCurrent += (float)((int)amount);
				if (instance.objectiveStatuses[index].progressCurrent >= (float)this.targetItemAmount)
				{
					base.CompleteObjective(index, instance, playerFor);
				}
				playerFor.MissionsDirty(true);
				return;
			}
		}
	}

	// Token: 0x06005D20 RID: 23840 RVA: 0x0020F03C File Offset: 0x0020D23C
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		if (this.checkExistingInventory)
		{
			int num = 0;
			foreach (global::ItemDefinition definition in this.targetItems)
			{
				num += playerFor.inventory.GetAmount(definition);
			}
			if (num > 0)
			{
				this.ProcessMissionEvent(playerFor, instance, index, global::BaseMission.MissionEventType.CRAFT_ITEM, new global::BaseMission.MissionEventPayload
				{
					IntIdentifier = this.targetItems[0].itemid
				}, (float)num);
			}
		}
	}

	// Token: 0x04004BDF RID: 19423
	[global::ItemSelector]
	public global::ItemDefinition[] targetItems;

	// Token: 0x04004BE0 RID: 19424
	public int targetItemAmount;

	// Token: 0x04004BE1 RID: 19425
	public bool checkExistingInventory;
}
