using System;
using UnityEngine;

// Token: 0x02000CB2 RID: 3250
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Harvest")]
public class MissionObjective_Harvest : global::MissionObjective
{
	// Token: 0x1700073C RID: 1852
	// (get) Token: 0x06005D49 RID: 23881 RVA: 0x0020FDB0 File Offset: 0x0020DFB0
	public override global::BasePlayer.PingType PingType
	{
		get
		{
			return this.pingType;
		}
	}

	// Token: 0x06005D4A RID: 23882 RVA: 0x0020FDB8 File Offset: 0x0020DFB8
	public override void PostServerLoad(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.PostServerLoad(index, instance, forPlayer);
		if (instance.objectiveStatuses[index].IsObjectiveActive())
		{
			this.InitialiseResourcePings(forPlayer);
		}
	}

	// Token: 0x06005D4B RID: 23883 RVA: 0x0020FDE0 File Offset: 0x0020DFE0
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)this.targetItemAmount;
	}

	// Token: 0x06005D4C RID: 23884 RVA: 0x0020FE1C File Offset: 0x0020E01C
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		this.InitialiseResourcePings(playerFor);
		if (this.countExisting && this.targetItems.Length != 0)
		{
			int num = 0;
			foreach (global::ItemDefinition definition in this.targetItems)
			{
				num += playerFor.inventory.GetAmount(definition);
			}
			this.ProcessMissionEvent(playerFor, instance, index, global::BaseMission.MissionEventType.HARVEST, new global::BaseMission.MissionEventPayload
			{
				IntIdentifier = this.targetItems[0].itemid
			}, (float)num);
		}
	}

	// Token: 0x06005D4D RID: 23885 RVA: 0x0020FEA0 File Offset: 0x0020E0A0
	private void InitialiseResourcePings(global::BasePlayer forPlayer)
	{
		if (this.pingResourceDispensers != null)
		{
			foreach (global::ItemDefinition forItem in this.pingResourceDispensers)
			{
				forPlayer.EnableResourcePings(forItem, this.pingType);
			}
		}
	}

	// Token: 0x06005D4E RID: 23886 RVA: 0x0020FEDC File Offset: 0x0020E0DC
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.HARVEST)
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
		global::ItemDefinition[] array = this.targetItems;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].itemid == payload.IntIdentifier)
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

	// Token: 0x06005D4F RID: 23887 RVA: 0x0020FF84 File Offset: 0x0020E184
	public override void ObjectiveCompleted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ObjectiveCompleted(playerFor, index, instance);
		if (this.pingResourceDispensers != null)
		{
			foreach (global::ItemDefinition forItem in this.pingResourceDispensers)
			{
				playerFor.DisableResourcePings(forItem, this.pingType);
			}
		}
	}

	// Token: 0x04004BFF RID: 19455
	[global::ItemSelector]
	public global::ItemDefinition[] targetItems;

	// Token: 0x04004C00 RID: 19456
	public int targetItemAmount;

	// Token: 0x04004C01 RID: 19457
	public global::ItemDefinition[] pingResourceDispensers;

	// Token: 0x04004C02 RID: 19458
	[SerializeField]
	private global::BasePlayer.PingType pingType = global::BasePlayer.PingType.GoTo;

	// Token: 0x04004C03 RID: 19459
	public bool countExisting;
}
