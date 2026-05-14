using System;
using UnityEngine;

// Token: 0x02000CB3 RID: 3251
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/HaveItem")]
public class MissionObjective_HaveItem : global::MissionObjective
{
	// Token: 0x06005D51 RID: 23889 RVA: 0x0020FFD8 File Offset: 0x0020E1D8
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)this.targetItemAmount;
	}

	// Token: 0x06005D52 RID: 23890 RVA: 0x00210014 File Offset: 0x0020E214
	protected override void DoServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float delta)
	{
		if (!base.CanProgress(index, instance) || this.targetItem == null || (base.IsCompleted(index, instance) && this.canBeReset && instance.objectiveStatuses[index].blockReset))
		{
			return;
		}
		if (base.IsCompleted(index, instance) && !this.canBeReset)
		{
			return;
		}
		int amount = assignee.inventory.GetAmount(this.targetItem.itemid, false);
		bool completed = instance.objectiveStatuses[index].completed;
		bool flag = amount >= this.targetItemAmount;
		if (completed != flag)
		{
			if (flag)
			{
				base.CompleteObjective(index, instance, assignee);
			}
			else
			{
				base.ResetObjective(index, instance, assignee, false, true, 0f);
				if (this.resetFollowupObjectives)
				{
					base.ResetFollowupObjectives(index, instance, assignee, true);
				}
			}
		}
		if (amount != (int)instance.objectiveStatuses[index].progressCurrent)
		{
			instance.objectiveStatuses[index].progressCurrent = (float)amount;
			assignee.MissionsDirty(false);
		}
	}

	// Token: 0x04004C04 RID: 19460
	[global::ItemSelector]
	public global::ItemDefinition targetItem;

	// Token: 0x04004C05 RID: 19461
	public int targetItemAmount;

	// Token: 0x04004C06 RID: 19462
	[Tooltip("If true, this objective will no longer be marked as completed if the objective criteria are no longer met.")]
	public bool canBeReset = true;

	// Token: 0x04004C07 RID: 19463
	[Tooltip("If true and canBeReset is enabled, then all objectives after this one will also be reset if this objective criteria is no longer met.")]
	public bool resetFollowupObjectives = true;

	// Token: 0x04004C08 RID: 19464
	[Header("Tutorial")]
	public global::BaseEntityRef[] pingEntitiesOnTutorialIsland;

	// Token: 0x04004C09 RID: 19465
	public global::BasePlayer.PingType pingType = global::BasePlayer.PingType.GoTo;
}
