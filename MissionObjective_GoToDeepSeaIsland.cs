using System;
using UnityEngine;

// Token: 0x02000CAF RID: 3247
public class MissionObjective_GoToDeepSeaIsland : global::MissionObjective
{
	// Token: 0x06005D3A RID: 23866 RVA: 0x0020F854 File Offset: 0x0020DA54
	public override bool IsObjectiveValid(int index, global::BaseMission.MissionInstance instance)
	{
		if (global::PointEntity<global::DeepSeaManager>.ServerInstance == null)
		{
			return false;
		}
		if (!global::PointEntity<global::DeepSeaManager>.ServerInstance.IsOpen())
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

	// Token: 0x06005D3B RID: 23867 RVA: 0x0020F8AC File Offset: 0x0020DAAC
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

	// Token: 0x06005D3C RID: 23868 RVA: 0x0020F908 File Offset: 0x0020DB08
	protected override void DoServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float delta)
	{
		if (!base.CanProgress(index, instance) || (base.IsCompleted(index, instance) && instance.objectiveStatuses[index].blockReset))
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		if (global::DeepSeaManager.IsInsideDeepSea(assignee))
		{
			for (int i = 0; i < global::DeepSeaManager.ServerIslands.Count; i++)
			{
				global::DeepSeaIsland deepSeaIsland = global::DeepSeaManager.ServerIslands[i];
				if (!(deepSeaIsland == null) && Vector3.SqrMagnitude(deepSeaIsland.transform.position - assignee.transform.position) <= 22500f)
				{
					flag2 = true;
					if (assignee.IsStandingOnEntity(deepSeaIsland, 8388608))
					{
						flag = true;
						break;
					}
				}
			}
		}
		bool completed = instance.objectiveStatuses[index].completed;
		bool flag3 = flag;
		if (completed != flag3)
		{
			if (flag3)
			{
				base.CompleteObjective(index, instance, assignee);
				return;
			}
			if (!flag2)
			{
				base.ResetObjective(index, instance, assignee, false, true, 0f);
			}
		}
	}

	// Token: 0x04004BF2 RID: 19442
	private const float ISLAND_PLAYER_DISTANCE_THRESHOLD = 150f;

	// Token: 0x04004BF3 RID: 19443
	private const float ISLAND_PLAYER_DISTANCE_THRESHOLD_SQR = 22500f;
}
