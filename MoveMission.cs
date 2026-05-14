using System;
using UnityEngine;

// Token: 0x02000CA0 RID: 3232
[CreateAssetMenu(menuName = "Rust/Missions/Move Mission")]
public class MoveMission : global::BaseMission
{
	// Token: 0x06005CEC RID: 23788 RVA: 0x0020E21C File Offset: 0x0020C41C
	public override void MissionStart(global::BaseMission.MissionInstance instance, global::BasePlayer assignee)
	{
		Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
		onUnitSphere.y = 0f;
		onUnitSphere.Normalize();
		Vector3 vector = assignee.transform.position + onUnitSphere * UnityEngine.Random.Range(this.minDistForMovePoint, this.maxDistForMovePoint);
		vector.y = global::WaterLevel.GetWaterOrTerrainSurface(vector, false, false, null);
		instance.objectiveStatuses[0].worldLocation = vector;
		base.MissionStart(instance, assignee);
	}

	// Token: 0x06005CED RID: 23789 RVA: 0x0020E294 File Offset: 0x0020C494
	public override void ServerThink(global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float delta)
	{
		float num = Vector3.Distance(instance.objectiveStatuses[0].worldLocation, assignee.transform.position);
		if (instance.status == global::BaseMission.MissionStatus.Active && num <= this.minDistFromLocation)
		{
			this.MissionSuccess(instance, assignee);
			global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(instance.providerID);
			if (baseNetworkable)
			{
				instance.objectiveStatuses[0].worldLocation = baseNetworkable.transform.position;
			}
			return;
		}
		if (instance.status == global::BaseMission.MissionStatus.Accomplished)
		{
			float num2 = this.minDistFromLocation;
		}
		base.ServerThink(instance, assignee, delta);
	}

	// Token: 0x04004BC0 RID: 19392
	public float minDistForMovePoint = 20f;

	// Token: 0x04004BC1 RID: 19393
	public float maxDistForMovePoint = 25f;

	// Token: 0x04004BC2 RID: 19394
	private float minDistFromLocation = 3f;
}
