using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000CB0 RID: 3248
public class MissionObjective_GoToFloatingCity : global::MissionObjective
{
	// Token: 0x06005D3E RID: 23870 RVA: 0x0020F9F0 File Offset: 0x0020DBF0
	private void OnEnable()
	{
		this.CacheSqrDistanceForCompletion();
	}

	// Token: 0x06005D3F RID: 23871 RVA: 0x0020F9F8 File Offset: 0x0020DBF8
	private void CacheSqrDistanceForCompletion()
	{
		this.sqrDistanceForCompletion = this.distanceForCompletion * this.distanceForCompletion;
		this.sqrDistanceForReset = this.distanceForReset * this.distanceForReset;
	}

	// Token: 0x06005D40 RID: 23872 RVA: 0x0020FA20 File Offset: 0x0020DC20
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
		for (int i = 0; i < global::DeepSeaManager.ServerFloatingCities.Count; i++)
		{
			if (global::DeepSeaManager.ServerFloatingCities[i] != null)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005D41 RID: 23873 RVA: 0x0020FA78 File Offset: 0x0020DC78
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		global::DeepSeaFloatingCity deepSeaFloatingCity = null;
		int count = global::DeepSeaManager.ServerFloatingCities.Count;
		using (PooledList<int> pooledList = Pool.Get<PooledList<int>>())
		{
			pooledList.Capacity = count;
			for (int i = 0; i < count; i++)
			{
				pooledList.Add(i);
			}
			for (int j = 0; j < count; j++)
			{
				int num = UnityEngine.Random.Range(j, count);
				List<int> list = pooledList;
				int index2 = j;
				PooledList<int> pooledList2 = pooledList;
				int index3 = num;
				int value = pooledList[num];
				int value2 = pooledList[j];
				list[index2] = value;
				pooledList2[index3] = value2;
				int index4 = pooledList[num];
				global::DeepSeaFloatingCity deepSeaFloatingCity2 = global::DeepSeaManager.ServerFloatingCities[index4];
				if (deepSeaFloatingCity2 != null)
				{
					deepSeaFloatingCity = deepSeaFloatingCity2;
					break;
				}
			}
			if (deepSeaFloatingCity == null)
			{
				Debug.LogError("Mission " + instance.GetMission().name + " failed to find a floating city", instance.GetMission());
			}
			else
			{
				base.SetObjectiveWorldLocation(index, instance, deepSeaFloatingCity.transform.position);
				playerFor.MissionsDirty(false);
			}
		}
	}

	// Token: 0x06005D42 RID: 23874 RVA: 0x0020FB9C File Offset: 0x0020DD9C
	protected override void DoServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float delta)
	{
		if (!base.CanProgress(index, instance) || (base.IsCompleted(index, instance) && instance.objectiveStatuses[index].blockReset))
		{
			return;
		}
		Vector3 objectiveWorldLocation = base.GetObjectiveWorldLocation(index, instance);
		float num = this.use2DDistance ? (objectiveWorldLocation - assignee.transform.position).SqrMagnitude2D() : Vector3.SqrMagnitude(objectiveWorldLocation - assignee.transform.position);
		bool completed = instance.objectiveStatuses[index].completed;
		bool flag = num <= this.sqrDistanceForCompletion;
		if (completed != flag)
		{
			if (flag)
			{
				base.CompleteObjective(index, instance, assignee);
				return;
			}
			if (num >= this.sqrDistanceForReset)
			{
				base.ResetObjective(index, instance, assignee, false, true, 0f);
			}
		}
	}

	// Token: 0x04004BF4 RID: 19444
	[Tooltip("Distance threshold to player for objective to complete (if distance is less that this value).")]
	[global::InspectorName("Distance For Completion (m)")]
	public float distanceForCompletion = 50f;

	// Token: 0x04004BF5 RID: 19445
	[global::InspectorName("Distance For Reset (m)")]
	[Tooltip("Distance threshold to player for objective to reset (if distance is greater than this value).")]
	public float distanceForReset = 50f;

	// Token: 0x04004BF6 RID: 19446
	[Tooltip("If true, disregards distance on the y-plane.")]
	public bool use2DDistance = true;

	// Token: 0x04004BF7 RID: 19447
	private float sqrDistanceForCompletion;

	// Token: 0x04004BF8 RID: 19448
	private float sqrDistanceForReset;
}
